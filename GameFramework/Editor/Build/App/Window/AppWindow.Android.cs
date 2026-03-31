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
        public class Android : BuilderGUIBase
        {
            private BuildOption Option
            {
                get;
                set;
            }

            public Android(BuildOption option)
            {
                Option = option;
            }

            public override void OnGUI()
            {
                Option.PlatformType = PlatformType.Android;

                EditorGUILayout.BeginHorizontal();
                {
                    EditorGUILayout.LabelField("Architectures", GUILayout.Width(160f));
                    Option.OptAndroid.Architectures = (AndroidArchitecture) EditorGUILayout.EnumFlagsField(Option.OptAndroid.Architectures);
                }

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                {
                    EditorGUILayout.LabelField("Is App Bundle", GUILayout.Width(160f));
                    Option.OptAndroid.IsUseObb = EditorGUILayout.Toggle(Option.OptAndroid.IsAppBundle);
                }

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                {
                    EditorGUILayout.LabelField("Is Use Obb", GUILayout.Width(160f));
                    Option.OptAndroid.IsUseObb = EditorGUILayout.Toggle(Option.OptAndroid.IsUseObb);
                }

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                {
                    EditorGUILayout.LabelField("Keystore Pass", GUILayout.Width(160f));
                    Option.OptAndroid.KeystorePass = EditorGUILayout.TextField(Option.OptAndroid.KeystorePass);
                }

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                {
                    EditorGUILayout.LabelField("Keyalias Pass", GUILayout.Width(160f));
                    Option.OptAndroid.KeyaliasPass = EditorGUILayout.TextField(Option.OptAndroid.KeyaliasPass);
                }

                EditorGUILayout.EndHorizontal();
            }
        }
    }
}
