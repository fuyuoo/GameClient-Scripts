// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    JPushInterfaceiOS.cs
// Tag:         推送苹果实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: JPushInterfaceiOS 推送苹果实现
// ========================================================================

#if !UNITY_EDITOR && UNITY_IOS
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GameFramework.SDK
{
	/// <summary>
	/// 部分JPush接口未封装，项目根据需求自行封装。
	/// </summary>
	public class JPushInterfaceiOS : IPushInterface
	{
		[DllImport("__Internal")]
        private static extern void _initJpush(string gameObject);

        [DllImport("__Internal")]
        private static extern void _setDebugJpush(bool enable);

        [DllImport("__Internal")]
        private static extern void _setAuth(bool enable);

        [DllImport("__Internal")]
        private static extern string _getRegistrationIdJpush();

        [DllImport("__Internal")]
        private static extern void _setTagsJpush(int sequence, string tags);

        [DllImport("__Internal")]
        private static extern void _addTagsJpush(int sequence, string tags);

        [DllImport("__Internal")]
        private static extern void _deleteTagsJpush(int sequence, string tags);

        [DllImport("__Internal")]
        private static extern void _cleanTagsJpush(int sequence);

        [DllImport("__Internal")]
        private static extern void _getAllTagsJpush(int sequence);

        [DllImport("__Internal")]
        private static extern void _checkTagBindStateJpush(int sequence, string tag);

        [DllImport("__Internal")]
        private static extern string _filterValidTagsJpush(string tags);

        [DllImport("__Internal")]
        private static extern void _setAliasJpush(int sequence, string alias);

        [DllImport("__Internal")]
        private static extern void _deleteAliasJpush(int sequence);

        [DllImport("__Internal")]
        private static extern void _getAliasJpush(int sequence);

        [DllImport("__Internal")]
        private static extern void _setBadgeJpush(int badge);

        [DllImport("__Internal")]
        private static extern void _resetBadgeJpush();

        [DllImport("__Internal")]
        private static extern void _setApplicationIconBadgeNumberJpush(int badge);

        [DllImport("__Internal")]
        private static extern int _getApplicationIconBadgeNumberJpush();

        [DllImport("__Internal")]
        private static extern void _startLogPageViewJpush(string pageName);

        [DllImport("__Internal")]
        private static extern void _stopLogPageViewJpush(string pageName);

        [DllImport("__Internal")]
        private static extern void _beginLogPageViewJpush(string pageName, int duration);

        [DllImport("__Internal")]
        public static extern void _setLocalNotificationJpush(int delay, int badge, string alertBodyAndIdKey);

        [DllImport("__Internal")]
        public static extern void _sendLocalNotificationJpush(string localParams);
        
        [DllImport("__Internal")]
        public static extern void _deleteLocalNotificationWithIdentifierKeyJpush(string idKey);

        [DllImport("__Internal")]
        public static extern void _clearAllLocalNotificationsJpush();

        /// <summary>
        /// 设置最大地理围栏监听个数,类型要求为NSInteger 类型, 默认值为10, iOS系统要求最大不能超过20个，否则会报错。
        /// </summary>
        /// <param name="count"></param>
        [DllImport("__Internal")]
        public static extern void _setGeofenecMaxCountJpush(int count);

        /// <summary>
        /// 删除地理围栏
        /// </summary>
        /// <param name="geofenceId">地理围栏ID</param>
        [DllImport("__Internal")]
        public static extern void _removeGeofenceWithIdentifierJpush(string geofenceId);


        //功能说明
        //API 用于统计用户应用崩溃日志
        //调用说明
        //如果需要统计 Log 信息，调用该接口。当你需要自己收集错误信息时，切记不要调用该接口。
        [DllImport("__Internal")]
        public static extern void _crashLogONJpush();

        //   功能说明

        //用于短信补充功能。设置手机号码后，可实现“推送不到短信到”的通知方式，提高推送达到率。
        //参数说明
        //mobileNumber 手机号码。只能以 “+” 或者数字开头，后面的内容只能包含 “-” 和数字，并且长度不能超过 20。如果传 nil 或空串则为解除号码绑定操作
        //completion 响应回调。成功则 error 为空，失败则 error 带有错误码及错误信息，具体错误码详见错误码定义
        //调用说明
        //此接口调用频率有限制，10s 之内最多 3 次。建议在登录成功以后，再调用此接口。结果信息通过 completion 异步返回，也可将completion 设置为 nil 不处理结果信息。
        [DllImport("__Internal")]
        public static extern void _setMobileNumberJpush(int sequence,string mobileNumber);

        [DllImport("__Internal")]
        public static extern void _setLatitudeJpush(double latitude, double longitude);

        /// <summary>
        ///  移除通知中心显示推送和待推送请求，
        /// </summary>
        /// <param name="idKey">要移除的id列表，null 移除所有</param>
        /// <param name="delivered">ture 显示的通知，false 还没有显示的通知，iOS10以下无效</param>
        [DllImport("__Internal")]
        public static extern void _removeNotificationJpush(string idKey, bool delivered);

        [DllImport("__Internal")]
        public static extern void _removeNotificationAllJpush();

        /// <summary>
        ///  查找通知中心显示推送和待推送请求，
        /// </summary>
        /// <param name="idKey">要查找的id列表，null 查找所有</param>
        /// <param name="delivered">ture 显示的通知，false 还没有显示的通知，iOS10以下无效</param>
        //[DllImport("__Internal")]
        //public static extern void _findNotification(string idKey, bool delivered);
		
		
		public void Init(string gameObject)
		{
			_initJpush(gameObject);
		}

		public void SetDebug(bool enable)
		{
			_setDebugJpush(enable);
		}

		public string GetRegistrationId()
		{
			return _getRegistrationIdJpush();
		}

		public void SetTags(int sequence, List<string> tags)
		{
			string tagsJsonStr = GameFramework.Logic.Utility.Json.ToJson(tags);
			_setTagsJpush(sequence, tagsJsonStr);
		}

		public void AddTags(int sequence, List<string> tags)
		{
			string tagsJsonStr = GameFramework.Logic.Utility.Json.ToJson(tags);
			_addTagsJpush(sequence, tagsJsonStr);
		}

		public void DeleteTags(int sequence, List<string> tags)
		{
			string tagsJsonStr = GameFramework.Logic.Utility.Json.ToJson(tags);
			_deleteTagsJpush(sequence, tagsJsonStr);
		}

		public void CleanTags(int sequence)
		{
			_cleanTagsJpush(sequence);
		}

		public void GetAllTags(int sequence)
		{
			_getAllTagsJpush(sequence);
		}

		public void CheckTagBindState(int sequence, string tag)
		{
			_checkTagBindStateJpush(sequence, tag);
		}

		public void SetAlias(int sequence, string alias)
		{
			_setAliasJpush(sequence, alias);
		}

		public void DeleteAlias(int sequence)
		{
			_deleteAliasJpush(sequence);
		}

		public void GetAlias(int sequence)
		{
			_getAliasJpush(sequence);
		}

		public List<string> FilterValidTags(List<string> jsonTags)
		{
			string tagsJsonStr = GameFramework.Logic.Utility.Json.ToJson(jsonTags);
			string reJson =  _filterValidTagsJpush(tagsJsonStr);
		    if (string.IsNullOrEmpty(reJson))
		    {
		        return new List<string>();
		    }
			string[] reStringArray = GameFramework.Logic.Utility.Json.ToObjectArray<string>(reJson);
			if (null == reStringArray)
			{
				return new List<string>();
			}
			return new List<string>(reStringArray);
		}

		public void SetMaxGeofenceNumber(int maxNumber)
		{
			_setGeofenecMaxCountJpush(maxNumber);
		}

		public void DeleteGeofence(string geofenceId)
		{
			_removeGeofenceWithIdentifierJpush(geofenceId);
		}

		public void SetMobileNumber(int sequence, string mobileNumber)
		{
			_setMobileNumberJpush(sequence, mobileNumber);
		}

		public void SetAuth(bool enable)
		{
			_setAuth(enable);
		}
	}
}
#endif