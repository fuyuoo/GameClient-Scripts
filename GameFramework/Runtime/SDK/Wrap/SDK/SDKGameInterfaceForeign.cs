// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKGameInterfaceForeign.cs
// Tag:         游戏sdk海外接口封装
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKGameInterfaceForeign 游戏sdk海外接口封装
// ========================================================================

#if !UNITY_EDITOR && CY_HW_SDK
using System;
using System.Collections.Generic;
using ChangYouPlatform;
using LitJson;
using UnityEngine;

namespace GameFramework.SDK
{
	public class SDKGameInterfaceForeign : ISDKGameInterface
	{
		private readonly Dictionary<string, Goods> m_CacheGoodsInfo = new();
		private readonly Dictionary<string, SDKGoodsWarp> m_GoodsInfoWarps = new();

		private Action<int, string> m_OnCallback;
		private readonly OnResultCallback m_OnResultCallback;

		public SDKGameInterfaceForeign()
		{
			m_OnResultCallback = new OnResultCallback(OnResult);
		}

		public void initSDK(Action<int, string> callback)
		{
			m_OnCallback = callback;
			PlatformGame.Game.InitSDK(m_OnResultCallback);
		}

		public void loginSDK()
		{
			Debug.Log("[SDKInterfaceForeign] sdk登录， 开始调用登录接口");
			PlatformGame.Account.Login();
		}

		public void logout()
		{
			PlatformGame.Account.Logout();
		}

		public void getSdkGoodsList()
		{
			PlatformGame.Pay.GoodsData();
			PlatformGame.Pay.LocalGoodsData();
		}

		public void Pay(Goods goods)
		{
			PlatformGame.Pay.Pay(goods);
		}

		public void patch()
		{
			// PlatformGame.Game.patch();
		}

		public void switchAccount(int accountType)
		{
			PlatformGame.Account.SwitchAccount((ChangYouPlatform.AccountType)accountType);
		}

		public void bindAccount(int accountType)
		{
			PlatformGame.Account.BindAccount((ChangYouPlatform.AccountType)accountType);
		}

		public void printGameEvent(SDKPlatformHelper.EEventID eEventID)
		{
			PlatformGame.Data.GameEvent(((int)eEventID).ToString());
		}

		public void CallChangYouQuestionnaire(string url, string roleId, string serverId, string remark = null)
		{
			// 当前版本未支持该功能
    		Debug.LogWarning("[SDKInterfaceForeign] CallChangYouQuestionnaire is not implemented in this version.");
		}

		public void TokenVerify(bool success, string gameUid, string channelOid, string accessToken)
		{
			PlatformGame.Game.TokenVerify(success, gameUid, channelOid, accessToken);
		}

		public void enterServer(int serverID, string serverName)
		{
			PlatformGame.Game.EnterServer(serverID.ToString(), serverName);
		}

		public void gameStarted(string roleId, string roleName, int roleLevel, string partyName, int balance,
				int vipLevel,
				long roleCreateTime)
		{
			PlatformGame.Game.GameStart(roleId, roleName, roleLevel, partyName, balance, vipLevel);
		}

		public void ShowRewardAdvertisement(string adKey, string pushInfo)
		{
			Debug.LogError("Not impl ShowRewardAdvertisement");
		}

		public void ShowInterstitialAdvertisement(string adKey)
		{
			Debug.LogError("Not impl ShowInterstitialAdvertisement");
		}

		public void ShowFullScreenAdvertisement(string adKey)
		{
			Debug.LogError("Not impl ShowFullScreenAdvertisement");
		}

		public void ShowBannerAdvertisement(string adKey)
		{
			Debug.LogError("Not impl ShowBannerAdvertisement");
		}

		public void appsflyer_EventCompleteRegistration(Dictionary<string, object> param)
		{
		}

		public void appsflyer_EventLogin(Dictionary<string, object> param)
		{
		}

		public void appsflyer_EventLevelAchieved(Dictionary<string, object> param)
		{
		}

		public void appsflyer_EventAchievementUnlocked(Dictionary<string, object> param)
		{
		}

		public void appsflyer_EventTutorialCompletion(Dictionary<string, object> param)
		{
		}

		public void appsflyer_EventStartPurchase(Dictionary<string, object> param)
		{
		}

		public void appsflyer_EventPurchaseCompletion(string price, Dictionary<string, object> param)
		{
		}

		public void appsflyer_CustomEvent(string eventName, Dictionary<string, object> param)
		{
		}

		public void firebase_CustomEvent(string eventName, Dictionary<string, string> param)
		{
		}

		public void Pay(SDKGoodsWarp goods)
		{
			if (m_CacheGoodsInfo.TryGetValue(goods.goodsRegisterId, out var goodsData))
			{
				goodsData.SetGoodsId(goods.goodsId);
				goodsData.SetServerId(goods.serverId.ToString());
				goodsData.SetServerName(goods.serverName);
				goodsData.SetRoleName(goods.roleName);
				PlatformGame.Pay.Pay(goodsData);
			}
			else
			{
				Debug.LogErrorFormat("[SDKGameInterfaceForeign] not found goods={0} info", goods.goodsRegisterId);
			}
		}

