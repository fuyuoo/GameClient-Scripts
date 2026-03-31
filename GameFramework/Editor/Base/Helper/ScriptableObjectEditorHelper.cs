// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ScriptableObjectEditorHelper.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ScriptableObjectEditorHelper
// ========================================================================

using System.IO;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 辅助序列化脚本创建工具。
    /// </summary>
    public class ScriptableObjectEditorHelper
    {
        /// <summary>
        /// 创建序列化脚本。
        /// </summary>
        [MenuItem("Assets/Tools/Create ScriptableObject")]
        public static void CreateScriptableObject()
        {
            UnityEngine.Object selectedObj = Selection.activeObject;
            if (selectedObj == null)
            {
                Debug.LogError("Please select create script object.");
                return;
            }

            string className = selectedObj.name;
            string classPath = Path.GetDirectoryName(AssetDatabase.GetAssetPath(selectedObj));
            ScriptableObject scriptable = ScriptableObject.CreateInstance(className);
            if (scriptable != null)
            {
                AssetDatabase.CreateAsset(scriptable, $"{classPath}/{selectedObj.name}.asset");
                Selection.activeObject = scriptable;
            }
            else
            {
                Debug.LogError("Create ScriptableObject error.");
            }
        }
    }
}
