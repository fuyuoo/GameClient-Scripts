// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLDouYinCN.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLDouYinCN 抖音国内
// ========================================================================

using System;
using System.IO;
using System.Threading.Tasks;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGLDouYinCN : AppBuilderWebGL
	{
		private string m_CompressPatchPath;
		private string m_CompressPatchConfigPath;
		
		public AppBuilderWebGLDouYinCN(BuildOption option) : base(option)
		{
		}

		public override void OnPreBuild()
		{
			base.OnPreBuild();
			
			PluginUtility.CopyWebGLDouYinCN();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_CN_SDK_MINI");
			PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, "_LOG;TTMINIGAME");// 待移除
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		public override AppBuilderResult OnBuild()
		{
#if UNITY_WEBGL && UNITY_CHANNEL_DOYYINCN
			Task<string> task = TTSDK.Tool.API.BuildManager.Build(TTSDK.Tool.Framework.Wasm);
			task.Wait();
			return new AppBuilderResult(true, task.Result);
#else
			throw new FrameworkException("[Build] appBuilder only build DouYin");
#endif
		}

		public override void OnPostBuild()
		{
			base.OnPostBuild();
		}
	}
}
