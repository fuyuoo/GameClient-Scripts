// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderMacOSNoSDK.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderMacOSNoSDK
// ========================================================================

using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppBuilderMacOSNoSDK : AppBuilderMacOS
    {
        public AppBuilderMacOSNoSDK(BuildOption option) : base(option)
        {
        }

        public override void OnPreBuild()
        {
            base.OnPreBuild();
            
            PluginUtility.CopyMacOSNoSDK();
            
            EditorUtility.Symbols.AddDefineSymbol("CY_NO_SDK");
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            
            ChannelVO channelVo = Option.PubConfig.GetChannelByType(Option.PlatformType, Option.ChannelType);
            PluginUtility.SetStandaloneNOSDKConfig(channelVo.BundleId);
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        }
    }
}
