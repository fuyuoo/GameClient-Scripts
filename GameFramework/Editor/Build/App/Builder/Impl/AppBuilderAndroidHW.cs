// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderAndroidHW.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderAndroidHW
// ========================================================================

using System;
using System.IO;
using GameFrameworkEditor;
using GameEditor;
using GameFramework.Base;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	public class AppBuilderAndroidHW : AppBuilderAndroid
	{
		public AppBuilderAndroidHW(BuildOption option) : base(option)
		{
		}

		/// <summary>
		/// 构建前事件。
		/// </summary>
		public override void OnPreBuild()
		{
			base.OnPreBuild();

			PluginUtility.CopyAndroidCYHW();
			
			PluginUtility.AddTargetSDKSymbol("CY_HW_SDK");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
			
			ChannelVO channelVo = Option.PubConfig.GetChannelByType(Option.PlatformType, Option.ChannelType);
			PluginUtility.SetAndroidCYHWConfig(channelVo.BundleId);
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 构建后事件。
		/// </summary>
		public override void OnPostBuild()
		{
			base.OnPostBuild();
			
			// 拷贝到最新目录
			if (File.Exists(Option.VersionInstallLastFilePath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallLastFilePath);
			}
			EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempPath, Option.VersionInstallLastFilePath);

			// 拷贝安装包到仓库
			if (File.Exists(Option.VersionInstallFilePath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallFilePath);
			}
			EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempPath, Option.VersionInstallFilePath);

			// 备份符号文件
			if (Option.ConfigureType == ConfigureType.Distribution)
			{
				if (File.Exists(Option.VersionInstallSymbolsFilePath))
				{
					FileUtil.DeleteFileOrDirectory(Option.VersionInstallSymbolsFilePath);
				}
				EditorUtility.CopyFileOrDirectory(Option.VersionInstallSymbolsFileTempPath, Option.VersionInstallSymbolsFilePath);
			}
		}
	}
}