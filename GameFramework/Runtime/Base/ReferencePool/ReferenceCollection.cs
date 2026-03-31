// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    RefCollection.cs
// Time:        2021-07-02 10:10:48
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 引用集合对象封装。
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Base
{
    public class ReferenceCollection
    {
        private readonly Queue<IReference> m_RefQueue;
        private readonly Type m_RefType;

        private Queue<IReference> RefQueue
        {
            get
            {
                return m_RefQueue;
            }
        }

        public Type RefType
        {
            get
            {
                return m_RefType;
            }
        }

        public int UsingRefCount
        {
            get;
            private set;
        }

        public int AcquireRefCount
        {
            get;
            private set;
        }

        public int ReleaseRefCount
        {
            get;
            private set;
        }

        public int AddRefCount
        {
            get;
            private set;
        }

        public int RemoveRefCount
        {
            get;
            private set;
        }
        
        public int UnusedCount
        {
            get
            {
                if (m_RefQueue != null)
                {
                    lock (m_RefQueue)
                    {
                        return m_RefQueue.Count;
                    }
                }
                return 0;
            }
        }

        public ReferenceCollection(Type refType)
        {
            m_RefQueue = new Queue<IReference>();
            m_RefType = refType;
            UsingRefCount = 0;
            AcquireRefCount = 0;
            ReleaseRefCount = 0;
            AddRefCount = 0;
            RemoveRefCount = 0;
        }

        public T Acquire<T>() where T : class, IReference, new()
        {
            if (typeof(T) != RefType)
            {
                throw new FrameworkException(string.Format("Type = {0} is invalid.", typeof(T)));
            }

            UsingRefCount++;
            AcquireRefCount++;
            lock (m_RefQueue)
            {
                if (m_RefQueue.Count > 0)
                {
                    return (T) m_RefQueue.Dequeue();
                }
            }

            AddRefCount++;

            return new T();
        }

        public IReference Acquire()
        {
            lock (m_RefQueue)
            {
                if (m_RefQueue.Count > 0)
                {
                    return m_RefQueue.Dequeue();
                }
            }

            AddRefCount++;

            return (IReference) Activator.CreateInstance(RefType);
        }

        public void Release(IReference reference)
        {
            reference.Clear();
            lock (m_RefQueue)
            {
                if (m_RefQueue.Contains(reference))
                {
                    throw new FrameworkException("The reference has been released.");
                }

                m_RefQueue.Enqueue(reference);
            }

            UsingRefCount--;
            ReleaseRefCount++;
        }

        public void Add<T>(int count) where T : class, IReference, new()
        {
            if (typeof(T) != RefType)
            {
                throw new FrameworkException(string.Format("Type={0} is invalid.", typeof(T)));
            }

            lock (m_RefQueue)
            {
                AddRefCount += count;
                while (count-- > 0)
                {
                    m_RefQueue.Enqueue(new T());
                }
            }
        }

        public void Add(Type refType, int count)
        {
            lock (m_RefQueue)
            {
                AddRefCount += count;
                while (count-- > 0)
                {
                    m_RefQueue.Enqueue((IReference) Activator.CreateInstance(RefType));
                }
            }
        }

        public void Remove(int count)
        {
            lock (m_RefQueue)
            {
                if (count > m_RefQueue.Count)
                {
                    count = m_RefQueue.Count;
                }

                RemoveRefCount += count;
                while (count-- > 0)
                {
                    m_RefQueue.Dequeue();
                }
            }
        }

        public void RemoveAll()
        {
            lock (m_RefQueue)
            {
                RemoveRefCount += m_RefQueue.Count;
                m_RefQueue.Clear();
            }
        }
    }
}