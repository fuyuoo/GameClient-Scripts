// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ModuleUpdatesPopup.cs
// Time:        2025-09-01 13:43:23
// Author:      sunhaowen
// Email:       sunhaowen@cyou-inc.com
// Version:     v1.0.8
// Description: 改固定cardframe层为动态，第8版实现
// ========================================================================

using UnityEditor;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using Newtonsoft.Json;

/// <summary>
/// Unity 打开工程时自动弹出的「模块更新日志」窗口。  
/// 数据全部直接来自 SVN：  
/// 1. 先用 <see cref="DownloadModulesXml"/> 把 modules.xml 取到本地。  
/// 2. 再遍历其中的 (name,plan,version)，拼成  
///    svn://10.2.6.20/…/仓库/<b>Name</b>/<b>Plan</b>/<b>Name_Plan_Version</b>/module_config.json  
///    依次 <see cref="DownloadSingleModuleConfig"/> 下载并解析。  
/// 3. 把所有模块按时间倒序显示；右下角 Toggle 可静默 7 天。  
/// </summary>
[InitializeOnLoad]
public class ModuleUpdatesPopup : EditorWindow
{
    // 与导出工具保持一致：CardFrame/Tools/Module/ModuleManagerTool.exe
    private const string MAIN_EXE_NAME        = "ModuleManagerTool.exe";
    // private const string MODULE_RELATIVE_PATH = "Tools\\Module";
    
    // ====== 7 天静默（与安装器共享）======
    private const string SUPPRESS_FILE_NAME = ".mmt_suppress_until";
    private const string PREF_SUPPRESS      = "MMT_UpdatePopupSuppress"; // 可选：保留老的 EditorPrefs 兼容
    private const string SESSION_SHOWN      = "MMT_InstallerShownThisSession"; // 避免同一会话多次弹
    // 本次 Unity 进程只弹一次（跨脚本重编也不再弹）
    private const string SESSION_POPUP_SHOWN = "MMT_InstallerAutoOpenDone";
    
    /// <summary>
    /// 用法：在 Unity 菜单点击「游戏工具箱/20 模块化工具/模块更新日志」。
    /// 作用：直接打开安装窗体（ModuleManagerForm）。
    /// 说明：会自动探测 CardFrame 根，并以 /installer --path 传给安装器。
    /// </summary>
    [MenuItem("Tools/模块化工具/模块安装器", false, 21)]
    public static void OpenInstallerByMenu()
    {
        OpenInstaller();
    }

