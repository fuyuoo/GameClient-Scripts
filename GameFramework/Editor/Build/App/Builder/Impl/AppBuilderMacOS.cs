// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderMacOS.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderMacOS
// ========================================================================

using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppBuilderMacOS : IAppBuilderPlatform
    {
        protected readonly BuildOption m_Option;
        public BuildOption Option => m_Option;

        public AppBuilderMacOS()
        {
        }
		
        public AppBuilderMacOS(BuildOption option)
        {
            m_Option = option;
        }
        
        public virtual void OnPreBuild()
        {
            // 优化下IL2cpp执行速度
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Standalone, Il2CppCodeGeneration.OptimizeSize);
            PlayerSettings.macOS.buildNumber = Option.SVNVersion;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, Option.ScriptingBackend);
            
            EditorUtility.Symbols.AddDefineSymbol("_LOG");
        }

        public virtual AppBuilderResult OnBuild()
        {
            throw new System.NotImplementedException();
        }

        public virtual void OnPostBuild()
        {
            throw new System.NotImplementedException();
        }
    }
}
