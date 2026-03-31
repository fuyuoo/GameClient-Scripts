// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildResultStatus.cs
// Time:        2023-04-24 17:18:09
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildResultStatus
// ========================================================================

namespace GameFrameworkEditor
{
    public enum BuildResultStatus
    {
        /// <summary>
        ///   <para>Indicates that the outcome of the build is in an unknown state.</para>
        /// </summary>
        Unknown,
        /// <summary>
        ///   <para>Indicates that the build completed successfully.</para>
        /// </summary>
        Succeeded,
        /// <summary>
        ///   <para>Indicates that the build failed.</para>
        /// </summary>
        Failed,
        /// <summary>
        ///   <para>Indicates that the build was cancelled by the user.</para>
        /// </summary>
        Cancelled,
    }
}
