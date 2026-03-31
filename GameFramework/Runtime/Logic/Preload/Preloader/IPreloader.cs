// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IPreloader.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IPreloader  简单预加载控制器，todo 待优化
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Logic
{
	public interface IPreloader
	{
		int Count
		{
			get;
		}
		void Start(Action<PreloadAssetInfo> callback);
	}
}