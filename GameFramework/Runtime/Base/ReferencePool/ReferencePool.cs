// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    RefPool.cs
// Time:        2021-07-02 10:09:22
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 通用的引用池静态类。
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Base
{
    public static class ReferencePool
    {
        private static readonly Dictionary<Type, ReferenceCollection> m_RefCollection;
        private static readonly Dictionary<Type, RefTypePropertyAttribute> m_RefPropertyCollection;

        private static readonly int s_DefaultMaxCapacity = 30;

        static ReferencePool()
        {
            m_RefCollection = new Dictionary<Type, ReferenceCollection>();
            m_RefPropertyCollection = new Dictionary<Type, RefTypePropertyAttribute>();
        }

        public static int Count
        {
            get
            {
                lock (m_RefCollection)
                {
                    return m_RefCollection.Count;
                }
            }
        }

        public static Dictionary<Type, ReferenceCollection> RefCollection
        {
            get
            {
                if (m_RefCollection != null)
                {
                    lock (m_RefCollection)
                    {
                        return m_RefCollection;
                    }
                }
                return null;
            }
        }

        public static void ClearAll()
        {
            lock (m_RefCollection)
            {
                foreach (KeyValuePair<Type, ReferenceCollection> pair in m_RefCollection)
                {
                    pair.Value.RemoveAll();
                }

                m_RefCollection.Clear();
            }
        }

        public static T Acquire<T>() where T : class, IReference, new()
        {
            return GetRefCollection(typeof(T)).Acquire<T>();
        }

        public static IReference Acquire(Type refType)
        {
            return GetRefCollection(refType).Acquire();
        }

        public static void Add<T>(int count) where T : class, IReference, new()
        {
            GetRefCollection(typeof(T)).Add<T>(count);
        }

        public static void Add(Type refType, int count)
        {
            GetRefCollection(refType).Add(refType, count);
        }

        public static void Release(IReference refObj)
        {
            GetRefCollection(refObj.GetType()).Release(refObj);
        }

        public static void Remove<T>(int count) where T : class, IReference
        {
            GetRefCollection(typeof(T)).Remove(count);
        }

        public static void Remove(Type refType, int count)
        {
            GetRefCollection(refType).Remove(count);
        }

        public static void RemoveAll<T>() where T : class, IReference
        {
            GetRefCollection(typeof(T)).RemoveAll();
        }

        public static void RemoveAll(Type refType)
        {
            GetRefCollection(refType).RemoveAll();
        }

        /// <summary>
        /// 移除所有预警的对象。
        /// </summary>
        /// <param name="maxCapacity"></param>
        public static void RemoveAllOverCapacityByCount(int maxCapacity)
        {
            lock (m_RefCollection)
            {
                foreach (KeyValuePair<Type, ReferenceCollection> pair in m_RefCollection)
                {
                    int removeCount = pair.Value.UnusedCount - maxCapacity;
                    if (removeCount > 0)
                    {
                        pair.Value.Remove(removeCount);
                    }
                }
            }
        }

        public static void RemoveAllOverCapacity()
        {
            lock (m_RefCollection)
            {
                foreach (KeyValuePair<Type, ReferenceCollection> pair in m_RefCollection)
                {
                    RefTypePropertyAttribute property;
                    if (!m_RefPropertyCollection.TryGetValue(pair.Key, out property))
                    {
                        object[] propertyObjs = pair.Key.GetCustomAttributes(typeof(RefTypePropertyAttribute), false);
                        object propertyObj = propertyObjs.Length > 0 ? propertyObjs[0] : null;
                        if (propertyObj != null)
                        {
                            property = propertyObj as RefTypePropertyAttribute;
                            m_RefPropertyCollection.Add(pair.Key, property);
                        }
                    }

                    int removeCount = 0; 
                    if (property != null)
                    {
                        removeCount = pair.Value.UnusedCount - property.MaxCapacity;
                    }
                    else
                    {
                        removeCount = pair.Value.UnusedCount - s_DefaultMaxCapacity;
                    }
                    if (removeCount > 0)
                    {
                        pair.Value.Remove(removeCount);
                    }
                }
            }
        }

        /// <summary>
        /// 移除所有对象池中未使用对象。
        /// </summary>
        public static void RemoveAllUnused()
        {
            lock (m_RefCollection)
            {
                foreach (KeyValuePair<Type, ReferenceCollection> pair in m_RefCollection)
                {
                    pair.Value.RemoveAll();
                }
            }
        }

        private static ReferenceCollection GetRefCollection(Type refType)
        {
            if (refType == null)
            {
                throw new FrameworkException("RefType is invalid.");
            }

            ReferenceCollection refCollection;
            lock (m_RefCollection)
            {
                if (!m_RefCollection.TryGetValue(refType, out refCollection))
                {
                    refCollection = new ReferenceCollection(refType);
                    m_RefCollection.Add(refType, refCollection);
                }
            }
            return refCollection;
        }
    }
}