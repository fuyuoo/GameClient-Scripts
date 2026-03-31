// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResType.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResType 资源类型
// ========================================================================

namespace GameFramework.Core
{
	public enum ResType
	{
		/// <summary>
		/// 无效资源。
		/// </summary>
		Invalid = -1,
		/// <summary>
		/// AssetBundle资源。
		/// </summary>
		Bundle = 0,
		/// <summary>
		/// 普通资源，非打包资源。
		/// </summary>
		Normal = 1,
	}
}