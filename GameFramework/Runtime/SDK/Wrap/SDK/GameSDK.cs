// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameSDK.cs
// Tag:         游戏sdk
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameSDK 游戏sdk
// ========================================================================

using System;

namespace GameFramework.SDK
{
	public static class GameSDK
	{
		private static ISDKGameInterface s_GameInterface;
		private static ISDKConfigInterface s_ConfigInterface;
		
		public static ISDKGameInterface Game()
		{
			if (s_GameInterface == null)
			{
#if !UNITY_EDITOR && CY_CN_SDK
				s_GameInterface = new SDKGameInterfaceCN();
#elif !UNITY_EDITOR && CY_HW_SDK
				s_GameInterface = new SDKGameInterfaceForeign();
#elif !UNITY_EDITOR && CY_CN_SDK_MINI
				s_GameInterface = new SDKGameInterfaceCNMini();
#elif !UNITY_EDITOR && CY_HW_SDK_MINI
				s_GameInterface = new SDKGameInterfaceForeignMini();
#else
				s_GameInterface = new SDKGameInterfaceDefault();
#endif
			}
			return s_GameInterface;
		}
		
		public static ISDKConfigInterface Config()
		{
			if (s_ConfigInterface == null)
			{
#if !UNITY_EDITOR && CY_CN_SDK
				s_ConfigInterface = new SDKConfigInterfaceCN();
#elif !UNITY_EDITOR && CY_HW_SDK
				s_ConfigInterface = new SDKConfigInterfaceForeign();
#elif !UNITY_EDITOR && CY_CN_SDK_MINI
				s_ConfigInterface = new SDKConfigInterfaceCNMini();
#elif !UNITY_EDITOR && CY_HW_SDK_MINI
				s_ConfigInterface = new SDKConfigInterfaceForeignMini();
#else
				s_ConfigInterface = new SDKConfigInterfaceDefault();
#endif
			}
			return s_ConfigInterface;
		}
	}
}