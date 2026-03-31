// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IFsmManager.cs
// Time:        2022-02-14 15:52:09
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IFsmManager 状态机管理器接口
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Core
{
    public interface IFsmManager
    {
        int Count
        {
            get;
        }

        bool HasFsm<T>() where T : class;

        bool HasFsm<T>(string name) where T : class;

        bool HasFsm(Type ownerType);
        
        bool HasFsm(Type ownerType, string name);
        
        IFsm<T> GetFsm<T>() where T : class;

        FsmBase GetFsm(Type ownerType);

        IFsm<T> GetFsm<T>(string name) where T : class;

        FsmBase GetFsm(Type ownerType, string name);

        FsmBase[] GetAllFsms();

        void GetAllFsms(List<FsmBase> results);

        IFsm<T> CreateFsm<T>(T owner, params FsmState<T>[] states) where T : class;

        IFsm<T> CreateFsm<T>(string name, T owner, params FsmState<T>[] states) where T : class;

        IFsm<T> CreateFsm<T>(T owner, List<FsmState<T>> states) where T : class;

        IFsm<T> CreateFsm<T>(string name, T owner, List<FsmState<T>> states) where T : class;

        bool DestroyFsm<T>() where T : class;

        bool DestroyFsm(Type ownerType);

        bool DestroyFsm<T>(string name) where T : class;

        bool DestroyFsm(Type ownerType, string name);

        bool DestroyFsm<T>(IFsm<T> fsm) where T : class;

        bool DestroyFsm(FsmBase fsm);
    }
}
