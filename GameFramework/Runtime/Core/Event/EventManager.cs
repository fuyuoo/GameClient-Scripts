// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EventManager.cs
// Tag:			游戏内事件管理器
// Time:        2025-08-25 20:36:32
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: EventManager  游戏内事件主管理器，提供事件系统初始化、事件添加、事件移除等
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using UnityEngine;
using UnityEngine.Pool;

namespace GameFramework.Core
{
	/// <summary>
	/// 事件系统，提供了事件ID的注册，以及对于事件ID的监听，事件的派发。事件的删除操作在监听事件时通过返回值控制，其他地方无需关心事件的删除。事件系统
	/// 内提供了对于无效事件的回收和处理，用户无需关心！
	/// </summary>
	public class EventManager : FrameworkManagerBase<EventManager>, IEventManager
	{
		/// <summary>
		/// 监听器唯一标识符。
		/// </summary>
		private long m_ListenerGUID;

		/// <summary>
		/// 上次清理时间。
		/// </summary>
		private float m_LastCleanTime = 0f;

		/// <summary>
		/// 1个参数事件队列
		/// </summary>
		private readonly Dictionary<int, List<EventListener>> m_ListenerMap = new(64); // 之前使用的Key不是int类型，而是GameEventID，并使用比较器：MyEnumCOmparer

		private long m_EventGUID = 0;

		/// <summary>
		/// 需要删除的事件队列
		/// </summary>
		private readonly List<EventListener> m_NeedRemoveListenerList = new List<EventListener>(8);

		private readonly List<int> m_NeedRemoveEventIDList = new List<int>(8);

		private readonly ObjectPool<EventListener> m_ObjectPoolEventListener = new(() => new EventListener(), null,
				(a)=> { a.Init(0,100,null,null,false,-1); });

		/// <summary>
		/// 获取某个事件类型 是否有任何监听器的存在，比如用来确认：CE_GAME_QUITE这个事件 是否有任何监听器在监听
		/// </summary>
		/// <param name="eventId"></param>
		/// <returns></returns>
		public bool HasAnyEventListener(int eventId)
		{
			return m_ListenerMap.ContainsKey(eventId);
		}

		/// <summary>
		/// 添加一个事件监听器
		/// <para>使用示例： GameEventSystem.Inst.AddEventListenerDepend(typeof(TestEvent), gameObject, (e) =>{  return GameEventFlowState.GoToNextEventFlow;});</para>
		///<para>另外lifeDepend用来确定事件的生存周期, 这个lifeDepend对象被destroy那么事件也跟着注销掉，不用手动删除事件</para>
		/// </summary>
		/// <param name="eventId">事件ID</param>
		/// <param name="lifeDepend">事件生命期依赖对象，这个对象被destroy那么事件会被自动Remove掉，不用手动删除事件</param>
		/// <param name="callback">回掉处理用的Func，GameEventFlowState参数用来处理后续事件流</param>
		/// <param name="priority">事件处理优先级，优先级越低越先处理事件，暂时先使用一个int进行标记</param>
		// 因为 热更dll的类型无法通过泛型传入到主工程中，所以只能用Type运行时把类型传进来。
		// public void AddEventListener<T>(Func<BaseGameEvent, GameEventFlowState> callback, int priority = 0) where T : BaseGameEvent
		public EventListener AddEventListenerDepend(int eventId, GameObject lifeDepend, Action<BaseGameEvent> callback, int priority = 100)
		{
			if (lifeDepend == null || callback == null)
			{
				GameLog.LogError("AddEventListenerDepend 错误：lifeDepend == null  或者 callback == null");
				return null;
			}

			return DoAddEventListener(false, lifeDepend, eventId, callback, priority);
		}

		/// <summary>
		/// 添加一个全局的事件监听器，不同于depend监听器，它不依赖于任何gameobject。如果要删除这个类型的事件必须手动调用remove或者使用事件返回值GoToNextAndRemoveThis
		/// </summary>
		/// <param name="eventId">类型</param>
		/// <param name="callback">回掉</param>
		/// <param name="priority">优先级</param>
		/// <returns>event的guid</returns>
		public EventListener AddEventListenerGlobal(int eventId, Action<BaseGameEvent> callback, int priority = 100)
		{
			if (callback == null)
			{
				GameLog.LogError("AddEventListenerGlobal 错误：callback == null    类型：" + eventId);
				return null;
			}

			return DoAddEventListener(true, null, eventId, callback, priority);
		}

		/// <summary>
		/// 抛出一个事件
		/// </summary>
		/// <param name="eventId"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public bool DispatchEvent(int eventId, BaseGameEvent data = null)
		{
			return DoDispatchEvent(eventId, data);
		}

