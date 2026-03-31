// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    JPushInterfaceAndroid.cs
// Tag:         推送android实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: JPushInterfaceAndroid 推送android实现
// ========================================================================

#if !UNITY_EDITOR && UNITY_ANDROID
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.SDK
{
	/// <summary>
	/// 部分JPush接口未封装，项目根据需求自行封装。
	/// </summary>
	public class JPushInterfaceAndroid : IPushInterface
	{
		private static AndroidJavaObject s_Plugin;

		private static int s_notificationDefaults = -1;
		private static int s_notificationFlags = 16;

		private static readonly int DEFAULT_ALL = -1;
		private static readonly int DEFAULT_SOUND = 1;
		private static readonly int DEFAULT_VIBRATE = 2;
		private static readonly int DEFAULT_LIGHTS = 4;

		private static readonly int FLAG_SHOW_LIGHTS = 1;
		private static readonly int FLAG_ONGOING_EVENT = 2;
		private static readonly int FLAG_INSISTENT = 4;
		private static readonly int FLAG_ONLY_ALERT_ONCE = 8;
		private static readonly int FLAG_AUTO_CANCEL = 16;
		private static readonly int FLAG_NO_CLEAR = 32;
		private static readonly int FLAG_FOREGROUND_SERVICE = 64;

		static JPushInterfaceAndroid()
		{
			using (AndroidJavaClass jpushClass = new AndroidJavaClass("cn.jiguang.unity.push.JPushBridge"))
			{
				s_Plugin = jpushClass.CallStatic<AndroidJavaObject>("getInstance");
			}
		}
		
		public void Init(string gameObject)
		{
			s_Plugin.Call("initPush", gameObject);
		}

		public void SetDebug(bool enable)
		{
			s_Plugin.Call("setDebug", enable);
		}

		public string GetRegistrationId()
		{
			return s_Plugin.Call<string>("getRegistrationId");
		}

		public void SetTags(int sequence, List<string> tags)
		{
			string tagsJsonStr = GameFramework.Base.Utility.Json.ToJson(tags);
            s_Plugin.Call("setTags", sequence, tagsJsonStr);
		}

		public void AddTags(int sequence, List<string> tags)
		{
			string tagsJsonStr = GameFramework.Base.Utility.Json.ToJson(tags);
            s_Plugin.Call("addTags", sequence, tagsJsonStr);
		}

		public void DeleteTags(int sequence, List<string> tags)
		{
			string tagsJsonStr = GameFramework.Base.Utility.Json.ToJson(tags);
            s_Plugin.Call("deleteTags", sequence, tagsJsonStr);
		}

		public void CleanTags(int sequence)
		{
			s_Plugin.Call("cleanTags", sequence);
		}

		public void GetAllTags(int sequence)
		{
			s_Plugin.Call("getAllTags", sequence);
		}

		public void CheckTagBindState(int sequence, string tag)
		{
			s_Plugin.Call("checkTagBindState", sequence, tag);
		}

		public void SetAlias(int sequence, string alias)
		{
			s_Plugin.Call("setAlias", sequence, alias);
		}

		public void DeleteAlias(int sequence)
		{
			s_Plugin.Call("deleteAlias", sequence);
		}

		public void GetAlias(int sequence)
		{
			s_Plugin.Call("getAlias", sequence);
		}

		public List<string> FilterValidTags(List<string> jsonTags)
		{
			string tagsJsonStr = GameFramework.Base.Utility.Json.ToJson(jsonTags);
			string reJson = s_Plugin.Call<string>("filterValidTags", tagsJsonStr);
			string[] reStringArray = GameFramework.Base.Utility.Json.ToObjectArray<string>(reJson);
			if (null == reStringArray)
			{
				return new List<string>();
			}
			List<string> reList = new List<string>();
			foreach (string item in reStringArray)
			{
			    reList.Add(item);
			}
			return reList;
		}

		public void SetMaxGeofenceNumber(int maxNumber)
		{
			s_Plugin.Call("setMaxGeofenceNumber", maxNumber);
		}

		public void DeleteGeofence(string geofenceId)
		{
			s_Plugin.Call("deleteGeofence", geofenceId);
		}

		public void SetMobileNumber(int sequence, string mobileNumber)
		{
			s_Plugin.Call("setMobileNumber", sequence, mobileNumber);
		}

		public void SetAuth(bool enable)
		{
			s_Plugin.Call("setAuth", enable);
		}
	}
}
#endif