using System;
using System.Collections.Generic;
using Game.Core;
using GameFramework.Core;
using GameFramework.SDK;
using ProtoBuf;

namespace HotFix_Project
{
	/// <summary>
	/// todo 从之前的GlobalDataSystem，改造而来，具体可查看之前的版本， 里面注册数据消息相关，建议移动到GlobalMsgMgr
	/// </summary>
	public class GlobalDataMgr : BaseContainer<GlobalDataMgr>
	{
		public override void Init()
		{
			GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_PlayerData_Sync, On_LC_PlayerData_Sync);
			GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_LOGIN_RET, On_LC_LOGIN_RET);
			GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_PlayerData_Complate, On_LC_PlayerData_Complate);
		}

		public override void Clear()
		{
			isReloadLoginScene = false;
			curWebServerId = -1;
			playerBaseInfo = null;
			m_callingID = 0;
			m_DiamondToGoldTimes = -1;
			isPlayerDataComplete = false;
			GoldMoney = 0;
			DiamonMoney = 0;
			PowerMoney = 0;
			RefinedMoney = 0;
			HallowsMoney = 0;
			GuildMoney = 0;
			CacheDelCoinMoney = 0;
		}
		
		/// <summary>
		/// 是否是从游戏返回的login场景
		/// </summary>
		public bool isReloadLoginScene = false;

		/// <summary>
		/// 返回login场景的缘由
		/// </summary>
		public enum BackLoginUIFrom
		{
			FirstLogin, // 第一次正常登录
			Logout, // 通过注销
			Other, // 非正常退出:被踢、断线
		}

		public BackLoginUIFrom BackLoginFrom = BackLoginUIFrom.FirstLogin;

		/// <summary>
		/// 当前选择serverID
		/// </summary>
		public int curWebServerId = -1;

		/// <summary>
		/// 玩家基础信息
		/// </summary>
		public PBPlayerInfo playerBaseInfo { get; set; }

		/// <summary>
		/// 当前来电ID
		/// </summary>
		public int m_callingID { get; set; }

		private int m_DiamondToGoldTimes = -1;

		#region =================== 货币统一地方===================

		public int GoldMoney = 0; //金币
		public int DiamonMoney = 0; //钻石
		public int PowerMoney = 0; //体力
		public int RefinedMoney = 0; //洗练石
		public int HallowsMoney = 0; //圣物币
		public int GuildMoney = 0; //公会币

		//缓存即将扣除的金币信息
		public int CacheDelCoinMoney = 0;

		/// <summary>
		/// 服务器端更新数据需要重置
		/// </summary>
		public void SetClientMoneyData(bool IsFreshUI = false)
		{
			int GoldMoneyTmp = playerBaseInfo.MoneyData.Gold;
			int DiamonMoneyTmp = playerBaseInfo.MoneyData.Diamon;
			int PowerMoneyTmp = playerBaseInfo.MoneyData.Power;
			int RefinedMoneyTmp = playerBaseInfo.MoneyData.Refined;
			int HallowsMoneyTmp = playerBaseInfo.MoneyData.Hallows;
			int GuildMoneyTmp = playerBaseInfo.MoneyData.GuildCoin;
			if (GoldMoney != GoldMoneyTmp)
			{
				GoldMoney = GoldMoneyTmp;
				if (IsFreshUI)
				{
					GameEvent.DispatchEvent(CE_RESOURCE_COIN_FRESH.ID);
				}
			}

			if (DiamonMoney != DiamonMoneyTmp)
			{
				DiamonMoney = DiamonMoneyTmp;
				if (IsFreshUI)
				{
					GameEvent.DispatchEvent(CE_RESOURCE_DIAMON_FRESH.ID);
				}
			}

			if (PowerMoney != PowerMoneyTmp)
			{
				PowerMoney = PowerMoneyTmp;
				if (IsFreshUI)
				{
					GameEvent.DispatchEvent(CE_RESOURCE_POWER_FRESH.ID);
				}
			}

			if (RefinedMoney != RefinedMoneyTmp)
			{
				RefinedMoney = RefinedMoneyTmp;
				if (IsFreshUI)
				{
					GameEvent.DispatchEvent(CE_RESOURCE_REFINED_FRESH.ID);
				}
			}

			if (HallowsMoney != HallowsMoneyTmp)
			{
				HallowsMoney = HallowsMoneyTmp;
				if (IsFreshUI)
				{
					GameEvent.DispatchEvent(CE_RESOURCE_HALLOWS_FRESH.ID);
				}
			}

			if (GuildMoney != GuildMoneyTmp)
			{
				GuildMoney = GuildMoneyTmp;
				if (IsFreshUI)
				{
					GameEvent.DispatchEvent(CE_RESOURCE_GUILD_FRESH.ID);
				}
			}
		}

		#endregion ==== 属性定义  结束 ====

		#region ============== 私有方法 ====================

		#region On_LC_PlayerData_Sync

		private void On_LC_PlayerData_Sync(IExtensible message)
		{
			GameLog.Info("监听到消息包：" + message);
			LC_PlayerData_Sync playerInfo = message as LC_PlayerData_Sync;
			if (playerInfo == null || playerInfo.PlayerBaseInfo == null)
			{
				SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.PlayerDataResError);
				return;
			}

			playerBaseInfo = playerInfo.PlayerBaseInfo;
			playerInfo.ISReconnect = ClientNetworkManager.Inst.IsReconnecting;

			SetClientMoneyData();
			GameLog.Log("login: On_LC_PlayerData_Sync : GameCenterLoginType = " +
			            Inst.playerBaseInfo.GameCenterLoginType);
			GameUtiles.SetPlayerStartUid(playerInfo.PlayerBaseInfo.PlatformID);
			//TODO 有几个参数现在没有。等待后续补充
			SDKManager.Inst.gameStarted(
					playerBaseInfo.PlatformID.ToString(),
					playerBaseInfo.NickName,
					playerBaseInfo.Level,
					"test",
					playerBaseInfo.MoneyData.Gold,
					1,
					1);

			SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.GoToGame);
			SDKManager.Inst.appsflyer_CustomEvent("af_user", playerInfo.PlayerBaseInfo.PlatformID);
