// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PoolManager.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PoolManager 对象池管理类
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
	public class PoolManager : FrameworkManagerBase<PoolManager>, IPoolManager
	{
		private const int DefCapacity = int.MaxValue;
		private const float DefExpireTime = float.MaxValue;
		private const int DefPriority = 0;

		private readonly Dictionary<TypeNamePair, PoolBase> m_Pools;
		private readonly List<PoolBase> m_CachedAllObjectPools;

		/// <summary>
		/// 初始化对象池管理器的新实例。
		/// </summary>
		public PoolManager()
		{
			m_Pools = new Dictionary<TypeNamePair, PoolBase>();
			m_CachedAllObjectPools = new List<PoolBase>();
		}

		/// <summary>
		/// 当前对象池数量。
		/// </summary>
		public int Count
		{
			get { return m_Pools.Count; }
		}

		/// <summary>
		/// 是否存在对象池。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public bool HasPool<T>() where T : ObjectBase
		{
			return InternalHasPool(new TypeNamePair(typeof(T)));
		}

		/// <summary>
		/// 是否存在对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public bool HasPool<T>(string name) where T : ObjectBase
		{
			return InternalHasPool(new TypeNamePair(typeof(T), name));
		}

		/// <summary>
		/// 是否存在对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public bool HasPool(Type objectType)
		{
			if (objectType == null)
			{
				throw new FrameworkException("Object type is invalid.");
			}

			if (!typeof(ObjectBase).IsAssignableFrom(objectType))
			{
				throw new FrameworkException(Utility.Text.Format("Object type '{0}' is invalid.", objectType.FullName));
			}

			return InternalHasPool(new TypeNamePair(objectType));
		}

		/// <summary>
		/// 是否存在对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public bool HasPool(Type objectType, string name)
		{
			if (objectType == null)
			{
				throw new FrameworkException("Object type is invalid.");
			}

			if (!typeof(ObjectBase).IsAssignableFrom(objectType))
			{
				throw new FrameworkException(Utility.Text.Format("Object type '{0}' is invalid.", objectType.FullName));
			}

			return InternalHasPool(new TypeNamePair(objectType, name));
		}

		/// <summary>
		/// 内部是否存在对象池。
		/// </summary>
		/// <param name="typeNamePair"></param>
		/// <returns></returns>
		private bool InternalHasPool(TypeNamePair typeNamePair)
		{
			return m_Pools.ContainsKey(typeNamePair);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public IPool<T> CreatePool<T>(int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime,
				int priority) where T : ObjectBase
		{
			return InternalCreatePool<T>(string.Empty, capacity, allowMultiSpawn, autoReleaseInterval, expireTime,
					priority);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public IPool<T> CreatePool<T>(string name, int capacity, bool allowMultiSpawn, float autoReleaseInterval,
				float expireTime, int priority) where T : ObjectBase
		{
			return InternalCreatePool<T>(name, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public IPool<T> CreatePool<T>(string name, int capacity, bool allowMultiSpawn) where T : ObjectBase
		{
			return InternalCreatePool<T>(name, capacity, allowMultiSpawn, DefExpireTime, DefExpireTime, DefPriority);
		}

		/// <summary>
		/// 创建对象池接口。
		/// </summary>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <returns></returns>
		public PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval,
				float expireTime, int priority)
		{
			return InternalCreatePool(string.Empty, objectType, capacity, allowMultiSpawn, autoReleaseInterval,
					expireTime, priority);
		}

		/// <summary>
		/// 创建对象池接口。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <returns></returns>
		public PoolBase CreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn,
				float autoReleaseInterval, float expireTime, int priority)
		{
			return InternalCreatePool(name, objectType, capacity, allowMultiSpawn, autoReleaseInterval, expireTime,
					priority);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <returns></returns>
		public PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn)
		{
			return InternalCreatePool(string.Empty, objectType, capacity, allowMultiSpawn, DefExpireTime, DefExpireTime,
					DefPriority);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <returns></returns>
		public PoolBase CreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn)
		{
			return InternalCreatePool(name, objectType, capacity, allowMultiSpawn, DefExpireTime, DefExpireTime,
					DefPriority);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="capacity"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// public IPool<T> CreatePool<T>(string name, bool allowMultiSpawn, int capacity, float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase
		// {
		//     return (IPool<T>) CreatePool(name, typeof(T), allowMultiSpawn, capacity, autoReleaseInterval, expireTime, priority);
		// }

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="capacity"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// public IPool<T> CreatePool<T>(string name, bool allowMultiSpawn, int capacity) where T : ObjectBase
		// {
		//     return CreatePool<T>(name, allowMultiSpawn, capacity, DefExpireTime, DefExpireTime, DefPriority);
		// }

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="capacity"></param>
		/// <returns></returns>
		// public PoolBase CreatePool(string name, Type objectType, bool allowMultiSpawn, int capacity)
		// {
		//     return CreatePool(name, objectType, allowMultiSpawn, capacity, DefExpireTime, DefExpireTime, DefPriority);
		// }

		// public PoolBase CreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority)
		// {
		//     return InternalCreatePool(name, objectType, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
		// }

		/// <summary>
		/// 内部创建对象池对象。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		private IPool<T> InternalCreatePool<T>(string name, int capacity, bool allowMultiSpawn,
				float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase
		{
			TypeNamePair typeNamePair = new TypeNamePair(typeof(T), name);
			if (HasPool<T>(name))
			{
				throw new FrameworkException(Utility.Text.Format("Already exist object pool '{0}'.",
						typeNamePair.ToString()));
			}

			Pool<T> objectPool =
					new Pool<T>(name, allowMultiSpawn, autoReleaseInterval, capacity, expireTime, priority);
			m_Pools.Add(typeNamePair, objectPool);
			return objectPool;
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="capacity"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		private PoolBase InternalCreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn,
				float autoReleaseInterval, float expireTime, int priority)
		{
			if (objectType == null)
			{
				throw new FrameworkException("Object type is invalid.");
			}

			if (!typeof(ObjectBase).IsAssignableFrom(objectType))
			{
				throw new FrameworkException(Utility.Text.Format("Object type '{0}' is invalid.", objectType.FullName));
			}

			TypeNamePair typeNamePair = new TypeNamePair(objectType, name);
			if (HasPool(objectType, name))
			{
				throw new FrameworkException(Utility.Text.Format("Already exist object pool '{0}'.",
						typeNamePair.ToString()));
			}

			Type poolType = typeof(Pool<>).MakeGenericType(objectType);
			PoolBase pool = (PoolBase)Activator.CreateInstance(poolType, name, allowMultiSpawn, autoReleaseInterval,
					capacity, expireTime, priority);

			m_Pools.Add(typeNamePair, pool);

			return pool;
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public bool DeletePool<T>() where T : ObjectBase
		{
			return InternalDeletePool(new TypeNamePair(typeof(T)));
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="name"></param>
		/// <returns></returns>
		public bool DeletePool<T>(string name) where T : ObjectBase
		{
			return InternalDeletePool(new TypeNamePair(typeof(T), name));
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <returns></returns>
		public bool DeletePool(Type objectType)
		{
			if (objectType == null)
			{
				throw new FrameworkException("Object type is invalid.");
			}

			if (!typeof(ObjectBase).IsAssignableFrom(objectType))
			{
				throw new FrameworkException(Utility.Text.Format("Object type '{0}' is invalid.", objectType.FullName));
			}

			return InternalDeletePool(new TypeNamePair(objectType));
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public bool DeletePool(Type objectType, string name)
		{
			if (objectType == null)
			{
				throw new FrameworkException("Object type is invalid.");
			}

			if (!typeof(ObjectBase).IsAssignableFrom(objectType))
			{
				throw new FrameworkException(Utility.Text.Format("Object type '{0}' is invalid.", objectType.FullName));
			}

			return InternalDeletePool(new TypeNamePair(objectType, name));
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="pool"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public bool DeletePool<T>(IPool<T> pool) where T : ObjectBase
		{
			if (pool == null)
			{
				throw new FrameworkException("Object pool is invalid.");
			}

			return InternalDeletePool(new TypeNamePair(typeof(T), pool.Name));
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="pool"></param>
		/// <returns></returns>
		public bool DeletePool(PoolBase pool)
		{
			if (pool == null)
			{
				throw new FrameworkException("Object pool is invalid.");
			}

			return InternalDeletePool(new TypeNamePair(pool.ObjectType, pool.Name));
		}

		/// <summary>
		/// 释放对象池中的可释放对象。
		/// </summary>
		public void Release()
		{
			GetAllPools(true, m_CachedAllObjectPools);
			foreach (PoolBase objectPool in m_CachedAllObjectPools)
			{
				objectPool.Release();
			}
		}

		/// <summary>
		/// /// <summary>
		/// 释放对象池中的所有未使用对象。        
		/// </summary>
		public void ReleaseAllUnused()
		{
			GetAllPools(true, m_CachedAllObjectPools);
			foreach (PoolBase objectPool in m_CachedAllObjectPools)
			{
				objectPool.ReleaseAllUnused();
			}
		}

		/// <summary>
		/// 内部删除对象池接口。
		/// </summary>
		/// <param name="typeNamePair"></param>
		/// <returns></returns>
		private bool InternalDeletePool(TypeNamePair typeNamePair)
		{
			PoolBase pool = null;
			if (m_Pools.TryGetValue(typeNamePair, out pool))
			{
				pool.Shutdown();
				return m_Pools.Remove(typeNamePair);
			}

			return false;
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public IPool<T> GetPool<T>() where T : ObjectBase
		{
			return (IPool<T>)InternalGetPool(new TypeNamePair(typeof(T)));
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public IPool<T> GetPool<T>(string name) where T : ObjectBase
		{
			return (IPool<T>)InternalGetPool(new TypeNamePair(typeof(T), name));
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public PoolBase GetPool(Type objectType)
		{
			if (objectType == null)
			{
				throw new FrameworkException("Object type is invalid.");
			}

			if (!typeof(ObjectBase).IsAssignableFrom(objectType))
			{
				throw new FrameworkException(Utility.Text.Format("Object type '{0}' is invalid.", objectType.FullName));
			}

			return InternalGetPool(new TypeNamePair(objectType));
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public PoolBase GetPool(Type objectType, string name)
		{
			if (objectType == null)
			{
				throw new FrameworkException("Object type is invalid.");
			}

			if (!typeof(ObjectBase).IsAssignableFrom(objectType))
			{
				throw new FrameworkException(Utility.Text.Format("Object type '{0}' is invalid.", objectType.FullName));
			}

			return InternalGetPool(new TypeNamePair(objectType, name));
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <param name="typeNamePair"></param>
		/// <returns></returns>
		private PoolBase InternalGetPool(TypeNamePair typeNamePair)
		{
			PoolBase pool = null;
			if (m_Pools.TryGetValue(typeNamePair, out pool))
			{
				return pool;
			}

			return null;
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <param name="sort"></param>
		/// <param name="results"></param>
		/// <exception cref="FrameworkException"></exception>
		public void GetAllPools(bool sort, List<PoolBase> results)
		{
			if (results == null)
			{
				throw new FrameworkException("Results is invalid.");
			}

			results.Clear();
			foreach (KeyValuePair<TypeNamePair, PoolBase> objectPool in m_Pools)
			{
				results.Add(objectPool.Value);
			}

			if (sort)
			{
				results.Sort(ObjectPoolComparer);
			}
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <returns></returns>
		public PoolBase[] GetAllPools()
		{
			return GetAllPools(false);
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <param name="results"></param>
		public void GetAllPools(List<PoolBase> results)
		{
			GetAllPools(false, results);
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <param name="sort"></param>
		/// <returns></returns>
		public PoolBase[] GetAllPools(bool sort)
		{
			if (sort)
			{
				List<PoolBase> results = new List<PoolBase>();
				foreach (KeyValuePair<TypeNamePair, PoolBase> objectPool in m_Pools)
				{
					results.Add(objectPool.Value);
				}

				results.Sort(ObjectPoolComparer);
				return results.ToArray();
			}
			else
			{
				int index = 0;
				PoolBase[] results = new PoolBase[m_Pools.Count];
				foreach (KeyValuePair<TypeNamePair, PoolBase> objectPool in m_Pools)
				{
					results[index++] = objectPool.Value;
				}

				return results;
			}
		}

		/// <summary>
		/// 比较器。
		/// </summary>
		/// <param name="a"></param>
		/// <param name="b"></param>
		/// <returns></returns>
		private int ObjectPoolComparer(PoolBase a, PoolBase b)
		{
			return a.Priority.CompareTo(b.Priority);
		}

		/// <summary>
		/// 心跳循环。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			foreach (KeyValuePair<TypeNamePair, PoolBase> objectPool in m_Pools)
			{
				objectPool.Value.Update(deltaTime, unscaledDeltaTime);
			}
		}

		protected override void OnInit()
		{
		}

		protected override void OnClear()
		{
			GetAllPools(true, m_CachedAllObjectPools);
			foreach (PoolBase pool in m_CachedAllObjectPools)
			{
				pool.Shutdown();
			}

			m_Pools.Clear();
			m_CachedAllObjectPools.Clear();
		}
	}
}