// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FsmState.cs
// Time:        2022-02-14 16:06:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: FsmState
// ========================================================================

using System;
using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public abstract class FsmState<T> where T : class
    {
        public FsmState()
        {
        }

        internal void Init(IFsm<T> fsm)
        {
            OnInit(fsm);
        }

        internal void Enter(IFsm<T> fsm)
        {
            OnEnter(fsm);
        }

        internal void Update(IFsm<T> fsm, float elapseSeconds, float realElapseSeconds)
        {
            OnUpdate(fsm, elapseSeconds, realElapseSeconds);
        }

        internal void Exit(IFsm<T> fsm, bool isShutdown)
        {
            OnExit(fsm, isShutdown);
        }

        internal void Destroy(IFsm<T> fsm)
        {
            OnDestroy(fsm);
        }

        protected virtual void OnInit(IFsm<T> fsm) { }

        protected virtual void OnEnter(IFsm<T> fsm) { }

        protected virtual void OnUpdate(IFsm<T> fsm, float elapseSeconds, float realElapseSeconds) { }

        protected virtual void OnExit(IFsm<T> fsm, bool isShutdown) { }

        protected virtual void OnDestroy(IFsm<T> fsm) { }

        protected void ChangeState<TState>(IFsm<T> fsm) where TState : FsmState<T>
        {
            Fsm<T> fsmImplement = (Fsm<T>) fsm;
            if (fsmImplement == null)
            {
                throw new FrameworkException("FSM is invalid.");
            }

            fsmImplement.ChangeState<TState>();
        }

        protected void ChangeState(IFsm<T> fsm, Type stateType)
        {
            Fsm<T> fsmImplement = (Fsm<T>) fsm;
            if (fsmImplement == null)
            {
                throw new FrameworkException("FSM is invalid.");
            }

            if (stateType == null)
            {
                throw new FrameworkException("State type is invalid.");
            }

            if (!typeof(FsmState<T>).IsAssignableFrom(stateType))
            {
                throw new FrameworkException(Utility.Text.Format("State type '{0}' is invalid.", stateType.FullName));
            }

            fsmImplement.ChangeState(stateType);
        }
    }
}
