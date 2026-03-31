// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PreloadController.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PreloadController  简单预加载控制器，todo 待优化
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;

namespace GameFramework.Logic
{
	public class PreloadController : TSingleton<PreloadController>
	{
		private readonly List<IPreloader> m_Preloaders = new List<IPreloader>();
		private int m_TotalCount;
		private int m_CurrentCount;
		
		private readonly PreloaderCoder m_Coder;
		private readonly PreloaderBundle m_Bundle;
		private readonly PreloaderAsset m_Asset;
		
		public int TotalCount => m_TotalCount;
		public int CurrentCount => m_CurrentCount;

		public PreloadController()
		{
			m_Coder = new PreloaderCoder();
			m_Preloaders.Add(m_Coder);
			
			m_Bundle = new PreloaderBundle();
			m_Preloaders.Add(m_Bundle);
			
			m_Asset = new PreloaderAsset();
			m_Preloaders.Add(m_Asset);
		}

		public PreloaderCoder Coder => m_Coder;
		public PreloaderBundle Bundle => m_Bundle;
		public PreloaderAsset Asset => m_Asset;
		
		/// <summary>
		/// 开始预加载。
		/// </summary>
		/// <param name="callback"></param>
		public void Start(Action<PreloadAssetInfo> callback)
		{
			foreach (var preloader in m_Preloaders)
			{
				m_TotalCount += preloader.Count;
			}
			foreach (var preloader in m_Preloaders)
			{
				preloader.Start((assetInfo) =>
				{
					m_CurrentCount++;
					assetInfo.TotalProgress = m_TotalCount;
					assetInfo.CurrentProgress = m_CurrentCount;
					callback?.Invoke(assetInfo);
				});
			}
		}
	}
}