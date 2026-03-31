// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKGameInterfaceCN.cs
// Tag:         游戏sdk国内封装实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKGameInterfaceCN 游戏sdk国内封装实现
// ========================================================================

#if !UNITY_EDITOR && CY_CN_SDK
using System;
using System.Collections.Generic;
using CySdk;
using LitJson;
using UnityEngine;

namespace GameFramework.SDK
{
	public class SDKGameInterfaceCN : ISDKGameInterface
	{
		private readonly Dictionary<string, Goods> m_CacheGoodsInfo = new();
		private readonly Dictionary<string, SDKGoodsWarp> m_GoodsInfoWarps = new();

		// 插件名称常量
		private const string PLUGIN_NAME = "ToutiaoAdPlugin";
		// 广告类型常量
		private const string AD_TYPE_REWARD = "ad_reward";
		private const string AD_TYPE_FULLSCREEN = "ad_fullscreen";
		private const string AD_TYPE_INTERSTITIAL = "ad_interation";
		private const string AD_TYPE_BANNER = "ad_banner";

		private Action<int, string> m_OnCallback;
		private readonly OnResultCallback m_OnResultCallback;
		
		public SDKGameInterfaceCN()
		{
			m_OnResultCallback = new OnResultCallback(OnResult);
		}

		public void initSDK(Action<int, string> callback)
		{
			m_OnCallback = callback;
			PlatformGame.game().initSDK(m_OnResultCallback);
		}

		public void loginSDK()
		{
			PlatformGame.game().login();
		}

		public void logout()
		{
			PlatformGame.game().logout();
		}

		public void getSdkGoodsList()
		{
			PlatformGame.game().goodsData();
		}

		public void patch()
		{
			Debug.LogError("TODO patch");
		}

		public void switchAccount(int loginType)
		{
			Debug.LogError("TODO switchAccount");
		}

		public void bindAccount(int loginType)
		{
			Debug.LogError("TODO bindAccount");
		}

		public void printGameEvent(SDKPlatformHelper.EEventID eEventID)
		{
			PlatformGame.game().gameEvent(((int)eEventID).ToString());
		}

		public void CallChangYouQuestionnaire(string url, string roleId, string serverId, string remark = null)
		{
			var gameInterface = PlatformGame.game();
			var condition = gameInterface.pluginAvailable("CYQuestionnairePlugin");
			Debug.LogWarning($"gameInterfaceType:{gameInterface.GetType()}");
			Debug.LogWarning($"condition:{condition}");
			if (condition)
			{
				Dictionary<string, object> dict = new Dictionary<string, object>();
				dict["url"] = url;
				dict["sojumpparm"] = remark;
				string jsonString = LitJson.JsonMapper.ToJson(dict);
				Debug.LogWarning($"jsonString:{jsonString}");
				gameInterface.currencyReqMetJson("CYQuestionnairePlugin", null, jsonString);
			}
		}

		public void TokenVerify(bool success, string gameUid, string channelOid, string accessToken)
		{
			PlatformGame.game().tokenVerify(success, gameUid, channelOid, accessToken);
		}

		public void enterServer(int serverID, string serverName)
		{
			PlatformGame.game().enterServer(serverID, serverName);
		}

		public void gameStarted(string roleId, string roleName, int roleLevel, string partyName, int balance, int vipLevel, long roleCreateTime)
		{
			PlatformGame.game().gameStarted(roleId, roleName, roleLevel, partyName, balance, vipLevel, roleCreateTime);
		}

		public void ShowRewardAdvertisement(string adKey, string pushInfo)
		{
			if (!PlatformGame.game().pluginAvailable(PLUGIN_NAME))
			{
				Debug.LogError("Not install ads reward plugin.");
				return;
			}

			string json = JsonMapper.ToJson(new Dictionary<string, object>
			{
			    ["adkey"] = adKey,
			    ["pushInfo"] = pushInfo
			});
			PlatformGame.game().currencyReqMetJson(PLUGIN_NAME, AD_TYPE_REWARD, json);
		}

		public void ShowInterstitialAdvertisement(string adKey)
		{
			if (!PlatformGame.game().pluginAvailable(PLUGIN_NAME))
			{
				Debug.LogError("Not install ads reward plugin.");
				return;
			}

			string json = JsonMapper.ToJson(new Dictionary<string, object>
			{
			    ["adkey"] = adKey
			});
			PlatformGame.game().currencyReqMetJson(PLUGIN_NAME, AD_TYPE_INTERSTITIAL, json);
		}

