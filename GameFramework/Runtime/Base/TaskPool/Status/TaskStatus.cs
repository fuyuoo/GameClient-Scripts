// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    TaskStatus.cs
// Time:        2021-07-04 03:57:12
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 任务状态。
// ========================================================================

namespace GameFramework.Base
{
    public enum TaskStatus
    {
        /// <summary>
        /// 完成任务。
        /// </summary>
        Done = 0,
        /// <summary>
        /// 可恢复任务。
        /// </summary>
        CanResume,
        /// <summary>
        /// 等待任务。
        /// </summary>
        HasToWait,
        /// <summary>
        /// 未知错误。
        /// </summary>
        UnknownError,
    }
}