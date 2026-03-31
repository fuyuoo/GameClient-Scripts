// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKInterfaceType.cs
// Time:        2022-04-21 11:40:51
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKInterfaceType sdk接口类型
// ========================================================================

namespace GameFramework.Base
{
	public enum SDKInterfaceType
	{
		/// <summary>
		/// 无效类型。
		/// </summary>
		Invalid = 0,
		/// <summary>
		/// 应用国内。
		/// </summary>
		AppCN = 0,
		/// <summary>
		/// 应用国外。
		/// </summary>
		AppHW = 1,
		/// <summary>
		/// 小游戏国内。
		/// </summary>
		MiniCN = 2,
		/// <summary>
		/// 小游戏国外。
		/// </summary>
		MiniHW = 3,
	}
}