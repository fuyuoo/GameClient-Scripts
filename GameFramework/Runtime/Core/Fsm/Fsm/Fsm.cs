// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Fsm.cs
// Time:        2022-02-14 16:02:19
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: Fsm 状态机继承状态机基类，实现基础接口
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;

namespace GameFramework.Core
{
    public class Fsm<T> : FsmBase, IReference, IFsm<T> where T : class
    {
        private T m_Owner;
        private readonly Dictionary<Type, FsmState<T>> m_States;
        private readonly Dictionary<string, Variable> m_Datas;
        private FsmState<T> m_CurrentState;
        private float m_CurrentStateTime;
        private bool m_IsDestroyed;
        private bool m_HasStateExiting;

        public Fsm()
        {
            m_Owner = null;
            m_States = new Dictionary<Type, FsmState<T>>();
            m_Datas = new Dictionary<string, Variable>(StringComparer.Ordinal);
            m_CurrentState = null;
            m_CurrentStateTime = 0f;
            m_IsDestroyed = true;
            m_HasStateExiting = false;
        }

        public override Type OwnerType
        {
            get
            {
                return typeof(T);
            }
        }

        public T Owner
        {
            get
            {
                return m_Owner;
            }
        }

        public override int FsmStateCount
        {
            get
            {
                return m_States.Count;
            }
        }

        public override bool IsRunning
        {
            get
            {
                return m_CurrentState != null;
            }
        }

        public override bool IsDestroyed
        {
            get
            {
                return m_IsDestroyed;
            }
        }

        public override bool HasStateExiting
        {
            get
            {
                return m_HasStateExiting;
            }
        }

        public FsmState<T> CurrentState
        {
            get
            {
                return m_CurrentState;
            }
        }

        public override string CurrentStateName
        {
            get
            {
                return m_CurrentState != null ? m_CurrentState.GetType().FullName : null;
            }
        }

        public override float CurrentStateTime
        {
            get
            {
                return m_CurrentStateTime;
            }
        }

        public static Fsm<T> Create(string name, T owner, params FsmState<T>[] states)
        {
            if (owner == null)
            {
                throw new FrameworkException("FSM owner is invalid.");
            }

            if (states == null || states.Length < 1)
            {
                throw new FrameworkException("FSM states is invalid.");
            }

            Fsm<T> fsm = ReferencePool.Acquire<Fsm<T>>();
            fsm.Name = name;
            fsm.m_Owner = owner;
            fsm.m_IsDestroyed = false;
            fsm.m_HasStateExiting = false;
            foreach (FsmState<T> state in states)
            {
                if (state == null)
                {
                    throw new FrameworkException("FSM states is invalid.");
                }

                Type stateType = state.GetType();
                if (fsm.m_States.ContainsKey(stateType))
                {
                    throw new FrameworkException(Utility.Text.Format("FSM '{0}' state '{1}' is already exist.", new TypeNamePair(typeof(T), name).ToString(), stateType));
                }

                fsm.m_States.Add(stateType, state);
                state.Init(fsm);
            }

            return fsm;
        }

        public static Fsm<T> Create(string name, T owner, List<FsmState<T>> states)
        {
            if (owner == null)
            {
                throw new FrameworkException("FSM owner is invalid.");
            }

            if (states == null || states.Count < 1)
            {
                throw new FrameworkException("FSM states is invalid.");
            }

            Fsm<T> fsm = ReferencePool.Acquire<Fsm<T>>();
            fsm.Name = name;
            fsm.m_Owner = owner;
            fsm.m_IsDestroyed = false;
            fsm.m_HasStateExiting = false;
            foreach (FsmState<T> state in states)
            {
                if (state == null)
                {
                    throw new FrameworkException("FSM states is invalid.");
                }

                Type stateType = state.GetType();
                if (fsm.m_States.ContainsKey(stateType))
                {
                    throw new FrameworkException(Utility.Text.Format("FSM '{0}' state '{1}' is already exist.", new TypeNamePair(typeof(T), name).ToString(), stateType));
                }

                fsm.m_States.Add(stateType, state);
                state.Init(fsm);
            }

            return fsm;
        }

        public void Start<TState>() where TState : FsmState<T>
        {
            if (IsRunning)
            {
                throw new FrameworkException("FSM is running, can not start again.");
            }

            FsmState<T> state = GetState<TState>();
            if (state == null)
            {
                throw new FrameworkException(Utility.Text.Format("FSM '{0}' can not start state '{1}' which is not exist.", new TypeNamePair(typeof(T), Name).ToString(), typeof(TState).FullName));
            }

            m_CurrentStateTime = 0f;
            m_CurrentState = state;
            m_CurrentState.Enter(this);
        }

