// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkManagerAbs.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 框架模块管理器抽象基类。
// ========================================================================

namespace GameFramework.Base
{
	public abstract class FrameworkManagerAbs : IFrameworkManager
	{
		/// <summary>
		/// 框架优先级。
		/// </summary>
		public virtual int Priority => 0;

		/// <summary>
		/// 系统状态。
		/// </summary>
		private SystemState m_State;

		/// <summary>
		/// 系统状态。
		/// </summary>
		public SystemState State
		{
			get => m_State;
			set => m_State = value;
		}

		/// <summary>
		/// 模块管理器是否关闭。
		/// </summary>
		internal virtual bool IsShutdown
		{
			get; private set;
		}

		/// <summary>
		/// 初始化。
		/// </summary>
		public virtual void Init()
		{
			IsShutdown = false;
			if (m_State != SystemState.Null)
				return;
			m_State = SystemState.InitOver;
		}

		/// <summary>
		/// 模块管理器更新。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		public void Update(float deltaTime, float unscaledDeltaTime)
		{
			OnUpdate(deltaTime, unscaledDeltaTime);
		}

		/// <summary>
		/// 模块管理器更新。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected virtual void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
		}

		/// <summary>
		/// 模块管理器清理。
		/// </summary>
		public virtual void Clear()
		{
			IsShutdown = true;
			m_State = SystemState.Null;
		}
	}
}