		public void ShowFullScreenAdvertisement(string adKey)
		{
			if (!PlatformGame.game().pluginAvailable(PLUGIN_NAME))
			{
				Debug.LogError("Not install ads reward plugin.");
				return;
			}
			
			string json = JsonMapper.ToJson(new Dictionary<string, object>
			{
			    ["adkey"] = adKey
			});
			PlatformGame.game().currencyReqMetJson(PLUGIN_NAME, AD_TYPE_FULLSCREEN, json);
		}

		public void ShowBannerAdvertisement(string adKey)
		{
			if (!PlatformGame.game().pluginAvailable(PLUGIN_NAME))
			{
				Debug.LogError("Not install ads reward plugin.");
				return;
			}
			string json = JsonMapper.ToJson(new Dictionary<string, object>
			{
			    ["adkey"] = adKey
			});
			PlatformGame.game().currencyReqMetJson(PLUGIN_NAME, AD_TYPE_BANNER, json);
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

		/// <summary>
		/// 支付商品。
		/// </summary>
		/// <param name="goods"></param>
		public void Pay(SDKGoodsWarp goods)
		{
			if (m_CacheGoodsInfo.TryGetValue(goods.goodsRegisterId, out var goodsData))
			{
				goodsData.setGoodsId(goods.goodsId);
				goodsData.setServerId(goods.serverId);
				goodsData.setServerName(goods.serverName);
				goodsData.setRoleName(goods.roleName);
				goodsData.setPushInfo(goods.pushInfo);
                PlatformGame.game().pay(goodsData);
			}
			else
			{
				Debug.LogErrorFormat("[SDKGameInterfaceCN] not found goods={0} info", goods.goodsRegisterId);
			}
		}

		/// <summary>
		/// 获取商品信息
		/// </summary>
		/// <param name="goodId"></param>
		/// <returns></returns>
		public SDKGoodsWarp GetGoods(string goodId)
		{
			return m_GoodsInfoWarps.GetValueOrDefault(goodId);
		}

		private void OnResult(string jsonParam)
		{
			Debug.Log("[SDKGameInterfaceCN] OnResult" + jsonParam);
			jsonParam = WWW.UnEscapeURL(jsonParam); //url 编码 转中文
			Debug.Log("[SDKGameInterfaceCN] OnResult coding: " + jsonParam);
			if (!jsonParam.ToLower().Contains("state_code"))
			{
				Debug.LogError("[SDKGameInterfaceCN] OnResult错误的回调:" + jsonParam);
				return;
			}
			JsonData jsonData = JsonMapper.ToObject(jsonParam);
			int eventCode = (int)jsonData["state_code"];
			switch (eventCode)
			{
				case ResultCode.INIT_SUCCESS:
				{
					Debug.Log("[SDKGameInterfaceCN] OnResult INIT_SUCCESS初始化成功");
					printGameEvent(SDKPlatformHelper.EEventID.InitSDKSuccess);
					m_OnCallback?.Invoke(ResultCode.INIT_SUCCESS, jsonParam);
					break;
				}
				case ResultCode.INIT_FAILED:
				{
					Debug.LogError("[SDKGameInterfaceCN] OnResult INIT_FAILED初始化失败：" + jsonParam);
					printGameEvent(SDKPlatformHelper.EEventID.InitSDKFailure);
					PlatformGame.game().initSDK(m_OnResultCallback);
					m_OnCallback?.Invoke(ResultCode.INIT_FAILED, jsonParam);
					break;
				}
				case ResultCode.GOODS_SUCCESS:
				{
					JsonData data = jsonData["data"];
					Debug.Log("[SDKGameInterfaceCN] OnResult GOODS_SUCCESS拉取商品列表成功,data: " + data);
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
                    Goods biGoods = GetGoodsInst(jd);
                    SDKGoodsWarp biGoodsWarp = GetGoodsWarpInst(jd);
                    m_CacheGoodsInfo.Add(biGoods.getGoodsRegisterId(), biGoods);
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
            inst.setGoodsId(jd["goods_id"].ToString());
            inst.setGoodsName(jd["goods_name"].ToString());
            inst.setGoodsPrice(Convert.ToDouble(jd["goods_price"].ToString()));
            inst.setGoodsDescribe(jd["goods_describe"].ToString());
            inst.setGoodsNumber(Convert.ToInt32(jd["goods_number"].ToString()));
            inst.setGoodsRegisterId(jd["goods_register_id"].ToString());
            inst.setGameGoodsId(jd["game_goods_id"].ToString());
            inst.setType(Convert.ToInt32(jd["type"].ToString()));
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