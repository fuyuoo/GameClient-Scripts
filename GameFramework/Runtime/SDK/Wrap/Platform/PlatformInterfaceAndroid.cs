// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformInterfaceAndroid.cs
// Tag:         游戏平台android实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformInterfaceAndroid 游戏平台android实现
// ========================================================================

#if !UNITY_EDITOR && UNITY_ANDROID
using System;
using UnityEngine;

namespace GameFramework.SDK
{
	public class PlatformInterfaceAndroid : AbsPlatformInterface
	{
		private const string NOTCH_CALLBACK_METHOD = "OnNotchCallBack";
		private const string GAMEOBJECT_ACTION_NAME = "GameHotfix";

		private AndroidJavaObject helper;
		private bool isHasNotch;
		private bool isSphere;
		private Vector2 notchSize;
		
		private Action<bool, bool, float> m_CheckNotchCallback;

		private AndroidJavaClass m_JavaClassTool;
		
		public override void Init(GameObject go)
		{
			helper = new AndroidJavaObject("com.wcl.notchfit.utils.CyAndroidUtils");
			AndroidJavaClass jClass = new("com.unity3d.player.UnityPlayer");
			AndroidJavaObject jContext = jClass.GetStatic<AndroidJavaObject>("currentActivity");
			helper.CallStatic("getNotchProperty", GAMEOBJECT_ACTION_NAME, NOTCH_CALLBACK_METHOD, jContext);
			
			m_JavaClassTool = new AndroidJavaClass("com.cyou.tw.Tools");// 应该统一到wcl库里面去
		}

		public override void CheckNotchInScreen(Action<bool, bool, float> callback)
		{
			m_CheckNotchCallback = callback;
			AndroidJavaClass jClass = new("com.unity3d.player.UnityPlayer");
			AndroidJavaObject jContext = jClass.GetStatic<AndroidJavaObject>("currentActivity");
			helper.CallStatic("getNotchProperty", GAMEOBJECT_ACTION_NAME, NOTCH_CALLBACK_METHOD, jContext);
		}

		public override void SetNotchInfo(System.Object data)
		{
			Debug.Log("获取到异形屏数据：" + data);
			if (data == null || string.IsNullOrEmpty(data.ToString())) return;
			string[] dataArr = data.ToString().Split(",");
			if (dataArr.Length < 5) return;
			try
			{
				isHasNotch = bool.Parse(dataArr[0]);
				notchSize = new Vector2(float.Parse(dataArr[1]), float.Parse(dataArr[2]));
				isSphere = bool.Parse(dataArr[4]);
				var size = dataArr[3] == "Top" ? notchSize.y : notchSize.x;
				m_CheckNotchCallback?.Invoke(isHasNotch, isSphere, size);
			}
			catch (Exception ex)
			{
				Debug.LogError("解析异形屏数据失败:" + ex.Message);
			}
		}

		public override bool HasNotchInScreen()
		{
			return isHasNotch;
		}

		public override long GetSDCardFreeSize()
		{
			Debug.Log("getSDCardFreeSize============================");
			return helper.CallStatic<long>("getSDCardFreeSize");
		}

		public override int CopyTextToClipboard(string text)
		{
			return helper.CallStatic<int>("copyTextToClipboard", text);
		}

		public override void SaveImageToAlbum(string path)
		{
			helper.CallStatic<int>("saveImageToAlbum", path);
		}

		public override void GoToAppSetting()
		{
			helper.CallStatic("goToAppSetting");
		}

		public override void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}

		/// <summary>
		/// android 环境下读取文件，
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public override byte[] ReadFile(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				Debug.LogError("platform read fileName is empty.");
				return null;
			}
			byte[] bytes = null;
			if (!Application.isEditor)
			{
				if (m_JavaClassTool == null)
				{
					return null;
				}
			    bytes = m_JavaClassTool.CallStatic<byte[]>("getBytesInAssets", fileName);
			}
			else
			{
				WWW www = new WWW($"{GetStreamAssetsPath()}{fileName}");
				while (!www.isDone)
				{
					/*wait*/
				}
				if (string.IsNullOrEmpty(www.error))
				{
					bytes = www.bytes;
				}
				www.Dispose();
			}
			return bytes;
		}

		public override string GetVersionCode()
		{
			if (m_JavaClassTool == null)
			{
				return "invalid";
			}
			return m_JavaClassTool.CallStatic<string>("getVersionCode");
		}
	}
}
#endif