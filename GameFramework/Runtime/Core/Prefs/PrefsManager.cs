// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PrefsManager.cs
// Time:        2025-05-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PrefsManager
// ========================================================================

using System.Collections.Generic;
using GameFramework.Base;

namespace GameFramework.Core
{
	public class PrefsManager : FrameworkManagerBase<PrefsManager>, IPrefsManager
	{
		protected static readonly string GLOBAL_NAME = "_GLOBAL_";

		private readonly Dictionary<string, Preferences> m_Cache = new Dictionary<string, Preferences>();
		private readonly IFactory m_DefaultFactory;
		private IFactory m_Factory;
		private IPrefsService m_Service;
		public IPrefsService Service => m_Service;

		public PrefsManager()
		{
			m_DefaultFactory = new PlayerPrefsPreferencesFactory();
		}

		/// <summary>
		/// 获取创建工厂。
		/// </summary>
		/// <returns></returns>
		protected IFactory GetFactory()
		{
			if (m_Factory != null)
			{
				return m_Factory;
			}

			return m_DefaultFactory;
		}

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		public void SetService(IPrefsService service)
		{
			m_Service = service;
		}

		/// <summary>
		/// 获取全局存储对象。
		/// </summary>
		/// <returns></returns>
		public Preferences GetGlobalPrefs()
		{
			Preferences prefs;
			if (m_Cache.TryGetValue(GLOBAL_NAME, out prefs))
			{
				return prefs;
			}

			prefs = GetFactory().Create(GLOBAL_NAME);
			m_Cache[GLOBAL_NAME] = prefs;
			return prefs;
		}

		/// <summary>
		/// 获取指定存储对象。
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		public Preferences GetPrefs(string name)
		{
			Preferences prefs;
			if (m_Cache.TryGetValue(name, out prefs))
			{
				return prefs;
			}

			prefs = GetFactory().Create(name);
			m_Cache[name] = prefs;
			return prefs;
		}

		/// <summary>
		/// 保存所有緩存。
		/// </summary>
		public void SaveAll()
		{
			foreach (Preferences prefs in m_Cache.Values)
			{
				prefs.Save();
			}
		}

		/// <summary>
		/// 刪除所有緩存。
		/// </summary>
		public void DeleteAll()
		{
			foreach (Preferences prefs in m_Cache.Values)
			{
				prefs.Delete();
			}
			m_Cache.Clear();
		}

		protected override void OnInit()
		{
		}

		protected override void OnClear()
		{
			SaveAll();
		}
	}
}