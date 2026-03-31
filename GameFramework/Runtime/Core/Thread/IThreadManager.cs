// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IThreadManager.cs
// Tag:		线程管理器接口
// Time:        2025-07-05 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IThreadManager 可以使用注意小游戏不支持多线程
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
	public interface IThreadManager
	{
		/// <summary>
		/// 添加一个新的线程任务。
		/// </summary>
		/// <param name="work"></param>
		/// <param name="onGameFrameUpdate"></param>
		/// <param name="onFinished"></param>
		/// <param name="onError"></param>
		/// <param name="lifeTarget"></param>
		/// <returns></returns>
		int AddNewThreadWork(Action work, Func<ThreadManager.ThreadUpdateResult> onGameFrameUpdate = null, Action onFinished = null,
				Action<Exception> onError = null, GameObject lifeTarget = null);

		/// <summary>
		/// 移除一个线程任务。
		/// </summary>
		/// <param name="guid"></param>
		/// <returns></returns>
		bool RemoveNewThreadWork(int guid);
	}
}