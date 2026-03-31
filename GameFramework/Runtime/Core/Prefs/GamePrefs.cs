// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GamePrefs.cs
// Time:        2025-09-10 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GamePrefs 本地数据存储对外包装
// ========================================================================

using System;

namespace GameFramework.Core
{
	public static class GamePrefs
	{
		/// <summary>
		/// 日志管理器。
		/// </summary>
		private static IPrefsManager s_Manager;
		/// <summary>
		/// 全局数据存储对象。
		/// </summary>
		private static Preferences s_Global;
		/// <summary>
		/// 玩家数据存储对象。
		/// </summary>
		private static Preferences s_Player;

		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IPrefsManager Manager
		{
			get { return s_Manager ?? (s_Manager = PrefsManager.Inst); }
		}
		
		/// <summary>
		/// 设置存储管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IPrefsManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new Exception("[GamePrefs] Don't set prefs manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		public static void SetService(IPrefsService service)
		{
			Manager.SetService(service);
		}

		/// <summary>
		/// 全局缓存对象。
		/// </summary>
		public static Preferences Global
		{
			get { return s_Global ?? (s_Global = Manager.GetGlobalPrefs()); }
		}

		/// <summary>
		/// 当前玩家缓存对象。
		/// </summary>
		public static Preferences Player
		{
			get { return s_Player ?? (s_Player = Manager.GetPrefs(GetPlayerGUID())); }
		}

		/// <summary>
		/// 创建一个自定义的数据缓存对象。
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public static Preferences GetPrefs(string key)
		{
			return Manager.GetPrefs(key);
		}
		
		/// <summary>
		/// 获取玩家GUID。
		/// </summary>
		/// <returns></returns>
		private static string GetPlayerGUID()
		{
			if (Manager.Service == null)
			{
				GameLog.LogError("Not set IPrefsService instance.");
			}
			return Manager.Service != null ? Manager.Service.GetPlayerGUID() : string.Empty;
		}
	}
}