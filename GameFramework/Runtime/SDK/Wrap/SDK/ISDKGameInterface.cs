// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ISDKGameInterface.cs
// Tag:         游戏sdk接口层
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ISDKGameInterface 游戏sdk接口层
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.SDK
{
	public interface ISDKGameInterface
	{
		/// <summary>
		/// 初始化SDK。
		/// </summary>
		void initSDK(Action<int, string> callback);

		/// <summary>
		/// 登录SDK
		/// </summary>
		void loginSDK();

		/// <summary>
		/// 登出。
		/// </summary>
		void logout();

		/// <summary>
		/// 获取商品列表
		/// </summary>
		void getSdkGoodsList();

		/// <summary>
		/// 补单
		/// </summary>
		void patch();

		/// <summary>
		/// 切换账号
		/// </summary>
		/// <param name="accountType"></param>
		void switchAccount(int accountType);

		/// <summary>
		/// 绑定
		/// </summary>
		/// <param name="accountType"></param>
		void bindAccount(int accountType);

		/// <summary>
		/// 事件上报
		/// </summary>
		/// <param name="eEventID"></param>
		void printGameEvent(SDKPlatformHelper.EEventID eEventID);

		/// <summary>
		/// 打开畅游问卷
		/// </summary>
		/// <param name="url">畅游问卷地址</param>
		/// <param name="roleId">角色id</param>
		/// <param name="serverId">服务器id</param>
		/// <param name="remark">可选字段（可包含中文或特殊字符，SDK会对此字段进行UrlEncode编码)，最大长度为100个字符(UrlEncode后)，超过会截断</param>
		void CallChangYouQuestionnaire(string url, string roleId, string serverId, string remark = null);

		void TokenVerify(bool success, string gameUid, string channelOid, string accessToken);

		void enterServer(int serverID, string serverName);

		void gameStarted(string roleId, string roleName, int roleLevel, string partyName, int balance, int vipLevel, long roleCreateTime);

		// 广告相关
		void ShowRewardAdvertisement(string adKey, string pushInfo);

		void ShowInterstitialAdvertisement(string adKey);

		void ShowFullScreenAdvertisement(string adKey);

		void ShowBannerAdvertisement(string adKey);

		/// <summary>
		/// 完成注册事件
		/// </summary>
		/// <param name="param">自定义参数</param>
		void appsflyer_EventCompleteRegistration(Dictionary<string, object> param);

		/// <summary>
		/// 登录成功事件
		/// </summary>
		/// <param name="param">自定义参数</param>
		void appsflyer_EventLogin(Dictionary<string, object> param);

		/// <summary>
		/// 角色等级提升事件
		/// </summary>
		/// <param name="param">自定义参数</param>
		void appsflyer_EventLevelAchieved(Dictionary<string, object> param);

		/// <summary>
		/// 成就解锁事件
		/// </summary>
		/// <param name="param">自定义参数</param>
		void appsflyer_EventAchievementUnlocked(Dictionary<string, object> param);

		/// <summary>
		/// 新手引导完成事件
		/// </summary>
		/// <param name="param">自定义参数</param>
		void appsflyer_EventTutorialCompletion(Dictionary<string, object> param);

		/// <summary>
		/// 发起购买事件
		/// </summary>
		/// <param name="param">自定义参数</param>
		void appsflyer_EventStartPurchase(Dictionary<string, object> param);

		/// <summary>
		/// 购买成功事件
		/// </summary>
		/// <param name="price">价格中不能带有逗号分隔符、货币符号或文本</param>
		/// <param name="param">自定义参数</param>
		void appsflyer_EventPurchaseCompletion(string price, Dictionary<string, object> param);

		/// <summary>
		/// 自定义事件
		/// </summary>
		/// <param name="eventName">事件名称</param>
		/// <param name="param">自定义参数</param>
		void appsflyer_CustomEvent(string eventName, Dictionary<string, object> param);

		/// <summary>
		/// 自定义事件
		/// </summary>
		/// <param name="eventName">事件名称</param>
		/// <param name="param">自定义参数</param>
		void firebase_CustomEvent(string eventName, Dictionary<string, string> param);

		/// <summary>
		/// 购买商品。
		/// </summary>
		/// <param name="goodsWarp"></param>
		void Pay(SDKGoodsWarp goodsWarp);
		
		/// <summary>
		/// 获取商品。
		/// </summary>
		/// <param name="goodId"></param>
		/// <returns></returns>
		SDKGoodsWarp GetGoods(string goodId);
	}
}