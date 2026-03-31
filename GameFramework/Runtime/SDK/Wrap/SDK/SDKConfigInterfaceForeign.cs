// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKConfigInterfaceForeign.cs
// Tag:         游戏配置海外封装实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKConfigInterfaceForeign 游戏配置海外封装实现
// ========================================================================

#if !UNITY_EDITOR && CY_HW_SDK
using ChangYouPlatform;

namespace GameFramework.SDK
{
	public class SDKConfigInterfaceForeign : ISDKConfigInterface
	{
		public string GetDeviceId()
		{
			return PlatformGame.Config.GetDeviceId();
		}

		public string GetChannelId()
		{
			return PlatformGame.Config.GetChannelId();
		}

		public string GetMediaChannelId()
		{
			return PlatformGame.Config.GetMediaChannelId();
		}

		public string GetSdkVersion()
		{
			return "not impl";
		}

		public string GetAppKey()
		{
			return PlatformGame.Config.GetAppKey();
		}

		public int GetMode()
		{
			return PlatformGame.Config.GetMode();
		}

		public bool IsLog()
		{
			return PlatformGame.Config.IsLog();
		}

		public string GetIp()
		{
			return "no impl";
		}

		public bool IsDebugMode()
		{
			return PlatformGame.Config.IsDebugMode();
		}

		public bool IsLandscape()
		{
			return false;
		}

		public string GetAppVersionName()
		{
			return "Not impl";
		}

		public int GetAppVersionCode()
		{
			return 0;
		}

		public string GetSdkVersionName()
		{
			return "no impl";
		}

		public int GetSdkVersionCode()
		{
			return 0;
		}

		public string GetChannelVersion()
		{
			return "no impl";
		}

		public string GetAppSecret()
		{
			return PlatformGame.Config.Get("appSecret");
		}

		public string GetCmbiChannelId()
		{
			return PlatformGame.Config.GetMediaChannelId();
		}

		public string GetAppName()
		{
			return PlatformGame.Config.GetAppKey();
		}

		public string GetNetworkType()
		{
			return "no impl";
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
#endif