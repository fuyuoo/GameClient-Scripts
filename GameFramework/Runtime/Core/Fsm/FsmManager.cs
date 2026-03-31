// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FsmManager.cs
// Time:        2022-02-14 15:27:12
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: FsmManager 状态机管理器
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;

namespace GameFramework.Core
{
    public class FsmManager : FrameworkManagerBase<FsmManager>, IFsmManager
    {
        private readonly Dictionary<TypeNamePair, FsmBase> m_Fsms;
        private readonly List<FsmBase> m_TempFsms;

        /// <summary>
        /// 初始化有限状态机管理器的新实例。
        /// </summary>
        public FsmManager()
        {
            m_Fsms = new Dictionary<TypeNamePair, FsmBase>();
            m_TempFsms = new List<FsmBase>();
        }

        /// <summary>
        /// 获取游戏框架模块优先级。
        /// </summary>
        /// <remarks>优先级较高的模块会优先轮询，并且关闭操作会后进行。</remarks>
        public override int Priority
        {
            get
            {
                return 60;
            }
        }

        /// <summary>
        /// 获取有限状态机数量。
        /// </summary>
        public int Count
        {
            get
            {
                return m_Fsms.Count;
            }
        }

        /// <summary>
        /// 是否存在状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool HasFsm<T>() where T : class
        {
            return InternalHasFsm(new TypeNamePair(typeof(T)));
        }

        /// <summary>
        /// 是否存在状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool HasFsm<T>(string name) where T : class
        {
            return InternalHasFsm(new TypeNamePair(typeof(T), name));
        }

        /// <summary>
        /// 是否存在状态机。
        /// </summary>
        /// <param name="ownerType"></param>
        /// <returns></returns>
        public bool HasFsm(Type ownerType)
        {
            return InternalHasFsm(new TypeNamePair(ownerType));
        }

        /// <summary>
        /// 是否存在状态机
        /// </summary>
        /// <param name="ownerType"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public bool HasFsm(Type ownerType, string name)
        {
            if (ownerType == null)
            {
                throw new FrameworkException("Owner type is invalid.");
            }

            return InternalHasFsm(new TypeNamePair(ownerType, name));
        }

        /// <summary>
        /// 获取状态机接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IFsm<T> GetFsm<T>() where T : class
        {
            return (IFsm<T>) InternalGetFsm(new TypeNamePair(typeof(T)));
        }

        /// <summary>
        /// 获取状态机基类
        /// </summary>
        /// <param name="ownerType"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public FsmBase GetFsm(Type ownerType)
        {
            if (ownerType == null)
            {
                throw new FrameworkException("Owner type is invalid.");
            }

            return InternalGetFsm(new TypeNamePair(ownerType));
        }

        /// <summary>
        /// 获取状态机接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public IFsm<T> GetFsm<T>(string name) where T : class
        {
            return (IFsm<T>) InternalGetFsm(new TypeNamePair(typeof(T), name));
        }

        /// <summary>
        /// 获取状态机基类
        /// </summary>
        /// <param name="ownerType"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public FsmBase GetFsm(Type ownerType, string name)
        {
            if (ownerType == null)
            {
                throw new FrameworkException("Owner type is invalid.");
            }

            return InternalGetFsm(new TypeNamePair(ownerType, name));
        }

        /// <summary>
        /// 获取所有状态机基类
        /// </summary>
        /// <returns></returns>
        public FsmBase[] GetAllFsms()
        {
            int index = 0;
            FsmBase[] results = new FsmBase[m_Fsms.Count];
            foreach (KeyValuePair<TypeNamePair, FsmBase> fsm in m_Fsms)
            {
                results[index++] = fsm.Value;
            }

            return results;
        }

        /// <summary>
        /// 获取所有状态机
        /// </summary>
        /// <param name="results"></param>
        /// <exception cref="FrameworkException"></exception>
        public void GetAllFsms(List<FsmBase> results)
        {
            if (results == null)
            {
                throw new FrameworkException("Results is invalid.");
            }

            results.Clear();
            foreach (KeyValuePair<TypeNamePair, FsmBase> fsm in m_Fsms)
            {
                results.Add(fsm.Value);
            }
        }

        /// <summary>
        /// 创建状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="owner"></param>
        /// <param name="states"></param>
        /// <returns></returns>
        public IFsm<T> CreateFsm<T>(T owner, params FsmState<T>[] states) where T : class
        {
            return CreateFsm(string.Empty, owner, states);
        }

        /// <summary>
        /// 创建状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="owner"></param>
        /// <param name="states"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public IFsm<T> CreateFsm<T>(string name, T owner, params FsmState<T>[] states) where T : class
        {
            TypeNamePair typeNamePair = new TypeNamePair(typeof(T), name);
            if (HasFsm<T>(name))
            {
                throw new FrameworkException(Utility.Text.Format("Already exist FSM '{0}'.", typeNamePair.ToString()));
            }

            Fsm<T> fsm = Fsm<T>.Create(name, owner, states);
            m_Fsms.Add(typeNamePair, fsm);

            return fsm;
        }

