// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedurePreload.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedurePreload
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.SDK;
using LitJson;
using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Logic
{
    /// <summary>
    /// SDK初始化。
    /// </summary>
    public class ProcedureInitSDK : GameFramework.Logic.ProcedureAbsBase
    {
        private bool m_IsDone = false;
        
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
            
            PlatformMgr.Inst.Init();
            SDKManager.Inst.initSDK(OnFinishCallback);
        }

        protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
        {
            base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);

            if (m_IsDone)
            {
                ChangeState<ProcedureResUpdate>(procedureOwner);
            }
        }
        
        /// <summary>
        /// 初始化SDK完成。
        /// </summary>
        private void OnFinishCallback(int code, string json)
        {
            if (SDKResultCodeWarp.INIT_SUCCESS == code)
            {
                m_IsDone = true;    
            }
            else if (SDKResultCodeWarp.INIT_FAILED == code)
            {
                string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.GAME_NET_ERROR);
                string btnStr = ConfigLocalDefault.Get(GlobalLocalDefine.GAME_RESTART); 
                ResUpdateController.Inst.ShowMsgBox(PauseState.NoNet,true, msgStr, btnStr, null, null);
            }
            else
            {
                HotfixUtils.Inst.CallBackHotFixScriptCallback(JsonMapper.ToObject(json));
            }
        }
    }
}
