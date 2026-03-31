// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AbsPlatformInterface.cs
// Tag:         平台接口抽象类
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AbsPlatformInterface 平台接口抽象类
// ========================================================================

using System;
using System.IO;
using System.Net.NetworkInformation;
using UnityEngine;

namespace GameFramework.SDK
{
	public abstract class AbsPlatformInterface : IPlatformInterface
	{
		public abstract void Init(GameObject go);

		public abstract void CheckNotchInScreen(Action<bool, bool, float> callback);

		public abstract void SetNotchInfo(object data);

		public abstract bool HasNotchInScreen();

		public abstract long GetSDCardFreeSize();

		public abstract int CopyTextToClipboard(string text);

		public abstract void SaveImageToAlbum(string path);

		public abstract void GoToAppSetting();

		public abstract void OpenUrl(string url);

		public virtual string GetMacAddress()
		{
			try
			{
				var nis = NetworkInterface.GetAllNetworkInterfaces();
				foreach (var ni in nis)
				{
					if (ni.OperationalStatus == OperationalStatus.Up && ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
					{
						var address = ni.GetPhysicalAddress();
						if (address.ToString().Length > 0)
						{
							return address.ToString();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to get MAC address: " + ex.Message);
			}
			return string.Empty;
		}

		public virtual byte[] ReadFile(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				Debug.LogError("platform read fileName is empty.");
				return null;
			}
			byte[] bytes = null;
			WWW www = new WWW(fileName);
			while (!www.isDone)
			{
				/*wait*/
			}

			if (string.IsNullOrEmpty(www.error))
			{
				bytes = www.bytes;
			}
			www.Dispose();
			return bytes;
		}

		public virtual string GetStreamAssetsPath()
		{
			return $"{Application.streamingAssetsPath}/";
		}

		public virtual string GetPersistentDataPath()
		{
			return $"{Application.persistentDataPath}/";
		}

		public virtual string GetVersionCode()
		{
			return SystemInfo.operatingSystem;
		}
	}
}