		public SDKGoodsWarp GetGoods(string goodId)
		{
			return m_GoodsInfoWarps.GetValueOrDefault(goodId);
		}

		private void OnResult(string jsonParam)
		{
			Debug.Log("[SDKGameInterfaceForeign] OnResult" + jsonParam);
			jsonParam = WWW.UnEscapeURL(jsonParam); //url 编码 转中文
			Debug.Log("[SDKGameInterfaceForeign] OnResult coding: " + jsonParam);
			if (!jsonParam.ToLower().Contains("state_code"))
			{
				Debug.LogError("[SDKGameInterfaceForeign] OnResult错误的回调:" + jsonParam);
				return;
			}

			JsonData jsonData = JsonMapper.ToObject(jsonParam);
			int eventCode = (int)jsonData["state_code"];
			switch (eventCode)
			{
				case ResultCode.INIT_SUCCESS:
				{
					Debug.Log("[SDKGameInterfaceForeign] OnResult INIT_SUCCESS初始化成功");
					SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.InitSDKSuccess);
					m_OnCallback?.Invoke(ResultCode.INIT_SUCCESS, jsonParam);
					break;
				}
				case ResultCode.INIT_FAILED:
				{
					Debug.LogError("[SDKGameInterfaceForeign] OnResult INIT_FAILED初始化失败：" + jsonParam);
					SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.InitSDKFailure);
					m_OnCallback?.Invoke(ResultCode.INIT_FAILED, jsonParam);
					break;
				}
				case ResultCode.GOODS_SUCCESS:
				{
					JsonData data = jsonData["data"];
					Debug.Log("[SDKGameInterfaceForeign] OnResult GOODS_SUCCESS拉取商品列表成功,data: " + data);
					InitGoodsDataCallback(data);
					break;
				}
				default:
				{
					m_OnCallback?.Invoke(eventCode, jsonParam);
					break;
				}
			}
		}

		private void InitGoodsDataCallback(JsonData jsonGoods)
		{
			Debug.Log("[SDKGameInterfaceCN] InitGoodsDataCallback1:" + jsonGoods.ToJson());
			Debug.Log("[SDKGameInterfaceCN] InitGoodsDataCallback2:" + jsonGoods.Count);

			m_CacheGoodsInfo.Clear();
			for (int i = 0; i < jsonGoods.Count; i++)
			{
				JsonData jd = jsonGoods[i];
				if (jd.Count != 0)
				{
					JsonData jdData = jd.IsArray ? jd[0] : jd;
                    Goods biGoods = GetGoodsInst(jd);
                    SDKGoodsWarp biGoodsWarp = GetGoodsWarpInst(jd);
					m_CacheGoodsInfo.Add(biGoods.goodsRegisterId, biGoods);
					m_GoodsInfoWarps.Add(biGoodsWarp.getGoodsRegisterId(), biGoodsWarp);
				}
				else
				{
					Debug.LogError("[SDKGameInterfaceCN] 未获取到商品数据");
				}
			}
		}

        /// <summary>
        /// 获取商品实例
        /// </summary>
        /// <param name="jd"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private Goods GetGoodsInst(JsonData jd)
        {
            Goods inst = new Goods();
            inst.SetGoodsId(jd["goods_id"].ToString());
            inst.SetGoodsName(jd["goods_name"].ToString());
            inst.SetGoodsPrice(jd["goods_price"].ToString());
            inst.SetGoodsDescribe(jd["goods_describe"].ToString());
            inst.SetGoodsNumber(jd["goods_number"].ToString());
            inst.SetGoodsRegisterId(jd["goods_register_id"].ToString());
            inst.SetGameGoodsId(jd["game_goods_id"].ToString());
            inst.SetGoodsType(jd["type"].ToString());
            return inst;
        }

        /// <summary>
        /// 获取商品实例
        /// </summary>
        /// <param name="jd"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private SDKGoodsWarp GetGoodsWarpInst(JsonData jd)
        {
            SDKGoodsWarp inst = new SDKGoodsWarp();
            inst.setGoodsId(jd["goods_id"].ToString());
            inst.setGoodsName(jd["goods_name"].ToString());
            inst.setGoodsPrice(Convert.ToDouble(jd["goods_price"].ToString()));
            inst.setGoodsDescribe(jd["goods_describe"].ToString());
            inst.setGoodsNumber(Convert.ToInt32(jd["goods_number"].ToString()));
            inst.setGoodsRegisterId(jd["goods_register_id"].ToString());
            inst.setGameGoodsId(jd["game_goods_id"].ToString());
            inst.setType(Convert.ToInt32(jd["type"].ToString()));
            inst.setJsonParam(jd.ToJson());
            return inst;
        }
	}
}
#endif