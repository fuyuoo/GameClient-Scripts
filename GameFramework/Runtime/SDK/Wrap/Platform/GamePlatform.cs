// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GamePlatform.cs
// Tag:         游戏平台
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GamePlatform 游戏平台
// ========================================================================

namespace GameFramework.SDK
{
	public static class GamePlatform
	{
		private static IPlatformInterface s_GameInterface;

		public static IPlatformInterface Game()
		{
			if (s_GameInterface == null)
			{
#if !UNITY_EDITOR && UNITY_ANDROID
				s_GameInterface = new PlatformInterfaceAndroid();
#elif !UNITY_EDITOR && UNITY_IOS
				s_GameInterface = new PlatformInterfaceiOS();
#elif !UNITY_EDITOR && UNITY_OPENHARMONY
				s_GameInterface = new PlatformInterfaceHarmony();
#else
				s_GameInterface = new PlatformInterfaceDefault();
#endif
			}
			return s_GameInterface;
		}
	}
}