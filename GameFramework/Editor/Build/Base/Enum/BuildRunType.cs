// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildRunType.cs
// Time:        2022-03-13 16:24:57
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildRunType
// ========================================================================

namespace GameFrameworkEditor
{
    /// <summary>
    /// 构建执行模式。
    /// </summary>
    public enum BuildRunType
    {
        /// <summary>
        /// 无效模式。
        /// </summary>
        Invalid = 0,
        /// <summary>
        /// 界面模式。
        /// </summary>
        GUI,
        /// <summary>
        /// 命令行模式。
        /// </summary>
        CLI,
    }
}
