// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppWindow.cs
// Time:        2021-12-29 14:33:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppWindow
// ========================================================================

using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppWindow
    {
        public class MacOS : BuilderGUIBase
        {
            private BuildOption Option
            {
                get;
                set;
            }

            public MacOS(BuildOption option)
            {
                Option = option;
            }

            public override void OnGUI()
            {
                Option.PlatformType = PlatformType.MacOS;

                EditorGUILayout.BeginHorizontal();
                {
                    EditorGUILayout.LabelField("Resolution Dialog Setting", GUILayout.Width(160f));
                    Option.OptMacOS.DisplayResolutionDialog = (ResolutionDialogSetting) EditorGUILayout.EnumPopup(Option.OptMacOS.DisplayResolutionDialog);
                }

                EditorGUILayout.EndHorizontal();
            }
        }
    }
}
