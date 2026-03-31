// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Level.cs
// Tag:         游戏日志控制器
// Time:        2025-08-26 16:00:00
// Author:      赵朝凡
// Email:       赵朝凡@cyou-inc.com
// Version:     v1.0.0
// Description: Level 游戏日志1.0.0 日志输出等级枚举类型
// ========================================================================

namespace GameFramework.Core
{
    public enum LogLevelType
    {
        ALL = 0,
        /// <summary>
        /// 调试日志。
        /// </summary>
        DEBUG,
        /// <summary>
        /// 输出信息。
        /// </summary>
        INFO,
        /// <summary>
        /// 警告日志。
        /// </summary>
        WARN,
        /// <summary>
        /// 错误日志。
        /// </summary>
        ERROR,
        /// <summary>
        /// 严重错误日志。
        /// </summary>
        FATAL,
        OFF
    }
}
