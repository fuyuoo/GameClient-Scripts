// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkManagerBase.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 框架模块管理器基类。
// ========================================================================

namespace GameFramework.Base
{
	public abstract class FrameworkManagerBase<T> : FrameworkManagerAbs where T : class, IFrameworkManager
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
			get { return s_Inst ?? (s_Inst = FrameworkManagerFactory.Inst.GetManager<T>()); }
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
		/// 清理。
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
		/// 更新。
		/// </summary>
		/// <param name="deltaTime">帧间隔时间。</param>
		/// <param name="unscaledDeltaTime">帧间隔时间（无缩放）。</param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
		}

		/// <summary>
		/// 清理。
		/// </summary>
		protected abstract void OnClear();
	}
}
