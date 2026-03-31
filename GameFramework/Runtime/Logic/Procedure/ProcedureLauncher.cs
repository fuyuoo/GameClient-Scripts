// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedureLauncher.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedureLauncher
// ========================================================================

using GameFramework.Core;
using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Logic
{
	public class ProcedureLauncher : GameFramework.Logic.ProcedureAbsBase
	{
		public override bool IsNative
		{
			get { return false; }
		}

		private bool m_IsDone = false;

		protected override void OnEnter(ProcedureOwner procedureOwner)
		{
			base.OnEnter(procedureOwner);

			m_IsDone = false;

			// 初始化资源管理器。
			InitResManager();
			// 初始化变体资源。
			InitCurrentVariant();
			// 初始化品质。
			InitQualitySettings();

			m_IsDone = true;
		}

		protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
		{
			base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);

			if (!m_IsDone)
			{
				return;
			}

			ChangeState<ProcedureCheckCache>(procedureOwner);
		}

		private void InitResManager()
		{
			GameUtil.SetEditorService();
		}

		private void InitCurrentVariant()
		{
		}

		private void InitQualitySettings()
		{
		}

		protected override void OnExit(ProcedureOwner procedureOwner, bool isShutdown)
		{
			base.OnExit(procedureOwner, isShutdown);
			m_IsDone = false;
		}
	}
}