using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using System;
using UnityEngine;
using UnityEngine.Networking;
using LitJson;
using System.Collections.Generic;
using GameFramework.Logic;
using GameFramework.Logic;
using GameFramework.SDK;

#if !UNITY_WEBGL
using System.Net.NetworkInformation;
#endif

namespace HotFix_Project
{
    /// <summary>
    /// todo 建议改为Container实现方式，叫LoginMsgMgr和LoginDataMgr, 涉及逻辑项目自行修改
    /// </summary>
    public class LoginManager : BaseSystem
    {
        #region ================ 单例 ===================
        // 单例
        private static readonly object s_lock = new object();
        private static LoginManager m_Inst;
        // private 构造函数, 禁止外部new操作，如果使用单例工厂需要暴露public构造函数，所以不使用单例工厂
        /// <summary>
        /// 单例
        /// </summary>
        public static LoginManager Inst
        {
            get
            {
                if (m_Inst == null)
                {
                    lock (s_lock)
                    {
                        if (m_Inst == null)
                        {
                            m_Inst = new LoginManager();
                        }
                    }
                }
                return m_Inst;
            }
        }
        #endregion

        #region 构造函数
        private LoginManager()
        {
            //GameTimeAndUpdateSystem.Inst.AddFrameUpdateListenerGlobal(1, -1, Update, null, true);
        }
        #endregion

        private int m_HttpId = -1;

        // 登录cd
        private const float LoginCD = 2f;
        private float loginTime = -LoginCD;
        
        //SystemShowErrorType
        //LoginByType
        //GlobalDataSystem.BackLoginUIFrom

        enum LoginErrorCode
        {
            Success,

            //登录信息请求系列
            ReqLoginInfoError_ReqError = 1001, //web请求失败
            ReqLoginInfoError_JsonError, //json解析失败
            ReqLoginInfoError_AuthFailed, //鉴权失败
            ReqLoginInfoError_VersionNotMatch, //版本号不一致
            ReqLoginInfoError_Other, //特殊的消息信息


            //登录Lobby系列
            LobbyError_ConnectFailed = 2001,
        }

        public enum ClientType
        {
            Defalut = 0,        //未知的
            Android = 1,        //android
            IOS = 2,            //ios
            Web = 3,            //web
        };

        /// <summary>
        /// 判断是不是登陆CD中
        /// </summary>
        /// <returns></returns>
        public bool IsLoginCd()
        {
            if (Time.time - loginTime < LoginCD)
            {
                GameLog.Log("登录间隔还在CD时间内，跳过本次登录操作，IsLoginCd = true");
                return true;
            }
            GameLog.Log("登录间隔不在CD时间内，执行后续登录操作，IsLoginCd = false");
            return false;

        }
        /// <summary>
        /// 当前是否SDK登录
        /// </summary>
        public bool IsSDKLogin { get { return Context.IsSDK; } }

        /// <summary>
        /// 玩家唯一Id
        /// </summary>
        public long LoginPlatformId { get; private set; }

        /// <summary>
        /// Lobby令牌
        /// </summary>
        public string LoginToken { get; private set; }

        /// <summary>
        /// 逻辑服Id
        /// </summary>
        public int LogicServerId { get; private set; }

        /// <summary>
        /// 微服务相关数据
        /// </summary>
        public List<MicroServiceData> chatServices { get; private set; }
        private string m_ChatServiceAddress;
        
        public List<MicroServiceData> friendServices { get; private set; }
        private string m_FriendServiceAddress;
        
        public List<MicroServiceData> playerInfoServices { get; private set; }
        public List<MicroServiceData> rankServices { get; private set; }
        public List<MicroServiceData> redeemCodeServices { get; private set; }

        /// <summary>
        /// Is Logout
        /// </summary>
        public bool IsLogout { get; private set; } = false;

        private bool IsRelogin = false;

