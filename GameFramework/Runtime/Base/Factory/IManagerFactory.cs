// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IManagerFactory.cs
// Time:        2025-09-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IManagerFactory 管理器基类工厂
// ========================================================================

#nullable enable
using System;

namespace GameFramework.Base
{
	public interface IManagerFactory
	{
		/// <summary>
		/// 初始化。
		/// </summary>
		void Init();

		/// <summary>
		/// 获取指定类型管理器。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		T? GetManager<T>() where T : class;
		
		/// <summary>
		/// 获取指定类型管理器。
		/// </summary>
		/// <param name="managerType"></param>
		/// <returns></returns>
		FrameworkManagerAbs GetManager(Type managerType);

		/// <summary>
		/// 管理器心跳。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="realElapseSeconds"></param>
		void Update(float deltaTime, float realElapseSeconds);
		
		/// <summary>
		/// 释放管理器。
		/// </summary>
		/// <param name="shutdownType"></param>
		void Clear(ShutdownType shutdownType);
	}
}