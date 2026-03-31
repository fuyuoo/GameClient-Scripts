// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderHarmonyOSNoSDK.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderHarmonyOSNoSDK
// ========================================================================

using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using System.IO;
using GameFramework.Base;


namespace GameFrameworkEditor
{
	public partial class AppBuilderHarmonyOSNoSDK : AppBuilderHarmonyOS
	{
		public AppBuilderHarmonyOSNoSDK(BuildOption option) : base(option)
		{
		}

		public override void OnPreBuild()
		{
			base.OnPreBuild();
			
			PluginUtility.CopyHarmonyOSNoSDK();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_NO_SDK");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
			
			ChannelVO channelVo = Option.PubConfig.GetChannelByType(Option.PlatformType, Option.ChannelType);
			PluginUtility.SetHarmonyOSNOSDKConfig(channelVo.BundleId);
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}



		/// <summary>
		/// 构建后事件。
		/// </summary>
		public override void OnPostBuild()
		{
			base.OnPostBuild();

			if (File.Exists(Option.VersionInstallTempPath))
			{
				Debug.LogError("Build app file temp is null.");
				return;
			}

			// 拷贝到最新目录
			if (File.Exists(Option.VersionInstallLastFilePath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallLastFilePath);
			}

			EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempPath, Option.VersionInstallLastFilePath);

			// 备份安装包
			if (File.Exists(Option.VersionInstallFilePath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallFilePath);
			}

			EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempPath, Option.VersionInstallFilePath);

			// 拷贝安装包到FTP目录
			// if (File.Exists(Option.FTPUploadPath))
			// {
			// 	FileUtil.DeleteFileOrDirectory(Option.FTPUploadPath);
			// }
			// EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempPath, Option.FTPUploadPath);

			// 备份符号文件
			if (Option.ConfigureType == ConfigureType.Distribution)
			{
				if (File.Exists(Option.VersionInstallSymbolsFilePath))
				{
					FileUtil.DeleteFileOrDirectory(Option.VersionInstallSymbolsFilePath);
				}

				EditorUtility.CopyFileOrDirectory(Option.VersionInstallSymbolsFileTempPath,
						Option.VersionInstallSymbolsFilePath);
			}
		}

	}
}