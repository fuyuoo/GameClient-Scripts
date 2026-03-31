// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IFsm.cs
// Time:        2022-02-14 16:03:30
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IFsm 状态机接口
// ========================================================================

using System;
using GameFramework.Base;

namespace GameFramework.Core
{
    public interface IFsm<T> where T : class
    {
        string Name
        {
            get;
        }
        
        string FullName
        {
            get;
        }

        T Owner
        {
            get;
        }

        int FsmStateCount
        {
            get;
        }

        bool IsRunning
        {
            get;
        }

        bool IsDestroyed
        {
            get;
        }

        bool HasStateExiting
        {
            get;
        }

        FsmState<T> CurrentState
        {
            get;
        }

        float CurrentStateTime
        {
            get;
        }

        void Start<TState>() where TState : FsmState<T>;

        void Start(Type stateType);

        bool HasState<TState>() where TState : FsmState<T>;

        bool HasState(Type stateType);

        TState GetState<TState>() where TState : FsmState<T>;

        FsmState<T> GetState(Type stateType);

        FsmState<T>[] GetAllStates();

        bool HasData(string name);

        TData GetData<TData>(string name) where TData : Variable;

        Variable GetData(string name);

        void SetData<TData>(string name, TData data) where TData : Variable;

        void SetData(string name, Variable data);

        bool RemoveData(string name);
    }
}
