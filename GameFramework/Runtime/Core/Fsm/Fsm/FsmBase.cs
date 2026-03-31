// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FsmBase.cs
// Time:        2022-02-14 15:59:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: FsmBase 状态机基类
// ========================================================================

using System;
using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public abstract class FsmBase
    {
        private string m_Name;

        public FsmBase()
        {
            m_Name = string.Empty;
        }

        public string Name
        {
            get
            {
                return m_Name;
            }
            protected set
            {
                m_Name = value ?? string.Empty;
            }
        }
        
        public string FullName
        {
            get
            {
                return new TypeNamePair(OwnerType, m_Name).ToString();
            }
        }

        public abstract Type OwnerType
        {
            get;
        }
        
        public abstract int FsmStateCount
        {
            get;
        }

        public abstract bool IsRunning
        {
            get;
        }

        public abstract bool IsDestroyed
        {
            get;
        }

        public abstract bool HasStateExiting
        {
            get;
        }

        public abstract string CurrentStateName
        {
            get;
        }

        public abstract float CurrentStateTime
        {
            get;
        }

        internal abstract void Update(float elapseSeconds, float realElapseSeconds);

        internal abstract void Shutdown();
    }
}
