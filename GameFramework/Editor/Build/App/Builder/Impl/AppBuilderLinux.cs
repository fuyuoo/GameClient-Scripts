// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderLinux.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderLinux
// ========================================================================

using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppBuilderLinux : IAppBuilderPlatform
    {
        protected readonly BuildOption m_Option;
        public BuildOption Option => m_Option;

        public AppBuilderLinux()
        {
        }
		
        public AppBuilderLinux(BuildOption option)
        {
            m_Option = option;
        }
        
        public virtual void OnPreBuild()
        {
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
