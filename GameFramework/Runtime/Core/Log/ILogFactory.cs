// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ILogFactory.cs
// Tag:         游戏日志控制器
// Time:        2025-08-26 16:00:00
// Author:      赵朝凡
// Email:       赵朝凡@cyou-inc.com
// Version:     v1.0.0
// Description: ILogFactory 游戏日志1.0.0 日志输出工厂接口方法
// ========================================================================

using System;

namespace GameFramework.Core
{
    public interface ILogFactory
    {
        ILog GetLogger<T>();

        ILog GetLogger(Type type);

        ILog GetLogger(string name);
    }
}
