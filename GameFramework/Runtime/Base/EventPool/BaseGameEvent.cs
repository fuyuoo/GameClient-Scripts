// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BaseGameEvent.cs
// Tag:			游戏内事件管理器
// Time:        2025-08-26 20:36:32
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: BaseGameEvent 游戏内事件管理器游戏事件基类
// ========================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Base
{
    /// <summary>
    /// 基础游戏事件类
    /// </summary>
    public class BaseGameEvent
    {
        /// <summary>
        /// 最大事件ID
        /// </summary>
        public static readonly int MaxEventID = 3000;
      
        private static int eventCount = 0;
        /// <summary>
        /// 获取一个新的事件ID
        /// </summary>
        /// <returns>事件ID</returns>
        protected static int GetEventID()
        {
            ++eventCount;
			if (eventCount >= MaxEventID)
			{
				Debug.LogError("错误：自增事件ID达到事件上限,请确认！当前事件ID上限值：" + MaxEventID);
			}
            return eventCount;
        }
        //public int EventID = 0; 暂时使用类型的hashcode作为事件id，外部直接使用类型，不需要单独定义eventiD了，如果后期类型操作过于麻烦再改为使用自定义ID的方式
    }

    /// <summary>
    /// 游戏事件在整个事件处理流中的状态，每个监听器处理完事件后都会返回这个状态用来控制是否需要让后续的监听器继续处理此事件。
    /// 监听器在注册时有参数控制它们处理事件的优先级
    /// </summary>
    public enum GameEventFlowState
    {
        /// <summary>
        /// 跳转到该事件的下一个监听器继续处理该事件！
        /// </summary>
        GoToNextEventFlow,
        /// <summary>
        /// 事件处理流程到此为止，跳过后续其他事件监听器的处理操作！
        /// </summary>
        EndOfEventFlow,
        /// <summary>
        /// 事件在触发监听后并处理完监听事件后需要删除掉监听器，就是用这个作为返回值，如果直接事件处理过程中删除事件监听器将导致后续监听器索引失效！
        /// </summary>
        GoToNextAndRemoveThis,
    }

    /// <summary>
    /// 游戏事件系统的事件类,  TODO 待修改  引用对象池
    /// </summary>
    public class EventListener 
    {
        // 定义一个公共整型变量EventID，用于存储事件的ID
        /// <summary>
        /// 事件的唯一标识符
        /// </summary>
        public int EventID;

        /// <summary>
        /// 事件触发时的回调函数，参数为BaseGameEvent类型
        /// </summary>
		public Action<BaseGameEvent> Callback;

		/// <summary>
		/// 事件的优先级
		/// </summary>
		private int eventPriority;

		/// <summary>
		/// 获取和设置事件的优先级，范围是0到100之间的整数
		/// </summary>
		public int EventPriority
		{
			get
			{
				return eventPriority;
			}
			set
			{
				if (eventPriority > 100)
					eventPriority = 100;
				else if (eventPriority < 0)
					eventPriority = 0;
				else
					eventPriority = value;
			}
		} 

        /// <summary>
        /// 生命周期依赖对象
        /// </summary>
        public GameObject LifeDepend;

        /// <summary>
        /// 事件是否为全局事件
        /// </summary>
        public bool IsGlobal;

        /// <summary>
        /// 事件唯一标识
        /// </summary>
        public long EventGUID;
	        
        /// <summary>
        ///	事件类型
        /// </summary>
        public Type EventType;

        /// <summary>
		/// 初始化事件监听器
		/// </summary>
		/// <param name="eventID">事件ID</param>
		/// <param name="evtPriority">事件优先级</param>
		/// <param name="callback">事件回调函数</param>
		/// <param name="lifeDepend">生命周期依赖对象</param>
		/// <param name="isGlobal">是否为全局事件</param>
		/// <param name="eventGUID">事件唯一标识</param>
		public void Init(int eventID, int evtPriority, Action<BaseGameEvent> callback, GameObject lifeDepend, bool isGlobal, long eventGUID)
		{
			this.EventID = eventID;
			this.EventPriority = evtPriority;
			this.Callback = callback;
			//callbackTargetStr = callback.Target != null ? callback.Target.ToString() : string.Empty,
			this.LifeDepend = lifeDepend;
			this.IsGlobal = isGlobal;
			this.EventGUID = eventGUID; // GUID每次new的时候自增1.
		}

        /// <summary>
        /// 返回事件监听器的字符串表示
        /// </summary>
        /// <returns>事件监听器的字符串表示</returns>
        public sealed override string ToString()
        {
            string str = StringBuilderEx.Inst.Append("eventID = ").Append(EventID).Append(" --- ")
            .Append("Callback = ").Append(Callback).Append(" --- ")
            .Append("Callback.Target = ").Append(Callback.Target == null ? "null" : Callback.Target).Append(" --- ")
            .Append("Callback.Method = ").Append(Callback.Method == null ? "null" : Callback.Method.ToString()).Append(" --- ")
            .Append("LifeDepend = ").Append(LifeDepend == null ? "null" : LifeDepend.name).Append(" --- ")
            .Append("IsGlobal = ").Append(IsGlobal).Append(" --- ")
            .Append("eventGUID = ").Append(EventGUID).Append(" --- ").ToString();
            return str;
        }
    }
}
