// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformInterfaceWebGL.cs
// Tag:         平台接口WebGL实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformInterfaceWebGL 平台接口WebGL实现
// ========================================================================

#if !UNITY_EDITOR && UNITY_WEBGL
using System;
using UnityEngine;

namespace GameFramework.SDK
{
	public class PlatformInterfaceWebGL : AbsPlatformInterface
	{
		public override void Init(GameObject go)
		{
			throw new System.NotImplementedException();
		}

		public override void CheckNotchInScreen(Action<bool, bool, float> callback)
		{
			throw new System.NotImplementedException();
		}

		public override void SetNotchInfo(System.Object data)
		{
			throw new System.NotImplementedException();
		}

		public override bool HasNotchInScreen()
		{
			throw new System.NotImplementedException();
		}

		public override long GetSDCardFreeSize()
		{
			throw new System.NotImplementedException();
		}

		public override int CopyTextToClipboard(string text)
		{
			throw new System.NotImplementedException();
		}

		public override void SaveImageToAlbum(string path)
		{
			throw new System.NotImplementedException();
		}

		public override void GoToAppSetting()
		{
			throw new System.NotImplementedException();
		}

		public override void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}

		public override string GetMacAddress()
		{
			return "241C04EC871F";
		}
	}
}
#endif