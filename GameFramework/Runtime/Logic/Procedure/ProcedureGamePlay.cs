// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedureGamePlay.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedureGamePlay  进入游戏状态，后续由场景状态切换
// ========================================================================

using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Logic
{
    public class ProcedureGamePlay : GameFramework.Logic.ProcedureAbsBase
    {
        public override bool IsNative
        {
            get { return false; }
        }

        protected override void OnEnter(ProcedureOwner procedureOwner)
        {
            base.OnEnter(procedureOwner);
            // 初始化各种System和Manager
            HotfixUtils.Inst.HotFixInit();
        }
    }
}