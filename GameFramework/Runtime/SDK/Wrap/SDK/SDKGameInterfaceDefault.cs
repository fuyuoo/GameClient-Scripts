// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKGameInterfaceDefault.cs
// Tag:         游戏sdk默认接口实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKGameInterfaceDefault 游戏sdk默认接口实现
// ========================================================================

using System;
using System.Collections.Generic;
// todo 必须改掉标记
// using GameFramework.Core;
using LitJson;
using UnityEngine;

namespace GameFramework.SDK
{
	public delegate void OnResultCallbackWarp(string jsonParam);

	public class SDKGameInterfaceDefault : ISDKGameInterface
	{
		private Action<int, string> m_OnCallback;
		private readonly OnResultCallbackWarp m_OnResultCallback;

		public SDKGameInterfaceDefault()
		{
			m_OnResultCallback = new OnResultCallbackWarp(OnResult);
		}

		public void initSDK(Action<int, string> callback)
		{
			m_OnCallback = callback;
			m_OnResultCallback?.Invoke("{\"state_code\":400,\"message\":\"suc\"}");
		}

		public void loginSDK()
		{
			Debug.Log("GameInterfaceImplDefault login");
			var json = JsonMapper.ToJson(new {
				data = new {
					channel_id = "4001",
					validateInfo = "50d2f67deb4b7ba8d5caf07c102ef85b3fbf4d8bb14a85762621455ec3bf4d1e7e697024013a07be5f3d42261eef9070a5772207d1645359514f121c506db869af095530e98f79dc569c5c31091bf2f4613c568c4068c4d3e20c20660d066422925ac3d506b296bba68049f7e82ec03630fa2aa931a74fe7324fbd9d0b869222e89f4a80d8c5663a567913ddd3489d5290d2d5b806ea55c13b0e1791aaba9111fed34fba8c02a8388895db0ef3d2398143ad5baabaae339cf94d92925b884dd19e95b28ec819f4dd3461ee25c533054775b09c53346b4aeb52f14780e87f4c359e4e1bf81a4e96bd4b0ece11647ebe9f694f925dcc3c7eb7fa8de75dc65e44871907f8d23f9db66c1669777ad66d629f30f1700feb028e0e",
					opcode = "10001"
				},
				message = "登录成功",
				state_code = 300
			});
			m_OnResultCallback?.Invoke(json);
		}

		public void logout()
		{
			string json = "{\"state_code\":200,\"data\":{},\"message\":\"注销成功\"}";
			m_OnResultCallback?.Invoke(json);
		}

		public void getSdkGoodsList()
		{
			string json =
					"{\"data\":[{\"goods_price\":1,\"goods_register_id\":\"com.cyou.mrd.hy.item01\",\"goods_number\":10,\"goods_id\":\"1127\",\"goods_icon\":\"http:\\/\\/t.changyou.com:9099\\/publicSour\\/mgp_payment_item_icon.png\",\"goods_name\":\"随心购\",\"goods_describe\":\"￥1元=1000元宝\",\"type\":3},{\"goods_price\":0.5,\"goods_register_id\":\"SDK.ITEM.online.22\",\"goods_number\":50,\"goods_id\":\"3148\",\"goods_icon\":\"999\",\"goods_name\":\"线上测试\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":2,\"goods_register_id\":\"sdk.01\",\"goods_number\":888,\"goods_id\":\"3168\",\"goods_icon\":\"PPP\",\"goods_name\":\"测试两下\",\"goods_describe\":\"999\",\"type\":0},{\"goods_price\":2,\"goods_register_id\":\"tijiaoanniuceshi\",\"goods_number\":1,\"goods_id\":\"4760\",\"goods_icon\":\"\",\"goods_name\":\"200\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":0.01,\"goods_register_id\":\"zhifufangshi\",\"goods_number\":1,\"goods_id\":\"1490\",\"goods_icon\":\"\",\"goods_name\":\"支付方式测试\",\"goods_describe\":\"1\",\"type\":0},{\"goods_price\":8,\"goods_register_id\":\"com.changyou.SDK.02\",\"goods_number\":1000,\"goods_id\":\"933\",\"goods_icon\":\"http:\\/\\/t.changyou.com:9099\\/publicSour\\/mgp_payment_item_icon.png\",\"goods_name\":\"1000元宝\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":0.01,\"goods_register_id\":\"comn.22222\",\"goods_number\":1,\"goods_id\":\"779\",\"goods_icon\":\"http:\\/\\/b173.photo.store.qq.com\\/psb?\\/99a09a2f-8fde-4594-b07c-15b4ea78b4c7\\/jSsNik95wXow4lzCnU*jTPXdbh*4EvP*lYCs7zQ1sQY!\\/m\\/dE8BKmfnJAAA&bo=yAD.AAAAAAADABM!&rf=photolist\",\"goods_name\":\"100元宝\",\"goods_describe\":\"11\",\"type\":0},{\"goods_price\":2,\"goods_register_id\":\"comn5555\",\"goods_number\":10,\"goods_id\":\"784\",\"goods_icon\":\"http:\\/\\/dmimg.5054399.com\\/allimg\\/optuji\\/lxhcosop\\/9.jpg\",\"goods_name\":\"200元宝\",\"goods_describe\":\"11\",\"type\":0},{\"goods_price\":2,\"goods_register_id\":\"com.changyou.SDK.05\",\"goods_number\":3000,\"goods_id\":\"1278\",\"goods_icon\":\"http:\\/\\/b173.photo.store.qq.com\\/psb?\\/99a09a2f-8fde-4594-b07c-15b4ea78b4c7\\/YVNmhr9waNCqhG.zvhpamUJls24gv*zNTyaJPcXSwDw!\\/b\\/dP4HKmevJQAA&bo=yAD.AAAAAAABABE!\",\"goods_name\":\"3000元宝\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":3,\"goods_register_id\":\"comn3333\",\"goods_number\":10,\"goods_id\":\"782\",\"goods_icon\":\"http:\\/\\/mrd.changyou.com\\/jingling\\/pme_daimond0.png\",\"goods_name\":\"300元宝\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":3,\"goods_register_id\":\"gai.com.changyou.SDK.01\",\"goods_number\":500,\"goods_id\":\"932\",\"goods_icon\":\"http:\\/\\/wenwen.soso.com\\/p\\/20120128\\/20120128184451-2105126613.jpg\",\"goods_name\":\"500元宝\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":3,\"goods_register_id\":\"com.changyou.SDK.03\",\"goods_number\":1500,\"goods_id\":\"934\",\"goods_icon\":\"http:\\/\\/b173.photo.store.qq.com\\/psb?\\/99a09a2f-8fde-4594-b07c-15b4ea78b4c7\\/jSsNik95wXow4lzCnU*jTPXdbh*4EvP*lYCs7zQ1sQY!\\/m\\/dE8BKmfnJAAA&bo=yAD.AAAAAAADABM!&rf=photolist\",\"goods_name\":\"1500元宝\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":11,\"goods_register_id\":\"comn4444\",\"goods_number\":100,\"goods_id\":\"783\",\"goods_icon\":\"\",\"goods_name\":\"11元商品\",\"goods_describe\":\"测试一下\",\"type\":0},{\"goods_price\":123456,\"goods_register_id\":\"com.changyou.SDK.04\",\"goods_number\":2000,\"goods_id\":\"935\",\"goods_icon\":\"http:\\/\\/b173.photo.store.qq.com\\/psb?\\/99a09a2f-8fde-4594-b07c-15b4ea78b4c7\\/jSsNik95wXow4lzCnU*jTPXdbh*4EvP*lYCs7zQ1sQY!\\/m\\/dE8BKmfnJAAA&bo=yAD.AAAAAAADABM!&rf=photolist\",\"goods_name\":\"2000元宝\",\"goods_describe\":\"测试一下\",\"type\":0}],\"message\":\"获取商品列表成功\",\"state_code\":800}";
			m_OnResultCallback?.Invoke(json);
		}

