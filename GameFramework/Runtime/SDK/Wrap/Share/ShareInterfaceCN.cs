// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ShareInterfaceCN.cs
// Tag:         分享国内实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ShareInterfaceCN 分享国内实现
// ========================================================================

#if !UNITY_EDITOR && CY_CN_SDK
using System;
using System.Collections.Generic;
using CySdk;
using LitJson;
using UnityEngine;

namespace GameFramework.SDK
{
	public class ShareInterfaceCN : IShareInterface
	{
		public void SDKShare(string shareType, string title, string titleUrl, string text, string imgPath, string imgUrl, string url,
				string comment, string site, string siteUrl)
		{
			if (PlatformGame.game().pluginAvailable("SharePlugin"))
			{
				Debug.Log("SDK分享插件可用");
				Dictionary<string, object> dict = new Dictionary<string, object>();
				if (shareType == "WEB")
				{
					dict[PlatformCYPlugin.SharePlugin.SHARE_TYPE] = PlatformCYPlugin.SharePlugin.SHARE_TYPE_WEB;
				}
				else if(shareType == "IMAGE")
				{
					dict[PlatformCYPlugin.SharePlugin.SHARE_TYPE] = PlatformCYPlugin.SharePlugin.SHARE_TYPE_IMAGE;
				}
				else
				{
					Debug.LogWarning("Unsupported share type: " + shareType);
				}
				dict[PlatformCYPlugin.SharePlugin.TITLE] = title;
				dict[PlatformCYPlugin.SharePlugin.TITLEURL] = titleUrl;
				dict[PlatformCYPlugin.SharePlugin.TEXT] = text;
				dict[PlatformCYPlugin.SharePlugin.IMAGEPATH] = imgPath;
				dict[PlatformCYPlugin.SharePlugin.IMAGEURL] = imgUrl;
				dict[PlatformCYPlugin.SharePlugin.URL] = url;
				dict[PlatformCYPlugin.SharePlugin.COMMENT] = comment;
				dict[PlatformCYPlugin.SharePlugin.SITE] = site;
				dict[PlatformCYPlugin.SharePlugin.SITEURL] = siteUrl;
				string jsonString = JsonMapper.ToJson(dict);
				try
				{
					PlatformGame.game().currencyReqMetJson(PlatformCYPlugin.SharePlugin.NAME,
							PlatformCYPlugin.SharePlugin.SHARE_ONEKEY, jsonString);
				}
				catch (Exception e)
				{
					Debug.LogError("SDK分享失败: " + e.Message);
					throw;
				}
			}
			else
			{
				Debug.Log("SDK分享插件不可用");
			}
		}
	}
}
#endif