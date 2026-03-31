// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EditorUtilityX.File.cs
// Time:        2024-1-4 15:43:21
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2024.3.30
// Description: 编辑器辅助类，脚本实行相关辅助类。
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;

namespace GameFrameworkEditor
{
	public static partial class EditorUtility
	{
		public static class File
		{
			/// <summary>
			/// 获取选择的所有文件
			/// </summary>
			public static string[] GetAllFiles()
			{
				List<string> allFiles = new List<string>();
				for (int i = 0; i < Selection.objects.Length; i++)
				{
					string s = Path.GetFullPath(Selection.objects[i]);
					allFiles.Add(s);
				}

				return allFiles.ToArray();
			}

			/// <summary>
			/// 获取一个根目录下的所有文件。
			/// </summary>
			/// <param name="dirPath">目录路径</param>
			/// <param name="patterns">匹配规则列表</param>
			/// <param name="filters">过滤规则列表</param>
			/// <returns>返回查找到列表</returns>
			public static string[] GetAllFiles(string dirPath, string[] patterns, string[] filters = null)
			{
				List<string> allFiles = new List<string>();
				string[] files = Directory.GetFiles(dirPath, "*.*", SearchOption.AllDirectories);
				foreach (string file in files)
				{
					bool isFind = false;
					if (patterns != null)
					{
						for (int i = 0; i < patterns.Length; i++)
						{
							if (file.EndsWith(patterns[i]) || patterns[i] == "*")
							{
								isFind = true;
							}
						}
					}

					if (filters != null)
					{
						for (int i = 0; i < filters.Length; i++)
						{
							if (file.Contains(filters[i]))
							{
								isFind = false;
							}
						}
					}

					if (!isFind)
					{
						continue;
					}

					allFiles.Add(Utility.Path.GetStandardPath(file));
				}

				return allFiles.ToArray();
			}
		}
		
		/// <summary>
        /// 写流到文件中。
        /// </summary>
        /// <param name="filePath">文件路径。</param>
        /// <param name="buffer">文件流。</param>
        /// <exception cref="FrameworkException"></exception>
        public static void WriteToFile(string filePath, byte[] buffer)
        {
            if (System.IO.File.Exists(filePath))
            {
                FileUtil.DeleteFileOrDirectory(filePath);
            }

            FileStream fileStream = null;
            BinaryWriter bineryWriter = null;
            try
            {
                fileStream = System.IO.File.Open(filePath, FileMode.Create);
                bineryWriter = new BinaryWriter(fileStream);
                bineryWriter.Write(buffer);
            }
            catch (Exception e)
            {
                throw new FrameworkException("FileStream writer exception.");
            }
            finally
            {
                if (bineryWriter != null)
                {
                    bineryWriter.Dispose();
                }
                if (fileStream != null)
                {
                    fileStream.Dispose();
                }
            }
        }

		/// <summary>
		/// 下文本数组到文件中。
		/// </summary>
		/// <param name="filePath"></param>
		/// <param name="stringArray"></param>
		/// <exception cref="FrameworkException"></exception>
        public static void WriteToTextFile(string filePath, string[] stringArray)
        {
            if (System.IO.File.Exists(filePath))
            {
                FileUtil.DeleteFileOrDirectory(filePath);
            }

            StreamWriter streamWriter = null;

            try
            {
                streamWriter = new StreamWriter(filePath, true, Encoding.UTF8);
                for (int i = 0; i < stringArray.Length; i++)
                {
                    streamWriter.WriteLine(stringArray[i]);
                }
            }
            catch (Exception e)
            {
                throw new FrameworkException("FileStream writer exception.");
            }
            finally
            {
                if (streamWriter != null)
                {
                    streamWriter.Dispose();
                }
            }
        }
	}
}