		private EventListener DoAddEventListener(bool isGlobal, GameObject lifeDepend, int eventId, Action<BaseGameEvent> callback, int priority = 100)
		{
			EventListener eventListener = m_ObjectPoolEventListener.Get();
			eventListener.Init(eventId, priority, callback, lifeDepend, isGlobal, ++m_EventGUID);
			if (!m_ListenerMap.TryGetValue(eventId, out var listenerList))
			{
				List<EventListener> listener = ListPool<EventListener>.Get();
				listener.Add(eventListener);
				m_ListenerMap.Add(eventId, listener);
			}
			else
			{
				EventListener targetEventListener = null;
				int count = listenerList.Count;
				for (int i = count - 1; i >= 0; i--)
				{
					if (listenerList[i].LifeDepend == null && !listenerList[i].IsGlobal)
					{
						m_ObjectPoolEventListener.Release(listenerList[i]);
						listenerList.RemoveAt(i);
						continue;
					}

					Action<BaseGameEvent> actionTarget = listenerList[i].Callback;
					bool isNull = (listenerList[i].IsGlobal == false) &&
					              (listenerList[i].LifeDepend.Equals(null)); // 判断依赖对象是否已经无效
					// 匿名函数的callback.Target在某些情况下是null，MainHotfix下也是null。所以为了统一运行时行为这里不再判断callback.Target 
					// 另外因为每次使用实名函数作为参数传递是new了一个Action对象所以每次的callback地址都不一样，最终选择使用callback.Method来实现回调唯一性确认（重新创建地址也不会变）
					bool isSameDepend = (listenerList[i].LifeDepend == lifeDepend);
					bool isSameCallbackMethod = (actionTarget.GetHashCode() == callback.GetHashCode());
					if (!isNull // 这个！null 的判断一定要加，之前的lifeDepend已经失效，需要重新添加！
					    && isSameDepend
					    && isSameCallbackMethod) // MONO下使用Method来判断回调函数的唯一性。
					{
						//GameLog.LogError(lifeDepend.gameObject.name);
						targetEventListener = listenerList[i];
						break;
					}
				}

				if (targetEventListener != null)
				{
					//GameLog.LogError("重复添加事件 ： " + typeHashcode + " 在对象：" + obj + ", 请检查！");
					GameLog.LogError("重复监听同一个事件,请检查！" + targetEventListener);
					return null;
				}
				else
				{
					//m_listenerMap[_eventID].Add(eventListener); // 添加到类型hashcode 集合
					if (eventListener.EventPriority == 100)
					{
						listenerList.Add(eventListener);
					}
					else
					{
						int index = listenerList.BinarySearch(0, listenerList.Count - 1, eventListener, CompareTo);
						if (-1 == index)
						{
							listenerList.Add(eventListener);
						}
						else
						{
							listenerList.Insert(index, eventListener); // 添加到类型hashcode 集合
						}
					}
				}
			}

			return eventListener;
		}

		//真正抛出一个事件
		private bool DoDispatchEvent(int intEventID, BaseGameEvent data)
		{
			List<EventListener> eventListenerList;
			if (m_ListenerMap.TryGetValue(intEventID, out eventListenerList))
			{
				m_NeedRemoveListenerList.Clear();
				int len = eventListenerList.Count;
				// 需要对list进行排序操作！按照事件监听器的优先级进行排序！如果优先级高的监听器处理完事件并返回 GameEventFlowState.EndOfEventFlow 则跳过后续处理操作！
				// 注意：尝试过修改成SortList，但是SortList是key，value的无法有重复的对象，这里的的排序规则是按照事件的优先级priority排序的，优先级priority可以一样.
				//if (len > 2)
				//    eventListenerList.Sort(); // 参见 GameEvent的 CompareTo 方法以及注释说明!
				if (data == null)
					data = new BaseGameEvent(); // 默认提供一个值，在invoke的时候进行try catch操作，避免后续有类型强转操作导致错误。
				for (int i = 0; i < len; i++)
				{
					var listener = eventListenerList[i];
					if (listener.Callback == null)
						continue;
					if (listener.IsGlobal)
					{
						try
						{
							listener.Callback.Invoke(data);
						}
						catch (InvalidCastException)
						{
							GameLog.LogError("类型强转错误： 事件" + listener.EventType + "在Dispatch的时候事件参数是null，请确传入正确的参数，或者去掉AddEvent时类型强转的代码。");
						}
						catch (Exception e)
						{
							GameLog.LogError(e);
						}
					}
					else
					{
						if (listener.LifeDepend == null)
							continue;
						try
						{
							listener.Callback.Invoke(data);
						}
						catch (InvalidCastException)
						{
							GameLog.LogError("类型强转错误： 事件" + listener.EventType + "在Dispatch的时候事件参数是null，请确传入正确的参数，或者去掉AddEvent时类型强转的代码。");
						}
						catch (Exception e)
						{
							GameLog.LogError(e);
						}
					}
				}
				return true;
			}
			return false;
		}

