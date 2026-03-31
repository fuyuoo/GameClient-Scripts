// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PreloaderAsset.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PreloaderAsset  简单预加载控制器，todo 待优化
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Core;

namespace GameFramework.Logic
{
	public class PreloaderAsset : IPreloader
	{
		private readonly List<string> m_List = new();
		private readonly Dictionary<string, PreloadAssetInfo> m_AssetInfos = new();

		public int Count => m_List.Count;
		public List<string> List => m_List;
		
		private Action<PreloadAssetInfo> m_OnFinishCallback;

		public PreloaderAsset()
		{
			// 这里添加即可
		}

		public PreloadAssetInfo GetAsset(string assetPath)
		{
			return m_AssetInfos.GetValueOrDefault(assetPath);
		}

		public void Start(Action<PreloadAssetInfo> callback)
		{
			m_OnFinishCallback = callback;
			LoadAllAsset();
		}
		
		private void LoadAllAsset()
		{ 
			foreach (var assetPath in m_List)
			{
				GameRes.LoadAssetAsync(assetPath, (result) =>
				{
					PreloadAssetInfo assetInfo = new PreloadAssetInfo(assetPath, result.asset, false);
					m_AssetInfos.Add(assetPath, assetInfo);
					m_OnFinishCallback?.Invoke(assetInfo);
				});
			}
		}
	}
}