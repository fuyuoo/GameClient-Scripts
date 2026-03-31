// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderHarmonyOS.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderHarmonyOS
// ========================================================================

using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameFrameworkEditor
{
	public partial class AppBuilderHarmonyOS : IAppBuilderPlatform
	{
		protected readonly BuildOption m_Option;
		public BuildOption Option => m_Option;

		public AppBuilderHarmonyOS()
		{
		}
		
		public AppBuilderHarmonyOS(BuildOption option)
		{
			m_Option = option;
		}
		
		public virtual void OnPreBuild()
		{
			EditorUtility.Symbols.AddDefineSymbol("_LOG");
		}

		public virtual AppBuilderResult OnBuild()
		{
			BuildPlayerOptions playerOptions = new BuildPlayerOptions();
			playerOptions.scenes = EditorUtility.GetEnabledScenes();
#if UNITY_OPENHARMONY
			if (EditorUserBuildSettings.exportAsOpenHarmonyProject)
			{
				playerOptions.locationPathName = Option.VersionInstallTempPath;
			}
			else
			{
				playerOptions.locationPathName = Option.VersionInstallFileTempPath;
			}
#endif
			playerOptions.target = Option.Target;
			playerOptions.options = BuildOptions.None;
			
			BuildReport report = BuildPipeline.BuildPlayer(playerOptions);
			bool isSuccess = report.summary.result == BuildResult.Succeeded;
			return new AppBuilderResult(isSuccess, null, report);
		}

		public virtual void OnPostBuild()
		{
			if (!Directory.Exists(Option.VersionInstallTempPath))
			{
				Debug.LogError("Build app file temp is null.");
				return;
			}
			
			// 压缩版本文件
			if (File.Exists(Option.VersionInstallFileTempZipPath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallFileTempZipPath);
			}
			bool isSuccess = EditorUtility.Compress.Zip(Option.VersionInstallTempPath, Option.VersionInstallFileTempZipPath);
			if (isSuccess)
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallTempPath);    
			}
            
			// 拷贝到最新目录
			if (File.Exists(Option.VersionInstallLastFilePath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallLastFilePath);
			}
			EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempZipPath, Option.VersionInstallLastFilePath);

			// 拷贝到版本目录
			if (File.Exists(Option.VersionInstallFilePath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallFilePath);
			}
			FileUtil.CopyFileOrDirectory(Option.VersionInstallFileTempZipPath, Option.VersionInstallFilePath);
		}
	}
}