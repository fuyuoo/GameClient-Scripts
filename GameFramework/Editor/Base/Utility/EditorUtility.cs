// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EditorUtilityX.cs
// Time:        2021-07-02 03:00:06
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: File Class
// ========================================================================

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using GameFramework.Base;
using GameFrameworkEditor;
using ICSharpCode.SharpZipLib.Zip;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace GameFrameworkEditor
{
    // [InitializeOnLoad]
    public static partial class EditorUtility
    {
        /// <summary>
        /// 默认编码格式。
        /// </summary>
        public static readonly Encoding UTF8WithoutBom = new UTF8Encoding(false);
        
        /// <summary>
        /// 用于非主线程里执行主线程的函数
        /// </summary>
        private static readonly Queue<Action> s_MainThreadActions = new Queue<Action>();

        static EditorUtility()
        {
            EditorApplication.update -= OnEditorUpdate;
            EditorApplication.update += OnEditorUpdate;
        }

        /// <summary>
        /// 目标平台是否一致。
        /// </summary>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static bool IsPlatformTypeTarget(PlatformType platformType)
        {
            return GetCurrentBuildPlatformType() == platformType;
        }

        /// <summary>
        /// 切换到目标平台。
        /// </summary>
        /// <param name="platformType"></param>
        public static void SwitchPlatform(PlatformType platformType)
        {
            if (GetCurrentBuildPlatformType() != platformType)
            {
                BuildTargetGroup buildTargetGroup = GetBuildTargetGroupByType(platformType);
                BuildTarget buildTarget = GetBuildTargetByType(platformType);
                SwitchPlatform(buildTargetGroup, buildTarget);
            }
        }

        /// <summary>
        /// 切换指定平台。
        /// </summary>
        /// <param name="targetGroup"></param>
        /// <param name="buildTarget"></param>
        public static void SwitchPlatform(BuildTargetGroup targetGroup, BuildTarget buildTarget)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(targetGroup, buildTarget);
            // 强制刷新资源，以确保平台切换生效
            AssetDatabase.Refresh();
            Debug.Log($"Switch target platform: {buildTarget} finish.");
        }

        /// <summary>
        /// 清楚控制台日志。
        /// </summary>
        public static void ClearConsoleLog()
        {
            Assembly assembly = Assembly.GetAssembly(typeof(UnityEditor.Editor));
            Type type = assembly.GetType("UnityEditor.LogEntries");
            MethodInfo method = type.GetMethod("Clear");
            if (method != null)
            {
                method.Invoke(new object(), null);
            }
        }

        /// <summary>
        /// 捕获Unity Editor update事件
        /// </summary>
        private static void OnEditorUpdate()
        {
            // 主线程委托
            while (s_MainThreadActions.Count > 0)
            {
                var action = s_MainThreadActions.Dequeue();
                if (action != null)
                {
                    action();
                }
            }
        }

        /// <summary>
        /// 异步线程回到主线程进行回调
        /// </summary>
        /// <param name="action"></param>
        public static void CallMainThread(Action action)
        {
            s_MainThreadActions.Enqueue(action);
        }

        public static List<string> FindAssets(string filter, string[] searchInFolders)
        {
            var list = new List<string>();
            var guids = AssetDatabase.FindAssets(filter, searchInFolders);
            foreach (var guid in guids)
            {
                list.Add(AssetDatabase.GUIDToAssetPath(guid));
            }

            return list;
        }

        public static HashSet<string> GetFilesHashSet(string path, HashSet<string> list = null)
        {
            if (list == null)
            {
                list = new HashSet<string>();
            }

            foreach (var file in Directory.GetFiles(path))
            {
                list.Add(file);
            }

            foreach (var subDir in Directory.GetDirectories(path))
            {
                GetFilesHashSet(subDir, list);
            }

            return list;
        }

        public static string MakeRelative(string dir, string file)
        {
            Debug.Log(dir + "\n" + file);

            return new Uri(file).MakeRelativeUri(new Uri(dir)).ToString();
        }

        public static string GetRelativePath(string folder, string filespec)
        {
            Uri pathUri = new Uri(filespec);
            // Folders must end in a slash
            if (!folder.EndsWith(System.IO.Path.DirectorySeparatorChar.ToString()))
            {
                folder += System.IO.Path.DirectorySeparatorChar;
            }

            Uri folderUri = new Uri(folder);

            return Uri.UnescapeDataString(folderUri.MakeRelativeUri(pathUri).ToString().Replace('\\', '/'));
        }

        /// <summary>
        /// 返回一个数最大次幂。
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static int CalcMaxPower(int num)
        {
            int index = 0;
            for (int i = 0; i < 32; i++)
            {
                if ((num & (1 << i)) == (1 << i))
                {
                    index = i;
                }
            }

            return 1 << index;
        }

        /// <summary>
        /// 一个数是否是二的次幂。
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static bool IsPowerOfTwo(long num)
        {
            return num > 0 && (num & (num - 1)) == 0;
        }

        /// <summary>
        /// 确认取消框
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static bool DialogConfirm(string message)
        {
            return UnityEditor.EditorUtility.DisplayDialog("提示", message, "确认", "取消");
        }

        /// <summary>
        /// 保存RendererTexture。
        /// </summary>
        /// <param name="rt">RendererTexture</param>
        /// <param name="saveDir">保存目录</param>
        /// <param name="texName">贴图名称</param>
        /// <returns></returns>
        public static bool SaveRenderTextureToPNG(RenderTexture rt, string saveDir, string texName)
        {
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D texture = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, false);
            texture.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            byte[] bytes = texture.EncodeToPNG();
            if (!Directory.Exists(saveDir))
            {
                Directory.CreateDirectory(saveDir);
            }

            string path = string.Format("{0}/{1}.png", saveDir, texName);
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }

            using (FileStream file = System.IO.File.Open(path, FileMode.Create))
            {
                BinaryWriter writer = new BinaryWriter(file);
                writer.Write(bytes);
                Object.DestroyImmediate(texture);
                RenderTexture.active = prev;
            }

            return true;
        }

        /// <summary>
        /// 动态设置默认的ICON图标。
        /// </summary>
        /// <param name="iconAssetPath"></param>
        public static void SetDefaultIcon(string iconAssetPath)
        {
            if (string.IsNullOrEmpty(iconAssetPath))
            {
                return;
            }

            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(iconAssetPath);
            if (texture == null)
            {
                throw new FrameworkException("Load Icon Asset Path: {0} is null.", iconAssetPath);
            }

            Texture2D[] textureArray = PlayerSettings.GetIconsForTargetGroup(BuildTargetGroup.Unknown, IconKind.Any);
            textureArray[0] = texture;
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, textureArray);

            AssetDatabase.SaveAssets();
        }
        
        /// <summary>
        /// 获取构建场景列表。
        /// </summary>
        /// <returns></returns>
        public static string[] GetBuildScenes()
        {
            List<string> names = new List<string>();
            names.Add("Assets/Scenes/Start.unity");
            names.Add("Assets/Scenes/Init.unity");
            return names.ToArray();
        }

        /// <summary>
        /// 获取激活场景。
        /// </summary>
        /// <returns></returns>
        public static string[] GetEnabledScenes()
        {
            List<string> list = new List<string>();
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled)
                {
                    continue;
                }

                list.Add(scene.path);
            }

            return list.ToArray();
        }

        /// <summary>
        /// 获取应用导出后缀。
        /// </summary>
        /// <param name="platformType">平台类型。</param>
        /// <param name="isBuildPlayer">是否构建播放器。</param>
        /// <returns></returns>
        public static string GetApplicationPrefix(PlatformType platformType, bool isBuildPlayer = true)
        {
            string prefix = "";
            switch (platformType)
            {
                case PlatformType.Android:
                    prefix = ".apk";
                    break;
                case PlatformType.iOS:
                    prefix = isBuildPlayer ? "" : ".7z";
                    break;
                case PlatformType.MacOS:
                    prefix = ".app";
                    break;
                case PlatformType.Window:
                    prefix = isBuildPlayer ? ".exe" : ".7z";
                    break;
                case PlatformType.HarmonyOS:
                    prefix = ".hap";
                    break;
                case PlatformType.WebGL:
                    prefix = isBuildPlayer ? "" : ".7z";
                    break;
                default:
                    prefix = ".err";
                    break;
            }
            return prefix;
        }

        /// <summary>
        /// 获取应用程序压缩后缀。
        /// </summary>
        /// <returns></returns>
        public static string GetApplicationCompressPrefix()
        {
            return "zip";
        }

        /// <summary>
        /// 获取游戏包名称。
        /// </summary>
        /// <param name="configureType"></param>
        /// <param name="companyName"></param>
        /// <param name="productCodeName"></param>
        /// <returns></returns>
        public static string GetPackageName(ConfigureType configureType, string companyName, string productCodeName)
        {
            string buildTypeAbbr = string.Empty;
            if (configureType == ConfigureType.Development || configureType == ConfigureType.DevelopmentTest)
            {
                buildTypeAbbr = "dev";
            }
            else if (configureType == ConfigureType.Distribution || configureType == ConfigureType.DistributionTest)
            {
                buildTypeAbbr = "dis";
            }

            return string.Format("com.{0}.{1}.{2}", companyName, productCodeName, buildTypeAbbr).ToLower();
        }

        /// <summary>
        /// 导出应用名称。
        /// </summary>
        /// <param name="configureType">构建类型。</param>
        /// <param name="projectCode">项目代号</param>
        /// <param name="channelType"></param>
        /// <param name="logicVersion">陈列版本。</param>
        /// <param name="SVNVersion">构建版本。</param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string GetApplicationName(ConfigureType configureType, string projectCode, ChannelType channelType, string logicVersion, string SVNVersion, string time = null)
        {
            if (string.IsNullOrEmpty(time)) {
                return string.Format("app_{4}_{0}_{1}_{2}_r{3}", logicVersion, configureType.ToString(), channelType.ToString(), SVNVersion, projectCode).ToLower();
            }
            return string.Format("app_{5}_{0}_{1}_{2}_r{3}_{4}", logicVersion, configureType.ToString(), channelType.ToString(), SVNVersion, time, projectCode).ToLower();
        }

        /// <summary>
        /// 获取当前平台类型。
        /// </summary>
        /// <returns></returns>
        public static PlatformType GetCurrentBuildPlatformType()
        {
            return GetBuildPlatformType(EditorUserBuildSettings.activeBuildTarget);
        }

        /// <summary>
        /// 根据构建目标类型获得构建平台类型。
        /// </summary>
        /// <param name="buildTarget"></param>
        /// <returns></returns>
        public static PlatformType GetBuildPlatformType(BuildTarget buildTarget)
        {
            switch (buildTarget)
            {
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64:
                    return PlatformType.Window;
                case BuildTarget.StandaloneOSX:
                    return PlatformType.MacOS;
                case BuildTarget.Android:
                    return PlatformType.Android;
#if UNITY_OPENHARMONY
                case BuildTarget.OpenHarmony:
                    return PlatformType.HarmonyOS;
#endif
                case BuildTarget.iOS:
                    return PlatformType.iOS;
                case BuildTarget.WebGL:
                    return PlatformType.WebGL;
                default:
                    return PlatformType.Invalid;
            }
        }
        
        /// <summary>
        /// 根据平台类型获取构建目标组。
        /// </summary>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static BuildTargetGroup GetBuildTargetGroupByType(PlatformType platformType)
        {
            switch (platformType)
            {
                case PlatformType.WebGL:
                    return BuildTargetGroup.WebGL;
                case PlatformType.Android:
                    return BuildTargetGroup.Android;
                case PlatformType.iOS:
                    return BuildTargetGroup.iOS;
#if UNITY_OPENHARMONY
                case PlatformType.HarmonyOS:
                    return BuildTargetGroup.OpenHarmony;
#endif
                case PlatformType.Window:
                    return BuildTargetGroup.Standalone;
                default:
                    return BuildTargetGroup.Unknown;
            }
        }
        
        /// <summary>
        /// 根据平台获取构建目标平台。
        /// </summary>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static BuildTarget GetBuildTargetByType(PlatformType platformType)
        {
            switch (platformType)
            {
                case PlatformType.WebGL:
                    return BuildTarget.WebGL;
                case PlatformType.Android:
                    return BuildTarget.Android;
                case PlatformType.iOS:
                    return BuildTarget.iOS;
#if UNITY_OPENHARMONY
                case PlatformType.HarmonyOS:
                    return BuildTarget.OpenHarmony;
#endif
                case PlatformType.Window:
                    return BuildTarget.StandaloneWindows64;
                default:
                    return BuildTarget.NoTarget;
            }
        }
        

        /// <summary>
        /// 目标字符串是否包含大写字符。
        /// </summary>
        /// <param name="str"></param>
        public static bool IsContainUpperLatter(string str)
        {
            return Regex.IsMatch(str, "[A-Z]");
        }

        /// <summary>
        /// 获取指定文件的编码类型。
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public static Encoding GetFileEncodeType(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
            {
                Debug.LogWarningFormat("Target file {0} is invalid.", filePath);
                return null;
            }

            FileStream fs = null;
            BinaryReader br = null;

            try
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                br = new BinaryReader(fs);
                byte[] buffer = br.ReadBytes(2);

                if (buffer[0] >= 0xEF)
                {
                    if (buffer[0] == 0xEF && buffer[1] == 0xBB)
                    {
                        return Encoding.UTF8;
                    }

                    if (buffer[0] == 0xFE && buffer[1] == 0xFF)
                    {
                        return Encoding.BigEndianUnicode;
                    }

                    if (buffer[0] == 0xFF && buffer[1] == 0xFE)
                    {
                        return Encoding.Unicode;
                    }

                    return Encoding.Default;
                }
            }
            catch (Exception e)
            {
                throw new FrameworkException(e.Message);
            }
            finally
            {
                if (br != null)
                {
                    br.Close();
                }
                if (fs != null)
                {
                    fs.Close();
                }
            }
            return Encoding.Default;
        }

        /// <summary>
        /// 拷贝文件或目录。
        /// </summary>
        /// <param name="srcPath"></param>
        /// <param name="dstPath"></param>
        /// <param name="searchPattern"></param>
        public static void CopyFileOrDirectory(string srcPath, string dstPath, string searchPattern = "*")
        {
            if (System.IO.File.Exists(srcPath))
            {
                string dstFileDir = System.IO.Path.GetDirectoryName(dstPath);
                if (!Directory.Exists(dstFileDir))
                {
                    if (dstFileDir != null) Directory.CreateDirectory(dstFileDir);
                }
                if (System.IO.File.Exists(dstPath))
                {
                    FileUtil.DeleteFileOrDirectory(dstPath);
                }
                FileUtil.CopyFileOrDirectory(srcPath, dstPath);
            }
            else
            {
                if (!Directory.Exists(srcPath))
                {
                    return;
                }
                string[] files = Directory.GetFiles(srcPath, searchPattern, SearchOption.AllDirectories);
                if (files.Length <= 0)
                {
                    return;
                }

                if (!Directory.Exists(dstPath))
                {
                    Directory.CreateDirectory(dstPath);
                }

                foreach (string file in files)
                {
                    int subIndex = srcPath.Length;
                    if (!(srcPath.EndsWith("/") || srcPath.EndsWith("\\")))
                    {
                        subIndex = srcPath.Length + 1;
                    }
                    string dstFilePath = Utility.Path.GetCombinePath(dstPath, file.Substring(subIndex));
                    string dstFileDir = System.IO.Path.GetDirectoryName(dstFilePath);
                    if (!Directory.Exists(dstFileDir))
                    {
                        if (dstFileDir != null) Directory.CreateDirectory(dstFileDir);
                    }
                    if (System.IO.File.Exists(dstPath))
                    {
                        FileUtil.DeleteFileOrDirectory(dstPath);
                    }
                    FileUtil.CopyFileOrDirectory(file, dstFilePath);
                }
            }

            Utility.Path.RemoveEmptyDirectory(dstPath);
        }

        /// <summary>
        /// 删除空目录。
        /// </summary>
        /// <param name="dirPath"></param>
        public static void DeleteEmptyDirectories(string dirPath)
        {
            if (!Directory.Exists(dirPath))
            {
                return;
            }

            foreach (string directory in Directory.GetDirectories(dirPath))
            {
                DeleteEmptyDirectories(directory);
                if (Directory.GetFiles(directory).Length == 0 && Directory.GetDirectories(directory).Length == 0)
                {
                    Directory.Delete(directory, false);
                }
            }
        }

        /// <summary>
        /// 设置文本拷贝缓存。
        /// </summary>
        /// <param name="text"></param>
        public static void SetTextCopyBuffer(string text)
        {
            GUIUtility.systemCopyBuffer = text;
        }

        /// <summary>
        /// 贴图格式设置为标准编辑器模式。
        /// </summary>
        /// <param name="texturePath"></param>
        public static void TextureFormatToRGBA32(string texturePath)
        {
            TextureImporter textureImporter = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (textureImporter != null)
            {
                textureImporter.isReadable = true;
                textureImporter.npotScale = TextureImporterNPOTScale.None;
                TextureImporterPlatformSettings settings = textureImporter.GetDefaultPlatformTextureSettings();
                settings.format = TextureImporterFormat.RGBA32;
                textureImporter.SetPlatformTextureSettings(settings);
                textureImporter.SaveAndReimport();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            else
            {
                Debug.LogErrorFormat("Texture path={0} not found.", texturePath);
            }
        }

        /// <summary>
        /// 文件流转引擎Texture2D，
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="width"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public static Texture2D FileStreamToTexture2D(string filePath, int width, int length)
        {
            FileStream fileStream = null;
            byte[] bytes = null;
            try
            {
                fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                fileStream.Seek(0, SeekOrigin.Begin);
                // 创建文件长度缓冲区
                bytes = new byte[fileStream.Length];
                // 读取文件
                fileStream.Read(bytes, 0, (int) fileStream.Length);
            }
            catch (Exception e)
            {
                throw new FrameworkException(e.Message);
            }
            finally
            {
                if (fileStream != null)
                {
                    fileStream.Dispose();
                }
            }

            Texture2D texture2D = new Texture2D(width, length, TextureFormat.RGBA32, false);
            texture2D.LoadImage(bytes);

            return texture2D;
        }

        /// <summary>
        /// 获取颜色值最大值。
        /// </summary>
        /// <param name="color32"></param>
        /// <returns></returns>
        public static byte GetMaxRGBAValue(Color32 color32)
        {
            byte tempVal = color32.r;

            if (color32.g > tempVal)
            {
                tempVal = color32.g;
            }

            if (color32.b > tempVal)
            {
                tempVal = color32.b;
            }

            if (color32.a > tempVal)
            {
                tempVal = color32.a;
            }

            return tempVal;
        }

        /// <summary>
        /// 获取颜色值最大通道索引。
        /// </summary>
        /// <param name="color32"></param>
        /// <returns></returns>
        public static int GetMaxRGBAIndex(Color32 color32)
        {
            byte tempVal = color32.r;
            int tempIdx = 0;

            if (color32.g > tempVal)
            {
                tempVal = color32.g;
                tempIdx = 1;
            }

            if (color32.b > tempVal)
            {
                tempVal = color32.b;
                tempIdx = 2;
            }

            if (color32.a > tempVal)
            {
                tempVal = color32.a;
                tempIdx = 3;
            }

            return tempIdx;
        }

        /// <summary>
        /// 缩放贴图。
        /// </summary>
        /// <param name="source"></param>
        /// <param name="targetWidth"></param>
        /// <param name="targetLength"></param>
        /// <returns></returns>
        public static Texture2D ScaleTexture2D(Texture2D source, int targetWidth, int targetLength)
        {
            Texture2D result = new Texture2D(targetWidth, targetLength, source.format, false);
            Color[] colors = result.GetPixels(0);
            float incX = (1.0f / (float) targetWidth);
            float incY = (1.0f / (float) targetLength);
            for (int px = 0; px < colors.Length; px++)
            {
                colors[px] = source.GetPixelBilinear(incX * ((float) px % targetWidth), incY * ((float) Mathf.Floor(px / targetWidth)));
            }

            result.SetPixels(colors, 0);
            result.Apply();

            return result;
        }

        /// <summary>
        /// 复制新的T2D图片
        /// </summary>
        /// <param name="sourceMap">原始图片</param>
        /// <returns>返回新的T2D图片，和原图无关</returns>
        /// <exception cref="FrameworkException"></exception>
        public static Texture2D CopyTexture2DToNew(Texture2D sourceMap)
        {
            Texture2D copyTexture = null;
            try
            {
                //转化为Texture2D
                Texture2D originalTexture = sourceMap;
                //复制一个新的Texture2D
                copyTexture = new Texture2D(originalTexture.width, originalTexture.height);
                copyTexture.SetPixels(originalTexture.GetPixels());
                copyTexture.Apply();
            }
            catch (Exception e)
            {
                throw new FrameworkException(e.Message);
            }

            return copyTexture;
        }

        /// <summary>
        /// 获取所有美术资源目录。
        /// </summary>
        /// <returns></returns>
        public static List<string> GetAllExportDirects()
        {
            // 搜索所有资源
            string root = Application.dataPath;
            // 获取根路径所有runtime
            List<string> directories = Directory.GetDirectories(root, "*", SearchOption.TopDirectoryOnly).ToList();

            // ret
            List<string> retList = new List<string>();
            foreach (string dir in directories)
            {
                string dirPath = Utility.Path.GetStandardPath(dir);
                if (dirPath.Contains("Assets/Export"))
                {
                    if (Directory.Exists(dir))
                    {
                        retList.Add(Utility.Path.GetStandardPath(dirPath).Replace(Application.dataPath, "Assets"));
                    }
                }
            }

            return retList;
        }

        /// <summary>
        /// 获取所有资源
        /// </summary>
        /// <returns></returns>
        public static List<string> GetAllExportAssetsPath()
        {
            List<string> allAssetsList = new List<string>();
            List<string> directories = GetAllExportDirects();
            //所有资源列表
            foreach (string dir in directories)
            {
                IEnumerable<string> rets = Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories).Where((s) => !s.EndsWith(".meta"));
                allAssetsList.AddRange(rets);
            }

            for (int i = 0; i < allAssetsList.Count; i++)
            {
                string res = allAssetsList[i];
                allAssetsList[i] = Utility.Path.GetStandardPath(res);
            }

            return allAssetsList;
        }
        
        /// <summary>
        /// 加载序列表话对象。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path"></param>
        /// <param name="isCreateIfNot"></param>
        /// <returns></returns>
        public static T GetScriptableObject<T>(string path, bool isCreateIfNot = true) where T : ScriptableObject
        {
            T scriptable = AssetDatabase.LoadAssetAtPath<T>(path);

            if (scriptable == null && isCreateIfNot)
            {
                scriptable = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(scriptable, path);
                AssetDatabase.SaveAssets();
            }

            return scriptable;
        }
    }
}
