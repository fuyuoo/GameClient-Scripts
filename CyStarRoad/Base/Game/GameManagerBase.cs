// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameManagerBase.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameManagerBase GamePlay管理器基类
// ========================================================================

using GameFramework.Base;

namespace HotFix_Project
{
	public abstract class GameManagerBase<T> : FrameworkManagerAbs where T : class, IFrameworkManager, new()
	{
		/// <summary>
		/// 模块实例。
		/// </summary>
		private static T s_Inst;

		/// <summary>
		/// 模块实例。
		/// </summary>
		public static T Inst
		{
			get { return s_Inst ?? (s_Inst = GameManagerFactory.Inst.GetManager<T>()); }
		}

		/// <summary>
		/// 初始化。
		/// </summary>
		public sealed override void Init()
		{
			base.Init();
			OnInit();
		}

		/// <summary>
		/// 释放。
		/// </summary>
		public sealed override void Clear()
		{
			base.Clear();
			OnClear();
		}

		/// <summary>
		/// 初始化。
		/// </summary>
		protected abstract void OnInit();

		/// <summary>
		/// 释放。
		/// </summary>
		protected abstract void OnClear();
	}
}
