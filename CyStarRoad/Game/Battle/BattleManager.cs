// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BattleManager.cs
// Time:        2025-05-27 20:35:55
// Author:      xxx
// Email:       xxx@cyou-inc.com
// Version:     v1.0.0
// Description: BattleManager GamePlay战斗管理器
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;

namespace HotFix_Project
{
	/// <summary>
	/// todo 测试，随时可以删除。
	/// </summary>
	[Manager("战斗管理器")]
	public class BattleManager : GameManagerBase<BattleManager>, IBattleManager
	{
		protected override void OnInit()
		{
			GameLog.Info("战斗管理器 管理器初始化");
		}

		protected override void OnClear()
		{
			GameLog.Info("战斗管理器 管理器清理");
		}
	}
}