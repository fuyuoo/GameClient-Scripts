// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameProcedure.cs
// Time:        2025-09-10 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameProcedure 流程调度对外包装
// ========================================================================

using System;

namespace GameFramework.Core
{
	public static class GameProcedure
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IProcedureManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IProcedureManager Manager
		{
			get { return s_Manager ?? (s_Manager = ProcedureManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IProcedureManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameProcedure] Don't set procedure manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 获取当前流程。
		/// </summary>
		public static ProcedureBase CurrentProcedure
		{
			get { return Manager.CurrentProcedure; }
		}

		/// <summary>
		/// 获取当前流程持续时间。
		/// </summary>
		public static float CurrentProcedureTime
		{
			get { return Manager.CurrentProcedureTime; }
		}

		/// <summary>
		/// 初始化流程管理器。
		/// </summary>
		/// <param name="fsmManager">有限状态机管理器。</param>
		/// <param name="procedures">流程管理器包含的流程。</param>
		public static void Init(IFsmManager fsmManager, params ProcedureBase[] procedures)
		{
			Manager.Init(fsmManager, procedures);
		}

		/// <summary>
		/// 开始流程。
		/// </summary>
		/// <typeparam name="T">要开始的流程类型。</typeparam>
		public static void StartProcedure<T>() where T : ProcedureBase
		{
			Manager.StartProcedure<T>();
		}

		/// <summary>
		/// 开始流程。
		/// </summary>
		/// <param name="procedureType">要开始的流程类型。</param>
		public static void StartProcedure(Type procedureType)
		{
			Manager.StartProcedure(procedureType);
		}

		/// <summary>
		/// 是否存在流程。
		/// </summary>
		/// <typeparam name="T">要检查的流程类型。</typeparam>
		/// <returns>是否存在流程。</returns>
		public static bool HasProcedure<T>() where T : ProcedureBase
		{
			return Manager.HasProcedure<T>();
		}

		/// <summary>
		/// 是否存在流程。
		/// </summary>
		/// <param name="procedureType">要检查的流程类型。</param>
		/// <returns>是否存在流程。</returns>
		public static bool HasProcedure(Type procedureType)
		{
			return Manager.HasProcedure(procedureType);
		}

		/// <summary>
		/// 获取流程。
		/// </summary>
		/// <typeparam name="T">要获取的流程类型。</typeparam>
		/// <returns>要获取的流程。</returns>
		public static ProcedureBase GetProcedure<T>() where T : ProcedureBase
		{
			return Manager.GetProcedure<T>();
		}

		/// <summary>
		/// 获取流程。
		/// </summary>
		/// <param name="procedureType">要获取的流程类型。</param>
		/// <returns>要获取的流程。</returns>
		public static ProcedureBase GetProcedure(Type procedureType)
		{
			return Manager.GetProcedure(procedureType);
		}
	}
}