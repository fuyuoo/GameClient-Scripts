// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SceneLightingCopy.cs
// Time:        2023-02-02 10:01:33
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SceneLightingCopy
// ========================================================================

using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameFrameworkEditor
{
    public static class SceneLightingCopy
    {
        private static SerializedObject s_SourceLightmapSettings = default;
        private static SerializedObject s_SourceRenderSettings = default;
        private static string s_SourceSunName = "";

        private const string CopySettingsMenuPath = "Window/Rendering/Copy Lighting Settings";
        private const string PasteSettingsMenuPath = "Window/Rendering/Paste Lighting Settings";
        private const string PasteSettingsAllMenuPath = "Window/Rendering/Paste Lighting Settings in open Scenes";

        [MenuItem(CopySettingsMenuPath, priority = 200)]
        private static void CopySettings()
        {
            UnityEngine.Object lightmapSettings;

            if (!TryGetSettings(typeof(LightmapEditorSettings), "GetLightmapSettings", out lightmapSettings))
            {
                return;
            }

            UnityEngine.Object renderSettings;

            if (!TryGetSettings(typeof(RenderSettings), "GetRenderSettings", out renderSettings))
            {
                return;
            }

            s_SourceLightmapSettings = new SerializedObject(lightmapSettings);
            s_SourceRenderSettings = new SerializedObject(renderSettings);

            // Get the sun name
            s_SourceSunName = "";
            SerializedProperty sunProperty = s_SourceRenderSettings.FindProperty("m_Sun");
            if (sunProperty != null && sunProperty.objectReferenceValue != null)
            {
                s_SourceSunName = sunProperty.objectReferenceValue.name;
            }
        }

        [MenuItem(PasteSettingsMenuPath, priority = 201)]
        private static void PasteSettings()
        {
            UnityEngine.Object lightmapSettings;

            if (!TryGetSettings(typeof(LightmapEditorSettings), "GetLightmapSettings", out lightmapSettings))
            {
                return;
            }

            UnityEngine.Object renderSettings;

            if (!TryGetSettings(typeof(RenderSettings), "GetRenderSettings", out renderSettings))
            {
                return;
            }

            CopyInternal(s_SourceLightmapSettings, new SerializedObject(lightmapSettings));

            SerializedObject targetRenderSettings = new SerializedObject(renderSettings);
            CopyInternal(s_SourceRenderSettings, targetRenderSettings);

            SerializedProperty sunProperty = targetRenderSettings.FindProperty("m_Sun");
            TryConnectSunSource(sunProperty, s_SourceSunName);

            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }

        private static void TryConnectSunSource(SerializedProperty sunProperty, string sunName)
        {
            if (sunProperty == null)
            {
                return;
            }

            if (sunProperty.objectReferenceValue != null)
            {
                return; // don't set sun if it's assigned already
            }

            if (string.IsNullOrEmpty(sunName))
            {
                return;
            }

            Scene activeScene = EditorSceneManager.GetActiveScene();
            Light sunLight = null;

            // Try to find an active sun first
            foreach (Light light in Resources.FindObjectsOfTypeAll<Light>())
            {
                if (!light.enabled)
                {
                    continue;
                }

                if (!string.Equals(light.name, sunName, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (light.gameObject.scene != activeScene)
                {
                    continue;
                }

                sunLight = light;

                break;
            }

            // If no active sun was found, consider inactive as well
            if (sunLight == null)
            {
                foreach (Light light in Resources.FindObjectsOfTypeAll<Light>())
                {
                    if (!string.Equals(light.name, s_SourceSunName, System.StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (light.gameObject.scene != activeScene)
                    {
                        continue;
                    }

                    sunLight = light;

                    break;
                }
            }

            if (sunLight != null)
            {
                sunProperty.objectReferenceValue = sunLight;
                sunProperty.serializedObject.ApplyModifiedProperties();
            }
        }

        [MenuItem(PasteSettingsAllMenuPath, priority = 202)]
        private static void PasteSettingsAll()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            try
            {
                for (int n = 0; n < SceneManager.sceneCount; ++n)
                {
                    Scene scene = SceneManager.GetSceneAt(n);

                    if (!scene.IsValid() || !scene.isLoaded)
                    {
                        continue;
                    }

                    SceneManager.SetActiveScene(scene);

                    PasteSettings();
                }
            }
            finally
            {
                SceneManager.SetActiveScene(activeScene);
            }
        }

        [MenuItem(PasteSettingsAllMenuPath, validate = true)]
        [MenuItem(PasteSettingsMenuPath, validate = true)]
        private static bool PasteValidate()
        {
            return s_SourceLightmapSettings != null && s_SourceRenderSettings != null;
        }

        private static void CopyInternal(SerializedObject source, SerializedObject dest)
        {
            SerializedProperty prop = source.GetIterator();
            while (prop.Next(true))
            {
                bool copyProperty = true;
                foreach (var propertyName in new[]
                {
                    "m_Sun", "m_FileID", "m_PathID", "m_ObjectHideFlags"
                })
                {
                    if (string.Equals(prop.name, propertyName, System.StringComparison.Ordinal))
                    {
                        copyProperty = false;

                        break;
                    }
                }

                if (copyProperty)
                    dest.CopyFromSerializedProperty(prop);
            }

            dest.ApplyModifiedProperties();
        }

        private static bool TryGetSettings(System.Type type, string methodName, out UnityEngine.Object settings)
        {
            settings = null;

            MethodInfo method = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic);
            if (method == null)
            {
                Debug.LogErrorFormat("CopyLightingSettings: Could not find {0}.{1}", type.Name, methodName);

                return false;
            }

            UnityEngine.Object value = method.Invoke(null, null) as UnityEngine.Object;
            if (value == null)
            {
                Debug.LogErrorFormat("CopyLightingSettings: Could get data from {0}.{1}", type.Name, methodName);

                return false;
            }

            settings = value;

            return true;
        }
    }
}
