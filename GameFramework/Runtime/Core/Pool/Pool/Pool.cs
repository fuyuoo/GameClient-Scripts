// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Pool.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: Pool<T>
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;

namespace GameFramework.Core
{
    public class Pool<T> : PoolBase, IPool<T> where T : ObjectBase
    {
        private readonly FrameworkMultiDictionary<string, ObjectRef<T>> m_Objects;
        private readonly Dictionary<object, ObjectRef<T>> m_ObjectMap;

        private readonly List<T> m_CachedCanReleaseObjects;
        private readonly List<T> m_CachedToReleaseObjects;

        private readonly ReleaseObjectFilterDelegate<T> m_DefaultReleaseObjectFilterCallback;

        private readonly bool m_AllowMultiSpawn;

        private float m_AutoReleaseInterval;
        private int m_Capacity;
        private float m_ExpireTime;
        private int m_Priority;
        private float m_AutoReleaseTime;

        private bool m_IsValid;

        /// <summary>
        /// 初始化对象池的新实例。
        /// </summary>
        /// <param name="name">对象池名称。</param>
        /// <param name="allowMultiSpawn">是否允许对象被多次获取。</param>
        /// <param name="autoReleaseInterval">对象池自动释放可释放对象的间隔秒数。</param>
        /// <param name="capacity">对象池的容量。</param>
        /// <param name="expireTime">对象池对象过期秒数。</param>
        /// <param name="priority">对象池的优先级。</param>
        public Pool(string name, bool allowMultiSpawn, float autoReleaseInterval, int capacity, float expireTime, int priority) : base(name)
        {
            m_Objects = new FrameworkMultiDictionary<string, ObjectRef<T>>();
            m_ObjectMap = new Dictionary<object, ObjectRef<T>>();
            m_CachedCanReleaseObjects = new List<T>();
            m_CachedToReleaseObjects = new List<T>();
            m_DefaultReleaseObjectFilterCallback = DefaultReleaseObjectFilterCallback;
            m_AllowMultiSpawn = allowMultiSpawn;
            m_AutoReleaseInterval = autoReleaseInterval;
            Capacity = capacity;
            ExpireTime = expireTime;
            m_Priority = priority;
            m_AutoReleaseTime = 0f;

            m_IsValid = true;
        }

        /// <summary>
        /// 获取对象池对象类型。
        /// </summary>
        public override Type ObjectType
        {
            get
            {
                return typeof(T);
            }
        }

        /// <summary>
        /// 获取对象池中对象的数量。
        /// </summary>
        public override int Count
        {
            get
            {
                return m_Objects.Count;
            }
        }

        /// <summary>
        /// 获取对象池中能被释放的对象的数量。
        /// </summary>
        public override int CanReleaseCount
        {
            get
            {
                GetCanReleaseObjects(m_CachedCanReleaseObjects);

                return m_CachedCanReleaseObjects.Count;
            }
        }

        /// <summary>
        /// 获取是否允许对象被多次获取。
        /// </summary>
        public override bool AllowMultiSpawn
        {
            get
            {
                return m_AllowMultiSpawn;
            }
        }

        /// <summary>
        /// 获取或设置对象池自动释放可释放对象的间隔秒数。
        /// </summary>
        public override float AutoReleaseInterval
        {
            get
            {
                return m_AutoReleaseInterval;
            }
            set
            {
                m_AutoReleaseInterval = value;
            }
        }

        /// <summary>
        /// 获取或设置对象池的容量。
        /// </summary>
        public override int Capacity
        {
            get
            {
                return m_Capacity;
            }
            set
            {
                if (value < 0)
                {
                    throw new FrameworkException("Capacity is invalid.");
                }

                if (m_Capacity == value)
                {
                    return;
                }

                m_Capacity = value;
                Release();
            }
        }

        /// <summary>
        /// 获取或设置对象池对象过期秒数。
        /// </summary>
        public override float ExpireTime
        {
            get
            {
                return m_ExpireTime;
            }

            set
            {
                if (value < 0f)
                {
                    throw new FrameworkException("ExpireTime is invalid.");
                }

                if (ExpireTime == value)
                {
                    return;
                }

                m_ExpireTime = value;
                Release();
            }
        }

