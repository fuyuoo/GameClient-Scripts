// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ShareMgr.cs
// Tag:         分享管理器
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ShareMgr 分享管理器
// ========================================================================

using GameFramework.Base;

namespace GameFramework.SDK
{

	public class ShareMgr : TSingleton<ShareMgr>
	{
		/// <summary>
		/// 游戏分享。
		/// </summary>
		/// <param name="shareType"></param>
		/// <param name="title"></param>
		/// <param name="titleUrl"></param>
		/// <param name="text"></param>
		/// <param name="imgPath"></param>
		/// <param name="imgUrl"></param>
		/// <param name="url"></param>
		/// <param name="comment"></param>
		/// <param name="site"></param>
		/// <param name="siteUrl"></param>
		public void Share(string shareType, string title, string titleUrl, string text, string imgPath,
				string imgUrl, string url, string comment, string site, string siteUrl)
		{
			GameShare.Game().SDKShare(shareType, title, titleUrl, text, imgPath, imgUrl, url, comment, site, siteUrl);
		}
	}
}