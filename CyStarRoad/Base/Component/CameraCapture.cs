// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    CameraCapture.cs
// Time:        2022-04-21 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v2025.0.1
// Description: CameraCapture 截图脚本
// ========================================================================

using System;
using System.Collections;
using System.IO;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;

namespace HotFix_Project
{
	public class CameraCapture : MonoSingleton<CameraCapture>
	{
		/// <summary>
		/// 分享截图。
		/// </summary>
		private Texture2D m_ScreenShot;

		/// <summary>
		/// 截屏。
		/// </summary>
		/// <param name="cb">回调函数 传回图像本地路径</param>
		public void CaptureScreen(Action<string> cb)
		{
			StartCoroutine(CaptureFinalScreen(cb));
		}

		private IEnumerator CaptureFinalScreen(Action<string> cb)
		{
			yield return new WaitForEndOfFrame(); // 等待所有相机（包括 UI 相机）渲染完成
			GameLog.Log("CameraCapture  Start  开始截图");
            if (Screen.width <= 0 || Screen.height <= 0)
            {
                GameLog.LogError("Invalid screen size for screenshot.");
                if (cb != null)
                    cb(null);
                yield break;
            }
            m_ScreenShot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
			m_ScreenShot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); // 从屏幕缓冲区读取像素
			m_ScreenShot.Apply(); // 应用像素数据
			m_ScreenShot.name = "screenshot.png";
			var bytes = m_ScreenShot.EncodeToPNG();
			var path = Path.Combine(Application.persistentDataPath, "screenshot.png");
            try
            {
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception ex)
            {
                GameLog.LogError($"Failed to save screenshot at {path}: {ex.Message}");
                if (cb != null)
                    cb(null);
                yield break;
            }
            GameLog.Log("CameraCapture  Start  截图结束");
			if (cb != null)
			{
				cb(path);
			}
		}
	
		protected override void OnDispose()
		{
			if (m_ScreenShot)
			{
				GameObject.Destroy(m_ScreenShot);
			}
		}
	}
}
