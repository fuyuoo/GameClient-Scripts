// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PreloaderBundle.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PreloaderBundle  简单预加载控制器，todo 待优化
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Core;

namespace GameFramework.Logic
{
	public class PreloaderBundle : IPreloader
	{
		private readonly List<string> m_List = new();
		private Dictionary<string, PreloadAssetInfo> m_AssetInfos = new();

		public int Count => m_List.Count;
		public List<string> List => m_List;
		
		public PreloaderBundle()
		{
			if (!Context.IsEditorRes)
			{
				List.Add("bundle/tables");
				List.Add("bundle/shaders");	
			}
		}

		/// <summary>
		/// 获取预加载Bundle资源。
		/// </summary>
		/// <param name="bundlePath"></param>
		/// <returns></returns>
		public PreloadAssetInfo GetAssetBundle(string bundlePath)
		{
			return m_AssetInfos.GetValueOrDefault(bundlePath);
		}

		public void Start(Action<PreloadAssetInfo> callback)
		{
			foreach (var bundleName in m_List)
			{
				string realBundleName = ResUtility.GetResName(bundleName);
				GameRes.LoadAssetBundleAsync(realBundleName, (result) =>
				{
					PreloadAssetInfo assetInfo = new PreloadAssetInfo(bundleName, result.Bundle, true);
					m_AssetInfos[bundleName] = assetInfo;
					callback?.Invoke(assetInfo);
				});
			}
		}

		public void Clear()
		{
			m_List.Clear();
		}
	}
}