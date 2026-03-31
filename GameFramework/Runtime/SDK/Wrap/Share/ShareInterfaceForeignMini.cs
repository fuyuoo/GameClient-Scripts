// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ShareInterfaceForeignMini.cs
// Tag:         分享小游戏海外实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ShareInterfaceForeignMini 分享小游戏海外实现
// ========================================================================

#if !UNITY_EDITOR && CY_HW_SDK_MINI
using System;

namespace GameFramework.SDK
{
	public class ShareInterfaceForeignMini : IShareInterface
	{
		public void SDKShare(string shareType, string title, string titleUrl, string text, string imgPath, string imgUrl, string url,
				string comment, string site, string siteUrl)
		{
			throw new Exception("Not Impl");
		}
	}
}
#endif