#if !UNITY_WEBGL
			//获得玩家数据后连接聊天微服务(当前微服务地址固定，服务区id也固定)        
			string chatAddress = LoginManager.Inst.GetChatMicroServiceAddress();
			GameNetWorkSystem.Inst.ConnectMicroService(chatAddress, playerInfo.PlayerBaseInfo.PlatformID.ToString(),
					playerInfo.PlayerBaseInfo.AreaID.ToString());
#endif
		}

		#endregion

		#region On_LC_LOGIN_RET

		private void On_LC_LOGIN_RET(IExtensible message)
		{
			GameLog.Log("监听到消息包：" + message);
			LC_LOGIN_RET ret = message as LC_LOGIN_RET;
			SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientRecLoginSuccess);
			SDKManager.Inst.appsflyer_CustomEvent("af_login");
			if (ret != null && ret.Result >= 0)
			{
				SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ClientToLobbyFristPack);

				//
				CL_PlayerData_REQ dataReq = new CL_PlayerData_REQ();
				GameNetWorkSystem.Inst.SendPacketToServerEx(dataReq.ID, dataReq);
			}
		}

		#endregion

		#region On_LC_PlayerData_Complate

		private void On_LC_PlayerData_Complate(IExtensible message)
		{
			GameLog.Log("监听到消息包 LC_PlayerData_Complate：" + message);
			//移除loading
			RemoveLoading_PlayerData();
			if (playerBaseInfo.NickName == "")
			{
				// GameUISystem.Inst.CreateUIAsycn(UIID.UI_OpeningComic);
			}

			AFInitConfig();
			GameUISystem.Inst.CheckDelayShowUI();
		}

		#endregion

		#region Loading界面处理

		//登录成功移除loading界面
		private long m_LoadingTimer = -1;

		// 游戏玩家数据是否准备完毕
		private bool isPlayerDataComplete = false;

		// 潘多拉是否触发
		private bool isPandoraShow = false;

		public void ShowLoading(UI_LoadingType loadingType)
		{
			GameUISystem.Inst.CreateUIAsync(UIID.UI_Loading, new UI_LoadingData { fromType = loadingType });
			if (loadingType == UI_LoadingType.ToMainScene)
			{
				GameTimer.RemoveUpdateListener(m_LoadingTimer);
				float delayTime = TableGameConfig.GetShowLoadingWaitTime();
				m_LoadingTimer = GameTimer.AddTimeUpdateListenerGlobal(delayTime, 1,
						TimeType.scaledTime, (e) =>
						{
							GameTimer.RemoveUpdateListener(m_LoadingTimer);
							GameUISystem.Inst.RemoveUIImmediate(UIID.UI_Loading);
							GameLog.Log("===============RemoveUI_Loading====2===");
						});
			}
		}

		//移除loading
		public void RemoveLoading()
		{
			GameLog.Info("===============RemoveUI_Loading====1===");
			GameUISystem.Inst.RemoveUIImmediate(UIID.UI_Loading);
			GameTimer.RemoveUpdateListener(m_LoadingTimer);
		}

		public void RemoveLoading_PlayerData()
		{
			if (isPlayerDataComplete)
				return;
			isPlayerDataComplete = true;
			GameEvent.DispatchEvent(CE_RemoveLoadingEvent.ID);
		}

		public void RemoveLoading_Pandora()
		{
			if (isPandoraShow)
				return;
			isPandoraShow = true;
			GameEvent.DispatchEvent(CE_RemoveLoadingEvent.ID);
		}

		#endregion 尝试打开 主角生日 （如果主界面 没有打开过）

		/// <summary>
		/// 获取玩家当前是半瓶界面还是全屏界面
		/// </summary>
		/// <param name="curLevel">当前等级</param>
		/// <returns></returns>
		private bool halfScreen = false;

		public void setHalfScreen(bool flag)
		{
			halfScreen = flag;
			GameEvent.DispatchEvent(CE_ChangeHalfScreen.ID);
		}

		public bool getHalfScreen()
		{
			return halfScreen;
		}

		#endregion

		#region AF埋点

		Dictionary<int, List<int>> stage = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> level = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dragonArea = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> mission = new Dictionary<int, List<int>>();

		public void AFAddtoDic(Dictionary<int, List<int>> dic, TableAFConfig table)
		{
			if (dic.ContainsKey(table.TrigerParam))
			{
				dic[table.TrigerParam].Add(table.ID);
			}
			else
			{
				List<int> list = new List<int>();
				list.Add(table.ID);
				dic.Add(table.TrigerParam, list);
			}
		}

		public void AFInitConfig()
		{
			stage.Clear();
			level.Clear();
			dragonArea.Clear();
			mission.Clear();
			int size = TableAFConfig.DataCount;
			//（打点触发时机）AF类型 1 关卡 2 任务  3升级 4 龙岛解锁
			foreach (TableAFConfig table in TableAFConfig.GetAllData())
			{
				switch (table.AFType)
				{
					case 1:
						AFAddtoDic(stage, table);
						break;
					case 2:
						AFAddtoDic(mission, table);
						break;
					case 3:
						AFAddtoDic(level, table);
						break;
					case 4:
						AFAddtoDic(dragonArea, table);
						break;
				}
			}
		}

		public void AFCheck(Dictionary<int, List<int>> dic, int num)
		{
			if (dic == null)
			{
				return;
			}

			if (dic.ContainsKey(num))
			{
				foreach (int id in dic[num])
				{
					TableAFConfig table = TableAFConfig.GetDataByID(id);
					if (table != null)
					{
						SDKManager.Inst.appsflyer_CustomEvent(table.EventName, table.EventParam);
					}
				}
			}
		}

		public void AFClient(int type, int num)
		{
			switch (type)
			{
				case 1:
					AFCheck(stage, num);
					break;
				case 2:
					AFCheck(mission, num);
					break;
				case 3:
					AFCheck(level, num);
					break;
				case 4:
					AFCheck(dragonArea, num);
					break;
			}
		}

		public void AFServer(int type)
		{
			switch (type)
			{
				case 1:
					SDKManager.Inst.appsflyer_CustomEvent("af_treaturedig_20");
					break;
				case 2:
					SDKManager.Inst.appsflyer_CustomEvent("af_summongear_50");
					break;
				case 3:
					SDKManager.Inst.appsflyer_CustomEvent("af_summongear_200");
					break;
				case 4:
					SDKManager.Inst.appsflyer_CustomEvent("af_summonskill_50");
					break;
				case 5:
					SDKManager.Inst.appsflyer_CustomEvent("af_summonskill_200");
					break;
				case 6:
					SDKManager.Inst.appsflyer_CustomEvent("af_summonpet_50");
					break;
				case 7:
					SDKManager.Inst.appsflyer_CustomEvent("af_summonpet_200");
					break;
				case 8:
					SDKManager.Inst.appsflyer_CustomEvent("af_dragonlevelup");
					break;
				case 9:
					SDKManager.Inst.appsflyer_CustomEvent("af_dragonmerge");
					break;
				case 10:
					SDKManager.Inst.appsflyer_CustomEvent("af_costumeunlock");
					break;
				case 11:
					SDKManager.Inst.appsflyer_CustomEvent("af_petlock");
					break;
				case 12:
					SDKManager.Inst.appsflyer_CustomEvent("af_satanpig");
					break;
				case 13:
					SDKManager.Inst.appsflyer_CustomEvent("af_first_purchase");
					break;
				case 14:
					SDKManager.Inst.appsflyer_CustomEvent("af_first_monthcard");
					break;
				case 15:
					SDKManager.Inst.appsflyer_CustomEvent("af_purchase_bp");
					break;
				case 16:
					SDKManager.Inst.appsflyer_CustomEvent("af_purchase_pack1");
					break;
				case 17:
					SDKManager.Inst.appsflyer_CustomEvent("af_purchase_ad");
					break;
				case 18:
					SDKManager.Inst.appsflyer_CustomEvent("ad_impression");
					break;
			}
		}

		// 公共方法（反射可调用）
		public string GetTableUnicodeRegex(int ID)
		{
			string regex = TableUnicodeRegex.GetDataByID(ID)?.Value;
			return regex;
		}

		#endregion
	}
}