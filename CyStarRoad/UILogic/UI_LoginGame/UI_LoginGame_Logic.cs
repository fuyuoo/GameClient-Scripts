
using Game.Core;
using GameFramework.Base;
using GameFramework.Core;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using GameFramework.Logic;
using GameFramework.SDK;
using Random = UnityEngine.Random;

namespace HotFix_Project
{
    public class UI_LoginGame_Logic : GameFramework.Logic.BaseUILogic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameButton 控件==========
		/// <summary>
		/// 登录按钮
		/// </summary>
		public GameButton LoginButton_0_btn;
		/// <summary>
		/// 公告按钮
		/// </summary>
		public GameButton NoticeBtn_1_btn;
		/// <summary>
		/// 修复按钮
		/// </summary>
		public GameButton RepairBtn_2_btn;
		/// <summary>
		/// 注销登出
		/// </summary>
		public GameButton AccountBtn_3_btn;
		/// <summary>
		/// selelctServer
		/// </summary>
		public GameButton bg_4_btn;
		/// <summary>
		/// 游客登录
		/// </summary>
		public GameButton gusetLoginButton_5_btn;
		/// <summary>
		/// Google登录
		/// </summary>
		public GameButton GoogleLoginButton_6_btn;
		/// <summary>
		/// FaceBase登录
		/// </summary>
		public GameButton FaceBookIDLoginButton_7_btn;
		/// <summary>
		/// AppleID登录
		/// </summary>
		public GameButton AppleIDLoginButton_8_btn;
		/// <summary>
		/// 客服
		/// </summary>
		public GameButton AIBtn_9_btn;
		/// <summary>
		/// 适龄提示按钮
		/// </summary>
		public GameButton AgeTipsBtn_10_btn;
		/// <summary>
		/// 用户协议
		/// </summary>
		public GameButton UserAgreementBtn_11_btn;
		/// <summary>
		/// 信息清单
		/// </summary>
		public GameButton UserInfoBtn_12_btn;
		/// <summary>
		/// 视频测试
		/// </summary>
		public GameButton TestVideo_13_btn;
		/// <summary>
		/// 视频跳过
		/// </summary>
		public GameButton TestVideo_Skip_14_btn;
		/// <summary>
		/// 测试分享
		/// </summary>
		public GameButton TestShare_15_btn;
		/// <summary>
		/// 测试
		/// </summary>
		public GameButton Test_16_btn;
		/// <summary>
		/// 关闭测试
		/// </summary>
		public GameButton CloseTest_17_btn;
		// ============= GameImage 控件==========
		/// <summary>
		/// 服务器状态_正常
		/// </summary>
		public GameImage StatusImg_Green_0_img;
		/// <summary>
		/// 服务器状态_红色
		/// </summary>
		public GameImage StatusImg_Red_1_img;
		/// <summary>
		/// 服务器状态_黄色
		/// </summary>
		public GameImage StatusImg_Yellow_2_img;
		/// <summary>
		/// 服务器状态_灰色
		/// </summary>
		public GameImage StatusImg_Gray_3_img;
		// ============= GameToggle 控件==========
		/// <summary>
		/// 协议同意选项
		/// </summary>
		public GameToggle AgreementToggle_0_tgl;
		// ============= InputFieldList 控件==========
		/// <summary>
		/// Game Input Field【文本输入控件】_0
		/// </summary>
		public GameInputField InputAccount_0_inpt;
		// ============= GameText 控件==========
		/// <summary>
		/// 默认服务器名
		/// </summary>
		public GameText SeverName_0_txt;
		/// <summary>
		/// 游戏版本号
		/// </summary>
		public GameText Gameversionnum_1_txt;
		/// <summary>
		/// 资源版本号
		/// </summary>
		public GameText Resversionnum_2_txt;
		// ============= GameObjectList 控件==========
		/// <summary>
		/// NormalLoginButtons
		/// </summary>
		public GameObject LoginBtns_0_go;
		/// <summary>
		/// SDKLoginBtns
		/// </summary>
		public GameObject SdkLoginBtns_1_go;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			LoginButton_0_btn = uiBinder.GameButtonList[0].btn;
			NoticeBtn_1_btn = uiBinder.GameButtonList[1].btn;
			RepairBtn_2_btn = uiBinder.GameButtonList[2].btn;
			AccountBtn_3_btn = uiBinder.GameButtonList[3].btn;
			bg_4_btn = uiBinder.GameButtonList[4].btn;
			gusetLoginButton_5_btn = uiBinder.GameButtonList[5].btn;
			GoogleLoginButton_6_btn = uiBinder.GameButtonList[6].btn;
			FaceBookIDLoginButton_7_btn = uiBinder.GameButtonList[7].btn;
			AppleIDLoginButton_8_btn = uiBinder.GameButtonList[8].btn;
			AIBtn_9_btn = uiBinder.GameButtonList[9].btn;
			AgeTipsBtn_10_btn = uiBinder.GameButtonList[10].btn;
			UserAgreementBtn_11_btn = uiBinder.GameButtonList[11].btn;
			UserInfoBtn_12_btn = uiBinder.GameButtonList[12].btn;
			TestVideo_13_btn = uiBinder.GameButtonList[13].btn;
			TestVideo_Skip_14_btn = uiBinder.GameButtonList[14].btn;
			TestShare_15_btn = uiBinder.GameButtonList[15].btn;
			Test_16_btn = uiBinder.GameButtonList[16].btn;
			CloseTest_17_btn = uiBinder.GameButtonList[17].btn;
			StatusImg_Green_0_img = uiBinder.GameImageList[0].image;
			StatusImg_Red_1_img = uiBinder.GameImageList[1].image;
			StatusImg_Yellow_2_img = uiBinder.GameImageList[2].image;
			StatusImg_Gray_3_img = uiBinder.GameImageList[3].image;
			AgreementToggle_0_tgl = uiBinder.GameToggleList[0].toggle;
			InputAccount_0_inpt = uiBinder.GameInputFieldList[0].inputFiled;
			SeverName_0_txt = uiBinder.GameTextList[0].text;
			Gameversionnum_1_txt = uiBinder.GameTextList[1].text;
			Resversionnum_2_txt = uiBinder.GameTextList[2].text;
			LoginBtns_0_go = uiBinder.GameObjectList[0].obj;
			SdkLoginBtns_1_go = uiBinder.GameObjectList[1].obj;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			LoginButton_0_btn = null;
			NoticeBtn_1_btn = null;
			RepairBtn_2_btn = null;
			AccountBtn_3_btn = null;
			bg_4_btn = null;
			gusetLoginButton_5_btn = null;
			GoogleLoginButton_6_btn = null;
			FaceBookIDLoginButton_7_btn = null;
			AppleIDLoginButton_8_btn = null;
			AIBtn_9_btn = null;
			AgeTipsBtn_10_btn = null;
			UserAgreementBtn_11_btn = null;
			UserInfoBtn_12_btn = null;
			TestVideo_13_btn = null;
			TestVideo_Skip_14_btn = null;
			TestShare_15_btn = null;
			Test_16_btn = null;
			CloseTest_17_btn = null;
			StatusImg_Green_0_img = null;
			StatusImg_Red_1_img = null;
			StatusImg_Yellow_2_img = null;
			StatusImg_Gray_3_img = null;
			AgreementToggle_0_tgl = null;
			InputAccount_0_inpt = null;
			SeverName_0_txt = null;
			Gameversionnum_1_txt = null;
			Resversionnum_2_txt = null;
			LoginBtns_0_go = null;
			SdkLoginBtns_1_go = null;
		}
        #endregion

        #region ===== 字段，属性 定义 ==================================
        // UI的绑定对象，绑定了UI上所有需要控制的显示对象，例如：Image，Text，Button等等。
        private static int nServerId;
        private static string nServerName;
        private List<ServerListData> ServerDataList = new List<ServerListData>();
        private int curServerIndex = -1;
        int nCurNoticeState = 1;    // 1录前公告 2登录后公告
        private bool _isClickNoticeBtn;//是否是点击的公告按钮 让弹出公告，及时公告2没内容 也让弹出面板。
        private bool hasBeenPopAgreement = false;
        private long autoLoginBtnTimerGUID = 0;
        private bool _isShowAnnouncement = false;
        #endregion
        
        #region ===== UIBind 的 Monobehavior 默认事件，暂时只支持 Awake，Start，Update，OnDestroy。
        public void Awake(BaseUI ui)
        {
            GameLog.Log(" login: ================== UI_LoginGame_Logic.Awake() start ===================");
            // -------------- 先进行BaseUILogic的初始化。--------------
            base.InitUILogic(ui);
            ui.PlayUIInAnim();
#if UNITY_WEBGL
	        PreLoadUISystem.Inst.PreloadNeedAllUI();
#endif
            _isShowAnnouncement = false;
            Button_Register();
            // -------------- UI 后续逻辑的初始化 --------------
            GameLog.Log("开始处理 " + ui.LogicFileName + " 逻辑");
            InitServerInfo();
            InitUIState();
            InitVersionInfo();
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.EnterLoginUI);
            

            CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
	            canvasGroup.alpha = 1;
            }
            GameNetWorkSystem.Inst.noSendCachePackets.Clear();
            GameNetWorkSystem.Inst.GetCacheLastSendPacketInfo().messageID = 0;
            GameNetWorkSystem.Inst.GetCacheLastSendPacketInfo().message = null;

            GameLog.Log("结束处理UI逻辑：" + ui.LogicFileName);
            // SDKPlatformHelper.PrintGameEvent("" + (int)SDKPlatformHelper.EEventID.EnterLoginUI);
            GameLog.Log("login: ================== UI_LoginGame_Logic.Awake() end ===================");
            if (Context.IsSDK)
            {
	            if (GlobalDataMgr.Inst.BackLoginFrom == GlobalDataMgr.BackLoginUIFrom.FirstLogin)
	            {
		            bool isShowAnnouncement = ShowAnnouncement();
		            if (!isShowAnnouncement)
		            {
#if UNITY_WEBGL
						if (PreLoadUISystem.Inst.IsComplete())
			            {
				            SDKManager.Inst.sdkLogin();
			            }
#else
			            //自动登录
			            //SDKManager.Inst.AutoSdkLogin();
#endif
		            }
	            }
	            else if (GlobalDataMgr.Inst.BackLoginFrom == GlobalDataMgr.BackLoginUIFrom.Other)
	            {
		            sdkLoginSuccess();
	            }
            }
            else
            {
	            if (GlobalDataMgr.Inst.BackLoginFrom == GlobalDataMgr.BackLoginUIFrom.FirstLogin)
	            {
		            ShowAnnouncement();
	            }
            }
