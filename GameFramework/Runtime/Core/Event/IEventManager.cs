// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IEventManager.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IEventManager 游戏内事件管理器接口类
// ========================================================================

using System;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
    public interface IEventManager
    {
        /// <summary>
		/// 获取某个事件类型 是否有任何监听器的存在，比如用来确认：CE_GAME_QUITE这个事件 是否有任何监听器在监听
		/// </summary>
		/// <param name="eventId"></param>
		/// <returns></returns>
        bool HasAnyEventListener(int eventId);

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
        EventListener AddEventListenerDepend(int eventId, GameObject lifeDepend, Action<BaseGameEvent> callback, int priority = 100);

        /// <summary>
		/// 添加一个全局的事件监听器，不同于depend监听器，它不依赖于任何gameobject。如果要删除这个类型的事件必须手动调用remove或者使用事件返回值GoToNextAndRemoveThis
		/// </summary>
		/// <param name="eventId">类型</param>
		/// <param name="callback">回掉</param>
		/// <param name="priority">优先级</param>
		/// <returns>event的guid</returns>
        EventListener AddEventListenerGlobal(int eventId, Action<BaseGameEvent> callback, int priority = 100);

        /// <summary>
		/// 抛出一个事件，参数为事件ID，BaseGameEvent的data默认为null，可以传入BaseGameEvent的data默认为null参数
		/// </summary>
		/// <param name="eventId"></param>
		/// <param name="data"></param>
		/// <returns></returns>
        bool DispatchEvent(int eventId, BaseGameEvent data = null);

        /// <summary>
		/// 删除一个事件, 删除事件操作由事件系统内部管理，外部程序不需要调用删除接口。
		/// <para>注意：不可以在事件处理过程中调用此接口删除监听器自己，如果需要在监听器处理过程中删除监听器自己只要把返回值改为 GameEventFlowState.GoToNextAndRemoveThis 即可</para>
		/// <para>请在注册事件时通过返回值GameEventFlowState确定事件的删除规则，不再建议使用此Remove接口"</para>
		/// </summary>
		/// <param name="listener">时间listener</param>
        void RemoveEventListener(EventListener listener);
        
        /// <summary>
        /// 删除一个事件。
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="callback"></param>
        void RemoveEventListener(int eventId, Action<BaseGameEvent> callback);
    }
}
