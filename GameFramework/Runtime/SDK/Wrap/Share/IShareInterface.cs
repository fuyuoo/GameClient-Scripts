// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IShareInterface.cs
// Tag:         分享接口
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IShareInterface 分享接口
// ========================================================================

namespace GameFramework.SDK
{
	public interface IShareInterface
	{
		public void SDKShare(string shareType, string title, string titleUrl, string text, string imgPath,
				string imgUrl, string url, string comment, string site, string siteUrl);
	}
}