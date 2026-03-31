// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformInterfaceDefault.cs
// Tag:         平台默认接口实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformInterfaceDefault 平台默认接口实现
// ========================================================================

using System;
using System.IO;
using UnityEngine;

namespace GameFramework.SDK
{
	public class PlatformInterfaceDefault : AbsPlatformInterface
	{
		private Action<bool, bool, float> m_CheckNotchCallback;
		
		public override void Init(GameObject go)
		{
		}

		public override void CheckNotchInScreen(Action<bool, bool, float> callback)
		{
			m_CheckNotchCallback = callback;
			SetNotchInfo(null);
		}

		public override void SetNotchInfo(System.Object data)
		{
			bool isPortrait = Screen.height > Screen.width;
			float notchVal = 0;
			if (isPortrait)
			{
				float fullScreenHeight = Screen.height;
				float safeScreenHeight = Screen.safeArea.height;
				float bottomSafeOffset = Screen.safeArea.y;
				float notchHeight = fullScreenHeight - safeScreenHeight - bottomSafeOffset;
				//竖屏模式下只用上下区域中大的那个，一般是相机的位置，保持UI上下偏移一致
				notchVal = Mathf.Max(notchHeight, bottomSafeOffset);
			}
			else
			{
				float fullScreenWidth = Screen.width;
				float safeScreenWidth = Screen.safeArea.width;
				float camSafeOffset = Screen.safeArea.x;
				float exHeight = fullScreenWidth - safeScreenWidth - camSafeOffset;
				//横屏模式下只用左右区域中大的那个，一般是相机的位置，保持UI左右偏移一致。上下感应区(一般是上滑操作)不考虑，做UI的时候注意一下。
				notchVal = Mathf.Max(camSafeOffset, exHeight);
			}
			m_CheckNotchCallback?.Invoke(notchVal > 0, false, notchVal);
		}

		public override bool HasNotchInScreen()
		{
			return false;
		}

		public override long GetSDCardFreeSize()
		{
			return int.MaxValue;
		}

		public override int CopyTextToClipboard(string text)
		{
			GUIUtility.systemCopyBuffer = text;
			return 0;
		}

		public override void SaveImageToAlbum(string path)
		{
		}

		public override void GoToAppSetting()
		{
		}

		public override void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}

		public override string GetPersistentDataPath()
		{
			return $"{Application.persistentDataPath}/__Cache/";
		}

		public override byte[] ReadFile(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				Debug.LogError("platform read fileName is empty.");
				return null;
			}
			byte[] bytes = File.ReadAllBytes($"{GetStreamAssetsPath()}{fileName}");
			return bytes;
		}
	}
}