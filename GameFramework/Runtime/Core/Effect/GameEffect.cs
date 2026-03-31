// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameEffect.cs
// Time:        2025-09-11
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameEffect 特效系统对外包装，只填调整结构，接口还是和之前一样，后续需要优化
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
	public static class GameEffect
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IEffectManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IEffectManager Manager
		{
			get { return s_Manager ?? (s_Manager = EffectManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IEffectManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new Exception("[GameEffect] Don't set effect manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 异步创建UI特效
		/// </summary>
		/// <param name="effectName">特效名称</param>
		/// <param name="parent">父节点</param>
		/// <param name="callback">回调函数</param>
		public static void CreateUIEffectAsync(string effectName, Transform parent, Action<UnityEngine.Object> callback)
		{
			Manager.CreateUIEffectAsync(effectName, parent, callback);
		}
	}
}