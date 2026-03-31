// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformInterfaceiOS.cs
// Tag:         平台苹果端实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformInterfaceiOS 平台苹果端实现
// ========================================================================

#if !UNITY_EDITOR && (UNITY_IOS || UNITY_IPHONE)
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GameFramework.SDK
{
	public class PlatformInterfaceiOS : AbsPlatformInterface
	{
		[DllImport("__Internal")]
		private static extern bool SDK_isIPhoneX();

		[DllImport("__Internal")]
		private static extern long SDK_getFreeSpace();

		[DllImport("__Internal")]
		private static extern void SDK_copyTextToClipboard(string text);

		[DllImport("__Internal")]
		private static extern void SDK_saveImageToSystemAlbum(string path);

		[DllImport("__Internal")]
		private static extern void SDK_initPushApp();

		[DllImport("__Internal")]
		private static extern string SDK_pushNotificationOne(string time, string message);

		[DllImport("__Internal")]
		private static extern void SDK_clearNotificationOne(string notifyId);

		[DllImport("__Internal")]
		private static extern void _iOS_OpenCamera(int imageFormat, float compressRatio, int width, float aspectRatio,
				bool isVertical);

		[DllImport("__Internal")]
		private static extern void _iOS_OpenPhotoLibrary(int imageFormat, float compressRatio, int width,
				float aspectRatio, bool isVertical);

		[DllImport("__Internal")]
		private static extern float SDK_getStatusBarHight();

		[DllImport("__Internal")]
		private static extern bool SDK_isGuideLineMode();

		[DllImport("__Internal")]
		private static extern bool SDK_isAudioPermissionOn();

		[DllImport("__Internal")]
		private static extern void SDK_startAudioPermission();

		[DllImport("__Internal")]
		private static extern void SDK_goToAppSetting();
		
		private Action<bool, bool, float> m_CheckNotchCallback;

		public override void Init(GameObject go)
		{
			bool hasNotch = SDK_isIPhoneX();
			bool hasSphere = SDK_isGuideLineMode();
			SetNotchInfo(null);
		}

		public override void CheckNotchInScreen(Action<bool, bool, float> callback)
		{
			m_CheckNotchCallback = callback;
			SetNotchInfo(null);
		}

		public override void SetNotchInfo(System.Object data)
		{
			bool hasNotch = SDK_isIPhoneX();
			bool hasSphere = SDK_isGuideLineMode();
			m_CheckNotchCallback?.Invoke(hasNotch, hasSphere, -1);
		}

		public override bool HasNotchInScreen()
		{
			return SDK_isIPhoneX();
		}

		public override long GetSDCardFreeSize()
		{
			return SDK_getFreeSpace();
		}

		public override int CopyTextToClipboard(string text)
		{
			SDK_copyTextToClipboard(text);
			return 0;
		}

		public override void SaveImageToAlbum(string path)
		{
			SDK_saveImageToSystemAlbum(path);
		}

		public override void GoToAppSetting()
		{
			SDK_goToAppSetting();
		}

		public override void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}

		public override string GetStreamAssetsPath()
		{
			return $"file://{Application.dataPath}/Raw/";
		}
	}
}
#endif