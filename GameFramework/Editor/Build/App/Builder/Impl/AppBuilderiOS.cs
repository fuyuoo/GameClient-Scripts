// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderiOS.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderiOS
// ========================================================================

using System.IO;
using GameEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameFrameworkEditor
{
	public partial class AppBuilderiOS : IAppBuilderPlatform
	{
		protected readonly BuildOption m_Option;
		public BuildOption Option => m_Option;

		public AppBuilderiOS(BuildOption option)
		{
			m_Option = option;
		}

		public virtual void OnPreBuild()
		{
			// 优化下IL2cpp执行速度
			PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.iOS, Il2CppCodeGeneration.OptimizeSize);
			PlayerSettings.iOS.buildNumber = Option.PubConfig.AppVersion.ToString();
			
			// todo 临时添加，之前的逻辑
			string sdkType = "CyForeign";
			string isRelease = Option.IsDebug ? "false" : "true";
			string fileName = Option.IsDebug ? "dev" : "dis";
            
			// ConfigFileHelper.SetCyPListConfigIsDev(sdkType, isRelease);
			// XcodeConfigData data = ConfigFileHelper.LoadConfigData(sdkType, fileName);
			// PlayerSettings.gcIncremental = false;
			// PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS,data.identifier);
			// PlayerSettings.iOS.iOSManualProvisioningProfileID = data.profileId;
			// PlayerSettings.iOS.appleDeveloperTeamID = data.signingTeamId;
			// PlayerSettings.iOS.iOSManualProvisioningProfileType = ProvisioningProfileType.Automatic;
			// PlayerSettings.iOS.appleEnableAutomaticSigning = true;
			
			PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, Option.ScriptingBackend);
			
			EditorUtility.Symbols.AddDefineSymbol("_LOG");
		}

		public virtual AppBuilderResult OnBuild()
		{
			BuildReport report = BuildPipeline.BuildPlayer(EditorUtility.GetEnabledScenes(), 
					Option.VersionInstallTempPath, Option.Target, BuildOptions.None);
			return new AppBuilderResult(report);
		}

		public virtual void OnPostBuild()
		{
			if (!Directory.Exists(Option.VersionInstallTempPath))
			{
			    Debug.LogError("Build app dir temp is null.");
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