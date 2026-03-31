// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PoolRef.cs
// Tag:         对象池引用封装
// Time:        2022-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PoolRef 对象池引用简单封装。
// ========================================================================

using System;
using Game.Core;
using HotFix_Project;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
	public class PoolRef
	{
		/// <summary>
		/// 引用对象池名称，与对象池名称一致。
		/// </summary>
		private readonly string m_Name;
		/// <summary>
		/// 引用对象池。
		/// </summary>
		private readonly IPool<GeneralGameObject> m_Pool;

		/// <summary>
		/// 引用池名称。
		/// </summary>
		public string Name => m_Name;

		public PoolRef(IPool<GeneralGameObject> pool)
		{
			m_Pool = pool;
			m_Name = m_Pool.Name;
		}

		/// <summary>
		/// 根据资源id异步获取对象。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="isOptimize"></param>
		/// <exception cref="Exception"></exception>
		public void Spawn(string assetPath, Action<GeneralGameObject> callback, bool isOptimize = false)
		{
			if (m_Pool == null)
			{
				throw new ("RefPool is empty.");
			}
			PoolComponent.Inst.SpawnAsync<GeneralGameObject>(m_Pool, assetPath, (obj) =>
			{
				callback?.Invoke(obj as GeneralGameObject);
			}, GeneralGameObject.Create, isOptimize);
		}

		/// <summary>
		/// 根据资源id异步获取对象。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="isOptimize"></param>
		public void Spawn(int assetId, Action<GeneralGameObject> callback, bool isOptimize = false)
		{
			TableAsset asset = TableAsset.GetDataByID(assetId);
			if (asset == null)
			{
				GameLog.LogError("Spawn assetId={0} not found in TableAsset", assetId);
				return;
			}
			Spawn(asset.AssetPath, callback, isOptimize);
		}

		/// <summary>
		/// 回收对象到对象池。
		/// </summary>
		/// <param name="obj"></param>
		public void Unspawn(GeneralGameObject obj)
		{
			if (m_Pool == null)
			{
				throw new ("RefPool is empty.");
			}
			m_Pool.Unspawn(obj);
		}

		/// <summary>
		/// 对象是否可使用。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public bool CanSpawn(string assetPath)
		{
			if (m_Pool == null)
			{
				throw new ("RefPool is empty.");
			}
			return m_Pool.CanSpawn(assetPath);
		}

		/// <summary>
		/// 释放所有未使用对象。
		/// </summary>
		/// <param name="assetToUnload"></param>
		public void ReleaseAllUnused(bool assetToUnload = false)
		{
			if (m_Pool == null)
			{
				throw new ("RefPool is empty.");
			}
			m_Pool.ReleaseAllUnused(assetToUnload);
		}
	}
}