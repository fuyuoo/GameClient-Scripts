// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResStructureMenu.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResStructureMenu
// ========================================================================

using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源结构规则配置设置菜单。
    /// </summary>
    public static class ResStructureMenu
    {
        [MenuItem("Assets/Tools/AssetBundle/SetSingle")]
        private static void SetBundleRuleSingle()
        {
            SetInternalBundleRule(ResBundleMode.Single);
        }

        [MenuItem("Assets/Tools/AssetBundle/SetDirectory")]
        private static void SetBundleRuleDirectory()
        {
            SetInternalBundleRule(ResBundleMode.Directory);
        }

        [MenuItem("Assets/Tools/AssetBundle/SetTopDirectory")]
        private static void SetBundleRuleTopDirectory()
        {
            SetInternalBundleRule(ResBundleMode.TopDirectory);
        }
        
        [MenuItem("Assets/Tools/AssetBundle/SetRootDirectory")]
        private static void SetBundleRuleRootDirectory()
        {
            SetInternalBundleRule(ResBundleMode.RootDirectory);
        }
        
        [MenuItem("Assets/Tools/AssetBundle/ClearAllAssetBundleNames")]
        private static void ClearAllAssetBundleNames()
        {
            string[] assetBundleNames = AssetDatabase.GetAllAssetBundleNames();
            foreach (string assetBundleName in assetBundleNames)
            {
                AssetDatabase.RemoveAssetBundleName(assetBundleName, true);
            }
        
            Debug.Log("Cleared all AssetBundle names. Total cleared: " + assetBundleNames.Length);
        }

        [MenuItem("Assets/Tools/AssetBundle/RemoveUnusedAssetBundleNames")]
        private static void RemoveUnusedAssetBundleNames()
        {
            AssetDatabase.RemoveUnusedAssetBundleNames();
            Debug.Log("Cleared all unused assetBundle names.");
        }

        /// <summary>
        /// 内部设置Bundle规则接口。 
        /// </summary>
        /// <param name="mode"></param>
        private static void SetInternalBundleRule(ResBundleMode mode)
        {
            UnityEngine.Object selectedObject = Selection.activeObject;

            if (selectedObject == null)
            {
                Debug.LogError("Please select project object.");

                return;
            }

            string selectedPath = AssetDatabase.GetAssetPath(selectedObject);
            ResStructureRule rule = new ResStructureRule();
            rule.Mode = mode;
            rule.Path = selectedPath;
            rule.Pattern = "*.*";
            ResStructure resStructure = ResStructure.Instance;
            bool isContain = false;
            int len = resStructure.StructureRules.Length;

            for (int i = 0; i < len; i++)
            {
                ResStructureRule ruleItem = resStructure.StructureRules[i];

                if (selectedPath.Equals(ruleItem.Path))
                {
                    isContain = true;
                    resStructure.StructureRules[i] = rule;
                }
            }

            if (!isContain)
            {
                ArrayUtility.Add(ref resStructure.StructureRules, rule);
            }

            UnityEditor.EditorUtility.SetDirty(resStructure);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = resStructure;
            Debug.Log(string.Format("Success set asset [{0}] rule.", selectedPath));
        }
    }
}
