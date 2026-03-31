// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResAnalyzer.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResAnalyzer
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Core;
using GameFrameworkEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 构建Res分析事项， 资源assetBundle分析器。
    /// </summary>
    /// 
    public class ResAnalyzer
    {
		private readonly StringBuilder m_Sb = new StringBuilder();
		private BuildOption m_Option;
		private ResManifest m_Manifest;

		public BuildOption Option => m_Option;
		public ResManifest Manifest => m_Manifest;

		public void Parse(BuildOption buildOption, ResManifest manifest)
		{
			m_Option = buildOption;
			m_Manifest = manifest;

			m_Sb.Length = 0;
			ParseBundleDeps();
			Save("dep");

			m_Sb.Length = 0;
			ParseBundleSize();
			Save("size");
		}

		/// <summary>
		/// 检查资源依赖。
		/// </summary>
		private void ParseBundleDeps()
		{
			if (!Manifest)
			{
				return;
			}

			ResBundleInfo[] bundles = Manifest.Bundles;
			if (bundles == null)
			{
				return;
			}

			m_Sb.AppendLine("index,assetBundle,deps,depsCount");

			int bundleIndex = 1;
			foreach (ResBundleInfo bundle in bundles)
			{
				ResBundleInfo[] depBundleInfos = Manifest.GetAllDependencies(bundle.Name);
				if (depBundleInfos != null)
				{
					if (depBundleInfos.Length > 8)
					{
						StringBuilder depSb = new StringBuilder();
						depSb.Append("\"");
						int index = 1;
						foreach (ResBundleInfo depBundleInfo in depBundleInfos)
						{
							depSb.Append($"{index}: {depBundleInfo.Name}\n");
							index++;
						}

						depSb.Append("\"");
						m_Sb.AppendLine($"{bundleIndex},{bundle.Name},{depSb},{depBundleInfos.Length}");
						bundleIndex++;
					}
				}
			}
		}

		/// <summary>
		/// 检查资源大小。
		/// </summary>
		private void ParseBundleSize()
		{
			if (Option == null)
			{
				return;
			}

			m_Sb.AppendLine("index,assetBundle,size(kb),size(mb),type");

			string workPath = Option.WorkingPath;
			string[] files = EditorUtility.File.GetAllFiles(workPath, new[] { ".txt" });
			int index = 1;
			foreach (string file in files)
			{
				if (!File.Exists(file))
				{
					continue;
				}

				FileInfo fileInfo = new FileInfo(file);
				long fileSizeKB = fileInfo.Length / 1024;
				bool isLargeFile = fileSizeKB > 1024;
				bool isSmallFile = fileSizeKB < 10;

				if (isLargeFile || isSmallFile)
				{
					string filePath = file.Substring(Application.dataPath.Length + 2);
					string fileType = isLargeFile ? "largeFile" : "littleFile";
					m_Sb.AppendLine($"{index},{filePath},{fileSizeKB}kb,{fileSizeKB / 1024}mb,{fileType}");
					index++;
				}
			}
		}

		/// <summary>
		/// 保存文件。
		/// </summary>
		private void Save(string fileName)
		{
			string outputPath = GetOutputPath(fileName);
			if (File.Exists(outputPath))
			{
				File.Delete(outputPath);
			}

			File.WriteAllText(outputPath, m_Sb.ToString());
		}

		private static string GetOutputPath(string fileName)
		{
			return $"Logs/assetbundle_{fileName}_analysis_check_{DateTime.Now:yyyyMMddHHmmssfff}.txt";
		}
    }
}
