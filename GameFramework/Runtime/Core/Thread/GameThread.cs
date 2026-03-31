// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameThread.cs
// Time:        2025-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameThread 线程对外包装
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
	public static class GameThread
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IThreadManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IThreadManager Manager
		{
			get { return s_Manager ?? (s_Manager = ThreadManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IThreadManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameThread] Don't set thread manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 添加一个新的线程任务。
		/// </summary>
		/// <param name="work"></param>
		/// <param name="onGameFrameUpdate"></param>
		/// <param name="onFinished"></param>
		/// <param name="onError"></param>
		/// <param name="lifeTarget"></param>
		/// <returns></returns>
		public static int AddNewThreadWork(Action work, Func<ThreadManager.ThreadUpdateResult> onGameFrameUpdate = null, Action onFinished = null,
				Action<Exception> onError = null, GameObject lifeTarget = null)
		{
			return Manager.AddNewThreadWork(work, onGameFrameUpdate, onFinished, onError, lifeTarget);
		}

		/// <summary>
		/// 移除一个线程任务。
		/// </summary>
		/// <param name="guid"></param>
		/// <returns></returns>
		public static bool RemoveNewThreadWork(int guid)
		{
			return Manager.RemoveNewThreadWork(guid);
		}
	}
}