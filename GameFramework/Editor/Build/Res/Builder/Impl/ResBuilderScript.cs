// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBuilderScript.cs
// Time:        2022-05-16 10:53:29
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ResBuilderScript
// ========================================================================

using System.Diagnostics;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFramework.Logic;
using GameFrameworkEditor;
using HybridCLR.Editor;
using HybridCLR.Editor.Commands;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GameFrameworkEditor
{
	/// <summary>
	/// 代码打包。
	/// </summary>
	public class ResBuilderScript : ResBuilderGeneral
	{
		public static readonly byte[] ENCRYPTION_CODE = new byte[] { 0x05, 0x62, 0x83 };

		// [MenuItem("Tools/Build/Build-Code", false, 301)]
		private static void BuildCodeMenu()
		{
			BuildOption option = new BuildOption();
			option.ConfigureType = ConfigureType.Development;
			option.PlatformType = EditorUtility.GetCurrentBuildPlatformType();
			Start(option);
		}

		/// <summary>
		/// 对完打Lua接口。
		/// </summary>
		/// <param name="option"></param>
		public static void Start(BuildOption option)
		{
			ResBuilderScript builderScript = new ResBuilderScript(null);
			builderScript.Option = option;
			builderScript.Build();
		}

		/// <summary>
		/// 构建函数。
		/// </summary>
		/// <param name="builder"></param>
		public ResBuilderScript(ResBuilder builder) : base(builder)
		{
		}

		protected override bool OnAssetBuild()
		{
			Stopwatch watch = new Stopwatch();
			watch.Start();
			{
				AssetDatabase.StartAssetEditing();

				// HybridCLR 一键打包执行的生成命令(LinkXml、AotDlls、il2CppDef等)
				PrebuildCommand.GenerateAll();

				string dstDir = Option.CodeTempPath;
				if (Directory.Exists(dstDir))
				{
					FileUtil.DeleteFileOrDirectory(dstDir);
				}

				EditorUtility.DeleteEmptyDirectories(dstDir);

				CopyAOTAssemblies(dstDir);
				CopyHotUpdateAssemblies(dstDir);
				AssetDatabase.Refresh();
				
				// 适配配置拷贝
				BuildTargetGroup buildTarget = EditorUtility.GetBuildTargetGroupByType(Option.PlatformType);
				CopyGameConfigJson(buildTarget);
				
				AssetDatabase.StopAssetEditing();
				AssetDatabase.Refresh();
			}
			watch.Stop();

			Debug.Log("[Res] build script success, time = " + watch.Elapsed.TotalSeconds);

			return true;
		}

		private static void CopyAOTAssemblies(string dstPath)
		{
			var target = EditorUserBuildSettings.activeBuildTarget;
			string aotAssembliesSrcDir = SettingsUtil.GetAssembliesPostIl2CppStripDir(target);

			if (!Directory.Exists(dstPath))
			{
				Directory.CreateDirectory(dstPath);
			}

			DirectoryInfo directory = new DirectoryInfo(dstPath);
			foreach (FileInfo file in directory.GetFiles())
			{
				file.Delete();
			}

			foreach (string dllName in PreloaderCoder.AotDllList)
			{
				string srcDllPath = $"{aotAssembliesSrcDir}/{dllName}.dll";
				if (!File.Exists(srcDllPath))
				{
					Debug.LogError($"ab中添加AOT补充元数据dll:{srcDllPath} 时发生错误,文件不存在。裁剪后的AOT dll在BuildPlayer时才能生成，因此需要你先构建一次游戏App后再打包。");
					continue;
				}
				string dllBytesPath = $"{dstPath}/{dllName}.bytes";
				File.Copy(srcDllPath, dllBytesPath, true);
				Debug.Log($"[CopyAOTAssembliesToStreamingAssets] copy AOT dll {srcDllPath} -> {dllBytesPath}");
			}
		}

		/// <summary>
		/// 处理dll
		/// </summary>
		private static void CopyHotUpdateAssemblies(string dstPath)
		{
			BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
			string hotfixDllSrcDir = SettingsUtil.GetHotUpdateDllsOutputDirByTarget(target);
			foreach (var dll in SettingsUtil.HotUpdateAssemblyFilesExcludePreserved)
			{
				string dllPath = $"{hotfixDllSrcDir}/{dll}";
				string dllBytesPath = $"{dstPath}/{Path.GetFileNameWithoutExtension(dll)}.bytes";
				File.Copy(dllPath, dllBytesPath, true);
				Debug.Log($"[CopyHotUpdateAssembliesToStreamingAssets] copy hotfix dll {dllPath} -> {dllBytesPath}");
			}
		}

		/// <summary>
		/// 拷贝游戏配置。
		/// </summary>
		/// <param name="target"></param>
		private static void CopyGameConfigJson(BuildTargetGroup target)
		{
			string aotAssembliesDstDir = Application.dataPath + "/GameResource/Config/";
			if (!Directory.Exists(aotAssembliesDstDir))
			{
				Directory.CreateDirectory(aotAssembliesDstDir);
			}
			DirectoryInfo directory = new DirectoryInfo(aotAssembliesDstDir);
			foreach (FileInfo file in directory.GetFiles()) 
			{
				file.Delete();
			}

			string platformResStr = "Android";
			if (target == BuildTargetGroup.iOS)
			{
				platformResStr = "IOS";
			}
			else if (target == BuildTargetGroup.WebGL)
			{
				platformResStr = "WebGL";
			}
#if UNITY_OPENHARMONY
	        else if (target == BuildTargetGroup.OpenHarmony)
	        {
	            platformResStr = "OpenHarmony";
	        }
#endif
			string yuanPath = Application.dataPath + "/PlatformRes/" + platformResStr + "/GameCofig";
			DirectoryInfo dir = new DirectoryInfo(yuanPath);
			FileInfo[] fil = dir.GetFiles();
			foreach (FileInfo f in fil)
			{
				File.Copy(f.FullName, aotAssembliesDstDir + f.Name, true);
			}
			AssetDatabase.Refresh();
		}

		public override bool OnPostBuild()
		{
			AssetDatabase.StartAssetEditing();
			{
				// if (Directory.Exists(Option.CodeTempPath))
				// {
				// 	FileUtil.DeleteFileOrDirectory(Option.CodeTempPath);
				// }
			}
			AssetDatabase.StopAssetEditing();
			AssetDatabase.Refresh();
			return base.OnPostBuild();
		}
	}
}