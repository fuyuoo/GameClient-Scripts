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
//         public class Window : BuilderGUIBase
//         {
//             private BuildOption Option
//             {
//                 get; set;
//             }
//
//             public Window(BuildOption option)
//             {
//                 Option = option;
//             }
//
//             public override void OnGUI()
//             {
//                 Option.PlatformType = PlatformType.Window;
//
//                 EditorGUILayout.BeginHorizontal();
//                 {
//                     EditorGUILayout.LabelField("Resolution Dialog Setting", GUILayout.Width(160f));
//                     Option.OptWindow.DisplayResolutionDialog = (ResolutionDialogSetting)EditorGUILayout.EnumPopup(Option.OptWindow.DisplayResolutionDialog);
//                 }
//                 EditorGUILayout.EndHorizontal();
//             }
//         }
//     }
// }
