// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PushInterfaceDefault.cs
// Tag:         推送接口默认实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PushInterfaceDefault 推送接口默认实现
// ========================================================================

using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.SDK
{
	public class PushInterfaceDefault : IPushInterface
	{
		public void Init(string gameObject)
		{
			Debug.Log("Init");
		}

		public void SetDebug(bool enable)
		{
			Debug.Log("SetDebug");
		}

		public string GetRegistrationId()
		{
			return "";
		}

		public void SetTags(int sequence, List<string> tags)
		{
			Debug.Log("SetTags");
		}

		public void AddTags(int sequence, List<string> tags)
		{
			Debug.Log("AddTags");
		}

		public void DeleteTags(int sequence, List<string> tags)
		{
			Debug.Log("DeleteTags");
		}

		public void CleanTags(int sequence)
		{
			Debug.Log("CleanTags");
		}

		public void GetAllTags(int sequence)
		{
			Debug.Log("GetAllTags");
		}

		public void CheckTagBindState(int sequence, string tag)
		{
			Debug.Log("CheckTagBindState");
		}

		public void SetAlias(int sequence, string alias)
		{
			Debug.Log("SetAlias");
		}

		public void DeleteAlias(int sequence)
		{
			Debug.Log("DeleteAlias");
		}

		public void GetAlias(int sequence)
		{
			Debug.Log("GetAlias");
		}

		public List<string> FilterValidTags(List<string> jsonTags)
		{
			return new List<string>();
		}

		public void SetMaxGeofenceNumber(int maxNumber)
		{
			Debug.Log("SetMaxGeofenceNumber");
		}

		public void DeleteGeofence(string geofenceId)
		{
			Debug.Log("DeleteGeofence");
		}

		public void SetMobileNumber(int sequence, string mobileNumber)
		{
			Debug.Log("SetMobileNumber");
		}

		public void SetAuth(bool enable)
		{
			Debug.Log("SetAuth");
		}
	}
}