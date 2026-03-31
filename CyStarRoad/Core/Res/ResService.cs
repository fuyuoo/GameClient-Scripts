// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResService.cs
// Time:        2025-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResService 资源加载服务接口默认实现
// ========================================================================

using Game.Core;
using GameFramework.Core;

namespace HotFix_Project
{
	public class ResService : IResService
	{
		public string GetAssetPath(int assetId)
		{
			TableAsset asset = TableAsset.GetDataByID(assetId);
			if (asset == null)
			{
				GameLog.LogError("[ResService] Asset table not found assetId: {0}", assetId);
				return string.Empty;
			}
			return asset.AssetPath;
		}
	}
}