// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKType.cs
// Time:        2022-04-21 11:40:51
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKType
// ========================================================================

namespace GameFramework.Base
{
	public enum SDKType
	{
		/// <summary>
		///	没有sdk。
		/// </summary>
		NO_SDK = 0,
		
		/// <summary>
		/// 国内App市场。
		/// </summary>
		CN_SDK = 1,
		/// <summary>
		/// 海外App市场。
		/// </summary>
		HW_SDK = 2,
		/// <summary>
		/// 微信CN小游戏。
		/// </summary>
		CN_WX_MINI_SDK = 3,
		/// <summary>
		/// 微信HW小游戏。
		/// </summary>
		HW_WX_MINI_SDK = 4,
		/// <summary>
		/// 抖音CN小游戏。
		/// </summary>
		CN_DY_MINI_SDK = 5,
		/// <summary>
		/// 抖音HW小游戏。
		/// </summary>
		HW_DY_MINI_SDK = 6,
		/// <summary>
		/// Facebook小游戏。
		/// </summary>
		HW_FB_MINI_SDK = 7,
	}
}