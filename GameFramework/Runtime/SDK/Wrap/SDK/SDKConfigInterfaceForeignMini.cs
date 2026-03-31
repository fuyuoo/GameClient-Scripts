// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKConfigInterfaceCN.cs
// Tag:         游戏配置国内封装实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKConfigInterfaceCN 游戏配置国内封装实现
// ========================================================================

#if !UNITY_EDITOR && CY_HW_SDK_MINI
using ChangYouPlatform;
using CySdk;

namespace GameFramework.SDK
{
	public class SDKConfigInterfaceForeignMini : ISDKConfigInterface
	{
		public string GetDeviceId()
		{
			return PlatformGame.config().deviceId();
		}

		public string GetChannelId()
		{
			return PlatformGame.config().channelId();
		}

		public string GetMediaChannelId()
		{
			return PlatformGame.config().getMediaChannelId();
		}

		public string getMediaChannelId()
		{
			return PlatformGame.config().getMediaChannelId();
		}

		public string GetSdkVersion()
		{
			return PlatformGame.config().sdkVersionName();
		}

		public string GetAppKey()
		{
			return PlatformGame.config().appKey();
		}

		public int GetMode()
		{
			return PlatformGame.config().mode();
		}

		public bool IsLog()
		{
			return PlatformGame.config().isLog();
		}

		public string GetIp()
		{
			return PlatformGame.config().ip();
		}

		public bool IsDebugMode()
		{
			return PlatformGame.config().isDebugMode();
		}

		public bool IsLandscape()
		{
			return PlatformGame.config().isLandscape();
		}

		public string GetAppVersionName()
		{
			return PlatformGame.config().appVersionName();
		}

		public int GetAppVersionCode()
		{
			return PlatformGame.config().appVersionCode();
		}

		public string GetSdkVersionName()
		{
			return PlatformGame.config().sdkVersionName();
		}

		public int GetSdkVersionCode()
		{
			return PlatformGame.config().sdkVersionCode();
		}

		public string GetChannelVersion()
		{
			return PlatformGame.config().channelVersion();
		}

		public string GetAppSecret()
		{
			return PlatformGame.config().appSecret();
		}

		public string GetCmbiChannelId()
		{
			return PlatformGame.config().cmbiChannelId();
		}

		public string GetAppName()
		{
			return PlatformGame.config().appName();
		}

		public string GetNetworkType()
		{
			return PlatformGame.config().networkType();
		}

		public bool IsSimulator()
		{
			return PlatformGame.config().isSimulator();
		}

		public int GetSimulatorState()
		{
			return PlatformGame.config().getSimulatorState();
		}
	}
}
#endif