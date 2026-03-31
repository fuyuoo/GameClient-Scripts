// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PrefsService.cs
// Time:        2025-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PrefsService 数据存储服务接口默认实现
// ========================================================================

using System;
using Game.Core;
using GameFramework.Core;

namespace HotFix_Project
{
	public class PrefsService : IPrefsService
	{
		public string GetPlayerGUID()
		{
			if (GlobalDataMgr.Inst.playerBaseInfo != null)
			{
				return GlobalDataMgr.Inst.playerBaseInfo.PlatformID.ToString();
			}
			throw new Exception("Not found player info.");
		}
	}
}