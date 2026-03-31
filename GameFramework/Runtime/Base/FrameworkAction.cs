// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IEventManager.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IEventManager
// ========================================================================

namespace GameFramework.Base
{
    public delegate void FrameworkAction();

    public delegate void FrameworkAction<in T>(T obj);

    public delegate void FrameworkAction<in T1, in T2>(T1 arg1, T2 arg2);

    public delegate void FrameworkAction<in T1, in T2, in T3>(T1 arg1, T2 arg2, T3 arg3);

    public delegate void FrameworkAction<in T1, in T2, in T3, in T4>(T1 arg1, T2 arg2, T3 arg3, T4 arg4);

    public delegate void FrameworkAction<in T1, in T2, in T3, in T4, in T5>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
}
