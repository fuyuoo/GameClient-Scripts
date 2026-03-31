// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadResVersionState.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: DownloadResVersionState 下载资源版本。
// ========================================================================

using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.SDK;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Logic
{
    /// <summary>
    /// 资源版本下载状态类，负责从服务器下载并处理资源版本信息文件:res_version.txt
    /// </summary>
    /// <remarks>
    /// 该类主要功能：
    /// 1. 下载服务器上的资源版本文件:res_version.txt
    /// 2. 解析版本信息并与本地版本进行对比
    /// 3. 根据对比结果决定后续更新流程
    /// </remarks>
    public class DownloadResVersionState : IResUpdateState
    {
        /// <summary>
        /// 服务器版本文件的URL地址
        /// </summary>
        private string m_ServerResConfigURL;
        /// <summary>
        /// 本地保存的服务器版本文件路径
        /// </summary>
        private readonly string m_ServerResConfigCachePath = ResUpdateHelper.ResCachePath + ResUpdateHelper.ServerResVersionFile;

        /// <summary>
        /// 下载协程的引用
        /// </summary>
        private Coroutine m_Coroutine;

        /// <summary>
        /// 初始化资源版本下载状态
        /// </summary>
        /// <param name="context">资源更新器上下文</param>
        public DownloadResVersionState(GameResUpdater context) : base(context)
        {
            emState = UpdateState.DownloadResVersion;
        }

        /// <summary>
        /// 处理资源版本下载状态的主要逻辑
        /// </summary>
        /// <remarks>
        /// 1. 检查是否已在工作中
        /// 2. 检测网络环境
        /// 3. 启动版本文件下载协程
        /// </remarks>
        public override void Handle()
        {
            if (bWorking) 
                return;
            bWorking = true;
            // 检测网络环境
            if (!CheckNetEnvOK()) 
                return;
            // 开始下载版本信息文件
            mResUpdater.mGrc.SetProgressText(ConfigLocalDefault.Get(GlobalLocalDefine.RES_VERSION_INFO));
            if (m_Coroutine != null)
                mResUpdater.mGrc.StopCoroutine(m_Coroutine);
            m_Coroutine = mResUpdater.mGrc.StartCoroutine(DownloadVersionFile());
        }

        /// <summary>
        /// 下载版本文件的协程方法
        /// </summary>
        /// <remarks>
        /// 主要流程：
        /// 1. 构建服务器版本文件的URL
        /// 2. 下载版本文件
        /// 3. 解析版本信息
        /// 4. 比对版本号和MD5
        /// 5. 根据比对结果设置下一个更新状态
        /// </remarks>
        /// <returns>协程迭代器</returns>
        private IEnumerator DownloadVersionFile()
        {
            // 请求资源版本信息，例如：https://cdn/res_config.json?v=1.0.11.1 加上服务器下发的版号作为参数，确保每次都能正确获取版本文件。
            string resVersionFile = ResUpdateHelper.resVersionFile;
            m_ServerResConfigURL = ResUpdateUtility.GetCdnFilePath($"{resVersionFile}?v={GameResUpdater.ServerVer}");
            GameLog.Info($"【HotUpdate】 连接资源服务器: {m_ServerResConfigURL} 开始下载res_config.json");
            using (UnityWebRequest request = UnityWebRequest.Get(m_ServerResConfigURL))
            {
                request.timeout = GameUtil.WebRequestTimeOutSecond;
                yield return request.SendWebRequest();
                while (!request.isDone)
                {
                    yield return null;
                }
                if (request.isNetworkError || request.isHttpError || !string.IsNullOrEmpty(request.error))
                {
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.DownloadVersionFileFailure);
                    GameLog.LogError($"【HotUpdate】连接cdn资源服务器: {m_ServerResConfigURL}, 出错: {request.error}");
                    bool isConfirm = false;
                    string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.RES_CONNECT_FAIL);
                    mResUpdater.ShowMsgBox(PauseState.CannotConnect, "", msgStr, () =>
                    {
                        isConfirm = true;
                        mResUpdater.QuitGame();
                    });
                    while (!isConfirm) yield return null;
                }
                else
                {
                    string resConfigStr = request.downloadHandler.text;
                    GameLog.Info("【HotUpdate】 cdn res_config文件下载完毕, res_config: {0}", resConfigStr);
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.DownloadVersionFileSuccess);

                    ResConfig resConfig = Utility.Json.ToObject<ResConfig>(resConfigStr);
                    Context.InitVer(resConfig);
                    GameResUpdater.ServerResConfig = resConfig;
                    
                    // ConfigVersion configVersion = DownLoadUtils.GetConfigVersion(resConfigStr);
                    int serverResVersion = ResUpdateHelper.GetResVersion(resConfig.GetVersionStr());
                    GameResUpdater.ServerResInfoMd5 = resConfig.ResInfoMd5;
                    GameLog.LogError(GameResUpdater.ServerResInfoMd5);
                    GameResUpdater.ServerResInfoRealPath = GameResUpdater.GetRealResInfo(GameResUpdater.ServerResInfoMd5);
                    FileStream file = null;
                    try
                    {
                        if (File.Exists(m_ServerResConfigCachePath))
                        {
                            File.Delete(m_ServerResConfigCachePath);
                        }
                        else
                        {
                            ResUpdateHelper.CheckLocalPath(m_ServerResConfigCachePath);
                        }
                        file = new FileStream(m_ServerResConfigCachePath, FileMode.Create);
                        file.Write(request.downloadHandler.data, 0, request.downloadHandler.data.Length);
                    }
                    finally
                    {
                        if (file != null)
                        {
                            file.Close();
                            file.Dispose();
                        }
                    }
                    GameLog.Info("【HotUpdate】 当前服务器资源版本：serverResVersion = " + serverResVersion);
                    GameLog.Info("【HotUpdate】 当前客户端资源版本：GameResUpdater.curResVersion = " + GameResUpdater.CurResVersion);
                    GameLog.Info("【HotUpdate】 当前服务器资源版本：szMD5 = " + GameResUpdater.ServerResInfoMd5);
                    GameLog.Info("【HotUpdate】 当前客户端资源版本：mResUpdater.currResInfoMd5 = " + GameResUpdater.CurResInfoMd5);
                    if (serverResVersion == GameResUpdater.CurResVersion && GameResUpdater.ServerResInfoMd5 == GameResUpdater.CurResInfoMd5)
                    {
                        // 版本号和MD5都一致，无需更新
                        // 认为资源版本一致
                        GameLog.Info("【HotUpdate】 版本号一致，md5一致，跳过下载流程，进入DownloadFinish阶段！");
                        mResUpdater.SetState(UpdateState.DownloadFinish);
                    }
                    else
                    {
                        // check res_info.txt文件是否存在
                        // 判定是否需要下载res_info.txt文件
                        string cacheInfoFile = Path.Combine(ResUpdateHelper.ResCachePath, GameResUpdater.CurResInfoRealPath);
                        string serverInfoFile = ResUpdateHelper.ResCachePath + GameResUpdater.ServerResInfoRealPath;

                        // 判断是否需要下载资源信息文件res_info.txt
                        if (GameResUpdater.ServerResInfoMd5 != GameResUpdater.CurResInfoMd5)
                        {
                            // MD5不一致，需要重新下载资源信息res_info.txt
                            GameLog.Info("【HotUpdate】 MD5不一致，重新下载资源res_info.txt");
                            mResUpdater.SetState(UpdateState.DownloadResInfo);
                        }
                        else if (serverResVersion == GameResUpdater.CurResVersion || (serverResVersion == GameResUpdater.CurCacheResVersion && File.Exists(cacheInfoFile)) || (serverResVersion >= GameResUpdater.CurCacheResVersion && File.Exists(serverInfoFile)))
                        {
                            // MD5一致且服务器信息文件（res_info.txt）已存在，直接检查资源信息
                            GameLog.Info("【HotUpdate】 资源版本号不一致，切换状态 CheckResInfo");
                            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListUpdateSuccess);
                            mResUpdater.SetState(UpdateState.CheckResInfo);
                        }
                    }
                }
            }
        }
    }
}
