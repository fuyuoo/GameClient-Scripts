// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    TimerManager.cs
// Tag:		时间管理器实现
// Time:        2025-07-05 20:36:32
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: TimerManager
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace GameFramework.Core
{
	/// <summary>
	/// 游戏的计时系统以及Update更新系统，可以注册监听器，以便对Time和Update进行监听处理！
	/// </summary>
	public class TimerManager : FrameworkManagerBase<TimerManager>, ITimerManager
	{
		// 客户端全局唯一GUID标记
		private long GUID = 0;
		/// <summary>
		/// 需要Update的队列.
		/// </summary>
		private readonly List<BaseCallbackEvent> m_CallbackEventList = new List<BaseCallbackEvent>();
		/// <summary>
		/// 移除事件回调。
		/// </summary>
		private readonly List<BaseCallbackEvent> m_RemoveList = new List<BaseCallbackEvent>();
		/// <summary>
		/// 帧回调事件池 ，计时回调事件池
		/// </summary>
		private readonly ObjectPool<FrameCallbackEvent> m_FramePool = new(() => new FrameCallbackEvent(), null,
				callbackEvent => callbackEvent.Reset(0, 0, true, null, null));
		/// <summary>
		/// 时间回调事件池
		/// </summary>
		private readonly ObjectPool<TimeCallbackEvent> m_TimePool = new(() => new TimeCallbackEvent(), null,
				callbackEvent => callbackEvent.Reset(0, 0, TimeType.unScaledTime, true, null, null));

		/// <summary>
		/// 初始化。
		/// </summary>
		protected override void OnInit()
		{
		}
		
		/// <summary>
		/// 在LateUpdate中回收再Update中使用完毕的事件
		/// </summary>
		private void OnLateUpdate()
		{
			int count = m_RemoveList.Count;
			if (count <= 0)
			{
				return;
			}
			for (int i = 0; i < count; ++i)
			{
				BaseCallbackEvent temp = m_RemoveList[i];
				// pushback回缓冲区
				if (temp.TimerType == GameTimerType.Frame)
				{
					m_FramePool.Release((FrameCallbackEvent)temp);
				}
				else
				{
					m_TimePool.Release((TimeCallbackEvent)temp);
				}
				// 清理Update队列
				m_CallbackEventList.Remove(temp);
			}

			m_RemoveList.Clear();
		}

		/// <summary>
		/// 注册一个全局帧更新监听器，用来在游戏帧更新时执行回调函数！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如 ：AddFrameUpdateListenerGlobal(6, 100, OnFrameUpdate); 表示：6帧执行一次回调, 执行100次, 共600帧 </para>
		/// 再或者AddFrameUpdateListener(1, -1, OnGameUpdate); 表示:1帧执行一次, -1表示无限循环
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少帧触发一次回调，1则每帧都执行一次，10表示10帧触发一次</param>
		/// <param name="updateCount">触发回掉的次数 -1表示无限循环，100表示触发100次</param>
		/// <param name="callback">回调函数，参数为FrameCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		/// <param name="isCheck">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		public long AddFrameUpdateListenerGlobal(int updateRate, int updateCount, Action<FrameCallbackEvent> callback,
				object userData = null, bool fireImmediately = false, bool isCheck = true)
		{
			FrameCallbackEvent callbackEvent = m_FramePool.Get();

			callbackEvent.Reset(updateRate, updateCount, true, null, callback, userData);
			// 判断是否是重复对象
			bool isHas = false;
			if (isCheck)
			{
				isHas = CheckIsHasFrameListener(callbackEvent);
			}
			if (isHas)
			{
				m_FramePool.Release(callbackEvent);
				return 0; // 如果发现重复，直接返回0
			}

			callbackEvent.StartTimer<FrameCallbackEvent>(fireImmediately);
			m_CallbackEventList.Add(callbackEvent);
			return callbackEvent.GUID;
		}

		/// <summary>
		/// 注册一个帧更新监听器，用来在游戏帧更新时执行回调函数！生命周期依赖于gameObj，当gameObj不可用时自动停止计时器。
		/// <para>例如 ：AddFrameUpdateListenerDepend(6, 100, gameObj, OnFrameUpdate); 表示：6帧执行一次回调, 执行100次, 共600帧 </para>
		/// 再或者AddFrameUpdateListener(1, -1, gameObj，OnGameUpdate); 表示:1帧执行一次, -1表示无限循环
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少帧触发一次回调，1则每帧都执行一次，10表示10帧触发一次</param>
		/// <param name="updateCount">触发回掉的次数 -1表示无限循环，100表示触发100次</param>
		/// <param name="lifeDepend">触发回掉的次数 -1表示无限循环，100表示触发100次</param>
		/// <param name="callback">回调函数，参数为FrameCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		public long AddFrameUpdateListenerDepend(int updateRate, int updateCount, GameObject lifeDepend,
				Action<FrameCallbackEvent> callback, object userData = null, bool fireImmediately = false)
		{
			FrameCallbackEvent callbackEvent = m_FramePool.Get();
			callbackEvent.Reset(updateRate, updateCount, false, lifeDepend, callback, userData);
			// 判断是否是重复对象
			bool isHas = CheckIsHasFrameListener(callbackEvent);
			if (isHas)
			{
				m_FramePool.Release(callbackEvent);
				return 0; // 如果发现重复，直接返回0
			}

			callbackEvent.StartTimer<FrameCallbackEvent>(fireImmediately);
			m_CallbackEventList.Add(callbackEvent);
			return callbackEvent.GUID;
		}

		/// <summary>
		/// 注册一个时间监听器，用于需要计时操作的地方！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如：AddTimeUpdateListenerGlobal(0.1f, 3, TimeType.scaledTime, OntimeUpdate,"用户自定义数据"); 表示：0.1秒执行一次，执行3次，一共是0.3秒 第一个参数gameobject可以为null</para>
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少秒执行一次回调，如果设置成1则每秒执行一次</param>
		/// <param name="loopCount">执行次数 ，这个值在这里表示执行多少次回调，如果设置成100则表示执行100次</param>
		/// <param name="type">时间类型：使用缩放时间还是真实时间，Unity会有时间缩放的操作，服务器可以忽略这个参数</param>
		/// <param name="callback">回调函数，参数为TimeCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		public long AddTimeUpdateListenerGlobal(float updateRate, int loopCount, TimeType type,
				Action<TimeCallbackEvent> callback, object userData = null, bool fireImmediately = false)
		{
			TimeCallbackEvent callbackEvent = m_TimePool.Get();
			callbackEvent.Reset(updateRate, loopCount, type, true, null, callback, userData);
			// 判断是否是重复对象
			bool isHas = CheckIsHasTimerListener(callbackEvent);
			if (isHas)
			{
				m_TimePool.Release(callbackEvent);
				return 0; // 如果发现重复，直接返回0
			}

			callbackEvent.StartTimer<TimeCallbackEvent>(fireImmediately);
			m_CallbackEventList.Add(callbackEvent);
			return callbackEvent.GUID;
		}

		/// <summary>
		/// 注册一个时间监听器，用于需要计时操作的地方！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如：AddTimeUpdateListenerDepend(0.1f, 3, TimeType.scaledTime, gameObj，OntimeUpdate,"用户自定义数据"); 表示：0.1秒执行一次，执行3次，一共是0.3秒 </para>
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少秒执行一次回调，如果设置成1则每秒执行一次</param>
		/// <param name="loopCount">执行次数 ，这个值在这里表示执行多少次回调，如果设置成100则表示执行100次</param>
		/// <param name="lifeDepend">生命周期所依赖的显示对象，当显示对象不可用时，自动停止并清除此计时器</param>
		/// <param name="type">时间类型：使用缩放时间还是真实时间，Unity会有时间缩放的操作，服务器可以忽略这个参数</param>
		/// <param name="callback">回调函数，参数为TimeCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">通过回调函数的参数可以使用用户自定义数据！</param>
		public long AddTimeUpdateListenerDepend(float updateRate, int loopCount, TimeType type, GameObject lifeDepend,
				Action<TimeCallbackEvent> callback, object userData = null, bool fireImmediately = false)
		{
			TimeCallbackEvent callbackEvent = m_TimePool.Get();
			callbackEvent.Reset(updateRate, loopCount, type, false, lifeDepend, callback, userData);
			// 判断是否是重复对象
			bool isHas = CheckIsHasTimerListener(callbackEvent);
			if (isHas)
			{
				m_TimePool.Release(callbackEvent);
				return 0; // 如果发现重复，直接返回0
			}

			// 如果不是重复对象则启动计时器
			callbackEvent.StartTimer<TimeCallbackEvent>(fireImmediately);
			m_CallbackEventList.Add(callbackEvent);
			return callbackEvent.GUID;
		}

		/// <summary>
		/// 通过注册时返回的long值，查找到对应类型的xxxxCallbackEvent
		/// </summary>
		/// <param name="guid">guid</param>
		/// <returns></returns>
		public T FindFrameCallbackEventWithGUID<T>(long guid) where T : BaseCallbackEvent, new()
		{
			int len = m_CallbackEventList.Count;
			for (int i = 0; i < len; i++)
			{
				if (m_CallbackEventList[i].GUID == guid)
				{
					return m_CallbackEventList[i] as T;
				}
			}
			return null;
		}

		/// <summary>
		/// 停止计时器
		/// </summary>
		/// <param name="guid">注册时返回的long值</param>
		public void RemoveUpdateListener(long guid)
		{
			if (guid <= 0)
			{
				return;
			}
			int len = m_CallbackEventList.Count;
			for (int i = 0; i < len; i++)
			{
				if (m_CallbackEventList[i].GUID == guid)
				{
					m_CallbackEventList[i].StopAndRemove();
				}
			}
		}

		/// <summary>
		/// 获取 GUID唯一自增标识 ，暂时只在Time系统中使用
		/// </summary>
		/// <returns></returns>
		public long GetGUID()
		{
			return ++GUID;
		}

		// 判断是否是重复TimerListener对象
		private bool CheckIsHasTimerListener(TimeCallbackEvent callbackEvent)
		{
			var len = m_CallbackEventList.Count;
			for (int i = 0; i < len; i++)
			{
				if (m_CallbackEventList[i].TimerType == GameTimerType.Time)
				{
					TimeCallbackEvent timeCallbackEvent = (TimeCallbackEvent)m_CallbackEventList[i];
					bool isCanAdd = timeCallbackEvent.IsCanAddTimeListener(callbackEvent);
					if (isCanAdd == false)
					{
						return true;
					}
				}
			}

			return false;
		}

		// 判断是否有重复的FrameListener
		private bool CheckIsHasFrameListener(FrameCallbackEvent callbackEvent)
		{
			var len = m_CallbackEventList.Count;
			for (int i = 0; i < len; i++)
			{
				if (m_CallbackEventList[i].TimerType == GameTimerType.Frame)
				{
					FrameCallbackEvent frameCallbackEvent = (FrameCallbackEvent)m_CallbackEventList[i];
					bool isCanAdd = frameCallbackEvent.IsCanAddFrameListener(callbackEvent);
					if (isCanAdd == false)
					{
						return true;
					}
				}
			}

			//GameLog.Info("可以添加");
			return false;
		}

		/// <summary>
		/// 框架心跳，会将上面Update移动到这里面，后续。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			int len = m_CallbackEventList.Count;
			for (int i = 0; i < len; i++)
			{
				BaseCallbackEvent callback = m_CallbackEventList[i];
				if (callback == null)
				{
					GameLog.LogError($"错误：发现无效的update监听器！索引位置: {i}, 总数量: {len}");
					continue;
				}

				try
				{
					GameTimeEventState state = callback.OnUpdate(deltaTime, unscaledDeltaTime);
					if (state == GameTimeEventState.stoped)
					{
						m_RemoveList.Add(m_CallbackEventList[i]); // 用完的事件先缓存起来，需要在lateUpdate中进行回收操作
					}
				}
				catch (Exception e)
				{
					GameLog.LogError($"错误: {e.Message} 下面是堆栈信息：\n{e.StackTrace}");
				}
			}
			OnLateUpdate();
		}

		protected override void OnClear()
		{
		}
	}
}