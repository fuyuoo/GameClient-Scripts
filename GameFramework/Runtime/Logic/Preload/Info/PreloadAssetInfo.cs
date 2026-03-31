// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PreloadAssetInfo.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PreloadAssetInfo  简单预加载控制器，todo 待优化
// ========================================================================

namespace GameFramework.Logic
{
	public struct PreloadAssetInfo
	{
		public string AssetPath;
		public object Obj;
		public bool IsBundle;

		// 临时变量
		public int TotalProgress;
		public int CurrentProgress;
		
		public PreloadAssetInfo(string assetPath, object obj, bool isBundle)
		{
			AssetPath = assetPath;
			Obj = obj;
			IsBundle = isBundle;

			TotalProgress = 0;
			CurrentProgress = 0;
		}
		
		public float GetProgress()
		{
			return (float)CurrentProgress / (float)TotalProgress;
		}
	}
}