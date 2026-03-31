// // ========================================================================
// // Copyright (c) 2025 ChangYou, All rights reserved.
// // http://www.changyou.com/
// // 
// // Filename:    AppWindow.cs
// // Time:        2021-12-29 14:33:20
// // Author:      xiangjinbao
// // Email:       xiangjinbao@cyou-inc.com
// // Version:     v1.0.0
// // Description: AppWindow
// // ========================================================================
//
// using GameFrameworkEditor;
// using UnityEditor;
// using UnityEngine;
//
// namespace GameFrameworkEditor
// {
//     public partial class AppWindow
//     {
//         public class iOS : BuilderGUIBase
//         {
//             private BuildOption Option
//             {
//                 get;
//                 set;
//             }
//
//             public iOS(BuildOption option)
//             {
//                 Option = option;
//             }
//
//             public override void OnGUI()
//             {
//                 Option.PlatformType = PlatformType.iOS;
//
//                 EditorGUILayout.BeginHorizontal();
//                 {
//                     EditorGUILayout.LabelField("Apple Id", GUILayout.Width(160f));
//                     Option.OptiOS.AppleId = EditorGUILayout.TextField(Option.OptiOS.AppleId);
//                 }
//
//                 EditorGUILayout.EndHorizontal();
//
//                 EditorGUILayout.BeginHorizontal();
//                 {
//                     EditorGUILayout.LabelField("Profile Type", GUILayout.Width(160f));
//                     Option.OptiOS.ProfileType = (ProvisioningProfileType) EditorGUILayout.EnumPopup(Option.OptiOS.ProfileType);
//                 }
//
//                 EditorGUILayout.EndHorizontal();
//
//                 EditorGUILayout.BeginHorizontal();
//                 {
//                     EditorGUILayout.LabelField("Profile Id", GUILayout.Width(160f));
//                     Option.OptiOS.ProfileId = EditorGUILayout.TextField(Option.OptiOS.ProfileId);
//                 }
//
//                 EditorGUILayout.EndHorizontal();
//             }
//         }
//     }
// }
