// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IPlatformInterface.cs
// Tag:         游戏平台接口
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IPlatformInterface 游戏平台接口
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.SDK
{
	public interface IPlatformInterface
	{
		void Init(GameObject go);

		void CheckNotchInScreen(Action<bool, bool, float> callback);

		void SetNotchInfo(System.Object data);

		bool HasNotchInScreen();
		
		long GetSDCardFreeSize();

		int CopyTextToClipboard(string text);

		void SaveImageToAlbum(string path);

		void GoToAppSetting();

		void OpenUrl(string url);

		string GetMacAddress();

		/// <summary>
		/// 读取文件。
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		byte[] ReadFile(string fileName);

		/// <summary>
		/// 获取StreamAssets路径。
		/// </summary>
		/// <returns></returns>
		string GetStreamAssetsPath();

		/// <summary>
		/// 获取对应平台的存储路径。
		/// </summary>
		/// <returns></returns>
		string GetPersistentDataPath();

		/// <summary>
		/// 获取AndroidVersionCode。
		/// </summary>
		/// <returns></returns>
		string GetVersionCode();
	}
}