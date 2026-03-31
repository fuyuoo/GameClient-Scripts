// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EditorUtilityX.Compress.cs
// Time:        2024-1-4 15:43:21
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2024.3.30
// Description: 编辑器辅助类，脚本实行相关辅助类。
// ========================================================================

using System;
using System.Diagnostics;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;
using Debug = System.Diagnostics.Debug;

namespace GameFrameworkEditor
{
	public static partial class EditorUtility
	{
		public static class Compress
		{
			/// <summary>
			/// 压缩文件夹为 ZIP 文件。
			/// </summary>
			/// <param name="src"></param>
			/// <param name="dst"></param>
			/// <returns></returns>
			public static bool Zip(string src, string dst)
			{
				string buildDir = Directory.GetParent(Application.dataPath).ToString();
				Process p = new Process();
				p.StartInfo.FileName = buildDir + "/Assets/Other/Tool/7za.exe";
				p.StartInfo.Arguments = "a " + dst + " " + src;
				p.StartInfo.CreateNoWindow = true;
				p.StartInfo.UseShellExecute = false;
				p.StartInfo.RedirectStandardOutput = true;
				p.StartInfo.RedirectStandardError = true;
				p.Start();
				p.WaitForExit();
				if (p.ExitCode != 0)
				{
					UnityEngine.Debug.LogError("7z error. " + Path.GetFullPath(src) + " " + Path.GetFullPath(dst));
					return false;
				}

				UnityEngine.Debug.Log("[Build] compress finish: " + Path.GetFullPath(dst));
				return true;
			}

			/// <summary>
			/// 解压zip文件。
			/// </summary>
			/// <param name="zipFilePath">解压文件路径。</param>
			public static void UnZip(string zipFilePath)
			{
				if (!System.IO.File.Exists(zipFilePath))
				{
					Console.WriteLine("Cannot find file '{0}'", zipFilePath);
					return;
				}

				using (ZipInputStream inputStream = new ZipInputStream(System.IO.File.OpenRead(zipFilePath)))
				{
					ZipEntry theEntry;
					while ((theEntry = inputStream.GetNextEntry()) != null)
					{
						Console.WriteLine(theEntry.Name);
						string directoryName = System.IO.Path.GetDirectoryName(theEntry.Name);
						string fileName = System.IO.Path.GetFileName(theEntry.Name);

						// 创建目录
						if (directoryName.Length > 0)
						{
							Directory.CreateDirectory(directoryName);
						}

						if (fileName != String.Empty)
						{
							if (theEntry.Name != null)
								using (FileStream streamWriter = System.IO.File.Create(theEntry.Name))
								{
									int size = 4096;
									byte[] data = new byte[size];
									while (true)
									{
										size = inputStream.Read(data, 0, data.Length);
										if (size > 0)
										{
											streamWriter.Write(data, 0, size);
										}
										else
										{
											break;
										}
									}
								}
						}
					}
				}
			}
		}
	}
}