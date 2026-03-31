// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameShare.cs
// Tag:         游戏分享
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameShare 游戏分享
// ========================================================================

namespace GameFramework.SDK
{
    public static class GameShare
    {
        private static IShareInterface s_GameInterface;

        public static IShareInterface Game()
        {
            return s_GameInterface ??= CreateShareInterface();
        }

        private static IShareInterface CreateShareInterface()
        {
#if !UNITY_EDITOR && CY_CN_SDK
            return new ShareInterfaceCN();
#elif !UNITY_EDITOR && CY_HW_SDK
            return new ShareInterfaceForeign();
#elif !UNITY_EDITOR && CY_CN_SDK_MINI
            return new ShareInterfaceCNMini();
#elif !UNITY_EDITOR && CY_HW_SDK_MINI
            return new ShareInterfaceForeignMini();
#else
            return new ShareInterfaceDefault();
#endif
        }
    }
}