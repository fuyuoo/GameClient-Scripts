// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKResultCodeWarp.cs
// Tag:         sdk返回嗎
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKResultCodeWarp sdk返回嗎, 特别留意与sdk内部的ResultCode保持一致
// ========================================================================

namespace GameFramework.SDK
{
	public static class SDKResultCodeWarp
	{
		/// <summary>
        /// 注销
        /// </summary>
        public const int LOGOUT = 200;

        /// <summary>
        /// 防沉迷未成年开放时间结束
        /// </summary>
        public const int CERTIFICATE_OPEN_TIME_END = 1403;
        
        /// <summary>
        /// 初始化成功
        /// </summary>
        public const int INIT_SUCCESS = 400;
        /// <summary>
        /// 初始化失败
        /// </summary>
        public const int INIT_FAILED = 401;
        /// <summary>
        /// 登录成功
        /// </summary>
        public const int LOGIN_SUCCESS = 300;
        /// <summary>
        /// 登录失败
        /// </summary>
        public const int LOGIN_FAILED = 301;

        /// <summary>
        /// 切换账号成功
        /// </summary>
        public const int SWITCH_ACCOUNT_SUCCESS = 600;

        /// <summary>
        /// 切换账号失败
        /// </summary>
        public const int SWITCH_ACCOUNT_FAILED = 601;

        /// <summary>
        /// 绑定账号成功
        /// </summary>
        public const int BIND_ACCOUNT_SUCCESS = 3010;
        /// <summary>
        /// 绑定账号失败
        /// </summary>
        public const int BIND_ACCOUNT_FAILED = 3011;
        /// <summary>
        /// 获取绑定信息成功
        /// </summary>
        public const int BIND_INFO_SUCCESS = 3020;
        /// <summary>
        /// 获取绑定信息失败
        /// </summary>
        public const int BIND_INFO_FAILED = 3021;
        /// <summary>
        /// 支付成功
        /// </summary>
        public const int PAY_SUCCESS = 100;
        /// <summary>
        /// 支付失败
        /// </summary>
        public const int PAY_FAILED = 101;
        /// <summary>
        /// 补单成功
        /// </summary>
        public const int PAY_PATCH_SUCCESS = 1010;
        /// <summary>
        /// 补单失败
        /// </summary>
        public const int PAY_PATCH_FAILED = 1011;
        /// <summary>
        /// 获取商品列表成功
        /// </summary>
        public const int GOODS_SUCCESS = 800;
        /// <summary>
        /// 获取商品列表失败
        /// </summary>
        public const int GOODS_FAILED = 801;
        /// <summary>
        /// 获取谷歌/苹果商品成功
        /// </summary>
        public const int LOCAL_GOODS_SUCCESS = 8010;
        /// <summary>
        /// 获取谷歌/苹果商品失败
        /// </summary>
        public const int LOCAL_GOODS_FAILED = 8011;
        /// <summary>
        /// AIHelp 检查网络成功
        /// </summary>
        public const int AIHELP_NETWORK_SUCCESS = 9000;
        /// <summary>
        /// AIHelp 检查网络失败
        /// </summary>
        public const int AIHELP_NETWORK_FAILED = 9001;
        /// <summary>
        /// 全部授权成功
        /// </summary>
        public const int PERMISSION_SUCCESS = 1201;
        /// <summary>
        /// 部分授权成功
        /// </summary>
        public const int PERMISSION_SUCCESS_PART = 1202;
        /// <summary>
        /// 授权失败
        /// </summary>
        public const int PERMISSION_FAILED = 1203;
        /// <summary>
        /// 永久拒绝授权
        /// </summary>
        public const int PERMISSION_FAILED_ISFOREVER = 1204;
        /// <summary>
        /// 取消设置授权
        /// </summary>
        public const int PERMISSION_FAILED_CANCEL = 1205;

        /// <summary>
        /// facebook邀请成功
        /// </summary>
        public const int FACEBOOK_INVITE_SUCCESS = 13101;

        /// <summary>
        /// facebook邀请失败
        /// </summary>
        public const int FACEBOOK_INVITE_FAILED = 13102;

        /// <summary>
        /// facebook分享成功
        /// </summary>
        public const int FACEBOOK_SHARE_SUCCESS = 13201;

        /// <summary>
        /// facebook分享失败
        /// </summary>
        public const int FACEBOOK_SHARE_FAILED = 13202;

