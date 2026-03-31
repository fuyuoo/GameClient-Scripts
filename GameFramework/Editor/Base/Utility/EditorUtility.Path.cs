// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EditorUtilityX.cs
// Time:        2021-12-29 21:28:24
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: EditorUtilityX
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameFrameworkEditor
{
	public static partial class EditorUtility
	{
		public static class Path
		{
			/// <summary>
			/// 获取当前文件路径。
			/// </summary>
			/// <param name="path"></param>
			/// <returns></returns>
			public static string GetCurrentFilePath([CallerFilePath] string path = null)
			{
				return path;
			}
			
			/// <summary>
			/// 获取临时Root路径，该路径不能修改。
			/// </summary>
			/// <returns></returns>
			public static string GetBuildTempRootPath()
			{
				return System.IO.Path.GetFullPath(string.Format("{0}/../Bin", Application.dataPath));
			}

			/// <summary>
			/// 获取项目构建跟路径（构建导出根路径）。
			/// </summary>
			/// <returns></returns>
			public static string GetBuildRootPath()
			{
				return System.IO.Path.GetFullPath(EditorGameDefine.BuildWorkPath);
			}

			/// <summary>
			/// 根据asset对象获取对象完整路径。
			/// </summary>
			/// <param name="asset">Unity对象</param>
			/// <returns></returns>
			public static string GetFullPath(UnityEngine.Object asset)
			{
				string fullPath = AssetDatabase.GetAssetPath(asset);
				fullPath = Application.dataPath + fullPath;
				fullPath = fullPath.Replace("AssetsAssets", "Assets");

				return Utility.Path.GetStandardPath(fullPath);
			}

			/// <summary>
			/// 根据assetPath获取完整路径。
			/// </summary>
			/// <param name="assetPath">Unity相对路径</param>
			/// <returns></returns>
			public static string GetFullPath(string assetPath)
			{
				string fullPath = Application.dataPath + assetPath;
				fullPath = fullPath.Replace("AssetsAssets", "Assets");

				return Utility.Path.GetStandardPath(fullPath);
			}

			/// <summary>
			/// 根据exportAssetPath路径获取全路径。
			/// </summary>
			/// <param name="exportAssetPath"></param>
			/// <returns></returns>
			public static string GetExportFullPath(string exportAssetPath)
			{
				string fullPath = string.Format("{0}GameResource/{1}", Application.dataPath, exportAssetPath);
				fullPath = fullPath.Replace("AssetsAssets", "Assets");

				return Utility.Path.GetStandardPath(fullPath);
			}
			
			/// <summary>
			/// 根据全路径获取AssetPath。
			/// </summary>
			/// <param name="fullPath"></param>
			/// <returns></returns>
			public static string GetAssetPath(string fullPath)
			{
				return Utility.Path.GetStandardPath(fullPath.Substring(fullPath.IndexOf("Assets", StringComparison.Ordinal)));
			}

			/// <summary>
			/// 获取选择路径中文件资源路径列表。
			/// </summary>
			/// <returns></returns>
			public static string[] GetSelectionAssetPaths()
			{
				List<string> selectionList = new List<string>();
				Object[] selectedObjects = Selection.objects;

				foreach (Object obj in selectedObjects)
				{
					string path = AssetDatabase.GetAssetPath(obj);
					if (Directory.Exists(path))
					{
						string[] allFiles = AssetDatabase.FindAssets("*", new[] { path });
						foreach (string file in allFiles)
						{
							string assetPath = AssetDatabase.GUIDToAssetPath(file);
							if (!selectionList.Contains(assetPath) && assetPath.StartsWith("Assets/"))
							{
								selectionList.Add(assetPath);
							}
						}
					}
					else if (System.IO.File.Exists(path))
					{
						if (!selectionList.Contains(path) && path.StartsWith("Assets/"))
						{
							selectionList.Add(path);
						}
					}
				}

				return selectionList.ToArray();
			}

			/// <summary>
			/// 获取选择文件文件夹列表。
			/// </summary>
			/// <returns></returns>
			public static string[] GetSelectionFolderAssetPaths()
			{
				List<string> selectionList = new List<string>();
				Object[] selectedObjects = Selection.objects;

				foreach (Object obj in selectedObjects)
				{
					string path = AssetDatabase.GetAssetPath(obj);
					if (Directory.Exists(path))
					{
						if (!selectionList.Contains(path) && path.StartsWith("Assets/"))
						{
							selectionList.Add(path);
						}
					}
				}

				return selectionList.ToArray();
			}
		}
	}
}