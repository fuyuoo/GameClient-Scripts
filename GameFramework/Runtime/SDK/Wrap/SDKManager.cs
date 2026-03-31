// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKManager.cs
// Tag:         sdk管理器
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: SDKManager sdk管理器
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;

namespace GameFramework.SDK
{
    /// <summary>
    /// cjj
    /// </summary>
    public class SDKManager : TSingleton<SDKManager>
    {
        private ISDKGameInterface m_Game;
        private ISDKConfigInterface m_Config;

        /// <summary>
        /// 单例模式初始化SDK接口
        /// </summary>
        public ISDKGameInterface Game
        {
            get { return m_Game ?? (m_Game = GameSDK.Game()); }
        }

        /// <summary>
        /// 单例模式初始化SDK配置
        /// </summary>
        public ISDKConfigInterface Config
        {
            get { return m_Config ?? (m_Config = GameSDK.Config()); }
        }

        /// <summary>
        /// 初始化回调
        /// </summary>
        /// <param name="callback"></param>
        public void initSDK(Action<int, string> callback)
        {
            Game.initSDK(callback);
        }

        /// <summary>
        /// SDK登录
        /// </summary>
        public void sdkLogin()
        {
            Game.loginSDK();
        }

        /// <summary>
        /// 获取SDK商品列表
        /// </summary>
        public void getSdkGoodsList()
        {
            Game.getSdkGoodsList();
        }

        /// <summary>
        /// 切换平台账号
        /// </summary>
        /// <param name="loginType"></param>
        public void switchAccount(SDKAccountType loginType)
        {
            Game.switchAccount((int)loginType);
        }

        /// <summary>
        /// 打印游戏事件
        /// </summary>
        /// <param name="eEventID"></param>
        public void printGameEvent(SDKPlatformHelper.EEventID eEventID)
        {
            Game.printGameEvent(eEventID);
        }

        /// <summary>
        /// 绑定账号
        /// </summary>
        /// <param name="loginType"></param>
        public void bindAccount(SDKAccountType loginType)
        {
            Game.bindAccount((int)loginType);
        }

        /// <summary>
        /// 补单
        /// </summary>
        public void patch()
        {
            Game.patch();
        }

        /// <summary>
        /// 打开畅游问卷
        /// </summary>
        /// <param name="url">畅游问卷地址</param>
        /// <param name="roleid">角色id</param>
        /// <param name="serverid">服务器id</param>
        /// <param name="remark">可选字段（可包含中文或特殊字符，SDK会对此字段进行UrlEncode编码)，最大长度为100个字符(UrlEncode后)，超过会截断</param>
        public void CallChangYouQuestionnaire(string url, string roleid, string serverid, string remark = null)
        {
            Game.CallChangYouQuestionnaire(url, roleid, serverid, remark);
        }

        /// <summary>
        /// 展示激励视频广告
        /// </summary>
        /// <param name="adKey">CYToutiaoAd.json中配置的广告位key</param>
        /// <param name="pushInfo">下发奖励时billing服务端通知给游戏的透传字段</param>
        public void ShowRewardAdvertisement(string adKey, string pushInfo = "")
        {
            Game.ShowRewardAdvertisement(adKey, pushInfo);
        }

        /// <summary>
        /// 展示插屏广告
        /// </summary>
        /// <param name="adKey">CYToutiaoAd.json中配置的广告位key</param>
        public void ShowInterstitialAdvertisement(string adKey)
        {
            Game.ShowInterstitialAdvertisement(adKey);
        }

        /// <summary>
        /// 展示全屏视频广告
        /// </summary>
        /// <param name="adKey">CYToutiaoAd.json中配置的广告位key</param>
        public void ShowFullScreenAdvertisement(string adKey)
        {
            Game.ShowFullScreenAdvertisement(adKey);
        }

        /// <summary>
        /// 展示Banner广告
        /// </summary>
        /// <param name="adKey">CYToutiaoAd.json中配置的广告位key</param>
        public void ShowBannerAdvertisement(string adKey)
        {
            Game.ShowBannerAdvertisement(adKey);
        }

        /// <summary>
        /// 自动SDK登录
        /// </summary>
        public void AutoSdkLogin()
        {
            sdkLogin();
        }

        /// <summary>
        /// SDK退出
        /// </summary>
        public void logout()
        {
            Game.logout();
        }

