// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLWeiChat.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLWeiChat 微信打包基类
// ========================================================================

using System;
using System.IO;
using GameFrameworkEditor;
using UnityEditor;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGLFacebookHW : AppBuilderWebGL
	{
		public AppBuilderWebGLFacebookHW(BuildOption option) : base(option)
		{
			PluginUtility.CopyWebGLFacebookHW();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_HW_SDK_MINI");
			PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, "_LOG");// 待移除
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
	}
}