        /// <summary>
        /// NoSDK，手动输入的账号
        /// </summary>
        /// <returns></returns>
        public string GetLastLoginAccount()
        {
            return GamePrefs.Global.GetString(LocalSaveDefine.USER_NAME, "");
            // return LocalSaveSystem.Inst.GetString(LocalSaveDefine.UserName, "", true);
        }

        /// <summary>
        /// NoSDK，手动输入的账号
        /// </summary>
        /// <param name="account"></param>
        public void SetLoginUserInfo(string account)
        {
            GamePrefs.Global.SetInt(LocalSaveDefine.SDK_PLATFORM, (int)0);
            GamePrefs.Global.SetString(LocalSaveDefine.USER_NAME, account);
        }

        /// <summary>
        /// SetLastWebLoginId
        /// </summary>
        /// <param name="webServerId"></param>
        public void SetLastWebLoginId(int webServerId)
        {
            GamePrefs.Global.SetInt(LocalSaveDefine.WEBSERVER_ID, webServerId);
        }

        /// <summary>
        /// GetLastWebLoginId
        /// </summary>
        /// <returns></returns>
        public int GetLastWebLoginId()
        {
            return GamePrefs.Global.GetInt(LocalSaveDefine.WEBSERVER_ID, -1);
        }
        
        /// <summary>
        /// 获取好友微服务地址。
        /// </summary>
        /// <returns></returns>
        public string GetFriendMicroServiceAddress()
        {
            if (string.IsNullOrEmpty(m_FriendServiceAddress))
            {
                m_FriendServiceAddress = GetMicroServiceAddress(friendServices, MicroMsgType.Http);
            }
            return m_FriendServiceAddress;
        }
        
        /// <summary>
        /// 获取聊天微服务地址。
        /// </summary>
        /// <returns></returns>
        public string GetChatMicroServiceAddress()
        {
            if (string.IsNullOrEmpty(m_ChatServiceAddress))
            {
                m_ChatServiceAddress = $"{GetMicroServiceAddress(chatServices, MicroMsgType.Ws)}/chat/";
            }
            return m_ChatServiceAddress;
        }

