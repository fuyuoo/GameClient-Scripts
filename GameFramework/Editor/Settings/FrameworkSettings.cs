// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkSettings.cs
// Time:        2022-08-09 16:52:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: FrameworkSettings
// ========================================================================

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	[FilePath("ProjectSettings/FrameworkSettings.asset", FilePathAttribute.Location.ProjectFolder)]
	public class FrameworkSettings : ScriptableSingleton<FrameworkSettings>
	{
		[SerializeField] 
		private List<ScriptableObject> m_Configs = new List<ScriptableObject>();
    
		public IReadOnlyList<ScriptableObject> Configs => m_Configs;
    
		public void AddConfig(ScriptableObject config)
		{
			if (config != null && !m_Configs.Contains(config))
			{
				m_Configs.Add(config);
				Save();
			}
		}
    
		public void RemoveConfig(ScriptableObject config)
		{
			if (m_Configs.Contains(config))
			{
				m_Configs.Remove(config);
				Save();
			}
		}
    
		public T GetConfig<T>() where T : ScriptableObject
		{
			foreach (var config in m_Configs)
			{
				if (config is T typedConfig)
					return typedConfig;
			}
			return null;
		}
    
		public List<T> GetConfigs<T>() where T : ScriptableObject
		{
			List<T> result = new List<T>();
			foreach (var config in m_Configs)
			{
				if (config is T typedConfig)
					result.Add(typedConfig);
			}
			return result;
		}
    
		public void Save()
		{
			Save(true);
		}
	}
}