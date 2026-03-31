// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ShareInterfaceForeign.cs
// Tag:         分享海外实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ShareInterfaceForeign 分享海外实现
// ========================================================================

#if !UNITY_EDITOR && CY_HW_SDK
using System;

namespace GameFramework.SDK
{
	public class ShareInterfaceForeign : IShareInterface
	{
		public void SDKShare(string shareType, string title, string titleUrl, string text, string imgPath, string imgUrl, string url,
				string comment, string site, string siteUrl)
		{
			throw new Exception("Not Impl");
		}
	}
}
#endif