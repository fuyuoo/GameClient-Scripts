// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IPushInterface.cs
// Tag:         游戏推送接口
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IPushInterface 游戏推送接口
// ========================================================================

using System.Collections.Generic;

namespace GameFramework.SDK
{
	public interface IPushInterface
	{
		void Init(string gameObject);

		void SetDebug(bool enable);

		string GetRegistrationId();

		void SetTags(int sequence, List<string> tags);

		void AddTags(int sequence, List<string> tags);

		void DeleteTags(int sequence, List<string> tags);

		void CleanTags(int sequence);

		void GetAllTags(int sequence);

		void CheckTagBindState(int sequence, string tag);

		void SetAlias(int sequence, string alias);

		void DeleteAlias(int sequence);

		void GetAlias(int sequence);

		List<string> FilterValidTags(List<string> jsonTags);

		void SetMaxGeofenceNumber(int maxNumber);

		void DeleteGeofence(string geofenceId);

		void SetMobileNumber(int sequence, string mobileNumber);

		void SetAuth(bool enable);
	}
}