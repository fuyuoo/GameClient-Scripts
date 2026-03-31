// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ObjectRef.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ObjectRef
// ========================================================================

using System;
using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    internal class ObjectRef<T> : IReference where T : ObjectBase
    {
        /// <summary>
        /// 目标对象。
        /// </summary>
        private T m_Object;

        /// <summary>
        /// 引用数量。
        /// </summary>
        private int m_SpawnCount;

        /// <summary>
        /// 初始化内部对象的新实例。
        /// </summary>
        public ObjectRef()
        {
            m_Object = null;
            m_SpawnCount = 0;
        }

        /// <summary>
        /// 获取对象名称。
        /// </summary>
        public string Name
        {
            get { return m_Object.Name; }
        }

        /// <summary>
        /// 获取对象是否被加锁。
        /// </summary>
        public bool Locked
        {
            get { return m_Object.Locked; }
            internal set { m_Object.Locked = value; }
        }

        /// <summary>
        /// 获取对象的优先级。
        /// </summary>
        public int Priority
        {
            get { return m_Object.Priority; }
            internal set { m_Object.Priority = value; }
        }

        /// <summary>
        /// 获取自定义释放检查标记。
        /// </summary>
        public bool CustomCanReleaseFlag
        {
            get { return m_Object.CustomCanReleaseFlag; }
        }

        /// <summary>
        /// 获取对象上次使用时间。
        /// </summary>
        public DateTime LastUseTime
        {
            get { return m_Object.LastUseTime; }
        }

        /// <summary>
        /// 获取对象是否正在使用。
        /// </summary>
        public bool IsInUse
        {
            get { return m_SpawnCount > 0; }
        }

        /// <summary>
        /// 获取对象的获取计数。
        /// </summary>
        public int SpawnCount
        {
            get { return m_SpawnCount; }
        }

        /// <summary>
        /// 创建内部对象。
        /// </summary>
        /// <param name="obj">对象。</param>
        /// <param name="spawned">对象是否已被获取。</param>
        /// <returns>创建的内部对象。</returns>
        public static ObjectRef<T> Create(T obj, bool spawned)
        {
            if (obj == null)
            {
                throw new FrameworkException("Object is invalid.");
            }

            ObjectRef<T> internalObject = ReferencePool.Acquire<ObjectRef<T>>();
            internalObject.m_Object = obj;
            internalObject.m_SpawnCount = spawned ? 1 : 0;
            if (spawned)
            {
                obj.OnSpawn();
            }

            return internalObject;
        }

        /// <summary>
        /// 清理内部对象。
        /// </summary>
        public void Clear()
        {
            m_Object = null;
            m_SpawnCount = 0;
        }

        /// <summary>
        /// 查看对象。
        /// </summary>
        /// <returns>对象。</returns>
        public T Peek()
        {
            return m_Object;
        }

        /// <summary>
        /// 获取对象。
        /// </summary>
        /// <returns>对象。</returns>
        public T Spawn()
        {
            if (m_Object == null)
            {
                throw new FrameworkException("Object is invalid.");
            }
            
            m_SpawnCount++;
            m_Object.LastUseTime = DateTime.Now;
            m_Object.OnSpawn();

            return m_Object;
        }

        /// <summary>
        /// 回收对象。
        /// </summary>
        public void Unspawn()
        {
            if (m_SpawnCount <= 0)
            {
                throw new FrameworkException(Utility.Text.Format("Object '{0}' spawn count is less than 0.", Name));
            }

            if (m_Object == null)
            {
                throw new FrameworkException("Object is invalid.");
            }
            
            m_Object.OnUnspawn();
            m_Object.LastUseTime = DateTime.Now;
            m_SpawnCount--;
        }

        /// <summary>
        /// 释放对象。
        /// </summary>
        /// <param name="isShutdown">是否是关闭对象池时触发。</param>
        public void Release(bool isShutdown)
        {
            if (m_Object != null)
            {
                m_Object.Release(isShutdown);
                ReferencePool.Release(m_Object);
            }
        }
    }
}