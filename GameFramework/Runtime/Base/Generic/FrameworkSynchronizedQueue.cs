// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkSynchronizedQueue.cs
// Time:        2022-05-13 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: FrameworkSynchronizedQueue
// ========================================================================

using System.Collections.Generic;

namespace GameFramework.Base
{
    public class FrameworkSynchronizedQueue<T>
    {
        private Queue<T> m_Queue;
        private object m_LockObject;

        public FrameworkSynchronizedQueue()
        {
            m_LockObject = new object();
            m_Queue = new Queue<T>();
        }

        public FrameworkSynchronizedQueue(int count)
        {
            m_LockObject = new object();
            m_Queue = new Queue<T>(count);
        }

        public FrameworkSynchronizedQueue(IEnumerable<T> collection)
        {
            m_LockObject = new object();
            m_Queue = new Queue<T>(collection);
        }

        public int Count
        {
            get
            {
                lock (m_LockObject)
                {
                    return m_Queue.Count;
                }
            }
        }

        public void Clear()
        {
            lock (m_LockObject)
            {
                m_Queue.Clear();
            }
        }

        public bool Contains(T obj)
        {
            lock (m_LockObject)
            {
                return m_Queue.Contains(obj);
            }
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            lock (m_LockObject)
            {
                m_Queue.CopyTo(array, arrayIndex);
            }
        }

        public void Enqueue(T value)
        {
            lock (m_LockObject)
            {
                m_Queue.Enqueue(value);
            }
        }

        public T Dequeue()
        {
            lock (m_LockObject)
            {
                return m_Queue.Dequeue();
            }
        }

        public T Peek()
        {
            lock (m_LockObject)
            {
                return m_Queue.Peek();
            }
        }

        public T[] ToArray()
        {
            lock (m_LockObject)
            {
                return m_Queue.ToArray();
            }
        }

        public void TrimExcess()
        {
            lock (m_LockObject)
            {
                m_Queue.TrimExcess();
            }
        }
    }
}