        /// <summary>
        /// 获取指定为服务器地址。
        /// </summary>
        /// <param name="microServices"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private string GetMicroServiceAddress(List<MicroServiceData> microServices, string type)
        {
            if (microServices != null)
            {
                foreach (var service in microServices)
                {
                    if (service.addresses is { Count: > 0 })
                    {
                        foreach (var address in service.addresses)
                        {
                            if (address.type == type)
                            {
                                return address.url;
                            }
                        }
                    }
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// 设置本地Web数据
        /// </summary>
        /// <param name="id">服务器IP</param>
        /// <param name="serverName">服务器IP</param>
        private void SetWebLoginInfo(int id, string serverName)
        {
            GamePrefs.Global.SetInt(LocalSaveDefine.SERVER_ID, id);
            GamePrefs.Global.SetString(LocalSaveDefine.WEBSERVER_NAME, serverName);
        }

        /// <summary>
        /// 获取web登录IP Port
        /// </summary>
        /// <returns></returns>
        public (int id, string srvName) GetWebLoginInfo()
        {
            var id = GamePrefs.Global.GetInt(LocalSaveDefine.SERVER_ID, -1);
            var name = GamePrefs.Global.GetString(LocalSaveDefine.WEBSERVER_NAME, null);
            return (id, name);
        }
        
        /// <summary>
        /// web请求所需数据 - CySDK
        /// </summary>
        /// <returns></returns>
        private ChannelStruct GetLoginInfoChannel_CySDK()
        {
            var data = SDKCallBackInfo.Inst.getArgsData();
            if(data == null)
            {
                GameLog.LogError("====>> GetLoginInfoChannel_CySDK, invalid ArgsData");
            }

            return new ChannelStruct()
            { 
                channel = SDKManager.Inst.Config.GetChannelId(),

                svnVersion = GameResUpdater.AppSVNVer,
                uuid = SDKCallBackInfo.Inst.uuid,
                sdktype = SDKCallBackInfo.SdkType,
                bichannel = SDKManager.Inst.Config.GetCmbiChannelId(),

                data = SDKCallBackInfo.Inst.getArgsData(),
                version = GameResUpdater.CacheVer,
                platform = ResUpdateUtility.GetPlatform(),
                logicServerId = -1,
            };
        }

        /// <summary>
        /// web请求所需数据 - 编辑器下
        /// </summary>
        /// <returns></returns>
        private ChannelStruct GetLoginInfoChannel_NoSDK()
        {
            return new ChannelStruct()
            {
#if _TestSDKLogin
                channel = "cyhwsdk4002",
                svnVersion = "00000000",
#else
                channel = "1111",
                svnVersion = GameResUpdater.AppSVNVer,
#endif
                uuid = GetLastLoginAccount(),
                sdktype = "none",
                bichannel = "none",
                code = null,
                version = GameResUpdater.CacheVer,
                platform = ResUpdateUtility.GetPlatform(),
                logicServerId = -1
            };
        }
        
        /// <summary>
        /// 登录请求。
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="serverName"></param>
        public void Login(int serverId, string serverName)
        {
            IsRelogin = false;
            if (IsLoginCd())
            {
                return;
            }

            RefreshWaitNetWork();

            IsLogout = false;

            loginTime = Time.time;
            GameLog.Log($"Login isSDK:{IsSDKLogin}");
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientStartLogin);

            ChannelStruct channel = null;
            if (IsSDKLogin)
            {
                channel = GetLoginInfoChannel_CySDK();
            }
            else
            {
                channel = GetLoginInfoChannel_NoSDK();
            }

            channel.logicServerId = serverId;

            ReqLoginInfo(channel);
            SetWebLoginInfo(serverId, serverName);

            //埋点
            SDKManager.Inst.enterServer(10001, serverName);
        }

        /// <summary>
        /// 断线重连流程
        /// </summary>
        public void Relogin()
        {
            IsRelogin = true;
            var lastWebLoginInfo = GetWebLoginInfo();

            IsLogout = false;

            loginTime = Time.time;
            GameLog.Info($"Login isSDK:{IsSDKLogin}");
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientStartLogin);

            ChannelStruct channel = null;
            channel = IsSDKLogin ? GetLoginInfoChannel_CySDK() : GetLoginInfoChannel_NoSDK();
            channel.logicServerId = lastWebLoginInfo.id;

            ReqLoginInfo(channel);
        }

        /// <summary>
        /// 退出
        /// </summary>
        public void Logout()
        {
            IsLogout = true;
            IsRelogin = false;

            if (GameNetWorkSystem.Inst.IsSocketConnect)
            {
                SendCL_PlayerData_LoginOut();
            }
            SDKManager.Inst.logout();
            GameUtiles.LogOutToLoginScene(GlobalDataMgr.BackLoginUIFrom.Logout);
            ClientNetworkManager.Inst.OnLogout();

            //GameNetWorkSystem.Inst.CloseMicroService();
            //GameNetWorkSystem.Inst.CloseSocketAll();
        }

        /// <summary>
        /// 玩家登出信息
        /// </summary>
        public void SendCL_PlayerData_LoginOut()
        {
            CL_PlayerData_LoginOut dataReq = new CL_PlayerData_LoginOut();
            GameNetWorkSystem.Inst.SendPacketToServerEx(dataReq.ID, dataReq);
        }

        private void ConnectToLobby(WebServerResultJsonStruct webInfo)
        {
            string address = "";
#if UNITY_WEBGL
            address = webInfo.data.gatewayWsAddr;
#else
            address = webInfo.data.gatewayAddr;
#endif
            GameLog.Info($"使用开始连接Gateway服务器:, address: {address}");
            string[] addressInfo = address.Split(':');
            if (addressInfo.Length >= 2)
            {
                string ip = addressInfo[0];
                int port = int.Parse(addressInfo[1]);
                if (!string.IsNullOrEmpty(ip) && (port > 0))
                {
                    GameNetWorkSystem.Inst.ConnectToGameServer(ip, port);
                }
                else
                {
                    string str = GameLocalization.GetText(1080614);
                    GameLog.LogError("[Network] current gateway address is error.");
                    GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });
                }
            }
            else
            {
                GameLog.LogError("[Network] Invalid gateway address format: " + address);
                GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });
            }
        }

        /// <summary>
        /// 登录到Lobby，是否重连
        /// </summary>
        /// <param name="isReconnect"></param>
        public void LoginToLobby(bool isReconnect)
        {
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientLoginLobbyStart);

            CL_LOGIN_REQ login = new CL_LOGIN_REQ();
            login.PlatformID = LoginPlatformId;
            login.Token = LoginToken;
            login.ServerId = LogicServerId;

            LoginInfo loginInfo = new LoginInfo();
            
            loginInfo.Version = GameResUpdater.CacheVer;
            loginInfo.DriverId = SDKManager.Inst.Config.GetDeviceId();
            loginInfo.LoginState = isReconnect ? 1 : 0; //登陆的状态  0  登陆  1 重连
            loginInfo.Playerage = 0;
            loginInfo.Playerbirthday = 0;
            loginInfo.SdkVersion = SDKManager.Inst.Config.GetSdkVersionName();
            loginInfo.SdkGameChannel = SDKManager.Inst.Config.GetCmbiChannelId();
            
            //
            if (SDKCallBackInfo.Inst.fireBaseToken != null) loginInfo.SdkToken = SDKCallBackInfo.Inst.fireBaseToken;
            if (SDKCallBackInfo.Inst.uuid != null) loginInfo.SdkUserId = SDKCallBackInfo.Inst.uuid;

            //DeviceInfo
            loginInfo.DeviceInfo = new PBDeviceInfo();
            loginInfo.DeviceInfo.ClientVersion = GameResUpdater.CacheVer;
            loginInfo.DeviceInfo.SystemSoftware = SystemInfo.operatingSystem;
            loginInfo.DeviceInfo.SystemHardware = SystemInfo.deviceName;
            loginInfo.DeviceInfo.TelecomOper = ""; //运营商
            loginInfo.DeviceInfo.Network = ""; //3G/WIFI/2G
            loginInfo.DeviceInfo.ScreenWidth = Screen.width;
            loginInfo.DeviceInfo.ScreenHight = Screen.height;
            loginInfo.DeviceInfo.Density = Screen.dpi;
            loginInfo.DeviceInfo.CpuHardware = SystemInfo.deviceModel;
            loginInfo.DeviceInfo.Memory = SystemInfo.systemMemorySize;
            loginInfo.DeviceInfo.GLRender = SystemInfo.graphicsDeviceType.ToString();
            loginInfo.DeviceInfo.GLVersion = SystemInfo.graphicsDeviceVersion;
            loginInfo.DeviceInfo.DeviceId = SDKManager.Inst.Config.GetDeviceId();

            //待确认需求
            loginInfo.DeviceInfo.IsEmulator = false; //是否模拟器
            loginInfo.DeviceInfo.Idfv = ""; //ios idfv，iOS 6.0 系统新增，用于给应用开发商（Vendor）标识用户
            loginInfo.DeviceInfo.AndroidId = ""; ////ANDROID_ID
            loginInfo.DeviceInfo.MAC = PlatformMgr.Inst.GetMacAddress();

            loginInfo.DeviceInfo.OAID = ""; //OAID
            loginInfo.DeviceInfo.CAID = ""; //CAID\
            loginInfo.ServerId = LogicServerId;
            //loginInfo.DeviceInfo.PlatID = ""; //设备类型 ID：IOS 填 0，安卓填 1，不能写其它值。
            //loginInfo.DeviceInfo.SecReportData = ""; //安全日志
            //待确认需求

            login.Extend = GameNetWorkSystem.Inst.SerializePackage(loginInfo);
            
            GameNetWorkSystem.Inst.SendPacketToServerEx(login.ID, login);
        }        

        /// <summary>
        /// 通过选择的服务器，从web校验及获取lobby数据
        /// </summary>
        /// <param name="channel"></param>
        private void ReqLoginInfo(ChannelStruct channel)
        {
            // channel
            string sendJsonData = JsonMapper.ToJson(channel);
            // url 地址
            string webUrl = CheckServerState.webServerVersionJsonStruct.data.webUrl;
            string url = $"{webUrl}/login/login";
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientStartSendLogin);
            
            if (m_HttpId > 0)
            {
                GameHttp.ClearRequest(m_HttpId);
                m_HttpId = -1;
            }
            if(IsRelogin)
            {
                m_HttpId = GameHttp.Post(url, sendJsonData, (result) =>
                {
                    if (result.IsSuccess)
                        onReconnectLoginInfoFinished(result.Text);
                    else
                        OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_ReqError, result.Error, result.Code);
                });
            }
            else
            {
                m_HttpId = GameHttp.Post(url, sendJsonData, (result) =>
                {
                    if (result.IsSuccess)
                        onReqLoginInfoFinished(result.Text);
                    else
                        OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_ReqError, result.Error, result.Code);
                });
            }
        }

        /// <summary>
        /// web请求完成返回
        /// </summary>
        /// <param name="respData">下载处理</param>
        private void onReqLoginInfoFinished(string respData)
        {
            WebServerResultJsonStruct resultStruct;
            string rspJsonData = respData;
            try
            {
                resultStruct = JsonMapper.ToObject<WebServerResultJsonStruct>(rspJsonData);
            }
            catch (Exception e)
            {
                OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_JsonError, e.Message);
                return;
            }

            int retResult = resultStruct.result;
            if (retResult == (int)LoginWebRetResult.SUCCESS)
            {
                if (resultStruct.data == null)
                {
                    OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_JsonError, "resultStruct.data == null");
                }
                else if (!string.IsNullOrEmpty(resultStruct.data.errorContent))
                {
                    OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_Other, resultStruct.data.errorContent);
                }
                else
                {
                    OnReqLoginInfoSuccess(resultStruct);
                }
            }
            else if (retResult == (int)LoginWebRetResult.Web_VersionNotMatch_0012)
            {
                var errorContent = "#{1000020}"; //当前网络不可用，请检查是否连接了可用的WiFi或者移动网络
                if (resultStruct.data != null && resultStruct.data.errorContent != null)
                {
                    errorContent = resultStruct.data.errorContent;
                }

                OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_VersionNotMatch, errorContent);
            }
            else if (retResult == (int)LoginWebRetResult.Web_AuthFailed_0006)
            {
                SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientReceiveTokenFailed);
                OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_AuthFailed, "Web_AuthFailed_0006");
            }
            else if (retResult == (int)LoginWebRetResult.Web_AuthFailed_0015)
            {
                //SDKManager.Inst.logout();
                SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientReceiveTokenFailed);
                OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_AuthFailed, "Web_AuthFailed_0015");
            }
            else
            {
                OnReqLoginInfoError(LoginErrorCode.ReqLoginInfoError_Other, "???");
            }
        }

        /// <summary>
        /// web请求成功
        /// </summary>
        /// <param name="resultStruct"></param>
        private void OnReqLoginInfoSuccess(WebServerResultJsonStruct resultStruct)
        {
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientReceiveToken);

            //进入游戏需要这两个
            LoginPlatformId = resultStruct.data.platformID;
            LoginToken = resultStruct.data.token;
            chatServices = resultStruct.data.chatServices;
            friendServices = resultStruct.data.friendServices;
            playerInfoServices = resultStruct.data.playerInfoServices;
            rankServices = resultStruct.data.rankServices;
            redeemCodeServices = resultStruct.data.redeemCodeServices;
            LogicServerId = resultStruct.data.logicServerId;

            if (IsSDKLogin)
            {
                //按照服务器的定义，这个实际上是gOpenId，MSDK使用的Id
                //实际不需要存储
                //LocalSaveSystem.Inst.SetString(LocalSaveDefine.UserName, resultStruct.data.sdkData, true);

                var sdkVerifyData = resultStruct.data.sdkVerifyData;
                if (sdkVerifyData != null)
                {
                    SDKManager.Inst.TokenVerify(sdkVerifyData.flag, sdkVerifyData.gameUid,
                        sdkVerifyData.channelOid, sdkVerifyData.accessToken);
                }
            }

            GameLog.Info("sdk 登陆完成返回3: 调用 LoginReq(),开始连接lobby服务器。");
            ClientNetworkManager.Inst.SetDisconnectReason(ClientNetworkManager.DisconnectReason.LoginFailed);
            ConnectToLobby(resultStruct);
        }

        /// <summary>
        /// web请求遇到问题，或校验报错处理
        /// </summary>
        /// <param name="errCode"></param>
        /// <param name="message"></param>
        /// <param name="httpErrorCode"></param>
        void OnReqLoginInfoError(LoginErrorCode errCode, string message, long httpErrorCode = 0)
        {
            GameLog.LogWarning($"ReqLoginError, errCode:{errCode}, httpErrorCode:{httpErrorCode}, message:{message}");
            if (errCode == LoginErrorCode.ReqLoginInfoError_ReqError)
            {
                // 401 表示token验证失败
                if (Context.IsSDK && httpErrorCode == 401)
                {
                    SDKManager.Inst.sdkLogin();
                }
                else
                {
                    MessageBoxTextType messageBoxTextTypeData = GameUISystem.Inst.GetUIInitData<MessageBoxTextType>(UIID.UI_MessageBox);
                    messageBoxTextTypeData.boxType = BoxType.BOX_TYPE_TEXT;
                    messageBoxTextTypeData.title = GameLocalization.GetText(1000302); //联网出现了一点小问题，请检查网络情况并点击确认重试
                    messageBoxTextTypeData.text = GameLocalization.GetText(1000020); //当前网络不可用，请检查是否连接了可用的WiFi或者移动网络
                    messageBoxTextTypeData.m_OnOkClicked = () =>
                    {
                        GameUISystem.Inst.RemoveUIImmediate(UIID.UI_MessageBox);
                    };
                    messageBoxTextTypeData.m_OnCancelClicked = () =>
                    {
                        GameUISystem.Inst.RemoveUIImmediate(UIID.UI_MessageBox);
                    };
                }
            }
            else if (errCode == LoginErrorCode.ReqLoginInfoError_JsonError)
            {
                //web服务器下发的json数据有问题，客户端解析出错！
                var err = $"{GameLocalization.GetText(1080615)}, e:{message}";
                GameLog.LogError(err);
            }
            else if (errCode == LoginErrorCode.ReqLoginInfoError_VersionNotMatch)
            {
            }
        }

        /// <summary>
        /// 根据平台类型获取对应的服务器配置信息，如果serverdo返回的数据中没有目标平台服务器数据，则默认使用第一个服务器配置
        /// </summary>
        /// <param name="plat"></param>
        /// <returns></returns>
        public static ServerListData GetSDKServerData(int plat)
        {
            if (Context.IsSDK)
            {
                for (int i = 0; i < ResUpdateHelper.SdkServerInfoList.Count; ++i)
                {
                    GameLog.Log("GetSDKServerData: " + i + ":" + ResUpdateHelper.SdkServerInfoList[i].ServerName);
                    if (ResUpdateHelper.SdkServerInfoList[i].ServerBigId == (int)plat)
                        return ResUpdateHelper.SdkServerInfoList[i];
                }
                GameLog.Log(plat + " 平台没有对应的SdkServerInfo信息，默认返回第一条信息");
                if (ResUpdateHelper.SdkServerInfoList == null || ResUpdateHelper.SdkServerInfoList.Count <= 0)
                    GameLog.LogError("SdkServerInfoList is empty!");
                return null;
            }
            return null;
        }

        /// <summary>
        /// 特殊处理
        /// 请求成功 刷新菊花时间 10内不返回关闭socket
        /// 请求失败 关闭菊花 弹窗连接失败
        /// </summary>
        private void RefreshWaitNetWork()
        {
            //刷新菊花时间
            UI_WaitNetWork_Logic ui_WaitNetWork_Logic = GameUISystem.Inst.TryGetUI<UI_WaitNetWork_Logic>(UIID.UI_WaitNetWork);
            if (ui_WaitNetWork_Logic != null)
            {
                ui_WaitNetWork_Logic.RefreshTimer();
            }
            else
            {

                bool ReConnect = false;
                GameUISystem.Inst.CreateUIAsync(UIID.UI_WaitNetWork, new UI_ReConnect_Data() { reConnect = ReConnect });
                //GameUISystem.Inst.CreateUIAsycn(UIID.UI_WaitNetWork);
            }
        }

        /// <summary>
        /// 向服务器请求服务器列表玩家的角色列表
        /// </summary>
        /// <param name="serverIp">服务器IP</param>
        /// <param name="serverPort">服务器端口</param>
        /// <param name="netUserName">网络用户名</param>
        public void SendReqRoleLogicServerList(string serverIp, string serverPort, string netUserName)
        {
            GameLog.Log("channel:");
            string channelId = SDKManager.Inst.Config.GetChannelId();
            string uuidTmp = netUserName;
            if (Context.IsSDK)
            {
                uuidTmp = SDKCallBackInfo.Inst.uuid;
            }

            BeforeLoginRequest reqParam = new BeforeLoginRequest()
            {
                channel = channelId,
                uuid = uuidTmp,
                sdktype = SDKCallBackInfo.SdkType,
            };
            string url = string.Format("{0}:{1}/before/login", serverIp, serverPort);
            if (string.IsNullOrEmpty(url))
            {
                GameLog.LogError("SDKLoginInfo error ! sdkServerInfo is null  serverIp: " + serverIp + ", serverPort: " + serverPort);
                return;
            }
            //Debug.LogError("SendReqRoleLogicServerList");
            GameUISystem.Inst.CreateUIAsync(UIID.UI_WaitNetWork);
            string sendJsonData = JsonMapper.ToJson(reqParam);
            if (m_HttpId > 0)
            {
                GameHttp.ClearRequest(m_HttpId);
            }
            GameLog.LogWarning("SendReqRoleLogicServerList GetJsonDataFromWebServer : " + sendJsonData);
            m_HttpId = GameHttp.Post(url, sendJsonData, (result) =>
            {
                if (result.IsSuccess)
                    SendReqRoleLogicServerListFinished(result.Text);
                else
                    SendReqRoleLogicServerListError(result.Code, result.Error);
            });
        }

        /// <summary>
        /// 请求角色列表完成回调
        /// </summary>
        /// <param name="respData">下载处理</param>
        private void SendReqRoleLogicServerListFinished(string respData)
        {
            string rspJsonData = respData;
            BeforeLoginResponse beforeLoginResponse = null;
            try
            {
                beforeLoginResponse = JsonMapper.ToObject<BeforeLoginResponse>(rspJsonData);
            }
            catch (Exception e)
            {
                GameLog.LogError(GameLocalization.GetText(1080615) + rspJsonData + " e1=" + e.Message);
                SendReqRoleLogicServerListError(0, rspJsonData + " e1=" + e.Message);
                // SDKManager.Inst.TokenVerify(false);
            }
            GameLog.Log("SendReqRoleLogicServerListFinished:" + rspJsonData);
        }

        private void SendReqRoleLogicServerListError(long code, string error)
        {
            GameLog.LogError(error);
        }

        #region Reconnect处理
        /// <summary>
        /// web请求完成返回
        /// </summary>
        /// <param name="respData">下载处理</param>
        private void onReconnectLoginInfoFinished(string respData)
        {
            WebServerResultJsonStruct resultStruct;
            string rspJsonData = respData;
            GameLog.Log($"====>> onReconnectLoginInfoFinished:{rspJsonData}");

            try
            {
                resultStruct = JsonMapper.ToObject<WebServerResultJsonStruct>(rspJsonData);
            }
            catch (Exception e)
            {
                OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_JsonError, e.Message);
                return;
            }

            int retResult = resultStruct.result;
            if (retResult == (int)LoginWebRetResult.SUCCESS)
            {
                if (resultStruct.data == null)
                {
                    OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_JsonError, "resultStruct.data == null");
                }
                else if (!string.IsNullOrEmpty(resultStruct.data.errorContent))
                {
                    OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_Other, resultStruct.data.errorContent);
                }
                else
                {
                    OnReconnectLoginInfoSuccess(resultStruct);
                }
            }
            else if (retResult == (int)LoginWebRetResult.Web_VersionNotMatch_0012)
            {
                var errorConten = "#{1000020}"; //当前网络不可用，请检查是否连接了可用的WiFi或者移动网络
                if (resultStruct.data != null && resultStruct.data.errorContent != null)
                {
                    errorConten = resultStruct.data.errorContent;
                }

                OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_VersionNotMatch, errorConten);
            }
            else if (retResult == (int)LoginWebRetResult.Web_AuthFailed_0006)
            {
                SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientReceiveTokenFailed);
                OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_AuthFailed, "Web_AuthFailed_0006");
            }
            else if (retResult == (int)LoginWebRetResult.Web_AuthFailed_0015)
            {
                //SDKManager.Inst.logout();
                SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientReceiveTokenFailed);
                OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_AuthFailed, "Web_AuthFailed_0015");
            }
            else
            {
                OnReconnectLoginInfoError(LoginErrorCode.ReqLoginInfoError_Other, "???");
            }
        }

        /// <summary>
        /// web请求成功
        /// </summary>
        /// <param name="resultStruct"></param>
        private void OnReconnectLoginInfoSuccess(WebServerResultJsonStruct resultStruct)
        {
            GameLog.Info("Reconnect Web登陆完成返回");
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientReceiveToken);

            //进入游戏需要这两个
            LoginPlatformId = resultStruct.data.platformID;
            LoginToken = resultStruct.data.token;
            chatServices = resultStruct.data.chatServices;
            friendServices = resultStruct.data.friendServices;
            playerInfoServices = resultStruct.data.playerInfoServices;
            rankServices = resultStruct.data.rankServices;
            redeemCodeServices = resultStruct.data.redeemCodeServices;
            LogicServerId = resultStruct.data.logicServerId;

            if (IsSDKLogin)
            {
                //按照服务器的定义，这个实际上是gOpenId，MSDK使用的Id
                //实际不需要存储
                //LocalSaveSystem.Inst.SetString(LocalSaveDefine.UserName, resultStruct.data.sdkData, true);
                var sdkVerifyData = resultStruct.data.sdkVerifyData;
                if (sdkVerifyData != null)
                {
                    SDKManager.Inst.TokenVerify(
                        sdkVerifyData.flag,
                        sdkVerifyData.gameUid,
                        sdkVerifyData.channelOid,
                        sdkVerifyData.accessToken);
                }
            }


            GameLog.Log("sdk 登陆完成返回3: 调用 LoginReq(),开始连接lobby服务器。");
            ClientNetworkManager.Inst.SetDisconnectReason(ClientNetworkManager.DisconnectReason.ReconnectFailed);
            ConnectToLobby(resultStruct);
        }

        /// <summary>
        /// web请求遇到问题，或校验报错处理
        /// </summary>
        /// <param name="errCode"></param>
        /// <param name="message"></param>
        /// <param name="httpErrorCode"></param>
        void OnReconnectLoginInfoError(LoginErrorCode errCode, string message, long httpErrorCode = 0)
        {
            if (errCode == LoginErrorCode.ReqLoginInfoError_VersionNotMatch)
            {
            }
            else
            {
                GameLog.Log($"====>> OnReconnectLoginInfoError, errCode:{errCode}, msg:{message}");
                GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });
            }
        }
        #endregion
    }
}
