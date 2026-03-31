// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ThreadManager.cs
// Tag:		    线程管理器实现
// Time:        2025-07-05 20:36:32
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: ThreadManager 可以使用注意小游戏不支持多线程
// ========================================================================

using System;
using System.Collections.Generic;
using System.Threading;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
	/// <summary>
	/// 游戏的线程系统,封装了线程操作与主线程的同步，每帧都检查一次线程工作内容是否完成，并通过回掉函数进行回掉操作！
	/// </summary>
	public class ThreadManager : FrameworkManagerBase<ThreadManager>, IThreadManager
	{
		private struct ThreadTuple
		{
			public Thread thread;
			public long gameUpdateGUID;
		}

		/// <summary>
		/// 线程执行过程中GameUpdate逻辑的返回结果，用来控制是否结束线程或者继续执行。
		/// </summary>
		public enum ThreadUpdateResult
		{
			/// <summary>
			/// 继续执行
			/// </summary>
			GoOn,
			/// <summary>
			/// 结束掉当前线程 
			/// </summary>
			CloseThread,
		}

		// 工作线程锁定对象
		private static readonly object s_WorkThreadGard = new object();
		// 工作线程
		private Thread mWorkThread;
		// 线程队列
		private List<Action> m_ActionList;

		// 独立线程队列
		private readonly Dictionary<int, ThreadTuple> m_ThreadList = new Dictionary<int, ThreadTuple>(10);
		// 线程GUID，创建时生成，删除时使用
		private int m_ThreadGUID = 0;
		private static readonly object s_NewThreadWorkListSync = new object();

		/// <summary>
		/// 系统 初始化操作
		/// </summary>
		/// <returns></returns>
		public void InitSystem()
		{
			State = SystemState.InitIng;
			lock (s_WorkThreadGard)
			{
				m_ActionList = new List<Action>(16);
			}
			mWorkThread = new Thread(new ThreadStart(WorkThreadStart));
			mWorkThread.IsBackground = true;
			mWorkThread.Start();
			Action<BaseGameEvent> callback = e =>
			{
				ClearWorkThread();
				ClearAllNewThread();
			};
			GameEvent.AddEventListenerGlobal(CE_GameClientQuit.ID, callback);
			State = SystemState.InitOver;
		}

		/// <summary>
		///  创建一个多线程，针对Unity进行的扩展，方便使用多线程操作。非Unity环境也可以使用，只是对Thread的进一步封装,并使用了GameTimer系统。
		/// </summary>
		/// <param name="work">线程中需要工作的内容</param>
		/// <param name="onGameFrameUpdate">游戏帧更新回调，方便处理一些额外逻辑</param>
		/// <param name="onFinished">线程工作完成的回调</param>
		/// <param name="onError">线程工作过程中出错导致的异常Exception的回调</param>
		/// <param name="lifeTarget">生命周期依赖对象，没有默认是MainGameController</param>
		/// <returns>threadGUID</returns>
		public int AddNewThreadWork(Action work, Func<ThreadUpdateResult> onGameFrameUpdate = null,
				Action onFinished = null, Action<Exception> onError = null, GameObject lifeTarget = null)
		{
			bool isFinished = false;
			Exception exception = null;
			Thread newThread = null;
			int threadGUID = GetGUID();
			long updateGUID = 0;
			try
			{
				newThread = new Thread(new ThreadStart(() =>
				{
					try
					{
						if (work != null)
							work.Invoke();
						isFinished = true;
					}
					catch (Exception e)
					{
						exception = e;
					}
				}));
				Action<FrameCallbackEvent> tempAction = new Action<FrameCallbackEvent>((FrameCallbackEvent e) =>
				{
					if (exception != null)
					{
						RemoveNewThreadWork(threadGUID);
						e.StopAndRemove();
						if (onError != null)
							onError(exception);
						else
							GameLog.LogError("线程处理过程中触发异常，请添加onError进行处理！" + work.Target);
					}
					else if (isFinished)
					{
						RemoveNewThreadWork(threadGUID);
						e.StopAndRemove();
						if (onFinished != null)
							onFinished();
					}
					else if (onGameFrameUpdate != null)
					{
						ThreadUpdateResult result = onGameFrameUpdate.Invoke();
						if (result == ThreadUpdateResult.CloseThread)
						{
							RemoveNewThreadWork(threadGUID);
							e.StopAndRemove();
						}
					}
				});
				GameObject go = FrameworkEntry.Inst.gameObject;
				if (lifeTarget != null)
					go = lifeTarget;
				updateGUID = GameTimer.AddFrameUpdateListenerDepend(1, -1, go, tempAction);
				newThread.IsBackground = true;
				lock (s_NewThreadWorkListSync)
				{
					m_ThreadList.Add(threadGUID, new ThreadTuple() { gameUpdateGUID = updateGUID, thread = newThread });
				}

				newThread.Start();
			}
			catch (Exception e)
			{
				GameLog.LogError(e.Message + "\n" + e.StackTrace);
			}

			return threadGUID;
		}

		/// <summary>
		/// 删除一个创建的多线程。
		/// </summary>
		/// <param name="guid">创建时返回的多线程的GUID</param>
		/// <returns></returns>
		public bool RemoveNewThreadWork(int guid)
		{
			lock (s_NewThreadWorkListSync)
			{
				ThreadTuple tempTuple;
				if (m_ThreadList.TryGetValue(guid, out tempTuple))
				{
					GameLog.Info("RemoveNewThreadWork : " + guid);
					Thread th = tempTuple.thread;
					if (th.ThreadState == ThreadState.Running ||
					    th.ThreadState == ThreadState.Background &&
					    !(((int)th.ThreadState & (int)ThreadState.AbortRequested) == 0))
					{
						th.Abort(); // 停止掉线程
					}

					// 计时器在这里停止，不能跟线程放一起，否则可能会因为线程已经停止而导致计时器没有正确停止掉！
					GameTimer.RemoveUpdateListener(tempTuple.gameUpdateGUID); // 停止掉游戏循环计时器
					m_ThreadList.Remove(guid);
					return true;
				}

				return false;
			}
		}

		private int GetGUID()
		{
			return ++m_ThreadGUID;
		}

		// 添加一个工作者回调函数
		private int AddWork(Action work)
		{
			lock (s_WorkThreadGard)
			{
				if (!m_ActionList.Contains(work))
					m_ActionList.Add(work);
				return work.GetHashCode();
			}
		}

		// 删除一个工作者回调函数
		private void RemoveWork(int hashCode)
		{
			lock (s_WorkThreadGard)
			{
				int len = m_ActionList.Count;
				for (int i = 0; i < len; ++i)
				{
					if (m_ActionList[i].GetHashCode() == hashCode)
					{
						m_ActionList.RemoveAt(i);
						return;
					}
				}
			}
		}

		// 子线程循环.当前没有捕获任何异常 .
		private void WorkThreadStart()
		{
			while (true)
			{
				Thread.Sleep(1);
				lock (s_WorkThreadGard)
				{
					int len = m_ActionList.Count;
					for (int i = 0; i < len; ++i)
					{
						m_ActionList[i].Invoke();
					}
				}
			}
		}

		// 清理共享的工作者线程。
		private void ClearWorkThread()
		{
			lock (s_WorkThreadGard)
			{
				m_ActionList.Clear();
				mWorkThread.Abort();
			}
		}

		// 清理独立工作线程队列中的所有的独立线程。
		private void ClearAllNewThread()
		{
			GameLog.Info("ClearAllNewThread()");
			lock (s_NewThreadWorkListSync)
			{
				foreach (var item in m_ThreadList)
				{
					Thread th = item.Value.thread;
					if (th != null && th.IsAlive)
					{
						if (th.ThreadState == ThreadState.Running ||
						    th.ThreadState == ThreadState.Background &&
						    !(((int)th.ThreadState & (int)ThreadState.AbortRequested) == 0))
						{
							item.Value.thread.Abort(); // 停止掉线程
							GameLog.Info("stop thread guid : " + item.Key);
							GameTimer.RemoveUpdateListener(item.Value.gameUpdateGUID); // 停止掉游戏循环计时器
						}
					}
				}

				m_ThreadList.Clear();
			}
		}

		protected override void OnInit()
		{
			State = SystemState.InitIng;
			m_ActionList = new List<Action>(16);
			mWorkThread = new Thread(new ThreadStart(WorkThreadStart));
			mWorkThread.IsBackground = true;
			mWorkThread.Start();
			Action<BaseGameEvent> callback = e =>
			{
				ClearWorkThread();
				ClearAllNewThread();
			};
			GameEvent.AddEventListenerGlobal(CE_GameClientQuit.ID, callback);
			State = SystemState.InitOver;
		}

		protected override void OnClear()
		{
		}
	}
}