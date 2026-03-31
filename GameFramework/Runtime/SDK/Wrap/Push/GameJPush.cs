// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameJPush.cs
// Tag:         游戏推送
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameJPush 游戏推送
// ========================================================================

namespace GameFramework.SDK
{
    public static class GameJPush
    {
        private static IPushInterface s_GameInterface;

        private static void InitializePlatformInterface()
        {
#if !UNITY_EDITOR && !CY_NO_SDK && UNITY_ANDROID
            s_GameInterface = new JPushInterfaceAndroid();
#elif !UNITY_EDITOR && !CY_NO_SDK && UNITY_IOS
            s_GameInterface = new JPushInterfaceiOS();
#else
            s_GameInterface = new PushInterfaceDefault();
#endif
        }

        public static IPushInterface Game()
        {
            if (s_GameInterface == null)
            {
                InitializePlatformInterface();
            }

            return s_GameInterface;
        }
    }
}