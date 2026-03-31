// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SceneOpenEditor.cs
// Time:        2022-01-06 15:01:22
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SceneOpenEditor
// ========================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GameFrameworkEditor
{
    public class SceneOpenEditor : UnityEditor.Editor
    {
        [MenuItem("Tools/Scene/Open Start %`")]
        public static void OpenLauncher()
        {
            if (Application.isPlaying)
            {
                Debug.LogError("Application is running, operation invalid.");
                return;
            }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene("Assets/Scenes/Start.unity");
            }
        }
    }
}