        /// <summary>
        /// 完成注册事件
        /// </summary>
        /// <param name="param">自定义参数</param>
        public void appsflyer_EventCompleteRegistration(Dictionary<string, object> param)
        {
            Game.appsflyer_EventCompleteRegistration(param);
        }

        /// <summary>
        /// 登录成功事件
        /// </summary>
        /// <param name="param">自定义参数</param>
        public void appsflyer_EventLogin(Dictionary<string, object> param)
        {
            Game.appsflyer_EventLogin(param);
        }

        /// <summary>
        /// 角色等级提升事件
        /// </summary>
        /// <param name="param">自定义参数</param>
        public void appsflyer_EventLevelAchieved(Dictionary<string, object> param)
        {
            Game.appsflyer_EventLevelAchieved(param);
        }

        /// <summary>
        /// 成就解锁事件
        /// </summary>
        /// <param name="param">自定义参数</param>
        public void appsflyer_EventAchievementUnlocked(Dictionary<string, object> param)
        {
            Game.appsflyer_EventAchievementUnlocked(param);
        }

        /// <summary>
        /// 新手引导完成事件
        /// </summary>
        /// <param name="param">自定义参数</param>
        public void appsflyer_EventTutorialCompletion(Dictionary<string, object> param)
        {
            Game.appsflyer_EventTutorialCompletion(param);
        }

        /// <summary>
        /// 发起购买事件
        /// </summary>
        /// <param name="param">自定义参数</param>
        public void appsflyer_EventStartPurchase(Dictionary<string, object> param)
        {
            Game.appsflyer_EventStartPurchase(param);
        }

        /// <summary>
        /// 购买成功事件
        /// </summary>
        /// <param name="price">价格中不能带有逗号分隔符、货币符号或文本</param>
        /// <param name="param">自定义参数</param>
        public void appsflyer_EventPurchaseCompletion(string price, Dictionary<string, object> param)
        {
            Game.appsflyer_EventPurchaseCompletion(price, param);
        }

        /// <summary>
        /// 自定义事件
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="param">自定义参数</param>
        public void appsflyer_CustomEvent(string eventName, Dictionary<string, object> param,
            Dictionary<string, string> param2)
        {
            Game.appsflyer_CustomEvent(eventName, param);
            Game.firebase_CustomEvent(eventName, param2);
        }

        /// <summary>
        /// appsfkyer事件打点
        /// </summary>
        /// <param name="eventName"></param>
        public void appsflyer_CustomEvent(string eventName)
        {
            var t = new Dictionary<string, object>();
            t.Add(eventName, 1);

            var t2 = new Dictionary<string, string>();
            t2.Add(eventName, "1");
            appsflyer_CustomEvent(eventName, t, t2);
        }

        /// <summary>
        /// appsfkyer事件打点
        /// </summary>
        /// <param name="eventName"></param>
        /// <param name="num"></param>
        public void appsflyer_CustomEvent(string eventName, long num)
        {
            var t = new Dictionary<string, object>();
            t.Add(eventName, num);
            var t2 = new Dictionary<string, string>();
            t2.Add(eventName, num.ToString());
            appsflyer_CustomEvent(eventName, t, t2);
        }

        /// <summary>
        /// token校验
        /// </summary>
        /// <param name="success"></param>
        /// <param name="gameUid"></param>
        /// <param name="channelOid"></param>
        /// <param name="accessToken"></param>
        public void TokenVerify(bool success, string gameUid, string channelOid, string accessToken)
        {
            Game.TokenVerify(success, gameUid, channelOid, accessToken);
        }

        /// <summary>
        /// 进入服务器
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="serverName"></param>
        public void enterServer(int serverId, string serverName)
        {
            Game.enterServer(serverId, serverName);
        }

        /// <summary>
        /// 启动游戏
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="roleName"></param>
        /// <param name="roleLevel"></param>
        /// <param name="partyName"></param>
        /// <param name="balance"></param>
        /// <param name="vipLevel"></param>
        /// <param name="roleCreateTime"></param>
        public void gameStarted(string roleId, string roleName, int roleLevel, string partyName, int balance,
            int vipLevel, long roleCreateTime)
        {
            Game.gameStarted(roleId, roleName, roleLevel, partyName, balance, vipLevel, roleCreateTime);
        }
    }
}