// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ISDKConfigInterface.cs
// Tag:         游戏配置接口层
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ISDKConfigInterface 游戏配置接口层
// ========================================================================

namespace GameFramework.SDK
{
	public interface ISDKConfigInterface
	{
		string GetDeviceId();
		string GetChannelId();
		string GetMediaChannelId();
		string GetSdkVersion();
		string GetAppKey();

		/// <summary>
		///  获取SDK环境，0：正式，1：测试
		/// </summary>
		/// <returns></returns>
		int GetMode();
		bool IsLog();
		string GetIp();
		bool IsDebugMode();
		bool IsLandscape();
		string GetAppVersionName();
		int GetAppVersionCode();
		string GetSdkVersionName();
		int GetSdkVersionCode();
		string GetChannelVersion();
		string GetAppSecret();
		string GetCmbiChannelId();
		string GetAppName();
		string GetNetworkType();
		bool IsSimulator();
		int GetSimulatorState();
	}
}