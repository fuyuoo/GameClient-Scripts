// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IResService.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IResService  资源管理器服务接口
// ========================================================================

namespace GameFramework.Core
{
	public interface IResService
	{
		/// <summary>
		/// 通过资源ID获取资源路径。
		/// </summary>
		/// <param name="assetId"></param>
		/// <returns></returns>
		string GetAssetPath(int assetId);
	}	
}
