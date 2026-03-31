// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadStatus.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadStatus
// ========================================================================

namespace GameFramework.Core
{
    public enum DownloadStatus
    {
        /// <summary>
        /// 准备下载。
        /// </summary>
        Todo = 0,

        /// <summary>
        /// 下载中。
        /// </summary>
        Doing,

        /// <summary>
        /// 下载完成。
        /// </summary>
        Done,

        /// <summary>
        /// 下载错误。
        /// </summary>
        Error
    }
}