		/// <summary>
		/// 删除一个事件, 删除事件操作由事件系统内部管理，外部程序不需要调用删除接口。
		/// <para>注意：不可以在事件处理过程中调用此接口删除监听器自己，如果需要在监听器处理过程中删除监听器自己只要把返回值改为 GameEventFlowState.GoToNextAndRemoveThis 即可</para>
		/// <para>请在注册事件时通过返回值GameEventFlowState确定事件的删除规则，不再建议使用此Remove接口"</para>
		/// </summary>
		/// <param name="listener">事件的listener</param>
		public void RemoveEventListener(EventListener listener)
		{
			//GameLog.Info("RemoveEventListener :  " + listener);
			if (null == listener)
			{
				GameLog.LogError("eventListener is null");
				return;
			}

			int intEventID = listener.EventID;
			List<EventListener> tempList;
			if (m_ListenerMap.TryGetValue(intEventID, out tempList))
			{
				for (int i = 0; i < tempList.Count; ++i)
				{
					if (tempList[i].EventPriority == listener.EventPriority &&
					    tempList[i].Callback.GetHashCode() ==
					    listener.Callback.GetHashCode() && // MONO 下使用Method来判断回调函数的唯一性
					    tempList[i].IsGlobal == listener.IsGlobal &&
					    tempList[i].LifeDepend == listener.LifeDepend)
					{
						m_ObjectPoolEventListener.Release(tempList[i]);
						tempList.RemoveAt(i);
						break;
					}
				}

				if (tempList.Count == 0)
				{
					ListPool<EventListener>.Release(tempList);
					m_ListenerMap.Remove(intEventID);
				}
			}
			else
			{
				//GameLog.Info("GameEventSystem.RemoveEventListener 要删除的事件不存在 ： ");
				GameLog.Info("GameEventSystem.RemoveEventListener 要删除的事件不存在 ： ");
			}
		}

		public void RemoveEventListener(int eventId, Action<BaseGameEvent> callback)
		{
			if (null == callback)
			{
				GameLog.LogError("callback is null");
				return;
			}
			bool removeSuccess = false;
			List<EventListener> tempList;
			if (m_ListenerMap.TryGetValue(eventId, out tempList))
			{
				for (int i = 0; i < tempList.Count; ++i)
				{
					if (tempList[i].Callback == callback)
					{
						m_ObjectPoolEventListener.Release(tempList[i]);
						tempList.RemoveAt(i);
						removeSuccess = true;
						break;
					}
				}

				if (tempList.Count == 0)
				{
					ListPool<EventListener>.Release(tempList);
					m_ListenerMap.Remove(eventId);
				}
			}
			else
			{
				GameLog.Info("GameEventSystem.RemoveEventListener 要删除的事件不存在 ： ");
			}
			if (!removeSuccess)
			{
				GameLog.LogError("RemoveEventListener 移除失败 注意： 事件ID不存在或回调函数不匹配 ： " + eventId);
			}
		}

		// 排序操作，根据事件的Priority优先级来进行排序, 
		private int CompareTo(EventListener a, EventListener b)
		{
			int value = a.EventPriority - b.EventPriority;
			if (value == 0)
			{
				return (int)(b.EventGUID - a.EventGUID); // 如果两个事件的priority相同，则触发guid小的事件，也就是先触发先添加的事件
			}

			//DebugSystem.GameLog.Info("CompareTo" + value);
			return value;
		}

		/// <summary>
		/// 框架心跳。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			m_LastCleanTime += unscaledDeltaTime;
			if (m_LastCleanTime >= 3.0f)
			{
				m_LastCleanTime = 0f;
				CleanInvalidListeners();
			}
		}

		/// <summary>
		/// 清理无效的监听器。
		/// </summary>
		private void CleanInvalidListeners()
		{
			m_NeedRemoveEventIDList.Clear();
			foreach (var item in m_ListenerMap)
			{
				//item.Value.RemoveAll(a => a.LifeDepend == null && !a.IsGlobal);
				for (int i = item.Value.Count - 1; i >= 0; --i)
				{
					EventListener eventListener = item.Value[i];
					if (null == eventListener.LifeDepend && !eventListener.IsGlobal)
					{
						m_ObjectPoolEventListener.Release(eventListener);
						item.Value.Remove(eventListener);
					}
				}

				if (item.Value.Count == 0)
				{
					m_NeedRemoveEventIDList.Add(item.Key); // 保存需要删除的事件
				}
			}

			int count = m_NeedRemoveEventIDList.Count;
			for (int i = 0; i < count; i++)
			{
				ListPool<EventListener>.Release(m_ListenerMap[m_NeedRemoveEventIDList[i]]);
				m_ListenerMap.Remove(m_NeedRemoveEventIDList[i]);
			}
		}

		protected override void OnInit()
		{
		}

		protected override void OnClear()
		{
		}
	}
}