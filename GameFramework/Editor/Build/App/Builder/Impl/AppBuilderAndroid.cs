// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderAndroid.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderAndroid
// ========================================================================

using System;
using System.IO;
using GameFrameworkEditor;
using GameEditor;
using GameFramework.Base;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameFrameworkEditor
{
	/// <summary>
	/// 构建Android
	/// </summary>
	public class AppBuilderAndroid : IAppBuilderPlatform
	{
		protected readonly BuildOption m_Option;
		public BuildOption Option => m_Option;

		public AppBuilderAndroid(BuildOption option)
		{
			m_Option = option;
		}

		public virtual void OnPreBuild()
		{
			// 优化下IL2cpp执行速度
			PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSize);
			PlayerSettings.Android.bundleVersionCode = Option.PubConfig.AppVersion;
			if (Option.ConfigureType == ConfigureType.Distribution)
			{
				EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Debugging;
			}

			PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, Option.ScriptingBackend);
			PlayerSettings.Android.targetArchitectures = Option.OptAndroid.Architectures;
			
			EditorUserBuildSettings.development = false;
			EditorUserBuildSettings.connectProfiler = false;

			EditorUserBuildSettings.buildAppBundle = Option.OptAndroid.IsAppBundle;
			EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

			EditorUtility.Symbols.AddDefineSymbol("_LOG");
		}

		public virtual AppBuilderResult OnBuild()
		{
			BuildPlayerOptions playerOptions = new BuildPlayerOptions();
			playerOptions.scenes = EditorUtility.GetEnabledScenes();
			playerOptions.locationPathName = Option.VersionInstallFileTempPath;
			playerOptions.target = Option.Target;
			playerOptions.options = BuildOptions.None;
			
			BuildReport report = BuildPipeline.BuildPlayer(playerOptions);
			bool isSuccess = report.summary.result == BuildResult.Succeeded;
			return new AppBuilderResult(isSuccess, null, report);
		}

		public virtual void OnPostBuild()
		{
			if (File.Exists(Option.VersionInstallTempPath))
			{
				Debug.LogError("Build app file temp is null.");
				return;
			}
			Debug.Log($"[Build] app build success, filePath: {Option.VersionInstallTempPath}");
		}
	}
}