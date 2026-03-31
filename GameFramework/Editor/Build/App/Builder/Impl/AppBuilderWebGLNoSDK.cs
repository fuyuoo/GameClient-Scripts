// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLNoSDK.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLNoSDK WebGL 没有SDK
// ========================================================================

using System;
using System.IO;
using System.Threading.Tasks;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGLNoSDK : AppBuilderWebGL
	{
		public AppBuilderWebGLNoSDK(BuildOption option) : base(option)
		{
		}
		
		public override void OnPreBuild()
		{
			base.OnPreBuild();
			
			PluginUtility.CopyWebGLNoSDK();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_NO_SDK");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
			
			ChannelVO channelVo = Option.PubConfig.GetChannelByType(Option.PlatformType, Option.ChannelType);
			PluginUtility.SetWebGLNOSDKConfig(channelVo.BundleId);
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
	}
}