        /// <summary>
        /// 创建状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="owner"></param>
        /// <param name="states"></param>
        /// <returns></returns>
        public IFsm<T> CreateFsm<T>(T owner, List<FsmState<T>> states) where T : class
        {
            return CreateFsm(string.Empty, owner, states);
        }

        /// <summary>
        /// 创建状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="owner"></param>
        /// <param name="states"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public IFsm<T> CreateFsm<T>(string name, T owner, List<FsmState<T>> states) where T : class
        {
            TypeNamePair typeNamePair = new TypeNamePair(typeof(T), name);
            if (HasFsm<T>(name))
            {
                throw new FrameworkException(Utility.Text.Format("Already exist FSM '{0}'.", typeNamePair));
            }

            Fsm<T> fsm = Fsm<T>.Create(name, owner, states);
            m_Fsms.Add(typeNamePair, fsm);

            return fsm;
        }

        /// <summary>
        /// 销毁状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool DestroyFsm<T>() where T : class
        {
            return InternalDestroyFsm(new TypeNamePair(typeof(T)));
        }

        /// <summary>
        /// 销毁状态机
        /// </summary>
        /// <param name="ownerType"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public bool DestroyFsm(Type ownerType)
        {
            if (ownerType == null)
            {
                throw new FrameworkException("Owner type is invalid.");
            }

            return InternalDestroyFsm(new TypeNamePair(ownerType));
        }

        /// <summary>
        /// 销毁状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool DestroyFsm<T>(string name) where T : class
        {
            return InternalDestroyFsm(new TypeNamePair(typeof(T), name));
        }

        /// <summary>
        /// 销毁状态机
        /// </summary>
        /// <param name="ownerType"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public bool DestroyFsm(Type ownerType, string name)
        {
            if (ownerType == null)
            {
                throw new FrameworkException("Owner type is invalid.");
            }

            return InternalDestroyFsm(new TypeNamePair(ownerType, name));
        }

        /// <summary>
        /// 销毁状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fsm"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public bool DestroyFsm<T>(IFsm<T> fsm) where T : class
        {
            if (fsm == null)
            {
                throw new FrameworkException("FSM is invalid.");
            }

            return InternalDestroyFsm(new TypeNamePair(typeof(T), fsm.Name));
        }

        /// <summary>
        /// 销毁状态机
        /// </summary>
        /// <param name="fsm"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public bool DestroyFsm(FsmBase fsm)
        {
            if (fsm == null)
            {
                throw new FrameworkException("FSM is invalid.");
            }

            return InternalDestroyFsm(new TypeNamePair(fsm.OwnerType, fsm.Name));
        }

        /// <summary>
        /// 是否存在状态机
        /// </summary>
        /// <param name="typeNamePair"></param>
        /// <returns></returns>
        private bool InternalHasFsm(TypeNamePair typeNamePair)
        {
            return m_Fsms.ContainsKey(typeNamePair);
        }

        /// <summary>
        /// 获取状态机
        /// </summary>
        /// <param name="typeNamePair"></param>
        /// <returns></returns>
        private FsmBase InternalGetFsm(TypeNamePair typeNamePair)
        {
            FsmBase fsm = null;
            if (m_Fsms.TryGetValue(typeNamePair, out fsm))
            {
                return fsm;
            }

            return null;
        }

        /// <summary>
        /// 销毁状态机
        /// </summary>
        /// <param name="typeNamePair"></param>
        /// <returns></returns>
        private bool InternalDestroyFsm(TypeNamePair typeNamePair)
        {
            FsmBase fsm = null;
            if (m_Fsms.TryGetValue(typeNamePair, out fsm))
            {
                fsm.Shutdown();

                return m_Fsms.Remove(typeNamePair);
            }

            return false;
        }

        /// <summary>
        /// 模块管理器更新
        /// </summary>
        /// <param name="deltaTime"></param>
        /// <param name="unscaledDeltaTime"></param>
        protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
        {
            m_TempFsms.Clear();
            if (m_Fsms.Count <= 0)
            {
                return;
            }

            foreach (KeyValuePair<TypeNamePair, FsmBase> fsm in m_Fsms)
            {
                m_TempFsms.Add(fsm.Value);
            }

            foreach (FsmBase fsm in m_TempFsms)
            {
                if (fsm.IsDestroyed)
                {
                    continue;
                }

                fsm.Update(deltaTime, unscaledDeltaTime);
            }
        }

        protected override void OnInit()
        {
        }

        protected override void OnClear()
        {
            foreach (KeyValuePair<TypeNamePair, FsmBase> fsm in m_Fsms)
            {
                fsm.Value.Shutdown();
            }

            m_Fsms.Clear();
            m_TempFsms.Clear();
        }
    }
}
