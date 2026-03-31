// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GamePool.cs
// Time:        2025-05-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GamePool 对象池对外封装
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Core
{
	public static class GamePool
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IPoolManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IPoolManager Manager
		{
			get { return s_Manager ?? (s_Manager = PoolManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IPoolManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GamePool] Don't set pool manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 获取对象池数量。
		/// </summary>
		public static int Count
		{
			get { return Manager.Count; }
		}

		/// <summary>
		/// 检查对象池是否存在。
		/// </summary>
		/// <typeparam name="T">对象类型。</typeparam>
		/// <returns>是否存在对象池。</returns>
		public static bool HasPool<T>() where T : ObjectBase
		{
			return Manager.HasPool<T>();
		}
		
		/// <summary>
		/// 检查对象池是否存在。
		/// </summary>
		/// <param name="name">对象池名称。</param>
		/// <typeparam name="T">对象类型。</typeparam>
		/// <returns>是否存在对象池。</returns>
		public static bool HasPool<T>(string name) where T : ObjectBase
		{
			return Manager.HasPool<T>(name);
		}

		/// <summary>
		/// 检查是否存在对象池。
		/// </summary>
		/// <param name="objectType">对象类型。</param>
		/// <returns>是否存在对象池。</returns>
		public static bool HasPool(Type objectType)
		{
			return Manager.HasPool(objectType);
		}
		
		/// <summary>
		/// 检查是否存在对象池。
		/// </summary>
		/// <param name="objectType">对象类型。</param>
		/// <param name="name">对象池名称。</param>
		/// <returns>是否存在对象池。</returns>
		public static bool HasPool(Type objectType, string name)
		{
			return Manager.HasPool(objectType, name);
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <typeparam name="T">对象类型。</typeparam>
		/// <returns>要获取的对象池。</returns>
		public static IPool<T> GetPool<T>() where T : ObjectBase
		{
			return Manager.GetPool<T>();
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <param name="name">对象池名称。</param>
		/// <typeparam name="T">对象类型。</typeparam>
		/// <returns>要获取的对象池。</returns>
		public static IPool<T> GetPool<T>(string name) where T : ObjectBase
		{
			return Manager.GetPool<T>(name);
		}

		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <param name="objectType">对象类型。</param>
		/// <returns>要获取的对象池。</returns>
		public static PoolBase GetPool(Type objectType)
		{
			return Manager.GetPool(objectType);
		}
		
		/// <summary>
		/// 获取对象池。
		/// </summary>
		/// <param name="objectType">对象类型。</param>
		/// <param name="name">对象池名称。</param>
		/// <returns>要获取的对象池。</returns>
		public static PoolBase GetPool(Type objectType, string name)
		{
			return Manager.GetPool(objectType, name);
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <returns>所有对象池。</returns>
		public static PoolBase[] GetAllPools()
		{
			return Manager.GetAllPools();
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <param name="results">所有对象池。</param>
		public static void GetAllPools(List<PoolBase> results)
		{
			Manager.GetAllPools(results);
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <param name="sort">是否根据对象池的优先级排序。</param>
		/// <returns>所有对象池。</returns>
		public static PoolBase[] GetAllPools(bool sort)
		{
			return Manager.GetAllPools(sort);
		}

		/// <summary>
		/// 获取所有对象池。
		/// </summary>
		/// <param name="sort">是否根据对象池的优先级排序。</param>
		/// <param name="results">所有对象池。</param>
		public static void GetAllPools(bool sort, List<PoolBase> results)
		{
			Manager.GetAllPools(sort, results);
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
		public static IPool<T> CreatePool<T>(int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase
		{
			return Manager.CreatePool<T>(capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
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
		public static IPool<T> CreatePool<T>(string name, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase
		{
			return Manager.CreatePool<T>(name, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public static IPool<T> CreatePool<T>(string name, int capacity, bool allowMultiSpawn) where T : ObjectBase
		{
			return Manager.CreatePool<T>(name, capacity, allowMultiSpawn);
		}

		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <returns></returns>
		public static PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority)
		{
			return Manager.CreatePool(objectType, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
		}
		
		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <param name="priority"></param>
		/// <returns></returns>
		public static PoolBase CreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority)
		{
			return Manager.CreatePool(name, objectType, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
		}
		
		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <returns></returns>
		public static PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn)
		{
			return Manager.CreatePool(objectType, capacity, allowMultiSpawn);
		}
		
		/// <summary>
		/// 创建对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <returns></returns>
		public static PoolBase CreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn)
		{
			return Manager.CreatePool(name, objectType, capacity, allowMultiSpawn);
		}
		
		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public static bool DeletePool<T>() where T : ObjectBase
		{
			return Manager.DeletePool<T>();
		}
		
		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public static bool DeletePool<T>(string name) where T : ObjectBase
		{
			return Manager.DeletePool<T>(name);
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="objectType"></param>
		/// <returns></returns>
		public static bool DeletePool(Type objectType)
		{
			return Manager.DeletePool(objectType);
		}
		
		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="objectType"></param>
		/// <returns></returns>
		public static bool DeletePool(Type objectType, string name)
		{
			return Manager.DeletePool(objectType, name);
		}

		/// <summary>
		/// 删除对象池。
		/// </summary>
		/// <param name="pool"></param>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public static bool DeletePool<T>(IPool<T> pool) where T : ObjectBase
		{
			return Manager.DeletePool<T>(pool);
		}

		/// <summary>
		///  删除对象池。
		/// </summary>
		/// <param name="pool"></param>
		/// <returns></returns>
		public static bool DeletePool(PoolBase pool)
		{
			return Manager.DeletePool(pool);
		}

		/// <summary>
		/// 释放对象池中可释放的对象。
		/// </summary>
		public static void Release()
		{
			Manager.Release();
		}

		/// <summary>
		/// 释放对象池中所有未使用的对象。
		/// </summary>
		public static void ReleaseAllUnused()
		{
			Manager.ReleaseAllUnused();
		}
	}
}