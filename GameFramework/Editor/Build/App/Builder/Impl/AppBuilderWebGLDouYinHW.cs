// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLDouYinHW.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLDouYinHW 抖音海外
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
	public partial class AppBuilderWebGLDouYinHW : AppBuilderWebGL
	{
		public AppBuilderWebGLDouYinHW(BuildOption option) : base(option)
		{
		}

		public override void OnPreBuild()
		{
			base.OnPreBuild();
			PluginUtility.CopyWebGLDouYinHW();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_HW_SDK_MINI");
			PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, "_LOG;TTMINIGAME");// 待移除
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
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