#if BATTLE_PVP
            LoginButton_0_btn.SetActive(false);
	        GameObject fightSceneObj = GameObject.Find("HttpServiceUtils");
	        if (fightSceneObj == null)
	        {
		        fightSceneObj = new GameObject("HttpServiceUtils");
		        GameObject.DontDestroyOnLoad(fightSceneObj);
	        }
	        FightSceneManager fightSceneManager = FightSceneTools.InitFightBase();
	        HttpServiceUtils httpServiceUtils = fightSceneObj.GetComponent<HttpServiceUtils>();
	        if (httpServiceUtils == null)
	        {
		        httpServiceUtils = fightSceneObj.AddComponent<HttpServiceUtils>();
	        }
#endif
        }

        public void Start()
        {
	        GameLog.Info(" login: ================== UI_LoginGame_Logic.Start() start ===================");
            GlobalDataMgr.Inst.RemoveLoading();            
            GameLog.Info(" login: ================== UI_LoginGame_Logic.Start() end ===================");
        }
        
        public void InitUIState(bool sdkOk = false)
        {
	        if (Context.IsSDK)
	        {
		        LoginBtns_0_go.gameObject.SetActive(false);
		        if (sdkOk)
		        {
			        LoginBtns_0_go.gameObject.SetActive(true);
			        SdkLoginBtns_1_go.gameObject.SetActive(false);
			        // GameLog.Log("[Login]-------------StartMSDKLogin, 直接登录，无需选择服务器");
			        // LoginManager.Inst.Login(nServerIp, nPort, SeverName_0_txt.text);
		        }
		        else
		        {
			        SdkLoginBtns_1_go.gameObject.SetActive(true);
		        }
		        GoogleLoginButton_6_btn.gameObject.SetActive(false);
	
                InputAccount_0_inpt.transform.parent.gameObject.SetActive(false);
                SeverName_0_txt.transform.parent.gameObject.SetActive(sdkOk);
	        }
	        else 
	        {
		        LoginButton_0_btn.gameObject.SetActive(true);
		        GoogleLoginButton_6_btn.gameObject.SetActive(false);
		        InputAccount_0_inpt.transform.parent.gameObject.SetActive(true);
		        SeverName_0_txt.transform.parent.gameObject.SetActive(true);
	        }
        }
        /// <summary>
        /// 准备UI 加载完毕
        /// </summary>
        public void preLoadUICallBack()
        {
#if UNITY_WEBGL
	        if (!_isShowAnnouncement)
			{
				if (Context.IsSDK)
				{
					//自动登录
					// WXUtils.Ins.LoaderWXMess();
					SDKManager.Inst.sdkLogin();
				}
			}
			// UI_Loading_Logic.SetSliderValueP(0.5f);
			// GameResUpdateControler.Inst.SetProgress(0.8f);
#endif
        }



        
        public void sdkLoginSuccess()
        {
	        LoginBtns_0_go.SetActive(true);
	        SdkLoginBtns_1_go.SetActive(false);
	        //请求付费数据
	        SDKManager.Inst.getSdkGoodsList();   //临时处理
	        // InitIronSourceManager();
	        // LoginButton_0_btnOnClick();
	        InitUIState(true);
        }

        public override void OnAsyncCompleted(string abName, object param)
        {
            //关闭其他效果
            GameUISystem.Inst.Clear();
        }

        public void OnDestroy()
        {
            base.ClearUILogic();
        }
        #endregion
        
        #region updateServerInfo
        public void updateServerInfo(int serverId, string serverName, int serverStatus, bool bShowServerlist = true)
        {
            nServerId = serverId;
            nServerName = serverName;
            SeverName_0_txt.text = serverName;
            SetServerStatus((ServerStatus)Convert.ToInt32(serverStatus));
            if (Context.IsSDK)
	            bg_4_btn.gameObject.SetActive(false);
            else
	            bg_4_btn.gameObject.SetActive(bShowServerlist);

            GameLog.Info("刷新当前默认连接服务器:updateServerInfo:" + serverName + ", " + serverId);
        }
        
        public void SetServerStatus(ServerStatus status)
        {
			StatusImg_Green_0_img.gameObject.SetActive(false);
			StatusImg_Red_1_img.gameObject.SetActive(false);
			StatusImg_Yellow_2_img.gameObject.SetActive(false);
			StatusImg_Gray_3_img.gameObject.SetActive(false);
	        switch (status)
	        {
				
		        case ServerStatus.Fluent:
			        StatusImg_Green_0_img.gameObject.SetActive(true);
			        break;
		        case ServerStatus.Crowded:
			        StatusImg_Yellow_2_img.gameObject.SetActive(true);
			        break;
		        case ServerStatus.Full:
			        StatusImg_Red_1_img.gameObject.SetActive(true);
			        break;
		        case ServerStatus.Offline:
			       StatusImg_Gray_3_img.gameObject.SetActive(true);
			        break;
		        case ServerStatus.Maintenance:
			        StatusImg_Gray_3_img.gameObject.SetActive(true);
			        break;
	        }
        }
        #endregion

        #region ===== 私有方法 ================================================


        #region InitServerInfo
        private void InitServerInfo()
        {
	        GameLog.LogWarning("UI_LoginGame_Logic.InitServerInfo: 111111111111111111111111");
	        ServerDataList = ResUpdateHelper.SdkServerInfoList;
	        bool bHasDefualtServer = false;
	        int curWebServerId = LoginManager.Inst.GetLastWebLoginId();
            GlobalDataMgr.Inst.curWebServerId = curWebServerId;
            string LastLoginIdentifier = LoginManager.Inst.GetLastLoginAccount();
	        for (int i = 0; i < ServerDataList.Count; i++)
	        {
		        if (curWebServerId == ServerDataList[i].ServerId)
		        {
			        curServerIndex = i;
			        bHasDefualtServer = true;
			        break;
		        }
	        }
	        InputAccount_0_inpt.text = LastLoginIdentifier;
	        if (!bHasDefualtServer)
	        {
		        curServerIndex = 0;
		        bHasDefualtServer = true;
	        }
	        if (curServerIndex != -1 && ServerDataList != null && ServerDataList.Count > 0 && curServerIndex < ServerDataList.Count)
	        {
		        updateServerInfo(
			        ServerDataList[curServerIndex].ServerId,
			        ServerDataList[curServerIndex].ServerName,
			        ServerDataList[curServerIndex].Status);
	        }
        }
        #endregion

        #region 维护公告
        public bool ShowAnnouncement()
        {
	       if (ResUpdateHelper.announceInfoList != null && ResUpdateHelper.announceInfoList.Count > 0)
	       {
		       GameUISystem.Inst.CreateUIAsync(UIID.UI_Announcement);
		       return true;
	       }
	       return false;

        }
        #endregion
        
        #region 关闭登录前公告回调
        // 显示登录后公告,每次拉取最新的
        public void ShowLoginNotice()
        {
			GameUISystem.Inst.CreateUIAsync(UIID.UI_Announcement);
        }
        #endregion

        #region 修复客户端热更文件
        /// <summary>
        ///   修复客户端热更文件
        /// </summary>
        private void RepairUpdateRes()
        {
            bool bSuc = File.Exists(ResUpdateHelper.ResCachePath + ResUpdateHelper.resVersionFile);
            if (bSuc)
            {
                ResUpdateHelper.DeleteFolder(ResUpdateHelper.ResCachePath);
                // 弹窗提示
            }
            else
            {
               // 弹窗提示
            }
        }
        #endregion

        #region InitVersionInfo
        private void InitVersionInfo()
        {
	        Gameversionnum_1_txt.text = Context.DisplayVersion;
        }
        #endregion

        #region Button_Register
        private void Button_Register()
        {
            // 修复的点击操作
            RepairBtn_2_btn.onClick = () =>
            {
	            // todo 修复`
            };

            // 按钮的点击操作
            LoginButton_0_btn.onClick = () =>
            {
               if(AgreementToggle_0_tgl.isOn)
               {
                LoginButton_0_btnOnClick();
               }else
               {
                 // TODO
               }
	            
	            
	            // InBattleMsgMgr.Inst.LevelUpShowShopPanel();
	            // InBattleMsgMgr.Inst.LevelUpShowNormalPanel();
            };

            //sdk登录按钮
            gusetLoginButton_5_btn.onClick = () =>
            {
	            GameLog.Log("gusetLoginButton_5_btn.onClick-------------sdkLogin");
	            SDKManager.Inst.sdkLogin();
            };

            //谷歌账号登录
            GoogleLoginButton_6_btn.onClick = () =>
            {
	            SDKManager.Inst.switchAccount(SDKAccountType.Google);
            };

            //AppleID账号登录
            AppleIDLoginButton_8_btn.onClick = () =>
            {
	            SDKManager.Inst.switchAccount(SDKAccountType.Apple);
            };

            //切换FaceBook账号
            FaceBookIDLoginButton_7_btn.onClick = () =>
            {
	            SDKManager.Inst.switchAccount(SDKAccountType.Facebook);
            };

            // 公告的点击操作
            NoticeBtn_1_btn.onClick = () =>
            {
                _isClickNoticeBtn = true;
                ShowLoginNotice();
            };

            bg_4_btn.onClick = () =>
            {
#if _LOG
				GameUISystem.Inst.CreateUIAsync(UIID.UI_ServerSelectPanel);
				bg_4_btn.gameObject.SetActive(false);
#endif
            };
            AgeTipsBtn_10_btn.onClick = () =>
            {
	            UI_CommonPop_Data pop_Data = GameUISystem.Inst.GetUIInitData<UI_CommonPop_Data>(UIID.UI_CommonPop);
	            pop_Data.title = GameLocalization.GetText(1095062);
	            pop_Data.content = System.Text.RegularExpressions.Regex.Unescape(
		            GameLocalization.GetText(1095063) +
		            GameLocalization.GetText(1095064) +
		            GameLocalization.GetText(1095065)
	            );
	            pop_Data.okText = GameLocalization.GetText(1095066);;
	            pop_Data.ShowOneBtn = true;

	            GameUISystem.Inst.CreateUIAsync(UIID.UI_CommonPopShort, pop_Data);
            };

            UserAgreementBtn_11_btn.onClick = () =>
            {
	            UI_CommonPop_Data pop_Data = GameUISystem.Inst.GetUIInitData<UI_CommonPop_Data>(UIID.UI_CommonPop);
	            pop_Data.title = GameLocalization.GetText(1095049);
	            pop_Data.content = System.Text.RegularExpressions.Regex.Unescape(
		            GameLocalization.GetText(1095050) +
		            GameLocalization.GetText(1095051) +
		            GameLocalization.GetText(1095052) +
		            GameLocalization.GetText(1095053) +
		            GameLocalization.GetText(1095054) +
		            GameLocalization.GetText(1095055) +
		            GameLocalization.GetText(1095056) +
		            GameLocalization.GetText(1095057) +
		            GameLocalization.GetText(1095058) +
		            GameLocalization.GetText(1095059));
       
	            pop_Data.okText = GameLocalization.GetText(1095060);
	            pop_Data.ShowOneBtn = true;

	            GameUISystem.Inst.CreateUIAsync(UIID.UI_CommonPop, pop_Data);
            };
            UserInfoBtn_12_btn.onClick = () =>
            {
	            UI_CommonPop_Data pop_Data = GameUISystem.Inst.GetUIInitData<UI_CommonPop_Data>(UIID.UI_CommonPop);
	            pop_Data.title = GameLocalization.GetText(1095067);
	            pop_Data.content =System.Text.RegularExpressions.Regex.Unescape(
		            GameLocalization.GetText(1095068) +
		            GameLocalization.GetText(1095069) +
		            GameLocalization.GetText(1095070) +
		            GameLocalization.GetText(1095071) +
		            GameLocalization.GetText(1095072) +
		            GameLocalization.GetText(1095073) +
		            GameLocalization.GetText(1095074) +
		            GameLocalization.GetText(1095075) +
		            GameLocalization.GetText(1095076) +
		            GameLocalization.GetText(1095077) +
		            GameLocalization.GetText(1095078));
	            pop_Data.okText = GameLocalization.GetText(1095079);
	            pop_Data.ShowOneBtn = true;

	            GameUISystem.Inst.CreateUIAsync(UIID.UI_CommonPop, pop_Data);
            };
            //视频测试
            TestVideo_13_btn.onClick = () =>
            {
	            // var mp = gameObject.GetComponentInChildren<MediaPlayer>(true);
	            // if (mp != null)
	            // {
		           //  mp.gameObject.SetActive(true);
		           //  GameVideo.ResourceManager.LoadVideoResource("Video_BigBuckDunny", (res,error) =>
		           //  {
			          //   if (res.LoadSuccess)
			          //   {
				         //    mp.OpenMedia(MediaPathType.AbsolutePathOrURL,res.LocalPath);
				         //    mp.Play();
			          //   }
		           //  });
	            // }
            };
            //视频测试跳过
            TestVideo_Skip_14_btn.onClick = () =>
            {
	            // var mp = gameObject.GetComponentInChildren<MediaPlayer>(true);
	            // if (mp != null)
	            // {
		           //  mp.Stop();
		           //  mp.gameObject.SetActive(false);
		           //  GameVideo.ResourceManager.UnloadVideoResource("BigBuckBunny-360p30-H264 1");
	            // }
            };
            //测试分享
            TestShare_15_btn.onClick = () =>
            {
	            // todo 后续测试全部移动到GMTest里面
            };
            
            //测试面板
            Test_16_btn.onClick = () =>
            {
				//var testPanel = transform.Find("TestPanel");
				//if (testPanel != null)
				//{
				// testPanel.gameObject.SetActive(true);
				//}
				GameUISystem.Inst.CreateUIAsync(UIID.UI_ChooseServer);
            };
			
            //关闭测试面板
            CloseTest_17_btn.onClick = () =>
            {
	            var testPanel = CloseTest_17_btn.transform.parent;
	            if (testPanel != null)
	            {
		            testPanel.gameObject.SetActive(false);
	            }
            };
        }

        private void LoginButton_0_btnOnClick()
        {
	        GameUISystem.Inst.RemoveUIImmediate(UIID.UI_Announcement);
	        if (Context.IsSDK)
	        {
		        GameLog.Log("LoginButton_0_btn.onClick-------------StartMSDKLogin");
                LoginManager.Inst.Login(nServerId, SeverName_0_txt.text);
	        }
	        else
	        {
		        if (InputAccount_0_inpt.text == null || InputAccount_0_inpt.text == "")
		        {
			        // string str = "请先输入账号";
			        // UI_NoticeTipsUP_Logic.Inst.PopTips(str);
			        InputAccount_0_inpt.text = Random.Range(0, 10) + "" + Random.Range(0, 10) + "" + Random.Range(0, 10)
			                                   + "" + Random.Range(0, 10) + ""+ Random.Range(0, 10) + "" +Random.Range(0, 10)
			                                   + "" +Random.Range(0, 10) + "" +Random.Range(0, 10);
		        }
				
				LoginManager.Inst.SetLoginUserInfo(InputAccount_0_inpt.text);
				LoginManager.Inst.Login(nServerId, SeverName_0_txt.text);
	        }
        }

        #endregion
        #endregion
		/// <summary>
		/// 是否有 显示 登录界面
		/// </summary>
		/// <returns></returns>
        public static bool IsShowLoginGameUI()
        {
	        bool retData = false;
	        UI_LoginGame_Logic uI_LoginGame_Logic = GameUISystem.Inst.TryGetUI<UI_LoginGame_Logic>(UIID.UI_LoginGame);
	        if (uI_LoginGame_Logic != null)
	        {
		        retData = true;
	        }
	        return retData;
        }
    }
}