        /// <summary>
        /// 获取facebook好友成功
        /// </summary>
        public const int FACEBOOK_FRIENDS_SUCCESS = 13301;

        /// <summary>
        /// 获取facebook好友失败
        /// </summary>
        public const int FACEBOOK_FRIENDS_FAILED = 13302;
        
        /// <summary>
        /// twitter分享成功
        /// </summary>
        public const int TWITTER_SHARE_SUCCESS = 13401;

        /// <summary>
        /// twitter分享失败
        /// </summary>
        public const int TWITTER_SHARE_FAILED = 13402;

        /// <summary>
        /// twitter分享取消
        /// </summary>
        public const int TWITTER_SHARE_CANCEL = 13403;

        /// <summary>
        /// 获取网关成功
        /// </summary>
        public const int HOST_SUCCESS = 1101;

        /// <summary>
        /// 获取网关失败
        /// </summary>
        public const int HOST_FAILED = 1102;

        /// <summary>
        /// 收到Google广告回调
        /// </summary>
        public const int GOOGLE_AD_RESULT = 10001;

        /// <summary>
        /// Google广告回调异常
        /// </summary>
        public const int GOOGLE_AD_FAILED = 10002;

        /// <summary>
        /// Google广告二级码，在收到Google广告回调后再判断
        /// </summary>
        public class Google_ADStatus
        {
            /// <summary>
            /// 广告加载成功
            /// </summary>
            public const int CODE_AD_LOAD_SUCCESS = 100;
            /// <summary>
            /// 广告加载失败
            /// </summary>
            public const int CODE_AD_LOAD_ERROR = 110;
            /// <summary>
            /// 广告呼出
            /// </summary>
            public const int CODE_AD_IMPRESS = 120;
            /// <summary>
            /// 广告展示成功
            /// </summary>
            public const int CODE_AD_SHOWED = 130;
            /// <summary>
            /// 广告展示失败
            /// </summary>
            public const int CODE_AD_SHOW_FAILD = 140;
            /// <summary>
            /// 广告关闭
            /// </summary>
            public const int CODE_AD_DISMISS = 150;
            /// <summary>
            /// 广告点击
            /// </summary>
            public const int CODE_AD_CLICK = 160;
            /// <summary>
            /// 获得广告奖励
            /// </summary>
            public const int CODE_AD_EARNREWARD = 170;

            /// <summary>
            /// 广告展示收入
            /// </summary>
            public const int CODE_AD_IMPRESS_PAID = 180;
                
            /// <summary>
            /// 广告页面将要展示，仅iOS包含此状态
            /// </summary>
            public const int CODE_AD_WILL_SHOW = 131;

            /// <summary>
            /// 广告页面将要关闭，仅iOS包含此状态
            /// </summary>
            public const int CODE_AD_WILL_DISMISS = 151;

        }

        /// <summary>
        /// 获取Firebase Token成功
        /// </summary>
        public const int FIREBASE_TOKEN_SUCCESS = 14101;

        /// <summary>
        /// 获取Firebase Token失败
        /// </summary>
        public const int FIREBASE_TOKEN_FAILED = 14402;

        /// <summary>
        /// 应用内接收到Firebase通知
        /// </summary>
        public const int FIREBASE_MESSAGE_RECEIVED = 14106;

        /// <summary>
        /// 获取Facebook邀请数据成功
        /// </summary>
        /// 仅Android客户端支持
        /// <returns>
        /// 回调格式
        /// {
        ///	"state_code": 13103,
        ///	"message": "获取Facebook邀请数据成功",
        ///	"data": 
        ///		[
        ///         {
        ///             "requestId":"636734441976154",
        ///             "data":"23388",
        ///             "from_id":"329263247860087",
        ///             "from_name":"赵越",
        ///             "to_id":"339173583560862",
        ///             "to_name":"Zhao Yue",
        ///             "created_time":"2023-10-09T07:24:12+0000"
        ///         }
        ///     ]
        /// }
        public const int FB_GETREQUESTDATA_SUCCESS = 13103;

        /// <summary>
        /// 获取Facebook邀请数据失败
        /// </summary>
        /// 仅Android客户端支持
        /// <returns>
        /// 回调格式
        /// {
        ///   "state_code": 13104,
        ///   "message": "获取Facebook邀请数据失败",
        ///   "data": {
        ///     "title": "notification title",
        ///     "msg": "notification message"
        ///   }
        /// }
        public const int FB_GETREQUESTDATA_FAILED = 13104;
	}
}