    /// <summary>
    /// 用法：Unity 菜单【游戏工具箱/20 模块化工具/模块安装器】点击后调用；
    /// 行为：自动探测 CardFrame 根目录，解析 EXE（优先 Public\Modules），并以 /installer --path "<CardFrame>" 启动。
    /// </summary>
    public static void OpenInstaller()
    {
        string cardFrameRoot = GetCardFrameRoot();
        if (string.IsNullOrEmpty(cardFrameRoot))
        {
            EditorUtility.DisplayDialog("错误",
                "未找到项目根目录（同级需含 Client / Public / Server）。", "OK");
            return;
        }

        string exePath = ResolveInstallerExe(cardFrameRoot);
        if (string.IsNullOrEmpty(exePath))
        {
            var tried = BuildExeCandidates(cardFrameRoot);
            EditorUtility.DisplayDialog(
                "错误",
                "未找到模块化工具可执行文件，已尝试以下路径：\n" + string.Join("\n", tried.Select(p => "• " + p)),
                "OK");
            return;
        }

        string args = $"/installer --path \"{cardFrameRoot}\"";
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName         = exePath,
                WorkingDirectory = Path.GetDirectoryName(exePath),
                Arguments        = args,
                UseShellExecute  = false
            });
        }
        catch (Exception ex)
        {
            EditorUtility.DisplayDialog("错误", $"启动安装器失败：\n{ex.Message}", "OK");
        }
    }

    
    /// <summary>
    /// 用法：根据项目根构造 EXE 搜索候选路径（按优先级从高到低）。
    /// </summary>
    private static string[] BuildExeCandidates(string root)
    {
        return new[]
        {
            Path.Combine(root, "Public", "Modules", MAIN_EXE_NAME),                      // 新：根直挂
            Path.Combine(root, "Public", "Modules", "ModuleManagerTool", MAIN_EXE_NAME), // 新：子目录
            Path.Combine(root, "Tools",  "Module",  MAIN_EXE_NAME),                      // 旧：兼容
        };
    }
    
    /// <summary>
    /// 用法：Unity 启动或域装载后，下一帧调用一次；
    /// 通过 SessionState 确保“本进程只弹一次”，避免脚本重编期间反复弹窗。
    /// </summary>
    [InitializeOnLoadMethod]
    private static void RegisterAutoPopup()
    {
        EditorApplication.delayCall += AutoPopupOncePerSession;
    }

    
    private static void AutoPopupOncePerSession()
    {
        // 先设“已弹过”闸门（整个 Unity 进程有效，脚本重编不重置）
        if (SessionState.GetBool(SESSION_POPUP_SHOWN, false))
            return;
        SessionState.SetBool(SESSION_POPUP_SHOWN, true);

        // 若在 7 天静默期内，直接退出（不弹，不打开）
        if (IsSuppressedNow())
            return;

        // 未静默 → 直接打开安装器（只在本进程首次执行到这里时发生一次）
        OpenInstaller();
    }

    // 读取 CardFrame/Public/Modules/.mmt_suppress_until 与（可选）EditorPrefs
    private static bool IsSuppressedNow()
    {
        // 1) 文件判定（与安装器共享）
        try
        {
            string root = GetCardFrameRoot();
            string p = Path.Combine(root, "Public", "Modules", SUPPRESS_FILE_NAME);
            if (File.Exists(p))
            {
                var s = (File.ReadAllText(p) ?? "").Trim();
                long ticks;
                if (long.TryParse(s, out ticks))
                    if (DateTime.UtcNow < new DateTime(ticks, DateTimeKind.Utc))
                        return true;

                DateTime dt;
                if (DateTime.TryParse(s, out dt))
                    if (DateTime.UtcNow < dt.ToUniversalTime())
                        return true;

                // 过期可选清理（不强制）
                // if (DateTime.UtcNow >= new DateTime(ticks, DateTimeKind.Utc)) File.Delete(p);
            }
        }
        catch { /* 忽略 */ }

        // 2) （可选）兼容旧的 EditorPrefs 静默
        try
        {
            long ticks = 0;
            long.TryParse(EditorPrefs.GetString(PREF_SUPPRESS, "0"), out ticks);
            if (ticks > 0 && DateTime.UtcNow < new DateTime(ticks, DateTimeKind.Utc))
                return true;
        }
        catch { /* 忽略 */ }

        return false;
    }

    
    /// <summary>
    /// 用法：启动安装器前调用；按优先级返回存在的 EXE 完整路径；不存在返回 null。
    /// </summary>
    private static string ResolveInstallerExe(string cardFrameRoot)
    {
        if (string.IsNullOrEmpty(cardFrameRoot)) return null;

        var candidates = BuildExeCandidates(cardFrameRoot);
        foreach (var p in candidates)
            if (!string.IsNullOrEmpty(p) && File.Exists(p))
                return p;

        return null;
    }

    /// <summary>
    /// 用法：任何需要“项目根（同级含 Client/Public/Server）”的位置调用。
    /// 行为：自 Application.dataPath 向上寻找“同级含 Client/Public/Server”的目录；
    ///       若找不到，则回退为工程根（Assets 的上一级）。
    /// 说明：不再依赖目录名必须等于“CardFrame”，适配不同项目根名称。
    /// </summary>
    private static string GetCardFrameRoot()
    {
        string start = Application.dataPath;
        var cur = new DirectoryInfo(start);
        for (int i = 0; cur != null && i <= 10; i++, cur = cur.Parent)
        {
            if (IsBaseProjectRoot(cur.FullName))
                return cur.FullName;
        }
        // 兜底：工程根 = Assets 的上一级
        return Path.GetDirectoryName(Application.dataPath);
    }
    
    /// <summary>
    /// 用法：内部辅助；判断是否为“基础工程根”。
    /// 规则：同级必须同时存在 Client / Public / Server 目录。
    /// </summary>
    private static bool IsBaseProjectRoot(string dir)
    {
        try
        {
            return Directory.Exists(Path.Combine(dir, "Client")) &&
                   Directory.Exists(Path.Combine(dir, "Public")) &&
                   Directory.Exists(Path.Combine(dir, "Server"));
        }
        catch
        {
            return false;
        }
    }
    
    // #region ----- 常量 & 偏好键 -----
    // /// <summary>SVN 仓库根（与 ModuleManagerTool 一致）</summary>
    // private const string SVN_ROOT = 
    //     "svn://10.2.6.20/TechCenter/Tools/Tool/ModuleManager/Repositories/"; // :contentReference[oaicite:0]{index=0}
    // private const string MODULES_XML    = "modules.xml";
    // private const string PREF_SUPPRESS  = "MMT_UpdatePopupSuppress"; // 一周静默
    // private const string SESSION_SHOWN = "MMT_UpdatePopupShown";    // 本会话已弹
    // private static readonly TimeSpan SUPPRESS_SPAN = TimeSpan.FromDays(7);  //测试：10 秒: TimeSpan.FromSeconds(10);
    // private const string INSTALLER_FOLDER  = "Installer";
    // private const string INSTALLER_EXE_NAME = "ModuleInstaller.exe";
    //
    // private const bool ENABLE_AUTO_POPUP = false; 
    //
    // private static readonly string TMP_DIR = 
    //     Path.Combine(Path.GetTempPath(), "ModuleUpdatesCache");
    //
    // #endregion
    //
    // #region ----- 数据结构 -----
    // /// <summary>modules.xml 里的一条版本声明</summary>
    // private readonly struct ModuleStub
    // {
    //     public readonly string name, plan, version;
    //     public ModuleStub(string n, string p, string v) { name = n; plan = p; version = v; }
    // }
    //
    // /// <summary>拼合后的单模块配置 + 时间</summary>
    // private sealed class UpdateInfo
    // {
    //     public string Name, Plan, Version, Description, ChangeLog;
    //     public DateTime Time;              // 用于排序
    // }
    //
    // private readonly List<UpdateInfo> _updates = new();
    // private Vector2 _scroll;
    // private bool    _dontShowAgain;
    // #endregion
    //
    // #region ----- 自动弹窗入口 -----
    //
    // /// <summary>
    // /// 注册一次 delayCall；此时不能访问 SessionState。
    // /// </summary>
    // [InitializeOnLoadMethod]
    // private static void RegisterAutoPopup()
    // {
    //     if (!ENABLE_AUTO_POPUP) return;             // 关闭时直接跳过
    //     
    //     // delayCall 会在 Editor 完全就绪、且每次 Domain Reload 后执行一次
    //     EditorApplication.delayCall += AutoPopupOncePerSession;
    // }
    //
    // /// <summary>
    // /// 真正的自动弹窗逻辑：<br/>
    // /// 1. 已弹过 → 直接 return<br/>
    // /// 2. 未弹过 → 先打 Session 标记，再检查一周静默，再打开窗口
    // /// </summary>
    // private static void AutoPopupOncePerSession()
    // {
    //     if (SessionState.GetBool(SESSION_SHOWN, false))
    //         return;                                     // 当会话里已经弹过
    //
    //     SessionState.SetBool(SESSION_SHOWN, true);     // 标记已弹
    //
    //     // 判断一周静默
    //     long ticks = long.TryParse(EditorPrefs.GetString(PREF_SUPPRESS, "0"), out var t) ? t : 0;
    //     if (ticks > 0 && DateTime.UtcNow < new DateTime(t, DateTimeKind.Utc))
    //         return;                                     // 仍处静默期
    //
    //     OpenWindow();                                   // 弹窗
    // }
    //
    // /// <summary>
    // /// 菜单手动打开：永远可用
    // /// </summary>
    // [MenuItem("游戏工具箱/20 模块化工具/模块更新日志", false, 20)]
    // private static void OpenFromMenu() => OpenWindow();
    //
    // /// <summary>
    // /// 统一的窗口创建
    // /// </summary>
    // private static void OpenWindow()
    // {
    //     GetWindow<ModuleUpdatesPopup>(true, "模块更新日志");
    // }
    // #endregion
    //
    // #region ----- 生命周期 -----
    // private void OnEnable()  => ReloadData();
    //
    // // 原有 OnDisable 方法保持即可；确保写到 PREF_SUPPRESS
    // private void OnDisable()
    // {
    //     if (_dontShowAgain)
    //     {
    //         var until = DateTime.UtcNow + SUPPRESS_SPAN;
    //         EditorPrefs.SetString(PREF_SUPPRESS, until.Ticks.ToString());
    //     }
    // }
    //
    // /// <summary>
    // /// 关闭窗口时若勾选静默，则写入 EditorPrefs。
    // /// </summary>
    // private static void SetSuppress() =>
    //     EditorPrefs.SetString(PREF_SUPPRESS, (DateTime.UtcNow + SUPPRESS_SPAN).Ticks.ToString());
    // #endregion
    //
    // #region ----- GUI 绘制 -----
    // // 成员字段
    // private GUIStyle _title, _sub, _desc;
    //
    // /// <summary>
    // /// 确保样式已创建（懒加载）。
    // /// </summary>
    // private void EnsureStyles()
    // {
    //     if (_title != null) return;                // 已存在则跳过
    //
    //     _title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 14 };
    //     _sub   = new GUIStyle(EditorStyles.label)      { fontSize = 12 };
    //     _desc  = new GUIStyle(EditorStyles.wordWrappedLabel);
    // }
    //
    // private void OnGUI()
    // {
    //     EnsureStyles();                             // ★ 防止样式为 null
    //
    //     DrawToolbar();
    //
    //     if (_updates.Count == 0)
    //     {
    //         EditorGUILayout.HelpBox("暂无模块信息，请检查 SVN 或网络连接。", MessageType.Info);
    //         return;
    //     }
    //
    //     // 滚动区域
    //     try
    //     {
    //         _scroll = EditorGUILayout.BeginScrollView(_scroll);
    //         foreach (var u in _updates)
    //             DrawOne(u);                         // 内部用 _title/_sub/_desc
    //     }
    //     finally
    //     {
    //         // 无论过程中是否抛异常，都保证成对 End
    //         EditorGUILayout.EndScrollView();
    //     }
    //
    //     // 右下角 Toggle
    //     using (new GUILayout.HorizontalScope())
    //     {
    //         GUILayout.FlexibleSpace();
    //         _dontShowAgain = GUILayout.Toggle(_dontShowAgain, "一周内不再自动弹窗");
    //     }
    // }
    //
    // // DrawOne() 中新增“描述”行
    // private void DrawOne(UpdateInfo up)
    // {
    //     EnsureStyles();
    //
    //     GUILayout.Label($"{up.Name}  ({up.Plan})", _title);
    //     GUILayout.Label($"版本：{up.Version}   |   日期：{up.Time:yyyy-MM-dd}", _sub);
    //     GUILayout.Label($"描述：{up.Description}", _desc);   // ★ 显示描述
    //     GUILayout.Label($"更新内容：{up.ChangeLog}", _desc);
    //     
    //     GUILayout.BeginHorizontal();
    //     GUILayout.FlexibleSpace();
    //     if (GUILayout.Button("安装该模块", GUILayout.Width(100)))
    //     {
    //         StartInstaller(up);
    //     }
    //     GUILayout.EndHorizontal();
    //
    //     GUILayout.Space(6);
    //     DrawSplitter();
    //     GUILayout.Space(4);
    // }
    //
    // /// <summary>
    // /// 绘制顶端工具栏（刷新按钮）。
    // /// </summary>
    // private void DrawToolbar()
    // {
    //     using var _ = new GUILayout.HorizontalScope(EditorStyles.toolbar);
    //     if (GUILayout.Button("刷新", EditorStyles.toolbarButton, GUILayout.Width(40)))
    //         ReloadData();
    // }
    //
    // /// <summary>
    // /// 浅灰色 1px 分割线。
    // /// </summary>
    // private static void DrawSplitter()
    // {
    //     var rect = EditorGUILayout.GetControlRect(false, 1);
    //     EditorGUI.DrawRect(rect, new Color(.4f, .4f, .4f, .3f));
    // }
    // #endregion
    //
    // #region ----- 数据加载核心流程 -----
    // /// <summary>
    // /// 总体刷新：下载 XML → 下载每个 module_config.json → 排序。
    // /// </summary>
    // private void ReloadData()
    // {
    //     _updates.Clear();
    //     Directory.CreateDirectory(TMP_DIR);
    //
    //     try
    //     {
    //         // 1. modules.xml
    //         string xmlPath = DownloadModulesXml();
    //
    //         // 2. 枚举所有 stub
    //         foreach (var stub in ParseModulesXml(xmlPath))
    //         {
    //             // 跳过BaseProject特例
    //             if (stub.name.Equals("BaseProject", StringComparison.OrdinalIgnoreCase))
    //                 continue;
    //
    //             var (cfg, mtime) = DownloadSingleModuleConfig(stub);
    //             if (cfg == null) continue;        // 下载失败自动忽略
    //
    //             _updates.Add(new UpdateInfo
    //             {
    //                 Name        = cfg.moduleName,
    //                 Plan        = cfg.plan,
    //                 Version     = cfg.version,
    //                 Description = cfg.description,
    //                 ChangeLog   = cfg.changeLog,
    //                 Time        = GuessTime(cfg, mtime)
    //             });
    //         }
    //
    //         // 3. 时间倒序
    //         _updates.Sort((a,b) => b.Time.CompareTo(a.Time));
    //     }
    //     catch (Exception ex)
    //     {
    //         UnityEngine.Debug.LogError($"ModuleUpdatesPopup 加载失败：{ex.Message}");
    //     }
    //
    //     Repaint();
    // }
    //
    // /// <summary>
    // /// 调用 svn export 把云端 modules.xml 存到本地临时目录。
    // /// </summary>
    // /// <returns>本地文件完整路径</returns>
    // private static string DownloadModulesXml()
    // {
    //     string local = Path.Combine(TMP_DIR, MODULES_XML);
    //     ExecSvn($"export --force \"{SVN_ROOT}{MODULES_XML}\" \"{local}\"");
    //     return local;
    // }
    //
    // /// <summary>
    // /// 解析 SVN 下载到的 modules.xml，产出 (name, plan, version) 列表。  
    // /// 不再试图 new XmlNodeList，而是先取节点列表再判空。  
    // /// </summary>
    // private static IEnumerable<ModuleStub> ParseModulesXml(string xmlPath)
    // {
    //     var doc = new XmlDocument();
    //     doc.Load(xmlPath);
    //
    //     // /modules/moduleGroup
    //     XmlNodeList groupNodes = doc.SelectNodes("/modules/moduleGroup");
    //     if (groupNodes == null) yield break;
    //
    //     foreach (XmlNode group in groupNodes)
    //     {
    //         string name = group.SelectSingleNode("name")?.InnerText ?? "";
    //         string plan = group.SelectSingleNode("plan")?.InnerText ?? "";
    //
    //         // /modules/moduleGroup/versions/version
    //         XmlNodeList versionNodes = group.SelectNodes("versions/version");
    //         if (versionNodes == null) continue;
    //
    //         foreach (XmlNode ver in versionNodes)
    //         {
    //             string version = ver.SelectSingleNode("versionNumber")?.InnerText ?? "1.0.0";
    //             yield return new ModuleStub(name, plan, version);
    //         }
    //     }
    // }
    //
    //
    // /// <summary>
    // /// svn export 单个 module_config.json，并用 Newtonsoft 反序列化。
    // /// </summary>
    // /// <param name="stub">模块三元组</param>
    // /// <returns>反序列化结果；失败则返回 null 并打印警告</returns>
    // private static (SingleModuleConfig cfg, DateTime mtime) DownloadSingleModuleConfig(ModuleStub stub)
    // {
    //     string dirName = $"{stub.name}_{stub.plan}_{stub.version}";
    //     string svnPath = $"{SVN_ROOT}{stub.name}/{stub.plan}/{dirName}/module_config.json";
    //     string local   = Path.Combine(TMP_DIR, $"{dirName}.json");
    //
    //     try
    //     {
    //         ExecSvn($"export --force \"{svnPath}\" \"{local}\"");
    //     }
    //     catch (Exception e)
    //     {
    //         // ★ 仅打印警告，返回空，调用方会 continue
    //         UnityEngine.Debug.LogWarning($"模块 {dirName} 忽略：{e.Message}");
    //         return (null, default);
    //     }
    //
    //     var json = File.ReadAllText(local);
    //     var cfg  = JsonConvert.DeserializeObject<SingleModuleConfig>(json);
    //     var mtime = File.GetLastWriteTimeUtc(local);
    //     return (cfg, mtime);
    // }
    //
    // /// <summary>
    // /// 根据 changeLog 中的 yyyyMMdd 或文件时间推断“更新日期”。
    // /// </summary>
    // private static DateTime GuessTime(SingleModuleConfig cfg, DateTime fileMtime)
    // {
    //     var m = Regex.Match(cfg.changeLog ?? "", @"(\d{8})");
    //     if (m.Success && DateTime.TryParseExact(m.Value,"yyyyMMdd",null,
    //             System.Globalization.DateTimeStyles.None,out var dt))
    //         return dt;
    //     return fileMtime;                  // ★ json 的最后修改时间
    // }
    // #endregion
    //
    // #region ----- SVN 帮助函数 -----
    // /// <summary>
    // /// 调用命令行 svn；若 exitCode≠0 则抛异常。
    // /// </summary>
    // private static void ExecSvn(string args)
    // {
    //     using var p = new Process {
    //         StartInfo = new ProcessStartInfo {
    //             FileName               = "svn",
    //             Arguments              = args,
    //             UseShellExecute        = false,
    //             RedirectStandardError  = true,
    //             RedirectStandardOutput = true,
    //             CreateNoWindow         = true
    //         }
    //     };
    //     p.Start();
    //     string err = p.StandardError.ReadToEnd();
    //     string outp= p.StandardOutput.ReadToEnd();
    //     p.WaitForExit();
    //     if (p.ExitCode != 0)
    //         throw new Exception($"svn {args}\n{err}\n{outp}");
    // }
    //
    // /// <summary>
    // /// 启动 安装窗体 并跳到指定模块
    // /// </summary>
    // /// <param name="up"></param>
    // private void StartInstaller(UpdateInfo up)
    // {
    //     // 1.计算 CardFrame 根目录（GameClient/../..）
    //     string cardFrameRoot = Path.GetFullPath(Path.Combine(
    //         Environment.CurrentDirectory, "..", ".."));
    //
    //     // 2.新的 installer exe 路径
    //     string exePath = Path.Combine(
    //         cardFrameRoot,
    //         "Tools", "Module",
    //         INSTALLER_FOLDER,
    //         INSTALLER_EXE_NAME);      // 指向 Installer\ModuleInstaller.exe
    //
    //     if (!File.Exists(exePath))
    //     {
    //         EditorUtility.DisplayDialog("错误", $"找不到安装器：\n{exePath}", "OK");
    //         return;
    //     }
    //
    //     // 3.传递参数（保持不变，如有需要可再调整）
    //     var psi = new ProcessStartInfo
    //     {
    //         FileName  = exePath,
    //         Arguments =
    //             $"--install \"{up.Name}\" \"{up.Plan}\" \"{up.Version}\" " +
    //             $"--path \"{cardFrameRoot}\"",
    //         UseShellExecute = false
    //     };
    //     Process.Start(psi);
    // }
    //
    // #endregion
    //
    // #region ----- JSON 映射类 -----
    // /// <summary>
    // /// 与 module_config.json 结构对应的 POCO（源自 ModuleManagerTool）:contentReference[oaicite:2]{index=2}。
    // /// </summary>
    // private sealed class SingleModuleConfig
    // {
    //     public string moduleName;
    //     public string plan;
    //     public string version;
    //     public string description;
    //     public string changeLog;
    //     public List<string> clientPaths;
    //     public List<string> serverPaths;
    //     public List<string> tablePaths;
    // }
    // #endregion
}
