// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformType.cs
// Time:        2022-03-09 21:37:38
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformType
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// 设备平台类型
    /// </summary>
    public enum PlatformType
    {
        /// <summary>
        /// 无效的。
        /// </summary>
        Invalid = 0,

        /// <summary>
        /// 苹果。
        /// </summary>
        iOS = 1,

        /// <summary>
        /// 安卓。
        /// </summary>
        Android = 2,

        /// <summary>
        /// 苹果PC
        /// </summary>
        MacOS = 3,

        /// <summary>
        /// WindowPC
        /// </summary>
        Window = 4,
        
        /// <summary>
        /// 鸿蒙平台。
        /// </summary>
        HarmonyOS = 5,
        
        /// <summary>
        /// Web平台。
        /// </summary>
        WebGL = 6,
        
        /// <summary>
        /// Linux平台。
        /// </summary>
        Linux = 7,
    }
}
