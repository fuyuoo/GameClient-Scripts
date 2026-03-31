// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLWeiChatHW.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLWeiChatHW 微信打包海外
// ========================================================================

using System;
using System.IO;
using System.Threading.Tasks;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGLWeiChatHW : AppBuilderWebGL
	{
		public AppBuilderWebGLWeiChatHW(BuildOption option) : base(option)
		{
		}

		public override void OnPreBuild()
		{
			base.OnPreBuild();
			
			PluginUtility.CopyWebGLWeiChatHW();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_HW_SDK_MINI");
			PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, "_LOG;WXMINIGAME");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
			
			PluginUtility.CopyWebGLWeiChatHW();
		}

		public override AppBuilderResult OnBuild()
		{
			return base.OnBuild();
		}

		public override void OnPostBuild()
		{
			base.OnPostBuild();
		}
	}
}