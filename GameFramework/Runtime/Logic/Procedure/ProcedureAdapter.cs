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

using GameFramework.SDK;
using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Logic
{
	public class ProcedureAdapter : GameFramework.Logic.ProcedureAbsBase
	{
		private bool m_IsDone = false;
		
		public override bool IsNative
		{
			get { return false; }
		}

		protected override void OnEnter(ProcedureOwner procedureOwner)
		{
			base.OnEnter(procedureOwner);

			m_IsDone = false;

			PushMgr.Inst.SetDebug(true);
			PushMgr.Inst.Init("PUSH_NAME");

			AdapterMobileController.Inst.Apply(OnFinish);
		}

		protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
		{
			base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
			if (m_IsDone)
			{
				ChangeState<ProcedureGamePlay>(procedureOwner);
			}
		}

		/// <summary>
		/// 适配完成。
		/// </summary>
		/// <param name="result"></param>
		private void OnFinish(bool result)
		{
			m_IsDone = true;
		}
	}
}
