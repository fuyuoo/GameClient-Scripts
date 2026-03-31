// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PoolHelper.cs
// Tag:         对象池
// Time:        2022-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PoolHelper 对象池简单封装。
// ========================================================================

using System;
using Game.Core;
using HotFix_Project;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
	public class PoolHelper
	{
		/// <summary>
		/// 创建通用对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		public static PoolRef CreateGeneralPool(string name)
		{
			var pool = GamePool.CreatePool<GeneralGameObject>(name, Int32.MaxValue, false);
			if (pool != null)
			{
				return new PoolRef(pool);
			}
			return null;
		}
		
		/// <summary>
		/// 创建通用对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="capacity"></param>
		/// <returns></returns>
		public static PoolRef CreateGeneralPool(string name, int capacity)
		{
			var pool = GamePool.CreatePool<GeneralGameObject>(name, capacity, false);
			if (pool != null)
			{
				return new PoolRef(pool);
			}
			return null;
		}
		
		/// <summary>
		/// 创建通用对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <returns></returns>
		public static PoolRef CreateGeneralPool(string name, int capacity, bool allowMultiSpawn)
		{
			var pool = GamePool.CreatePool<GeneralGameObject>(name, capacity, allowMultiSpawn);
			if (pool != null)
			{
				return new PoolRef(pool);
			}
			return null;
		}
		
		/// <summary>
		/// 创建通用对象池。
		/// </summary>
		/// <param name="name"></param>
		/// <param name="capacity"></param>
		/// <param name="allowMultiSpawn"></param>
		/// <param name="autoReleaseInterval"></param>
		/// <param name="expireTime"></param>
		/// <returns></returns>
		public static PoolRef CreateGeneralPool(string name, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime)
		{
			var pool = GamePool.CreatePool<GeneralGameObject>(name, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, 0);
			if (pool != null)
			{
				return new PoolRef(pool);
			}
			return null;
		}
	}
}
