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

namespace GameFramework.Base
{
    public partial class EventPool<T> where T : BaseEventArgs
    {
        private sealed class Event : IReference
        {
            public object Sender
            {
                get;
                private set;
            }

            public T EventArgs
            {
                get;
                private set;
            }

            public Event()
            {
                Sender = null;
                EventArgs = null;
            }

            public static Event Create(object sender, T e)
            {
                Event eventNode = ReferencePool.Acquire<Event>();
                eventNode.Sender = sender;
                eventNode.EventArgs = e;

                return eventNode;
            }

            public void Clear()
            {
                Sender = null;
                EventArgs = null;
            }
        }
    }
}
