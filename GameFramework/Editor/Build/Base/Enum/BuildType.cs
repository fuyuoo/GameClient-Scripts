// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildType.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildType
// ========================================================================

namespace GameFrameworkEditor
{
    /// <summary>
    /// 构建版本类型。
    /// </summary>
    public enum BuildType
    {
        /// <summary>
        /// 无效类型。
        /// </summary>
        Invalid = 0,

        /// <summary>
        /// 应用。
        /// </summary>
        App = 1,

        /// <summary>
        /// 资源。
        /// </summary>
        Res = 2,
    }
}