// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ShareInterfaceCNMini.cs
// Tag:         分享国内小游戏实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ShareInterfaceCNMini 分享国内小游戏实现
// ========================================================================

#if !UNITY_EDITOR && CY_CN_SDK_MINI
using UnityEngine;

namespace GameFramework.SDK
{
	public class ShareInterfaceCNMini : IShareInterface
	{
		public void SDKShare(string shareType, string title, string titleUrl, string text, string imgPath, string imgUrl, string url,
				string comment, string site, string siteUrl)
		{
			Debug.LogError("Default Impl");
		}
	}
}
#endif