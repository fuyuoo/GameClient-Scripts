// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderiOSCN.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderiOSCN
// ========================================================================

using System.IO;
using GameFrameworkEditor;
using GameEditor;
using GameFramework.Base;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppBuilderiOSCN : AppBuilderiOS
    {
        public AppBuilderiOSCN(BuildOption option) : base(option)
        {
        }
        
        public override void OnPreBuild()
        {
            base.OnPreBuild();
            
            PluginUtility.CopyIosCYCN();
            
            PluginUtility.AddTargetSDKSymbol("CY_CN_SDK");
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        }

        public override AppBuilderResult OnBuild()
        {
#if UNITY_IOS && SDK_CN_SDK
            if (EditorUtility.Symbols.HasDefineSymbols("CY_CN_SDK"))
            {
                BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
                buildPlayerOptions.scenes = EditorUtility.GetBuildScenes();
                buildPlayerOptions.target = BuildTarget.iOS;
                buildPlayerOptions.locationPathName = Option.VersionInstallTempPath;
                buildPlayerOptions.options = BuildOptions.Development;
                Debug.Log("============================ Start ExportIOSProjectWithOption ,Path :" + Option.VersionInstallTempPath);
                CYXCBuildAndRun.ExportIOSProjectWithOption(buildPlayerOptions);
                return new AppBuilderResult(true);
            }
            return new AppBuilderResult(false, "CY_CN_SDK not found.");
#else
            throw new FrameworkException("[Build] current builder is invalid.");
#endif
        }

        public override void OnPostBuild()
        {
            base.OnPostBuild();
        }
    }
}
