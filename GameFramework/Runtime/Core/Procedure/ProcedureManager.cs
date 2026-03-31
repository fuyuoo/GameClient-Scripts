// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedureManager.cs
// Time:        2022-02-14 15:28:01
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedureManager
// ========================================================================

using System;
using GameFramework.Base;

namespace GameFramework.Core
{
    public class ProcedureManager : FrameworkManagerBase<ProcedureManager>, IProcedureManager
    {
        private IFsmManager m_FsmManager;
        private IFsm<IProcedureManager> m_ProcedureFsm;

        public ProcedureManager()
        {
            m_FsmManager = null;
            m_ProcedureFsm = null;
        }

        public override int Priority
        {
            get
            {
                return -10;
            }
        }

        public ProcedureBase CurrentProcedure
        {
            get
            {
                if (m_ProcedureFsm == null)
                {
                    throw new FrameworkException("You must init procedure first.");
                }

                return (ProcedureBase) m_ProcedureFsm.CurrentState;
            }
        }

        public float CurrentProcedureTime
        {
            get
            {
                if (m_ProcedureFsm == null)
                {
                    throw new FrameworkException("You must init procedure first.");
                }

                return m_ProcedureFsm.CurrentStateTime;
            }
        }

        public void Init(IFsmManager fsmManager, params ProcedureBase[] procedures)
        {
            if (fsmManager == null)
            {
                throw new FrameworkException("FSM manager is invalid.");
            }

            m_FsmManager = fsmManager;
            m_ProcedureFsm = m_FsmManager.CreateFsm(this, procedures);
        }

        public void StartProcedure<T>() where T : ProcedureBase
        {
            if (m_ProcedureFsm == null)
            {
                throw new FrameworkException("You must init procedure first.");
            }

            m_ProcedureFsm.Start<T>();
        }

        public void StartProcedure(Type procedureType)
        {
            if (m_ProcedureFsm == null)
            {
                throw new FrameworkException("You must init procedure first.");
            }

            m_ProcedureFsm.Start(procedureType);
        }

        public bool HasProcedure<T>() where T : ProcedureBase
        {
            if (m_ProcedureFsm == null)
            {
                throw new FrameworkException("You must init procedure first.");
            }

            return m_ProcedureFsm.HasState<T>();
        }

        public bool HasProcedure(Type procedureType)
        {
            if (m_ProcedureFsm == null)
            {
                throw new FrameworkException("You must init procedure first.");
            }

            return m_ProcedureFsm.HasState(procedureType);
        }

        public ProcedureBase GetProcedure<T>() where T : ProcedureBase
        {
            if (m_ProcedureFsm == null)
            {
                throw new FrameworkException("You must init procedure first.");
            }

            return m_ProcedureFsm.GetState<T>();
        }

        public ProcedureBase GetProcedure(Type procedureType)
        {
            if (m_ProcedureFsm == null)
            {
                throw new FrameworkException("You must init procedure first.");
            }

            return (ProcedureBase) m_ProcedureFsm.GetState(procedureType);
        }

        protected override void OnInit()
        {
        }

        protected override void OnClear()
        {
            if (m_FsmManager != null)
            {
                if (m_ProcedureFsm != null)
                {
                    m_FsmManager.DestroyFsm(m_ProcedureFsm);
                    m_ProcedureFsm = null;
                }
                m_FsmManager = null;
            }
        }
    }
}
