// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedureBase.cs
// Time:        2022-02-14 17:04:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedureBase
// ========================================================================

using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Core
{
    public abstract class ProcedureBase : FsmState<IProcedureManager>
    {
        /// <summary>
        /// 是否为第一个流程。
        /// </summary>
        public virtual bool IsFirst
        {
            get
            {
                return false;
            }
        }
        
        protected override void OnInit(ProcedureOwner procedureOwner)
        {
            base.OnInit(procedureOwner);
        }

        protected override void OnEnter(ProcedureOwner procedureOwner)
        {
            base.OnEnter(procedureOwner);
        }

        protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
        {
            base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
        }

        protected override void OnExit(ProcedureOwner procedureOwner, bool isShutdown)
        {
            base.OnExit(procedureOwner, isShutdown);
        }

        protected override void OnDestroy(ProcedureOwner procedureOwner)
        {
            base.OnDestroy(procedureOwner);
        }
    }
}
