// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameFsm.cs
// Time:        2025-05-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameFsm 状态机对外封装
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Core
{
	public static class GameFsm
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IFsmManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IFsmManager Manager
		{
			get { return s_Manager ?? (s_Manager = FsmManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IFsmManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameFsm] Don't set fsm manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 获取有限状态机数量。
		/// </summary>
		public static int Count
		{
			get { return Manager.Count; }
		}

		/// <summary>
		/// 是否存在状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public static bool HasFsm<T>() where T : class
		{
			return Manager.HasFsm<T>();
		}

		/// <summary>
		/// 是否存在状态机
		/// </summary>
		/// <param name="ownerType"></param>
		/// <returns></returns>
		public static bool HasFsm(Type ownerType)
		{
			return Manager.HasFsm(ownerType);
		}
		
		/// <summary>
		/// 是否存在状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="name"></param>
		/// <returns></returns>
		public static bool HasFsm<T>(string name) where T : class
		{
			return Manager.HasFsm<T>(name);
		}

		/// <summary>
		/// 是否存在状态机
		/// </summary>
		/// <param name="ownerType"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		public static bool HasFsm(Type ownerType, string name)
		{
			return Manager.HasFsm(ownerType, name);
		}

		/// <summary>
		/// 获取状态机接口
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public static IFsm<T> GetFsm<T>() where T : class
		{
			return Manager.GetFsm<T>();
		}

		/// <summary>
		/// 获取状态机基类
		/// </summary>
		/// <param name="ownerType"></param>
		/// <returns></returns>
		public static FsmBase GetFsm(Type ownerType)
		{
			return Manager.GetFsm(ownerType);
		}

		/// <summary>
		/// 获取状态机接口
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="name"></param>
		/// <returns></returns>
		public static IFsm<T> GetFsm<T>(string name) where T : class
		{
			return Manager.GetFsm<T>(name);
		}

		/// <summary>
		/// 获取状态机基类
		/// </summary>
		/// <param name="ownerType"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		public static FsmBase GetFsm(Type ownerType, string name)
		{
			return Manager.GetFsm(ownerType, name);
		}

		/// <summary>
		/// 获取所有状态机基类
		/// </summary>
		/// <returns></returns>
		public static FsmBase[] GetAllFsms()
		{
			return Manager.GetAllFsms();
		}

		/// <summary>
		/// 获取所有状态机
		/// </summary>
		/// <param name="results"></param>
		public static void GetAllFsms(List<FsmBase> results)
		{
			Manager.GetAllFsms(results);
		}

		/// <summary>
		/// 创建状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="owner"></param>
		/// <param name="states"></param>
		/// <returns></returns>
		public static IFsm<T> CreateFsm<T>(T owner, params FsmState<T>[] states) where T : class
		{
			return Manager.CreateFsm(owner, states);
		}

		/// <summary>
		/// 创建状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="name"></param>
		/// <param name="owner"></param>
		/// <param name="states"></param>
		/// <returns></returns>
		public static IFsm<T> CreateFsm<T>(string name, T owner, params FsmState<T>[] states) where T : class
		{
			return Manager.CreateFsm(name, owner, states);
		}

		/// <summary>
		/// 创建状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="owner"></param>
		/// <param name="states"></param>
		/// <returns></returns>
		public static IFsm<T> CreateFsm<T>(T owner, List<FsmState<T>> states) where T : class
		{
			return Manager.CreateFsm(owner, states);
		}

		/// <summary>
		/// 创建状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="name"></param>
		/// <param name="owner"></param>
		/// <param name="states"></param>
		/// <returns></returns>
		public static IFsm<T> CreateFsm<T>(string name, T owner, List<FsmState<T>> states) where T : class
		{
			return Manager.CreateFsm(name, owner, states);
		}

		/// <summary>
		/// 销毁状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public static bool DestroyFsm<T>() where T : class
		{
			return Manager.DestroyFsm<T>();
		}

		/// <summary>
		/// 销毁状态机
		/// </summary>
		/// <param name="ownerType"></param>
		/// <returns></returns>
		public static bool DestroyFsm(Type ownerType)
		{
			return Manager.DestroyFsm(ownerType);
		}

		/// <summary>
		/// 销毁状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="name"></param>
		/// <returns></returns>
		public static bool DestroyFsm<T>(string name) where T : class
		{
			return Manager.DestroyFsm<T>(name);
		}

		/// <summary>
		/// 销毁状态机
		/// </summary>
		/// <param name="ownerType"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		public static bool DestroyFsm(Type ownerType, string name)
		{
			return Manager.DestroyFsm(ownerType, name);
		}

		/// <summary>
		/// 销毁状态机
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="fsm"></param>
		/// <returns></returns>
		public static bool DestroyFsm<T>(IFsm<T> fsm) where T : class
		{
			return Manager.DestroyFsm<T>(fsm);
		}

		/// <summary>
		/// 销毁状态机
		/// </summary>
		/// <param name="fsm"></param>
		/// <returns></returns>
		public static bool DestroyFsm(FsmBase fsm)
		{
			return Manager.DestroyFsm(fsm);
		}
	}
}