        public void Start(Type stateType)
        {
            if (IsRunning)
            {
                throw new FrameworkException("FSM is running, can not start again.");
            }

            if (stateType == null)
            {
                throw new FrameworkException("State type is invalid.");
            }

            if (!typeof(FsmState<T>).IsAssignableFrom(stateType))
            {
                throw new FrameworkException(Utility.Text.Format("State type '{0}' is invalid.", stateType.FullName));
            }

            FsmState<T> state = GetState(stateType);
            if (state == null)
            {
                throw new FrameworkException(Utility.Text.Format("FSM '{0}' can not start state '{1}' which is not exist.", new TypeNamePair(typeof(T), Name).ToString(), stateType.FullName));
            }

            m_CurrentStateTime = 0f;
            m_CurrentState = state;
            m_CurrentState.Enter(this);
        }

        public bool HasState<TState>() where TState : FsmState<T>
        {
            return m_States.ContainsKey(typeof(TState));
        }

        public bool HasState(Type stateType)
        {
            if (stateType == null)
            {
                throw new FrameworkException("State type is invalid.");
            }

            if (!typeof(FsmState<T>).IsAssignableFrom(stateType))
            {
                throw new FrameworkException(Utility.Text.Format("State type '{0}' is invalid.", stateType.FullName));
            }

            return m_States.ContainsKey(stateType);
        }

        public TState GetState<TState>() where TState : FsmState<T>
        {
            FsmState<T> state = null;
            if (m_States.TryGetValue(typeof(TState), out state))
            {
                return (TState)state;
            }
            return null;
        }

        public FsmState<T> GetState(Type stateType)
        {
            if (stateType == null)
            {
                throw new FrameworkException("State type is invalid.");
            }

            if (!typeof(FsmState<T>).IsAssignableFrom(stateType))
            {
                throw new FrameworkException(Utility.Text.Format("State type '{0}' is invalid.", stateType.FullName));
            }

            FsmState<T> state = null;
            if (m_States.TryGetValue(stateType, out state))
            {
                return state;
            }

            return null;
        }

        public FsmState<T>[] GetAllStates()
        {
            int index = 0;
            FsmState<T>[] results = new FsmState<T>[m_States.Count];
            foreach (KeyValuePair<Type, FsmState<T>> state in m_States)
            {
                results[index++] = state.Value;
            }
            return results;
        }

        public bool HasData(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new FrameworkException("Data name is invalid.");
            }

            return m_Datas.ContainsKey(name);
        }

        public TData GetData<TData>(string name) where TData : Variable
        {
            return (TData)GetData(name);
        }

        public Variable GetData(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new FrameworkException("Data name is invalid.");
            }

            Variable data = null;
            if (m_Datas.TryGetValue(name, out data))
            {
                return data;
            }

            return null;
        }

        public void SetData<TData>(string name, TData data) where TData : Variable
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new FrameworkException("Data name is invalid.");
            }

            m_Datas[name] = data;
        }

        public void SetData(string name, Variable data)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new FrameworkException("Data name is invalid.");
            }

            m_Datas[name] = data;
        }

        public bool RemoveData(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new FrameworkException("Data name is invalid.");
            }

            return m_Datas.Remove(name);
        }
        
        internal void ChangeState<TState>() where TState : FsmState<T>
        {
            ChangeState(typeof(TState));
        }

        internal void ChangeState(Type stateType)
        {
            if (m_HasStateExiting)
            {
                throw new FrameworkException("FSM is exiting state, can not change state.");
            }

            if (m_CurrentState == null)
            {
                throw new FrameworkException("Current state is invalid.");
            }

            FsmState<T> state = GetState(stateType);
            if (state == null)
            {
                throw new FrameworkException(Utility.Text.Format("FSM '{0}' can not change state to '{1}' which is not exist.", new TypeNamePair(typeof(T), Name).ToString(),
                        stateType.FullName));
            }

            m_HasStateExiting = true;
            m_CurrentState.Exit(this, false);
            m_HasStateExiting = false;
            m_CurrentStateTime = 0f;
            m_CurrentState = state;
            m_CurrentState.Enter(this);
        }

        internal override void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (m_CurrentState == null)
            {
                return;
            }

            m_CurrentStateTime += elapseSeconds;
            m_CurrentState.Update(this, elapseSeconds, realElapseSeconds);
        }

        public void Clear()
        {
            if (m_CurrentState != null)
            {
                m_HasStateExiting = true;
                m_CurrentState.Exit(this, true);
                m_HasStateExiting = false;
            }

            foreach (KeyValuePair<Type, FsmState<T>> state in m_States)
            {
                state.Value.Destroy(this);
            }

            Name = null;
            m_Owner = null;
            m_States.Clear();
            m_Datas.Clear();
            m_CurrentState = null;
            m_CurrentStateTime = 0f;
            m_IsDestroyed = true;
            m_HasStateExiting = false;
        }
        
        internal override void Shutdown()
        {
            ReferencePool.Release(this);
        }
    }
}
