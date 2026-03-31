// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKConfigInterfaceDefault.cs
// Tag:         游戏配置默认封装实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKConfigInterfaceDefault 游戏配置默认封装实现
// ========================================================================

namespace GameFramework.SDK
{
	public class SDKConfigInterfaceDefault : ISDKConfigInterface
	{
		public string GetDeviceId()
		{
			return "UnityDemo";
		}
		
		public string GetAppKey()
		{
			return "1394628137031";
		}

		public string GetChannelId()
		{
			return "4002";
		}

		public string GetMediaChannelId()
		{
			return "1234567890";
		}

		public int GetMode()
		{
			return 0;
		}

		public string GetSdkVersion()
		{
			return UnityEngine.Application.version;
		}

		public bool IsLog()
		{
			return true;
		}

		public string GetIp()
		{
			return "192.168.0.1";
		}

		public bool IsDebugMode()
		{
			return GetMode() != 0;
		}

		public bool IsLandscape()
		{
			return true;
		}

		public string GetAppVersionName()
		{
			return "1.0.0";
		}

		public int GetAppVersionCode()
		{
			return 1;
		}
		
		public string GetSdkVersionName()
		{
			return "1.0.0";
		}

		public int GetSdkVersionCode()
		{
			return 1;
		}

		public string GetChannelVersion()
		{
			return "";
		}

		public string GetAppSecret()
		{
			return "95c505cf187f44dc8c450e0b88fc1672";
		}
		
		public string GetCmbiChannelId()
		{
			return "";
		}

		public string GetAppName()
		{
			return "";
		}

		public string GetNetworkType()
		{
			return "";
		}

		public bool IsSimulator()
		{
			return false;
		}

		public int GetSimulatorState()
		{
			return 0;
		}
	}
}