// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderiOSHW.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderiOSHW
// ========================================================================

using System.IO;
using System.Linq;
using GameEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameFrameworkEditor
{
	public partial class AppBuilderiOSHW : AppBuilderiOS
	{
		public AppBuilderiOSHW(BuildOption option) : base(option)
		{
		}
		
		public override void OnPreBuild()
		{
			base.OnPreBuild();
			
			PluginUtility.CopyIosCYHW();
            PluginUtility.AddTargetSDKSymbol("CY_HW_SDK");
            
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		public override AppBuilderResult OnBuild()
		{
			Debug.Log("Export_hotfix_ios_shell_HW  开始构建");
			BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
			buildPlayerOptions.scenes = EditorUtility.GetEnabledScenes();
			buildPlayerOptions.target = BuildTarget.iOS;
			buildPlayerOptions.locationPathName = Option.VersionInstallTempPath;
			buildPlayerOptions.options = BuildOptions.Development;
			Debug.Log("============================ Start Export_hotfix_ios_shell_HW ,Path :" + Option.VersionInstallTempPath);
			BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
			Debug.Log("Export_hotfix_ios_shell_HW  构建结束");
			bool isSuccess = report.summary.result == BuildResult.Succeeded;
			return new AppBuilderResult(isSuccess, null, report);
		}

		public override void OnPostBuild()
		{
			base.OnPostBuild();
		}
	}
}