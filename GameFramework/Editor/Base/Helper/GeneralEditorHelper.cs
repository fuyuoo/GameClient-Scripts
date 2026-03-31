// ========================================================================
// Copyright (c) 2021 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GeneralEditorHelper.cs
// Time:        2021-12-27 20:37:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: GeneralEditorHelper
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 常用的编辑器辅助函数。
    /// </summary>
    public class GeneralEditorHelper
    {
        /// <summary>
        /// 获取对象类型。
        /// </summary>
        [MenuItem("Assets/Tools/Helper/Object Type")]
        private static void RunType()
        {
            Object selectObj = Selection.activeObject;

            if (selectObj != null)
            {
                Debug.Log(selectObj.GetType());
            }
            else
            {
                Debug.LogError("Please select object.");
            }
        }

        /// <summary>
        /// 清除引擎缓冲。
        /// </summary>
        [MenuItem("Assets/Tools/Helper/Clear Cache")]
        private static void RunClearCache()
        {
            Caching.ClearCache();
            PlayerPrefs.DeleteAll();
        }

        /// <summary>
        /// 清除持久化目录。
        /// </summary>
        [MenuItem("Assets/Tools/Helper/Clear PersistentData")]
        private static void RunClearPersistentDataPath()
        {
            string persistentDir = Application.persistentDataPath;
            if (Directory.Exists(persistentDir))
            {
                FileUtil.DeleteFileOrDirectory(persistentDir);
            }
        }

        /// <summary>
        /// 打开持久化目录。
        /// </summary>
        [MenuItem("Assets/Tools/Helper/Open PersistentDataFolder")]
        private static void RunOpenPersistentDataPath()
        {
            string persistentDir = Application.persistentDataPath;
            if (Directory.Exists(persistentDir))
            {
                System.Diagnostics.Process.Start(persistentDir);
            }
            else
            {
                Debug.LogErrorFormat("Not exist folder persistentDir: {0}", persistentDir);
            }

            Debug.LogFormat("persistentDir={0}", persistentDir);
        }

        /// <summary>
        /// 重命名资源，全部大写。
        /// </summary>
        [MenuItem("Assets/Tools/Helper/Rename/Upper")]
        private static void RenameUpper()
        {
            string path = "";
            string name = GetAssetName(ref path);
            string newName = name.ToUpper();
            AssetDatabase.RenameAsset(path, newName);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 重命名资源，全部小写。
        /// </summary>
        [MenuItem("Assets/Tools/Helper/Rename/Lower")]
        private static void RenameLower()
        {
            string path = "";
            string name = GetAssetName(ref path);
            string newName = name.ToLower();
            AssetDatabase.RenameAsset(path, newName);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 重命名资源。
        /// </summary>
        private static string GetAssetName(ref string assetPath)
        {
            Object selectionObject = Selection.activeObject;
            if (selectionObject == null)
            {
                Debug.LogError("Please select object.");

                return string.Empty;
            }

            assetPath = AssetDatabase.GetAssetPath(selectionObject);
            if (string.IsNullOrEmpty(assetPath))
            {
                Debug.LogError("Object path is null");

                return string.Empty;
            }

            int index = assetPath.LastIndexOf("/", StringComparison.Ordinal) + 1;
            int length = assetPath.Length - index;
            string name = assetPath.Substring(index, length);

            return name;
        }
        
        [MenuItem("GameObject/CopyNodeFullPath", false, 0)]
        private static void GetGameObjectPath()
        {
            GameObject selectionGameObject = Selection.activeGameObject;
            if (!selectionGameObject)
            {
                return;
            }

            Transform selectionTransfom = selectionGameObject.transform;
            List<string> pathList = new List<string>();
            GetTransformFullPath(selectionTransfom, pathList);

            StringBuilder sb = new StringBuilder();
            
            for (int i = pathList.Count - 2; i >= 0; i--)
            {
                sb.Append(pathList[i]);
                if (i > 0)
                {
                    sb.Append('/');
                }
            }

            GUIUtility.systemCopyBuffer = sb.ToString();

            Debug.Log(sb.ToString());
        }

        /// <summary>
        /// 递归获取节点全路径。
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="stringBuilder"></param>
        private static void GetTransformFullPath(Transform transform, List<string> stringBuilder)
        {
            if (transform)
            {
                stringBuilder.Add(transform.name);
                if (transform.parent)
                {
                    GetTransformFullPath(transform.parent, stringBuilder);
                }
            }
        }
    }
}