		public void patch()
		{
			Debug.Log("patch");
		}

		public void switchAccount(int accountType)
		{
			Debug.Log("switchAccount");
		}

		public void bindAccount(int accountType)
		{
			Debug.Log("bindAccount");
		}

		public void printGameEvent(SDKPlatformHelper.EEventID eEventID)
		{
			Debug.Log("GameEvent：" + (int)eEventID);
		}

		public void CallChangYouQuestionnaire(string url, string roleId, string serverId, string remark = null)
		{
			Debug.Log("CallChangYouQuestionnaire：" + url);
		}

		public void TokenVerify(bool success, string gameUid, string channelOid, string accessToken)
		{
			Debug.Log("TokenVerify");
		}

		public void enterServer(int serverID, string serverName)
		{
			Debug.Log("enterServer");
		}

		public void gameStarted(string roleId, string roleName, int roleLevel, string partyName, int balance,
				int vipLevel, long roleCreateTime)
		{
			Debug.Log("gameStarted");
		}

		public void ShowRewardAdvertisement(string adKey, string pushInfo)
		{
			Debug.Log("ShowRewardAdvertisement");
		}

		public void ShowInterstitialAdvertisement(string adKey)
		{
			Debug.Log("ShowInterstitialAdvertisement");
		}

		public void ShowFullScreenAdvertisement(string adKey)
		{
			Debug.Log("ShowFullScreenAdvertisement");
		}

		public void ShowBannerAdvertisement(string adKey)
		{
			Debug.Log("ShowBannerAdvertisement");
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

		public void Pay(SDKGoodsWarp goodsWarp)
		{
			m_OnResultCallback.Invoke("{\"state_code\":100,\"state_msg\":\"支付成功\"}");
		}

		public SDKGoodsWarp GetGoods(string goodId)
		{
			return null;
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
				case SDKResultCodeWarp.INIT_SUCCESS:
				{
					Debug.Log("[SDKGameInterfaceCN] OnResult INIT_SUCCESS初始化成功");
					printGameEvent(SDKPlatformHelper.EEventID.InitSDKSuccess);
					m_OnCallback?.Invoke(SDKResultCodeWarp.INIT_SUCCESS, jsonParam);
					break;
				}
				case SDKResultCodeWarp.INIT_FAILED:
				{
					Debug.LogError("[SDKGameInterfaceCN] OnResult INIT_FAILED初始化失败：" + jsonParam);
					printGameEvent(SDKPlatformHelper.EEventID.InitSDKFailure);
					m_OnCallback?.Invoke(SDKResultCodeWarp.INIT_FAILED, jsonParam);
					break;
				}
				default:
				{
					m_OnCallback?.Invoke(eventCode, jsonParam);
					break;
				}
			}
		}
	}
}