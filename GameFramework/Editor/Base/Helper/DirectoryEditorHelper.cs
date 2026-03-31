// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DirectoryEditorHelper.cs
// Time:        2021-12-27 20:37:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DirectoryEditorHelper
// ========================================================================

using System;
using System.Diagnostics;
using GameFramework.Base;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	/// <summary>
	/// 辅助引擎重要目录工具。
	/// </summary>
	public static class DirectoryEditorHelper
	{
		/// <summary>
		/// 常用文件夹。
		/// </summary>
		private static readonly string s_TemporaryCachePath = Application.temporaryCachePath;

		private static readonly string s_PersistentDataPath = Application.persistentDataPath;
		private static readonly string s_StreamingAssetsPath = Application.streamingAssetsPath;
		private static readonly string s_ApplicationDataPath = Application.dataPath;

		/// <summary>
		/// 打开 Temporary Cache Path 文件夹。
		/// </summary>
		[MenuItem("Assets/Tools/System Directory/1: TemporaryCachePath", false, 301)]
		[MenuItem("Tools/System Directory/1: TemporaryCachePath", false, 301)]
		private static void OpenFolderTemporaryCachePath()
		{
			InternalOpenFolder(s_TemporaryCachePath);
		}

		/// <summary>
		/// 打开 Persistent Data Path 文件夹。
		/// </summary>
		[MenuItem("Assets/Tools/System Directory/2: PersistentDataPath", false, 302)]
		[MenuItem("Tools/System Directory/2: PersistentDataPath", false, 302)]
		private static void OpenFolderPersistentDataPath()
		{
			InternalOpenFolder(s_PersistentDataPath);
		}

		/// <summary>
		/// 打开 Streaming Assets Path 文件夹。
		/// </summary>
		[MenuItem("Assets/Tools/System Directory/3: StreamingAssets", false, 303)]
		[MenuItem("Tools/System Directory/3: StreamingAssets", false, 303)]
		private static void OpenFolderStreamingAssetsPath()
		{
			InternalOpenFolder(s_StreamingAssetsPath);
		}

		/// <summary>
		/// 打开 Data Path 文件夹。
		/// </summary>
		[MenuItem("Assets/Tools/System Directory/4: DataPath", false, 304)]
		[MenuItem("Tools/System Directory/4: DataPath", false, 304)]
		private static void OpenFolderDataPath()
		{
			InternalOpenFolder(s_ApplicationDataPath);
		}

		/// <summary>
		/// 打开指定文件夹。
		/// </summary>
		/// <param name="folderPath"></param>
		/// <exception cref="Exception"></exception>
		private static void InternalOpenFolder(string folderPath)
		{
			folderPath = Utility.Path.GetStandardPath(string.Format("\"{0}\"", folderPath));
			folderPath = folderPath.Replace("/", "\\");
			EditorUtility.SetTextCopyBuffer(folderPath);
			switch (Application.platform)
			{
				case RuntimePlatform.WindowsEditor:
					Process.Start("explorer.exe", folderPath);
					break;
				case RuntimePlatform.OSXEditor:
					Process.Start("open", folderPath);
					break;
				default:
					throw new Exception(string.Format("Not support folder on '{0}' platform.", Application.platform.ToString()));
			}
		}
	}
}