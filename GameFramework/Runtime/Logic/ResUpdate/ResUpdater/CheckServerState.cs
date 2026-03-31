// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    CheckServerState.cs
// Time:        2025-05-19 17:01:04
// Author:      WangMeng
// Email:       WangMeng@cyou-inc.com
// Version:     V1.0.0
// Description: CheckServerState 检查服务器状态。
// ========================================================================

using LitJson;
using System;
using System.Collections;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.SDK;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Logic
{
    /// <summary>
    /// 服务器状态检查类，负责检查服务器状态并处理版本更新逻辑
    /// </summary>
    /// <remarks>
    /// 该类主要功能包括：
    /// - 检查网络环境
    /// - 获取本地版本信息
    /// - 请求服务器版本信息
    /// - 比对版本号并决定更新策略
    /// - 处理不同平台的更新流程
    /// </remarks>
    public class CheckServerState : IResUpdateState
    {
        public const int SUCCESS = 0;
        public const int ERROR_FAILED = 1;
        public const int ERROR_CRITICIAL = 2;
        
        private bool m_CheckNetPause = false;

        /// <summary>
        /// 服务器状态检查器，负责与资源服务器通信并处理版本更新逻辑
        /// </summary>
        public static bool IsUseMobileNet = false;

        #region 临时变量缓存

        /// <summary>
        /// 服务器返回的配置数据结构, director服返回数据，地址默认app_config.json中配置
        /// </summary>
        public static WebServerVersionJsonStruct webServerVersionJsonStruct = null;

        /// <summary>
        /// 当前执行的协程引用
        /// </summary>
        private Coroutine coroutine;

        ///// <summary>
        ///// 服务器请求数据结构
        ///// </summary>
        private VersionRequest versionRequest;

        /// <summary>
        /// 最终请求的服务器URL
        /// </summary>
        private string finalUrl;
        
        /// <summary>
        /// 服务器列表请求URL
        /// </summary>
        private string serverListUrl;
        /// <summary>
        /// 公告请求URL
        /// </summary>
        private string announceUrl;

        /// <summary>
        /// 发送给服务器的JSON数据
        /// </summary>
        private string sendJsonData;

        /// <summary>
        /// 初始化完成标志
        /// </summary>        
        private bool isInitFinished;

        /// <summary>
        /// 需要下载的App大小（MB）
        /// </summary>
        public static long needDownloadAppMB;

        #endregion

        #region 构造函数

        /// <summary>
        /// 初始化服务器状态检查器
        /// </summary>
        /// <param name="context">资源更新器</param>
        public CheckServerState(GameResUpdater context) : base(context)
        {
            GameLog.Info("【HotUpdate】 GameStart****CheckServerState Start");
            emState = UpdateState.CheckServerState;
        }

        #endregion

        #region Handle (Update中轮询)

        /// <summary>
        /// 处理状态更新，检测网络环境并启动版本检查协程
        /// </summary>
        public override void Handle()
        {
            if (bWorking)
                return;
            bWorking = true;

            // 本地模式：初始化本地资源信息后直接完成
            if (ResUpdateController.IsLocalResMode && GameMainController.OfflineLogin)
            {
                GameLog.Info("【HotUpdate】 本地模式：跳过服务器检查，直接初始化本地资源");
                coroutine = mResUpdater.mGrc.StartCoroutine(LocalModeInit());
                return;
            }

            // 检测网络环境
            if (!CheckNetEnvOK())
                return;
            mResUpdater.mGrc.SetProgressText(GlobalLocalDefine.PARSE_LAST_VERSION);
            if (!ResUpdateHelper.IsResUpdateValid)
            {
                coroutine =  mResUpdater.mGrc.StartCoroutine(DoVersionCheck());
            }
            else
            {
                if (null != coroutine)
                    mResUpdater.mGrc.StopCoroutine(coroutine);
                coroutine = mResUpdater.mGrc.StartCoroutine(DoLoadLogic());
            }
        }

        /// <summary>
        /// 本地模式初始化：读取本地资源配置后直接进入完成状态
        /// </summary>
        private IEnumerator LocalModeInit()
        {
            GameLog.Info("【HotUpdate】 本地模式：开始初始化本地资源信息");
            yield return GetLocalVersion();
            GameLog.Info("【HotUpdate】 本地模式：初始化完成，进入游戏");
            mResUpdater.SetState(UpdateState.DownloadFinish);
        }
        #endregion

        #region DoLoadLogic

        /// <summary>
        /// 执行资源更新的主加载流程协程
        /// </summary>
        /// <remarks>
        /// 主要流程分为两个阶段：
        /// 1. 初始化阶段：获取本地版本信息并初始化服务器请求参数
        /// 2. 服务器请求阶段：向资源服务器发起版本校验请求
        /// 方法会处理不同平台(WebGL/其他平台)的差异逻辑
        /// </remarks>
        /// <returns>协程迭代器</returns>
        public IEnumerator DoLoadLogic()
        {
            if (!isInitFinished)
            {
                yield return GetLocalVersion();
                InitServerRequest();
                isInitFinished = false;
            }
            yield return RequestServerRequest();
        }

        #endregion

        #region 版本号对比

        /// <summary>
        /// 执行版本号比对逻辑，决定是否需要更新或强制更新
        /// </summary>
        /// <remarks>
        /// 版本比对流程：
        /// 1. WebGL平台直接设置资源路径并进入游戏
        /// 2. 其他平台根据服务器返回结果进行以下判断：
        ///    - 服务器维护状态：直接进入游戏
        ///    - 版本号一致：无需更新，直接进入游戏
        ///    - 大版本号不一致：需要整包更新，根据平台打开不同应用商店
        ///    - 大版本号一致但小版本号不同：进入热更新流程
        ///    - 服务器版本小于客户端版本：显示错误提示
        /// </remarks>
        public IEnumerator DoVersionCheck()
        {
            if (ResUpdateController.IsLocalResMode)
            {
                mResUpdater.SetState(UpdateState.DownloadFinish);
                yield break;    
            }
            
            GameLog.Info("【HotUpdate】服务器版本号:" + GameResUpdater.ServerVer + ", 本地版本号:" + GameResUpdater.CacheVer);
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ResourceInitComplete);
            if (webServerVersionJsonStruct != null && webServerVersionJsonStruct.result == -1)
            {
                // 无需更新直接进入游戏
                GameLog.Info("【HotUpdate】ServerDo停机维护中，直接进入游戏！");
                mResUpdater.SetState(UpdateState.DownloadFinish);
            }
            // 版本比对
            else if (string.IsNullOrEmpty(GameResUpdater.ServerVer) || GameResUpdater.StreamVer == GameResUpdater.ServerVer)
            {
                // 无需更新直接进入游戏
                GameLog.Info("【HotUpdate】游戏版本号一致，无需下载资源，直接进入游戏！");
                mResUpdater.SetState(UpdateState.DownloadFinish);
            }
            else
            {
                GameLog.Info("【HotUpdate】开始比对游戏版本号");
                // 检查服务端版本号，如果大版本号不一致，直接要求强更
                if (GameResUpdater.CurServerBigVer > GameResUpdater.CurStreamBigVer)
                {
                    GameLog.Info("【HotUpdate】游戏大版本号不一致。整包更新url:" + webServerVersionJsonStruct.data.apUrl);
                    ResUpdateUtility.OpenAppStoreUpdate(mResUpdater, GlobalLocalDefine.UPDATE_APP);
                }
                else if (GameResUpdater.CurServerBigVer == GameResUpdater.CurStreamBigVer)
                {
                    // 大版本一致的情况下，先尝试清空本地下载的apk目录
                    if (Directory.Exists(DownloadNewAppPackage.DownloadFolder))
                    {
                        GameLog.Info($"【HotUpdate】apk强更包安装完毕，服务器版本跟本地包内完本一致({GameResUpdater.CurServerBigVer}),之前下载的apk目录还在。删除之前下载的强更apk目录，以及资源缓存目录！");
                        Directory.Delete(DownloadNewAppPackage.DownloadFolder, true);
                        ResUpdateHelper.DeleteFolder(ResUpdateHelper.ResCachePath);
                    }
                    // 需处理覆盖安装的情况。若缓存目录版本号小于stream版本号，则删除缓存目录文件
                    if (GameResUpdater.CurCacheBigVer < GameResUpdater.CurStreamBigVer)
                    {
                        GameLog.Info("【HotUpdate】缓存目录版本号小于stream版本号，删除缓存目录文件!");
                        ResUpdateHelper.DeleteFolder(ResUpdateHelper.ResCachePath);
                    }
                    // 版本号一致，直接进入游戏
                    if (GameResUpdater.CurServerResVersion == GameResUpdater.CurResVersion)
                    {
                        GameLog.Info("【HotUpdate】游戏号一致,无需更新!");
                        mResUpdater.SetState(UpdateState.DownloadFinish);
                    }
                    else if (GameResUpdater.CurServerResVersion > GameResUpdater.CurResVersion)
                    {
                        GameLog.Info("【HotUpdate】小版本更新，更新地址: {0}", webServerVersionJsonStruct.data.resUrl);
                        // 如果大版本号一致，小版本号不同，进入下一流程热更
                        ResUpdateHelper.WWWServerPath = webServerVersionJsonStruct.data.resUrl;
                        if (!ResUpdateHelper.WWWServerPath.EndsWith("/"))
                            ResUpdateHelper.WWWServerPath += "/";
                        ResUpdateHelper.ServerResMd5 = webServerVersionJsonStruct.data.resVersionMd5;
                        mResUpdater.SetState(UpdateState.DownloadResVersion);
                    }
                    else
                    {
                        ShowServerVerErrorTip();
                    }
                }
                else
                {
                    ShowServerVerErrorTip();
                }
            }
            yield break;
        }
        
        /// <summary>
        /// 显示服务器版本错误提示。
        /// </summary>
        private void ShowServerVerErrorTip()
        {
            // 服务器大版本号比客户端大版本号还小?
            GameLog.LogError("【HotUpdate】远程资源服务器版本比当前客户端要小!服务器版本号:" + GameResUpdater.ServerVer + ", 当前客户端版本号:" + GameResUpdater.StreamVer);
            // 服务器连接错误[{0}]，请稍后重试或联系客服! [0]
            string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.SERVER_ERR, (int)PauseState.ServerConfigError);
            mResUpdater.ShowMsgBox(PauseState.ServerConfigError, "", msgStr, () =>
            {
                bWorking = false;
            });
        }

        #endregion

        #region 获取本地StreamAsset下的res_config(只需执行一次)

        private IEnumerator InitResConfig()
        {
            bool isDone = false;
            ResUtility.ReadStreamingAssetsStringAsync(ResUpdateHelper.resVersionFile, (str) =>
            {
                if (str == null)
                {
                    ShowPackageExpTip();
                }
                else
                {
                    ResConfig resConfig = JsonMapper.ToObject<ResConfig>(str);
                    if (resConfig != null)
                    {
                        Context.InitVer(resConfig);
                        GameResUpdater.StreamResConfig = resConfig;
                    }
                    else
                    {
                        ShowPackageExpTip();
                    }
                }
                isDone = true;
            });
            while (!isDone)
            {
                yield return null;
            }
        }

        /// <summary>
        /// 显示安装包异常提示。
        /// </summary>
        private void ShowPackageExpTip()
        {
            string pkgExpStr = ConfigLocalDefault.Get(GlobalLocalDefine.PKG_EXP);
            mResUpdater.ShowMsgBox(PauseState.APKError, "", pkgExpStr, () =>
            {
                mResUpdater.QuitGame();
            });
        }

        /// <summary>
        /// 获取本地版本信息的协程方法
        /// </summary>
        /// <remarks>
        /// 该方法执行两个主要步骤：
        /// 1. 读取并解析安装包内StreamingAssets目录下的res_version.txt文件
        /// 2. 读取并解析本地缓存目录中的res_version.txt文件(如果存在)
        /// 
        /// 解析成功后会设置以下信息：
        /// - 流版本号(StreamVer)
        /// - 缓存版本号(CacheVer)
        /// - 资源信息MD5值
        /// - 资源信息路径
        /// </remarks>
        /// <returns>协程迭代器</returns>
        private IEnumerator GetLocalVersion()
        {
            yield return InitResConfig();
            
            GameResUpdater.AppSVNVer =  GameResUpdater.StreamResConfig.SVNVersion;
            
            GameResUpdater.StreamVer = GameResUpdater.StreamResConfig.GetVersionStr();
            GameResUpdater.CacheVer = GameResUpdater.StreamResConfig.GetVersionStr();
            
            GameResUpdater.CurResInfoMd5 = GameResUpdater.StreamResConfig.ResInfoMd5;
            GameResUpdater.CurResInfoRealPath = GameResUpdater.GetRealResInfo(GameResUpdater.CurResInfoMd5);
            
            GameResUpdater.StreamResInfoMd5 = GameResUpdater.StreamResConfig.ResInfoMd5;
            GameResUpdater.StreamResInfoRealPath = GameResUpdater.GetRealResInfo(GameResUpdater.StreamResInfoMd5);
            
            // 2,读取客户端本地缓存的res_version.txt
            string cacheVerStr = null;
            string cacheVerFilePath = Path.Combine(ResUpdateHelper.ResCachePath, ResUpdateHelper.resVersionFile);
            if (File.Exists(cacheVerFilePath))
            {
                cacheVerStr = File.ReadAllText(cacheVerFilePath);   
            }
            if (!string.IsNullOrEmpty(cacheVerStr))
            {
                ResConfig resConfig = Utility.Json.ToObject<ResConfig>(cacheVerStr);
                Context.InitVer(resConfig);
                GameResUpdater.CacheResConfig = resConfig;

                GameResUpdater.ResSVNVer = resConfig.SVNVersion;
                
                GameResUpdater.CacheVer = resConfig.GetVersionStr();
                GameResUpdater.CurResVersion = GameResUpdater.CurCacheResVersion;
                GameResUpdater.CurResInfoMd5 = resConfig.ResInfoMd5;
                GameResUpdater.CurResInfoRealPath = GameResUpdater.GetRealResInfo(GameResUpdater.CurResInfoMd5);
            }
            else
            {
                GameResUpdater.CurResVersion = GameResUpdater.CurStreamResVersion;
            }
        }

        #endregion

        #region 获取服务器地址(只需执行一次)

        /// <summary>
        /// 初始化服务器请求参数并确定最终请求URL
        /// </summary>
        /// <remarks>
        /// 该方法执行以下操作：
        /// 1. 创建并填充ServerDoRequest对象，包含平台、商店、时间戳和版本信息
        /// 2. 将请求对象序列化为JSON字符串
        /// 3. 根据平台ID选择合适的服务器URL
        ///    - 当platformId为1时，使用QQ服务器URL
        ///    - 其他情况下，有50%概率使用QQ服务器URL，50%概率使用微信服务器URL
        /// </remarks>
        private void InitServerRequest()
        {
            versionRequest = new VersionRequest();
            versionRequest.platform = ResUpdateUtility.GetPlatform();
            versionRequest.channel = ResUpdateUtility.GetChannel();
            versionRequest.version = GameResUpdater.CacheVer;
            sendJsonData = JsonMapper.ToJson(versionRequest);
            finalUrl = Context.appConfig.DefaultServer;
        }

        #endregion

        #region(拉取服务器列表和公告信息)

        private IEnumerator RequestServerListRequest()
        {
            bool isDone = false;
            string finalServerListUrl = $"{serverListUrl}/{ResUpdateUtility.GetPlatform()}";
            GameHttp.Get(finalServerListUrl, (result) =>
            {
                if (result.IsSuccess)
                {
                    WebServerListJsonStruct webJsonStruct = null;
                    try
                    {
                        webJsonStruct = JsonMapper.ToObject<WebServerListJsonStruct>(result.Text);
                    }
                    catch (System.Exception ex)
                    {
                        GameLog.LogError($"【HotUpdate】拉取服务器列表失败:{ex.Message}服务起列表网址：{finalServerListUrl}");
                    }
                    if (webJsonStruct != null && webJsonStruct.serverlistdata != null)
                    {
                        for (int i = 0; i < webJsonStruct.serverlistdata.Count; i++)
                        {
                            ResUpdateHelper.SdkServerInfoList.Add(webJsonStruct.serverlistdata[i]);
                        }
                    }
                    else
                    {
                        GameLog.LogError("【HotUpdate】获取当前服务器列表为Empty.");
                    }    
                }
                else
                {
                    GameLog.LogError($"【HotUpdate】拉取服务器列表失败, 服务起列表网址：{finalServerListUrl}, 错误信息：{result.Error}");
                }
                isDone = true;
            });
            while (!isDone)
            {
                yield return null;
            }
        }

        private IEnumerator RequestAnnouncementRequest()
        {
            bool isDone = false;
            GameHttp.Get(announceUrl, (result) =>
            {
                if (result.IsSuccess)
                {
                    WebAnnounceJsonStruct webAnnounceJsonStruct = null;
                    try
                    {
                        webAnnounceJsonStruct = JsonMapper.ToObject<WebAnnounceJsonStruct>(result.Text);
                    }
                    catch (System.Exception ex)
                    {
                        GameLog.LogError($"【HotUpdate】公告服务器返回json数据反序列化失败:{ex.Message}公告地址：{announceUrl}");
                    }
                    if (webAnnounceJsonStruct.noticelistdata != null)
                    {
                        for (int i = 0; i < webAnnounceJsonStruct.noticelistdata.Count; i++)
                        {
                            ResUpdateHelper.announceInfoList.Add(webAnnounceJsonStruct.noticelistdata[i]);
                        }
                        GameLog.LogWarning("【HotUpdate】公告信息获取成功：" + JsonMapper.ToJson(webAnnounceJsonStruct));
                    }
                }
                else
                {
                    GameLog.LogError($"【HotUpdate】公告服务器返回失败, 公告地址：{announceUrl}, 错误信息：{result.Error}");
                }
                isDone = true;
            });
            while (!isDone)
            {
                yield return null;
            }
        }

        /// <summary>
        /// 执行服务器请求协程，包含重试机制和超时处理
        /// </summary>
        /// <remarks>
        /// 1. 创建带证书验证的POST请求
        /// 2. 处理3次重试逻辑
        /// 3. 解析服务器返回的JSON数据
        /// 4. 处理网络超时和异常情况
        /// </remarks>
        /// <returns>协程迭代器</returns>
        private IEnumerator RequestServerRequest()
        {
            if (string.IsNullOrEmpty(finalUrl))
            {
                GameLog.LogError("【HotUpdate】CheckServerState.RequestServerRequest: finalUrl is null or empty!");
                yield break;
            }

            int erroRetryCont = 3;
            UnityWebRequest request = null;
            Step_Retry:
            erroRetryCont--;
            if (request != null)
            {
                if (request.uploadHandler != null)
                    request.uploadHandler.Dispose();
                if (request.downloadHandler != null)
                    request.downloadHandler.Dispose();
                request.Dispose();
                request = null;
            }

            request = new UnityWebRequest();
            using (request)
            {
                string getUrl = finalUrl + "/" + ResUpdateUtility.GetPlatform() + "/" + ResUpdateUtility.GetChannel() + "/" + GameResUpdater.CacheVer;
                request.certificateHandler = HttpVerifyCertificate.Instance;
                request.url = getUrl;
                request.timeout = GameUtil.WebRequestTimeOutSecond;
                request.method = UnityWebRequest.kHttpVerbGET;
                // 默认使用 DownloadHandlerBuffer 可以继承并扩展基类 DownloadHandler
                request.downloadHandler =  new DownloadHandlerBuffer(); 
                GameLog.Info("【HotUpdate】请求资源配置数据, request url: {0}", getUrl);
                float timeRecordTime = Time.realtimeSinceStartup;
                yield return request.SendWebRequest();
                bool isOutTime = false;
                while (!request.isDone)
                {
                    if (Time.realtimeSinceStartup - timeRecordTime > GameUtil.WebRequestTimeOutSecond)
                    {
                        isOutTime = true;
                        break;
                    }
                    yield return null;
                }

                if (isOutTime || !string.IsNullOrEmpty(request.error))
                {
                    if (erroRetryCont > 0) 
                        goto Step_Retry;
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ConnectResServerFailure);
                    GameLog.LogError("【HotUpdate】request url: {0}, error: {1}", request.url, request.error);
                    // 当前网络不可用，请检查是否连接了可用的WiFi或者移动网络! [1]
                    string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.GAME_NET_ERROR);
                    mResUpdater.ShowMsgBox(PauseState.CannotConnect, "",msgStr, () =>
                    {
                        coroutine = mResUpdater.mGrc.StartCoroutine(DoLoadLogic());
                    });
                }
                else
                {
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ConnectResServerComplete);
                    string msgRespStr = request.downloadHandler.text;
                    GameLog.Info("【HotUpdate】ServerDo 请求返回：{0}", msgRespStr);
                    // 获取成功后的操作
                    try
                    {
                        webServerVersionJsonStruct = JsonMapper.ToObject<WebServerVersionJsonStruct>(msgRespStr);
                    }
                    catch (Exception ex)
                    {
                        GameLog.LogError("【HotUpdate】web服务器返回json数据反序列化失败:" + ex.Message);
                    }
                    if (webServerVersionJsonStruct == null || webServerVersionJsonStruct.data == null)
                    {
                        SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.RequestVersionInfoFailure);
                        string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.GAME_NET_ERROR);
                        mResUpdater.ShowMsgBox(PauseState.CannotConnect, "", msgStr, () =>
                        {
                            coroutine = mResUpdater.mGrc.StartCoroutine(DoLoadLogic());
                        });
                    }
                    else
                    {
                        // 成功解析后
                        GameLog.Info("【HotUpdate】serverVersion:" + webServerVersionJsonStruct.data.serverVersion);
                        GameResUpdater.ServerVer = webServerVersionJsonStruct.data.serverVersion;
                        serverListUrl = webServerVersionJsonStruct.data.serverListUrl;
                        announceUrl = webServerVersionJsonStruct.data.announceInfoUrl;
                        GameResUpdater.AppDownloadURL = webServerVersionJsonStruct.data.apUrl;
                        SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.RequestVersionInfoSuccess);
                        yield return RequestServerListRequest();
                        yield return RequestAnnouncementRequest();
                        yield return DoVersionCheck();
                    }
                }
            }
        }
        #endregion
    }
}