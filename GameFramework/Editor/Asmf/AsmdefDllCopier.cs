// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AsmdefDllCopier.cs
// Time:        2025-07-31 15:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.1.0
// Description: AsmdefDllCopier。编辑器工具，用于编译所有.asmdef文件的DLL及其依赖项并复制到指定目录。
// ========================================================================

using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor.Compilation;

namespace GameFrameworkEditor
{
	public class AsmdefDllCopier : UnityEditor.Editor
	{
		/// <summary>
		/// 输出目录
		/// </summary>
		private static readonly string s_OutputDirectory = "Assets/Scripts/GameFramework/Runtime/Lib~/";

		/// <summary>
		/// 是否包含依赖项
		/// </summary>
		private static readonly bool s_IncludeDependencies = true;

		/// <summary>
		/// 是否拷贝PDB调试文件
		/// </summary>
		private static readonly bool s_CopyPdbFiles = true;

		/// <summary>
		/// 是否拷贝XML文档文件
		/// </summary>
		private static readonly bool s_CopyXmlDocFiles = true;

		[MenuItem("Tools/Asmf/Compilation GameFramework Library")]
		public static void ShowWindow()
		{
			CopyAllAsmdefDllsWithDependencies();
		}

		/// <summary>
		/// 拷贝所有.asmdef文件的DLL及其依赖项到指定目录
		/// </summary>
		public static void CopyAllAsmdefDllsWithDependencies()
		{
			// 确保目标目录存在
			if (!Directory.Exists(s_OutputDirectory))
			{
				Directory.CreateDirectory(s_OutputDirectory);
			}

			// 强制编译项目
			AssetDatabase.Refresh();
			CompilationPipeline.RequestScriptCompilation();

			// 延迟执行以确保编译完成
			EditorApplication.delayCall += ExecuteCopyProcess;
		}

		/// <summary>
		/// 执行拷贝流程
		/// </summary>
		private static void ExecuteCopyProcess()
		{
			// 获取所有.asmdef文件
			string[] asmdefFiles =
					Directory.GetFiles(Application.dataPath, "*.asmdef", SearchOption.AllDirectories);
			var allAssemblies = CompilationPipeline.GetAssemblies();
			var copiedAssemblies = new HashSet<string>();
			int copiedCount = 0;

			foreach (string asmdefPath in asmdefFiles)
			{
				string relativePath = "Assets" + asmdefPath.Replace(Application.dataPath, "").Replace("\\", "/");
				string assemblyName = Path.GetFileNameWithoutExtension(relativePath);

				// 处理程序集及其依赖项
				ProcessAssembly(assemblyName, allAssemblies, copiedAssemblies, ref copiedCount);
			}

			AssetDatabase.Refresh();
			Debug.Log($"Successfully copied {copiedCount} files to {s_OutputDirectory}");
		}

		/// <summary>
		/// 处理单个程序集及其依赖项
		/// </summary>
		/// <param name="assemblyName">程序集名称</param>
		/// <param name="allAssemblies">所有程序集列表</param>
		/// <param name="copiedAssemblies">已拷贝程序集集合</param>
		/// <param name="copiedCount">已拷贝文件计数</param>
		private static void ProcessAssembly(string assemblyName, Assembly[] allAssemblies, HashSet<string> copiedAssemblies, ref int copiedCount)
		{
			if (copiedAssemblies.Contains(assemblyName))
				return;

			var assembly = allAssemblies.FirstOrDefault(a => a.name == assemblyName);
			if (assembly == null)
			{
				Debug.LogWarning($"Assembly not found: {assemblyName}");
				return;
			}

			// 处理依赖项
			if (s_IncludeDependencies)
			{
				foreach (var dependency in assembly.assemblyReferences)
				{
					if (!IsSystemAssembly(dependency.name))
					{
						ProcessAssembly(dependency.name, allAssemblies, copiedAssemblies, ref copiedCount);
					}
				}
			}

			// 拷贝程序集文件
			string scriptAssembliesPath = Path.Combine(Application.dataPath, "../Library/ScriptAssemblies");
			CopyAssemblyFiles(assemblyName, scriptAssembliesPath, copiedAssemblies, ref copiedCount);
		}

