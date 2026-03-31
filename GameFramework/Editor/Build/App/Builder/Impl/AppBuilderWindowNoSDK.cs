// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWindowNoSDK.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWindowNoSDK
// ========================================================================

using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Content;
using UnityEngine;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWindowNoSDK : AppBuilderWindow
	{
		public AppBuilderWindowNoSDK(BuildOption option) : base(option)
		{
		}

		public override void OnPreBuild()
		{
			base.OnPreBuild();
			
			PluginUtility.CopyWindowNoSDK();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_NO_SDK");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
			
			ChannelVO channelVo = Option.PubConfig.GetChannelByType(Option.PlatformType, Option.ChannelType);
			PluginUtility.SetStandaloneNOSDKConfig(channelVo.BundleId);
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
	}
}