// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    CheckWebGLServerState.cs
// Time:        2025-05-19 17:01:04
// Author:      WangMeng
// Email:       WangMeng@cyou-inc.com
// Version:     V1.0.0
// Description: CheckWebGLServerState 检查服务器状态。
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
    public class CheckWebGLServerState : IResUpdateState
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
        //ServerDoRequest serverDoRequest;

        private VersionRequest versionRequest;

        /// <summary>
        /// 最终请求的服务器URL
        /// </summary>
        private string finalUrl;

        private string announceUrl;
        private string serverListUrl;

        /// <summary>
        /// 发送给服务器的JSON数据
        /// </summary>
        private string sendJsonData;

        /// <summary>
        /// 初始化完成标志
        /// </summary>        
        private bool initFinished;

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
        public CheckWebGLServerState(GameResUpdater context) : base(context)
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
            // 检测网络环境
            if (!CheckNetEnvOK())
                return;
            
            mResUpdater.mGrc.SetProgressText(GlobalLocalDefine.PARSE_LAST_VERSION);
            if (null != coroutine)
                mResUpdater.mGrc.StopCoroutine(coroutine);
            coroutine = mResUpdater.mGrc.StartCoroutine(DoLoadLogic());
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
            mResUpdater.mGrc.SetProgressText("Getting the latest version..."); //"正在获取最新版本..."

            if (!initFinished)
            {
                InitServerRequest();
                initFinished = false;
            }

            yield return RequestServerRequest();
            mResUpdater.SetState(UpdateState.DownloadFinish);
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
        public IEnumerator VersionCheck()
        {
            GameLog.Info("【HotUpdate】服务器版本号:" + GameResUpdater.ServerVer + ", 本地版本号:" + GameResUpdater.CacheVer);
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ResourceInitComplete);
            ResUpdateHelper.WWWServerPath = webServerVersionJsonStruct.data.resUrl;
            if (!ResUpdateHelper.WWWServerPath.EndsWith("/"))
                ResUpdateHelper.WWWServerPath += "/";
            ResUpdateHelper.ServerResMd5 = webServerVersionJsonStruct.data.resVersionMd5;
            GameLog.Info("【HotUpdate】ServerDo停机维护中，直接进入游戏！");
            yield return InitVerConfig();
            mResUpdater.SetState(UpdateState.DownloadFinish);
        }

        #endregion

        private IEnumerator InitVerConfig()
        {
            bool isDone = false;
            ResUtility.ReadStreamingAssetsStringAsync(ResUpdateHelper.resVersionFile, (str) =>
            {
                if (str == null)
                {
                    mResUpdater.ShowMsgBox(PauseState.APKError, "安装包异常", "请重新安装游戏", () =>
                    {
                        mResUpdater.QuitGame();
                    });
                }
                else
                {
                    ResConfig resConfig = JsonMapper.ToObject<ResConfig>(str);
                    if (resConfig != null)
                    {
                        Context.InitVer(resConfig);
                        GameResUpdater.StreamResConfig = resConfig;
                    }
                }
                isDone = true;
            });
            while (!isDone)
            {
                yield return null;
            }
        }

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
            GameLog.Info("【HotUpdate】SendJsonData = " + sendJsonData);
            finalUrl = Context.appConfig.DefaultServer;
            GameLog.Info("【HotUpdate】DoLoadLogic Start" + " finalUrl =" + finalUrl);
        }

        #endregion

        #region(拉取服务器列表和公告信息)

        /// <summary>
        /// 请求服务器列表。
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// 请求公告信息。
        /// </summary>
        /// <returns></returns>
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
                        GameLog.LogError($"【HotUpdate】公告服务器返回json数据反序列化失败:{ex.Message}, 公告地址：{announceUrl}");
                    }
                    if (webAnnounceJsonStruct.noticelistdata != null)
                    {
                        for (int i = 0; i < webAnnounceJsonStruct.noticelistdata.Count; i++)
                        {
                            ResUpdateHelper.announceInfoList.Add(webAnnounceJsonStruct.noticelistdata[i]);
                        }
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

            int errRetryCont = 3;
            UnityWebRequest request = null;
            Step_Retry:
            errRetryCont--;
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
                string getUrl = finalUrl + "/" + ResUpdateUtility.GetPlatform() + "/" + ResUpdateUtility.GetChannel() + "/" + "1.0.0.1";
                // string getUrl = finalUrl + "/" + Platform + "/" + Store + "/" + GameResUpdater.CacheVer;
                request.certificateHandler = Core.HttpVerifyCertificate.Instance;
                request.url = getUrl;
                request.timeout = 5;
                // request.method = UnityWebRequest.kHttpVerbPOST;
                request.method = UnityWebRequest.kHttpVerbGET;
                // upload和download都使用这个header，否则需要单独对uploadHandler和downloadHandler的contentType进行配置。例如：request.uploadHandler.contentType = "application/json";
                // request.SetRequestHeader("Content-Type", "application/json");
                request.downloadHandler =
                    new DownloadHandlerBuffer(); // 默认使用 DownloadHandlerBuffer 可以继承并扩展基类 DownloadHandler
                GameLog.Info("【HotUpdate】请求资源配置数据,platform:" + ResUpdateUtility.GetPlatform() + ", store:" + ResUpdateUtility.GetChannel() + ", cacheVer:" +
                            GameResUpdater.CacheVer + ", request.url:" + request.url);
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
                    if (errRetryCont > 0)
                    {
                        goto Step_Retry;
                    }
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ConnectResServerFailure);
                    GameLog.Info("【HotUpdate】request.error:" + request.error);
                    GameLog.LogWarning("【HotUpdate】Url:" + request.url);
                    //当前网络不可用，请检查是否连接了可用的WiFi或者移动网络! [1]
                    mResUpdater.ShowMsgBox(PauseState.CannotConnect, "",
                        "The current network is not available, please check if you are connected to a valid WiFi or mobile network! [1]",
                        () =>
                        {
                            GameLog.Info("【HotUpdate】请求服务器serverdo数据失败，关闭应用");
                            // mResUpdater.QuitGame();
                            coroutine = mResUpdater.mGrc.StartCoroutine(DoLoadLogic());
                        });
                }
                else
                {
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ConnectResServerComplete);
                    // 获取成功后的操作
                    try
                    {
                        webServerVersionJsonStruct = JsonMapper.ToObject<WebServerVersionJsonStruct>(request.downloadHandler.text);
                    }
                    catch (System.Exception ex)
                    {
                        GameLog.Info("【HotUpdate】web服务器返回json数据反序列化失败:" + ex.Message);
                    }

                    if (webServerVersionJsonStruct == null || webServerVersionJsonStruct.data == null)
                    {
                        SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.RequestVersionInfoFailure);
                        //暂时无法进入花语市，请稍后再试! 错误:1
                        mResUpdater.ShowMsgBox(PauseState.CannotConnect, "",
                            "Unable to enter the Dragon Knight Continent temporarily, please try again later! Error: 1",
                            () =>
                            {
                                GameLog.Info("【HotUpdate】点击更新了，关闭应用");
                                // mResUpdater.QuitGame();
                                coroutine = mResUpdater.mGrc.StartCoroutine(DoLoadLogic());
                            });
                    }
                    else
                    {
                        // 成功解析后
                        GameLog.Info("【HotUpdate】ServerDo 请求返回：:" + request.downloadHandler.text);
                        GameLog.Info("【HotUpdate】serverVersion:" + webServerVersionJsonStruct.data.serverVersion);
                        GameResUpdater.ServerVer = webServerVersionJsonStruct.data.serverVersion;
                        serverListUrl = webServerVersionJsonStruct.data.serverListUrl;
                        announceUrl = webServerVersionJsonStruct.data.announceInfoUrl;
                        // GameResUpdater.Advanced = webServerDoResultJsonStruct.data.advanced;
                        // GameResUpdateController.Inst.ClientVerTxt.text = "V" + GameResUpdater.ServerVer;
                        GameResUpdater.AppDownloadURL = webServerVersionJsonStruct.data.apUrl;
                        SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.RequestVersionInfoSuccess);
                        ResUpdateHelper.ServerResMd5 = webServerVersionJsonStruct.data.resVersionMd5;
                        yield return RequestServerListRequest();
                        yield return RequestAnnouncementRequest();
                        yield return VersionCheck();
                    }
                }
                
                ResUpdateController.Inst.SetProgress(0.05f);
                if (webServerVersionJsonStruct.data.loginNeedBigNum > 0)
                {
                    int clientBigNum = GameResUpdater.CurCacheBigVer;
                    if (clientBigNum < webServerVersionJsonStruct.data.loginNeedBigNum)
                    {
                        ResUpdateController.Inst.ShowMsgBox(PauseState.FileDownError, false, string.Format("当前版本号过低(V{0})", GameResUpdater.CurCacheBigVer), "确认", () =>
                        {
                            // WXUtils.Ins.ClearGameResCache();
                        },null);
                    }
                    else
                    {
                        yield return DownLoadUtils.WebGlNewResInfo(ResUpdateHelper.ServerResMd5);
                        ResUpdateController.Inst.SetProgress(0.06f);
                        GameLog.Info("【HotUpdate】ServerDo停机维护中，直接进入游戏！");
                        mResUpdater.SetState(UpdateState.DownloadFinish);
                    }
                }
                else
                {
                    // yield return DownLoadUtils.WebGlNewResInfo(ResUpdateHelper.serverResMd5);
                    ResUpdateController.Inst.SetProgress(0.06f);
                    GameLog.Info("【HotUpdate】ServerDo停机维护中，直接进入游戏！");
                    mResUpdater.SetState(UpdateState.DownloadFinish);
                }
            }
        }
        #endregion
    }
}