		/// <summary>
		/// 拷贝程序集相关文件
		/// </summary>
		/// <param name="assemblyName">程序集名称</param>
		/// <param name="scriptAssembliesPath">脚本程序集路径</param>
		/// <param name="copiedAssemblies">已拷贝程序集集合</param>
		/// <param name="copiedCount">已拷贝文件计数</param>
		private static void CopyAssemblyFiles(string assemblyName, string scriptAssembliesPath, HashSet<string> copiedAssemblies, ref int copiedCount)
		{
			if (!IsFrameworkAssembly(assemblyName))
			{
				return;
			}
			
			// 拷贝DLL文件
			string dllPath = Path.Combine(scriptAssembliesPath, $"{assemblyName}.dll");
			if (File.Exists(dllPath))
			{
				CopyFileToTarget(dllPath, $"{assemblyName}.dll");
				copiedCount++;

				// 拷贝PDB文件
				if (s_CopyPdbFiles)
				{
					string pdbPath = Path.Combine(scriptAssembliesPath, $"{assemblyName}.pdb");
					if (File.Exists(pdbPath))
					{
						CopyFileToTarget(pdbPath, $"{assemblyName}.pdb");
						copiedCount++;
					}
				}

				// 拷贝XML文档文件
				if (s_CopyXmlDocFiles)
				{
					string xmlPath = Path.Combine(scriptAssembliesPath, $"{assemblyName}.xml");
					if (File.Exists(xmlPath))
					{
						CopyFileToTarget(xmlPath, $"{assemblyName}.xml");
						copiedCount++;
					}
				}

				copiedAssemblies.Add(assemblyName);
				Debug.Log($"Copied {assemblyName} assembly files");
			}
			else
			{
				Debug.LogWarning($"DLL file not found for assembly: {assemblyName}");
			}
		}

		/// <summary>
		/// 拷贝文件到目标目录
		/// </summary>
		/// <param name="sourcePath">源文件路径</param>
		/// <param name="targetFileName">目标文件名</param>
		private static void CopyFileToTarget(string sourcePath, string targetFileName)
		{
			string targetPath = Path.Combine(s_OutputDirectory, targetFileName);
			File.Copy(sourcePath, targetPath, true);
		}

		/// <summary>
		/// 判断是否为系统程序集
		/// </summary>
		/// <param name="assemblyName">程序集名称</param>
		/// <returns>是否为系统程序集</returns>
		private static bool IsSystemAssembly(string assemblyName)
		{
			// 系统程序集列表
			var systemAssemblies = new HashSet<string>
			{
					"mscorlib", "System", "System.Core", "UnityEngine", "UnityEditor",
					"netstandard", "UnityEngine.CoreModule", "nunit.framework"
			};

			return systemAssemblies.Contains(assemblyName) ||
			       assemblyName.StartsWith("System.") ||
			       assemblyName.StartsWith("UnityEngine.") ||
			       assemblyName.StartsWith("UnityEditor.") ||
			       assemblyName.StartsWith("Unity.") ||
			       assemblyName.StartsWith("Microsoft.") ||
			       assemblyName.StartsWith("Mono.") ||
			       assemblyName.StartsWith("mcs");
		}

		/// <summary>
		/// 是否框架程序集。
		/// </summary>
		/// <param name="assemblyName"></param>
		/// <returns></returns>
		private static bool IsFrameworkAssembly(string assemblyName)
		{
			return assemblyName.StartsWith("GameFramework") 
			       && !(assemblyName.StartsWith("GameFramework.Logic") 
			            || assemblyName.StartsWith("GameFramework.SDK") 
			            || assemblyName.StartsWith("GameFramework.Editor"));
		}
	}
}