        /// <summary>
        /// 获取或设置对象池的优先级。
        /// </summary>
        public override int Priority
        {
            get
            {
                return m_Priority;
            }
            set
            {
                m_Priority = value;
            }
        }

        /// <summary>
        /// 对象池是否有效。
        /// </summary>
        public override bool IsValid
        {
            get
            {
                return m_IsValid;
            }
        }

        /// <summary>
        /// 创建对象。
        /// </summary>
        /// <param name="obj">对象。</param>
        /// <param name="spawned">对象是否已被获取。</param>
        public void Register(T obj, bool spawned)
        {
            if (!IsValid)
            {
                throw new FrameworkException("Pool is invalid.");
            }

            if (obj == null)
            {
                throw new FrameworkException("Object is invalid.");
            }

            ObjectRef<T> internalObject = ObjectRef<T>.Create(obj, spawned);
            m_Objects.Add(obj.Name, internalObject);
            m_ObjectMap.Add(obj.Target, internalObject);
            if (Count > m_Capacity)
            {
                Release();
            }
        }

        /// <summary>
        /// 检查对象。
        /// </summary>
        /// <returns>要检查的对象是否存在。</returns>
        public bool CanSpawn()
        {
            return CanSpawn(string.Empty);
        }

        /// <summary>
        /// 检查对象。
        /// </summary>
        /// <param name="name">对象名称。</param>
        /// <returns>要检查的对象是否存在。</returns>
        public bool CanSpawn(string name)
        {
            FrameworkLinkedListRange<ObjectRef<T>> objectRange;
            if (m_Objects.TryGetValue(name, out objectRange))
            {
                foreach (ObjectRef<T> internalObject in objectRange)
                {
                    if (m_AllowMultiSpawn || !internalObject.IsInUse)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        
        /// <summary>
        /// 获取指定名字的数量
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public int GetCountByName(string name)
        {
            if (m_Objects!= null && m_Objects.TryGetValue(name, out var objectRange))
            {
                return objectRange.Count;
            }
            return 0;
        }

        /// <summary>
        /// 获取对象。
        /// </summary>
        /// <returns>要获取的对象。</returns>
        public T Spawn()
        {
            return Spawn(string.Empty);
        }

        /// <summary>
        /// 获取对象。
        /// </summary>
        /// <param name="name">对象名称。</param>
        /// <returns>要获取的对象。</returns>
        public T Spawn(string name)
        {
            if (!IsValid)
            {
                throw new FrameworkException("Pool is invalid.");
            }

            FrameworkLinkedListRange<ObjectRef<T>> objectRange;
            if (m_Objects.TryGetValue(name, out objectRange))
            {
                foreach (ObjectRef<T> internalObject in objectRange)
                {
                    if (m_AllowMultiSpawn || !internalObject.IsInUse)
                    {
                        return internalObject.Spawn();
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 回收对象。
        /// </summary>
        /// <param name="obj">要回收的对象。</param>
        public void Unspawn(T obj)
        {
            if (obj == null)
            {
                throw new FrameworkException("Object is invalid.");
            }

            Unspawn(obj.Target);
        }

        /// <summary>
        /// 回收对象。
        /// </summary>
        /// <param name="target">要回收的对象。</param>
        public void Unspawn(object target)
        {
            if (target == null)
            {
                throw new FrameworkException("Target is invalid.");
            }

            ObjectRef<T> internalObject = GetObject(target);
            if (internalObject != null)
            {
                internalObject.Unspawn();
                if (Count > m_Capacity && internalObject.SpawnCount <= 0)
                {
                    Release();
                }
            }
            else
            {
                throw new FrameworkException("Can't find target in pool '{0}', target type is '{1}', target value is '{2}'.", Name, target.GetType().FullName, target);
            }
        }

        /// <summary>
        /// 设置对象是否被加锁。
        /// </summary>
        /// <param name="obj">要设置被加锁的对象。</param>
        /// <param name="locked">是否被加锁。</param>
        public void SetLocked(T obj, bool locked)
        {
            if (obj == null)
            {
                throw new FrameworkException("Object is invalid.");
            }

            SetLocked(obj.Target, locked);
        }

        /// <summary>
        /// 设置对象是否被加锁。
        /// </summary>
        /// <param name="target">要设置被加锁的对象。</param>
        /// <param name="locked">是否被加锁。</param>
        public void SetLocked(object target, bool locked)
        {
            if (target == null)
            {
                throw new FrameworkException("Target is invalid.");
            }

            ObjectRef<T> internalObject = GetObject(target);
            if (internalObject != null)
            {
                internalObject.Locked = locked;
            }
            else
            {
                throw new FrameworkException(Utility.Text.Format("Can not find target in pool '{0}', target type is '{1}', target value is '{2}'.", Name, target.GetType().FullName,
                        target.ToString()));
            }
        }

        /// <summary>
        /// 设置对象的优先级。
        /// </summary>
        /// <param name="obj">要设置优先级的对象。</param>
        /// <param name="priority">优先级。</param>
        public void SetPriority(T obj, int priority)
        {
            if (obj == null)
            {
                throw new FrameworkException("Object is invalid.");
            }

            SetPriority(obj.Target, priority);
        }

        /// <summary>
        /// 设置对象的优先级。
        /// </summary>
        /// <param name="target">要设置优先级的对象。</param>
        /// <param name="priority">优先级。</param>
        public void SetPriority(object target, int priority)
        {
            if (target == null)
            {
                throw new FrameworkException("Target is invalid.");
            }

            ObjectRef<T> internalObject = GetObject(target);
            if (internalObject != null)
            {
                internalObject.Priority = priority;
            }
            else
            {
                throw new FrameworkException(Utility.Text.Format("Can not find target in pool '{0}', target type is '{1}', target value is '{2}'.", Name, target.GetType().FullName, target.ToString()));
            }
        }

        /// <summary>
        /// 释放对象池中的可释放对象。
        /// </summary>
        public override void Release()
        {
            Release(Count - m_Capacity, m_DefaultReleaseObjectFilterCallback);
        }

        /// <summary>
        /// 释放对象池中的可释放对象。
        /// </summary>
        /// <param name="toReleaseCount">尝试释放对象数量。</param>
        public override void Release(int toReleaseCount)
        {
            Release(toReleaseCount, m_DefaultReleaseObjectFilterCallback);
        }

        /// <summary>
        /// 释放对象池中的可释放对象。
        /// </summary>
        /// <param name="releaseObjectFilterCallback"></param>
        public void Release(ReleaseObjectFilterDelegate<T> releaseObjectFilterCallback)
        {
            Release(Count - m_Capacity, releaseObjectFilterCallback);
        }

        /// <summary>
        /// 释放对象池中的可释放对象。
        /// </summary>
        /// <param name="toReleaseCount"></param>
        /// <param name="releaseObjectFilterCallback"></param>
        public void Release(int toReleaseCount, ReleaseObjectFilterDelegate<T> releaseObjectFilterCallback)
        {
            if (releaseObjectFilterCallback == null)
            {
                throw new FrameworkException("Release object filter callback is invalid.");
            }

            if (toReleaseCount < 0)
            {
                toReleaseCount = 0;
            }

            DateTime expireTime = DateTime.MinValue;
            if (m_ExpireTime < float.MaxValue)
            {
                expireTime = DateTime.Now.AddSeconds(-m_ExpireTime);
            }

            m_AutoReleaseTime = 0f;
            GetCanReleaseObjects(m_CachedCanReleaseObjects);
            List<T> toReleaseObjects = releaseObjectFilterCallback(m_CachedCanReleaseObjects, toReleaseCount, expireTime);
            if (toReleaseObjects == null || toReleaseObjects.Count <= 0)
            {
                return;
            }

            foreach (T toReleaseObject in toReleaseObjects)
            {
                ReleaseObject(toReleaseObject);
            }
        }

        /// <summary>
        /// 释放对象池中的所有未使用对象。
        /// </summary>
        public override void ReleaseAllUnused(bool isShutdown = false)
        {
            m_AutoReleaseTime = 0f;
            GetCanReleaseObjects(m_CachedCanReleaseObjects);
            foreach (T toReleaseObject in m_CachedCanReleaseObjects)
            {
                ReleaseObject(toReleaseObject, isShutdown);
            }
        }

        internal override void Update(float elapseSeconds, float realElapseSeconds)
        {
            m_AutoReleaseTime += realElapseSeconds;
            if (m_AutoReleaseTime < m_AutoReleaseInterval)
            {
                return;
            }

            Release();
        }

        private ObjectRef<T> GetObject(object target)
        {
            if (target == null)
            {
                throw new FrameworkException("Target is invalid.");
            }

            ObjectRef<T> internalObject = null;
            if (m_ObjectMap.TryGetValue(target, out internalObject))
            {
                return internalObject;
            }

            return null;
        }

        private void ReleaseObject(T obj, bool isShutdown = false)
        {
            if (obj == null)
            {
                throw new FrameworkException("Object is invalid.");
            }

            ObjectRef<T> internalObject = GetObject(obj.Target);
            if (internalObject == null)
            {
                throw new FrameworkException("Can not release object which is not found.");
            }

            m_Objects.Remove(obj.Name, internalObject);
            m_ObjectMap.Remove(obj.Target);

            internalObject.Release(isShutdown);
            ReferencePool.Release(internalObject);
        }

        private void GetCanReleaseObjects(List<T> results)
        {
            if (results == null)
            {
                throw new FrameworkException("Results is invalid.");
            }

            results.Clear();
            foreach (KeyValuePair<object, ObjectRef<T>> objectInMap in m_ObjectMap)
            {
                ObjectRef<T> internalObject = objectInMap.Value;
                if (internalObject == null)
                {
                    GameLog.LogError(string.Format("[Pool] pool {0} may be a problem", Name));
                }
                else
                {
                    if (internalObject.IsInUse || internalObject.Locked || !internalObject.CustomCanReleaseFlag)
                    {
                        continue;
                    }
                    results.Add(internalObject.Peek());
                }
            }
        }

        private List<T> DefaultReleaseObjectFilterCallback(List<T> candidateObjects, int toReleaseCount, DateTime expireTime)
        {
            m_CachedToReleaseObjects.Clear();
            if (expireTime > DateTime.MinValue)
            {
                for (int i = candidateObjects.Count - 1; i >= 0; i--)
                {
                    if (candidateObjects[i].LastUseTime <= expireTime)
                    {
                        m_CachedToReleaseObjects.Add(candidateObjects[i]);
                        candidateObjects.RemoveAt(i);

                        continue;
                    }
                }

                toReleaseCount -= m_CachedToReleaseObjects.Count;
            }

            for (int i = 0; toReleaseCount > 0 && i < candidateObjects.Count; i++)
            {
                for (int j = i + 1; j < candidateObjects.Count; j++)
                {
                    if (candidateObjects[i].Priority > candidateObjects[j].Priority || candidateObjects[i].Priority == candidateObjects[j].Priority &&
                        candidateObjects[i].LastUseTime > candidateObjects[j].LastUseTime)
                    {
                        T temp = candidateObjects[i];
                        candidateObjects[i] = candidateObjects[j];
                        candidateObjects[j] = temp;
                    }
                }

                m_CachedToReleaseObjects.Add(candidateObjects[i]);
                toReleaseCount--;
            }

            return m_CachedToReleaseObjects;
        }

        internal override void Shutdown()
        {
            foreach (KeyValuePair<object, ObjectRef<T>> objectInMap in m_ObjectMap)
            {
                objectInMap.Value.Release(true);
                ReferencePool.Release(objectInMap.Value);
            }

            m_Objects.Clear();
            m_ObjectMap.Clear();

            m_CachedCanReleaseObjects.Clear();
            m_CachedToReleaseObjects.Clear();

            m_IsValid = false;
        }
    }
}
