// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ShareInterfaceDefault.cs
// Tag:         分享默认实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ShareInterfaceDefault 分享默认实现
// ========================================================================

using UnityEngine;

namespace GameFramework.SDK
{
	public class ShareInterfaceDefault : IShareInterface
	{
		public void SDKShare(string shareType, string title, string titleUrl, string text, string imgPath, string imgUrl, string url,
				string comment, string site, string siteUrl)
		{
			Debug.Log("ShareInterfaceDefault Impl");
		}
	}
}