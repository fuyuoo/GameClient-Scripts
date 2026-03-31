// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameEvent.cs
// Time:        2025-05-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameEvent 事件对外封装
// ========================================================================

using System;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
	public static class GameEvent
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IEventManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IEventManager Manager
		{
			get { return s_Manager ?? (s_Manager = EventManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IEventManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameEvent] Don't set event manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 获取某个事件类型 是否有任何监听器的存在，比如用来确认：CE_GAME_QUITE这个事件 是否有任何监听器在监听
		/// </summary>
		/// <param name="eventId"></param>
		/// <returns></returns>
		public static bool HasAnyEventListener(int eventId)
		{
			return Manager.HasAnyEventListener(eventId);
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
		public static EventListener AddEventListenerDepend(int eventId, GameObject lifeDepend, Action<BaseGameEvent> callback, int priority = 100)
		{
			return Manager.AddEventListenerDepend(eventId, lifeDepend, callback, priority);
		}

		/// <summary>
		/// 添加一个全局的事件监听器，不同于depend监听器，它不依赖于任何gameobject。如果要删除这个类型的事件必须手动调用remove或者使用事件返回值GoToNextAndRemoveThis
		/// </summary>
		/// <param name="eventId">类型</param>
		/// <param name="callback">回掉</param>
		/// <param name="priority">优先级</param>
		/// <returns>event的guid</returns>
		public static EventListener AddEventListenerGlobal(int eventId, Action<BaseGameEvent> callback, int priority = 100)
		{
			return Manager.AddEventListenerGlobal(eventId, callback, priority);
		}

		/// <summary>
		/// 抛出一个事件，参数为事件ID，BaseGameEvent的data默认为null，可以传入BaseGameEvent的data默认为null参数
		/// </summary>
		/// <param name="eventId"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public static bool DispatchEvent(int eventId, BaseGameEvent data = null)
		{
			return Manager.DispatchEvent(eventId, data);
		}

		/// <summary>
		/// 删除一个事件, 删除事件操作由事件系统内部管理，外部程序不需要调用删除接口。
		/// <para>注意：不可以在事件处理过程中调用此接口删除监听器自己，如果需要在监听器处理过程中删除监听器自己只要把返回值改为 GameEventFlowState.GoToNextAndRemoveThis 即可</para>
		/// <para>请在注册事件时通过返回值GameEventFlowState确定事件的删除规则，不再建议使用此Remove接口"</para>
		/// </summary>
		/// <param name="listener">时间listener</param>
		public static void RemoveEventListener(EventListener listener)
		{
			Manager.RemoveEventListener(listener);
		}
		
		/// <summary>
		/// 删除一个事件.
		/// </summary>
		/// <param name="eventId"></param>
		/// <param name="callback"></param>
		public static void RemoveEventListener(int eventId, Action<BaseGameEvent> callback)
		{
			Manager.RemoveEventListener(eventId, callback);
		}
	}
}