// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedureUpdate.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedureUpdate
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Core;
using GameFramework.SDK;
using UnityEngine;
using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Logic
{
    public class ProcedureResUpdate : ProcedureAbsBase
    {
        private bool m_IsDone;
        private GameResUpdater m_ResUpdater;
        
        public override bool IsNative
        {
            get
            {
                return false;
            }
        }

        protected override void OnEnter(ProcedureOwner procedureOwner)
        {
            base.OnEnter(procedureOwner);

            m_IsDone = false;
            m_ResUpdater = new GameResUpdater(ResUpdateController.Inst);
            
            OnPlayLogoFinish();

            m_IsDone = true;
        }

        protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
        {
            base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
            if (m_ResUpdater != null)
            {
                m_ResUpdater.Update();
                if (m_ResUpdater.IsFinish && m_IsDone)
                {
                    ChangeState<ProcedurePreload>(procedureOwner);
                }
            }
        }
        
        private void OnPlayLogoFinish()
        {
            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.SplashComplete);
#if UNITY_WEBGL
            m_ResUpdater.SetState(UpdateState.CheckWebGLServerState);   
#else
            m_ResUpdater.SetState(UpdateState.CheckServerState);
#endif
        }
    }
}
