// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResManifestMenu.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResManifestMenu
// ========================================================================

using GameFramework.Core;
using GameFrameworkEditor;
using UnityEditor;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 自定义Manifest文件选中菜单。
    /// </summary>
    public static class ResManifestMenu
    {
        [MenuItem("Assets/Tools/AssetBundle/BundleManifest")]
        private static void BuildManifest()
        {
            ParseManifest();
        }

        /// <summary>
        /// 解析Manifest文件。
        /// </summary>
        private static void ParseManifest()
        {
            Selection.activeObject = GetManifest();
        }

        private static ResManifest GetManifest()
        {
            return EditorUtility.GetScriptableObject<ResManifest>(BuildPath.GetManifestFilePath());
        }
    }
}