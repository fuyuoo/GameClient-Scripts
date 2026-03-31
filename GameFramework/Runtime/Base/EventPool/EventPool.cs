// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IEventManager.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IEventManager
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Base
{
    public partial class EventPool<T> where T : BaseEventArgs
    {
        private readonly Dictionary<int, EventHandler<T>> m_EventHandlers;
        private readonly Queue<Event> m_Events;

        private readonly EventMode m_EventMode;
        
        private EventHandler<T> m_DefaultHandler;

        /// <summary>
        /// 初始化事件池的新实例
        /// </summary>
        /// <param name="mode">事件池模式</param>
        public EventPool(EventMode mode)
        {
            m_EventHandlers = new Dictionary<int, EventHandler<T>>();
            m_Events = new Queue<Event>();

            m_EventMode = mode;
            
            m_DefaultHandler = null;
        }

        /// <summary>
        /// 事件数量。
        /// </summary>
        public int Count
        {
            get
            {
                return m_Events.Count;
            }
        }

        /// <summary>
        /// 事件池轮询
        /// </summary>
        /// <param name="elapseSeconds">逻辑流逝时间，以秒为单位</param>
        /// <param name="realElapseSeconds">真实流逝时间，以秒为单位</param>
        public void OnUpdate(float elapseSeconds, float realElapseSeconds)
        {
            while (m_Events.Count > 0)
            {
                Event eventNode = null;
                lock (m_Events)
                {
                    eventNode = m_Events.Dequeue();
                    HandleEvent(eventNode.Sender, eventNode.EventArgs);
                }

                ReferencePool.Release(eventNode);
            }
        }

        /// <summary>
        /// 关闭并清理事件池。
        /// </summary>
        public void Shutdown()
        {
            Clear();
            m_EventHandlers.Clear();
            m_DefaultHandler = null;
        }

        /// <summary>
        /// 清理事件。
        /// </summary>
        public void Clear()
        {
            lock (m_Events)
            {
                m_Events.Clear();
            }
        }
        
        /// <summary>
        /// 设置默认事件处理函数。
        /// </summary>
        /// <param name="handler"></param>
        public void SetDefaultHandler(EventHandler<T> handler)
        {
            m_DefaultHandler = handler;
        }

        /// <summary>
        /// 订阅事件处理函数。
        /// </summary>
        /// <param name="id">事件类型编号</param>
        /// <param name="handler">要订阅的事件处理函数</param>
        public void Register(int id, EventHandler<T> handler)
        {
            if (handler == null)
            {
                throw new FrameworkException("Event handler is invalid.");
            }

            EventHandler<T> eventHandler = null;
            if (!m_EventHandlers.TryGetValue(id, out eventHandler) || eventHandler == null)
            {
                m_EventHandlers[id] = handler;
            }
            else if ((m_EventMode & EventMode.AllowMultiHandler) == 0)
            {
                throw new FrameworkException(string.Format("Event '{0}' not allow multi handler.", id.ToString()));
            }
            else if ((m_EventMode & EventMode.AllowDuplicateHandler) == 0 && Check(id, handler))
            {
                throw new FrameworkException(string.Format("Event '{0}' not allow duplicate handler.", id.ToString()));
            }
            else
            {
                eventHandler += handler;
                m_EventHandlers[id] = eventHandler;
            }
        }

        /// <summary>
        /// 取消订阅事件处理函数
        /// </summary>
        /// <param name="id">事件类型编号</param>
        /// <param name="handler">要取消订阅的事件处理函数</param>
        public void Unregister(int id, EventHandler<T> handler)
        {
            if (handler == null)
            {
                throw new FrameworkException("Event handler is invalid.");
            }

            if (m_EventHandlers.ContainsKey(id))
            {
                m_EventHandlers[id] -= handler;
            }
        }

        /// <summary>
        /// 抛出事件，这个操作是线程安全的，即使不在主线程中抛出，也可保证在主线程中回调事件处理函数，但事件会在抛出后的下一帧分发
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        public void Send(object sender, T e)
        {
            Event eventNode = Event.Create(sender, e);
            lock (m_Events)
            {
                m_Events.Enqueue(eventNode);
            }
        }

        /// <summary>
        /// 抛出事件立即模式，这个操作不是线程安全的，事件会立刻分发
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        public void SendNow(object sender, T e)
        {
            HandleEvent(sender, e);
        }

        /// <summary>
        /// 处理事件结点
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void HandleEvent(object sender, T e)
        {
            EventHandler<T> handlers = null;
            if (m_EventHandlers.TryGetValue(e.Id, out handlers))
            {
                if (handlers != null)
                {
                    handlers(sender, e);
                    return;
                }
            } 
            else if (null != m_DefaultHandler)
            {
                m_DefaultHandler(sender, e);
            }

            // todo
            // if ((m_EventMode & EventMode.AllowNoHandler) == 0)
            // {
            //     throw new FrameworkException(string.Format("Event '{0}' not allow no handler.", e.Id));
            // }
        }

        /// <summary>
        /// 检查订阅事件处理函数
        /// </summary>
        /// <param name="id">事件类型编号</param>
        /// <param name="handler">要检查的事件处理函数</param>
        /// <returns>是否存在事件处理函数</returns>
        public bool Check(int id, EventHandler<T> handler)
        {
            if (handler == null)
            {
                throw new FrameworkException("Event handler is invalid!");
            }

            EventHandler<T> handlers = null;
            if (!m_EventHandlers.TryGetValue(id, out handlers))
            {
                return false;
            }

            if (handlers == null)
            {
                return false;
            }

            foreach (EventHandler<T> i in handlers.GetInvocationList())
            {
                if (i == handler)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
