// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ChannelType.cs
// Time:        2021-09-24 18:34:24
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ChannelType
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// 渠道类型, 渠道名称不能随意修改。
    /// </summary>
    public enum ChannelType : ushort
    {
        /// <summary>
        /// 无效渠道。
        /// </summary>
        Invalid = 0,
        /// <summary>
        /// Window编辑器。
        /// </summary>
        UnityEditor = 1,
        /// <summary>
        /// Andorid默认渠道。
        /// </summary>
        AndroidCustom = 2,
        /// <summary>
        /// 海外Android，母包。
        /// </summary>
        AndroidHW = 3,
        /// <summary>
        /// 国内Android，母包。
        /// </summary>
        AndroidCN = 4,
        /// <summary>
        /// iOS默认渠道。
        /// </summary>
        iOSCustom = 5,
        /// <summary>
        /// 海外iOS渠道，母包。
        /// </summary>
        iOSHW = 6,
        /// <summary>
        /// 国内iOS渠道，母包。
        /// </summary>
        iOSCN = 7,
        /// <summary>
        /// Window默认渠道。
        /// </summary>
        WindowCustom = 8,
        /// <summary>
        /// Window商店。
        /// </summary>
        WindowStore = 9,
        /// <summary>
        /// MacOS默认渠道。
        /// </summary>
        MacOSCustom = 10,
        /// <summary>
        /// MacOS商店。
        /// </summary>
        MacOSStore = 11,
        /// <summary>
        /// Linux默认渠道。
        /// </summary>
        LinuxCustom = 12,
        /// <summary>
        /// Linux商店。
        /// </summary>
        LinuxStore = 13,
        /// <summary>
        /// Linux默认渠道。
        /// </summary>
        HarmonyOSCustom = 14,
        /// <summary>
        /// Linux商店。
        /// </summary>
        HarmonyOSStore = 15,
        /// <summary>
        /// WebGL默认渠道。网页H5
        /// </summary>
        WebGLCustom = 16,
        /// <summary>
        /// 微信CN小程序。 
        /// </summary>
        WebGLWeiChatCN = 17,
        /// <summary>
        /// 微信HW小程序。 
        /// </summary>
        WebGLWeiChatHW = 18,
        /// <summary>
        /// 抖音CN小程序。 
        /// </summary>
        WebGLDouYinCN = 19,
        /// <summary>
        /// 抖音HW小程序。 
        /// </summary>
        WebGLDouYinHW = 20,
        /// <summary>
        /// Facebook小程序。 
        /// </summary>
        WebGLFacebook = 21
    }
}
