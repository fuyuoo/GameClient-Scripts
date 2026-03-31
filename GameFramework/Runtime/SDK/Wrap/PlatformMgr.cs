// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformMgr.cs
// Tag:         平台管理器
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformMgr 平台管理器
// ========================================================================

using System;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.SDK
{
	public class PlatformMgr : TSingleton<PlatformMgr>
	{
		/// <summary>
		/// 初始化
		/// </summary>
		/// <param name="go"></param>
		public void Init(GameObject go = null)
		{
			if (go == null)
			{
				// 可选择日志记录或抛出异常
				Debug.LogWarning("Init called with null GameObject.");
			}

			GamePlatform.Game().Init(go);
		}
		
		/// <summary>
		/// 检测手机挖孔屏、刘海屏。
		/// </summary>
		/// <param name="callback"></param>
		public void CheckNotchInScreen(Action<bool, bool, float> callback)
		{
			GamePlatform.Game().CheckNotchInScreen(callback);
		}

		/// <summary>
		/// 设置手机挖孔屏、刘海屏
		/// </summary>
		/// <param name="data"></param>
		public void SetNotchInfo(System.Object data)
		{
			GamePlatform.Game().SetNotchInfo(data);
		}

		/// <summary>
		/// 检测手机挖孔屏、刘海屏
		/// </summary>
		public bool HasNotchInScreen()
		{
			return GamePlatform.Game().HasNotchInScreen();
		}

		/// <summary>
		/// 获取SD卡剩余空间大小
		/// </summary>
		/// <returns></returns>
		public long GetSDCardFreeSize()
		{
			return GamePlatform.Game().GetSDCardFreeSize();
		}

		/// <summary>
		/// 复制文本信息到手机粘贴板
		/// </summary>
		/// <param name="text"></param>
		/// <returns></returns>
		public int CopyTextToClipboard(string text)
		{
			return GamePlatform.Game().CopyTextToClipboard(text);
		}

		/// <summary>
		/// 保存图片到手机相册
		/// </summary>
		/// <param name="path"></param>
		public void SaveImageToAlbum(string path)
		{
			GamePlatform.Game().SaveImageToAlbum(path);
		}

		/// <summary>
		/// 跳转手机设置页面
		/// </summary>
		public void GoToAppSetting()
		{
			GamePlatform.Game().GoToAppSetting();
		}

		/// <summary>
		/// 打开浏览器
		/// </summary>
		/// <param name="url"></param>
		public void OpenUrl(string url)
		{
			GamePlatform.Game().OpenUrl(url);
		}

		/// <summary>
		/// 获取手机MAC地址
		/// </summary>
		/// <returns></returns>
		public string GetMacAddress()
		{
			return GamePlatform.Game().GetMacAddress();
		}

		/// <summary>
		/// 读取文件
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public byte[] ReadFile(string fileName)
		{
			return GamePlatform.Game().ReadFile(fileName);
		}

		/// <summary>
		/// 获取StreamAssets路径
		/// </summary>
		/// <returns></returns>
		public string GetStreamAssetsPath()
		{
			return GamePlatform.Game().GetStreamAssetsPath();
		}

		/// <summary>
		/// 获取PersistentData路径
		/// </summary>
		/// <returns></returns>
		public string GetPersistentDataPath()
		{
			return GamePlatform.Game().GetPersistentDataPath();
		}
		
		/// <summary>
		/// 获取系统版本号。
		/// </summary>
		public void GetVersionCode()
		{
			GamePlatform.Game().GetVersionCode();
		}
	}
}