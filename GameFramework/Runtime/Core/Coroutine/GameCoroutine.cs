// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameCoroutine.cs
// Time:        2025-05-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameCoroutine 协程对外封装
// ========================================================================

using System;
using System.Collections;
using UnityEngine;

namespace GameFramework.Core
{
	public static class GameCoroutine
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static ICoroutineManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static ICoroutineManager Manager
		{
			get { return s_Manager ?? (s_Manager = CoroutineManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(ICoroutineManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new Exception("[GameCoroutine] Don't set coroutine manager many times");
			s_Manager = manager;
		}
		
		/// <summary>
		/// 启动一个协程。
		/// </summary>
		/// <param name="enumerator"></param>
		/// <param name="lifeDepend"></param>
		/// <param name="repeat"></param>
		/// <returns></returns>
		public static Coroutine StartCoroutine(IEnumerator enumerator, GameObject lifeDepend, bool repeat = false)
		{
			return Manager.StartCoroutine(enumerator, lifeDepend, repeat);
		}
		
		/// <summary>
		/// 启动一个协程。
		/// </summary>
		/// <param name="enumerator"></param>
		/// <returns></returns>
		public static Coroutine StartCoroutineOnly(IEnumerator enumerator)
		{
			return Manager.StartCoroutineOnly(enumerator);
		}
		
		/// <summary>
		/// 停止一个协程。
		/// </summary>
		/// <param name="coroutine"></param>
		public static void StopCoroutine(Coroutine coroutine)
		{
			Manager.StopCoroutine(coroutine);
		}
		
		/// <summary>
		/// 停止一个协程。
		/// </summary>
		/// <param name="gameObject"></param>
		public static void StopCoroutine(GameObject gameObject)
		{
			Manager.StopCoroutine(gameObject);
		}
		
		/// <summary>
		/// 清空所有协程。
		/// </summary>
		public static void ClearCoroutine()
		{
			Manager.ClearCoroutine();
		}
	}
}