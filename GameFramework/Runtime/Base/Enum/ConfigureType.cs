// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ConfigureType.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ConfigureType
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// 构建版本类型。
    /// </summary>
    public enum ConfigureType
    {
        /// <summary>
        /// 无效类型。
        /// </summary>
        Invalid = 0,

        /// <summary>
        /// 开发类型。
        /// </summary>
        Development = 1,

        /// <summary>
        /// 开发测试类型。
        /// </summary>
        DevelopmentTest = 2,

        /// <summary>
        /// 发布类型。
        /// </summary>
        Distribution = 3,

        /// <summary>
        /// 发布测试类型。
        /// </summary>
        DistributionTest = 4,
    }
}