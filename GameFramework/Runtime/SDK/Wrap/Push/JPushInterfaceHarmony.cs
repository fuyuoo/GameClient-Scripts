// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    JPushInterfaceHarmony.cs
// Tag:         推送鸿蒙实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: JPushInterfaceHarmony 推送鸿蒙实现
// ========================================================================

#if UNITY_EDITOR && UNITY_OPENHARMONY
using System.Collections.Generic;

namespace GameFramework.SDK
{
	public class JPushInterfaceHarmony : IPushInterface
	{
		public void Init(string gameObject)
		{
			throw new System.NotImplementedException();
		}

		public void SetDebug(bool enable)
		{
			throw new System.NotImplementedException();
		}

		public string GetRegistrationId()
		{
			throw new System.NotImplementedException();
		}

		public void SetTags(int sequence, List<string> tags)
		{
			throw new System.NotImplementedException();
		}

		public void AddTags(int sequence, List<string> tags)
		{
			throw new System.NotImplementedException();
		}

		public void DeleteTags(int sequence, List<string> tags)
		{
			throw new System.NotImplementedException();
		}

		public void CleanTags(int sequence)
		{
			throw new System.NotImplementedException();
		}

		public void GetAllTags(int sequence)
		{
			throw new System.NotImplementedException();
		}

		public void CheckTagBindState(int sequence, string tag)
		{
			throw new System.NotImplementedException();
		}

		public void SetAlias(int sequence, string alias)
		{
			throw new System.NotImplementedException();
		}

		public void DeleteAlias(int sequence)
		{
			throw new System.NotImplementedException();
		}

		public void GetAlias(int sequence)
		{
			throw new System.NotImplementedException();
		}

		public List<string> FilterValidTags(List<string> jsonTags)
		{
			throw new System.NotImplementedException();
		}

		public void SetMaxGeofenceNumber(int maxNumber)
		{
			throw new System.NotImplementedException();
		}

		public void DeleteGeofence(string geofenceId)
		{
			throw new System.NotImplementedException();
		}

		public void SetMobileNumber(int sequence, string mobileNumber)
		{
			throw new System.NotImplementedException();
		}

		public void SetAuth(bool enable)
		{
			throw new System.NotImplementedException();
		}
	}
}
#endif