// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SelectionHelper.cs
// Time:        2023-07-07 09:54:49
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v2023.0.1
// Description: SelectionHelper
// ========================================================================

using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text.RegularExpressions;

public class GUIDFindAssetEditorHelper : EditorWindow
{
    private string guid = "";
    private string filePath = "";
    private Vector2 scrollPosition;

    [MenuItem("Tools/资源查找/GUID文件查找工具", false, 19)]
    static void ShowWindow()
    {
        GetWindow<GUIDFindAssetEditorHelper>("GUID文件查找工具");
    }

    private void OnGUI()
    {
        GUILayout.Label("GUID和文件路径互查工具", EditorStyles.boldLabel);

        // GUID输入区域
        GUILayout.BeginHorizontal();
        guid = EditorGUILayout.TextField("GUID:", guid);
        if (GUILayout.Button("查找文件", GUILayout.Width(100)))
        {
            FindFileByGuid();
        }
        GUILayout.EndHorizontal();

        // 文件路径输入区域
        GUILayout.BeginHorizontal();
        filePath = EditorGUILayout.TextField("文件路径:", filePath);
        if (GUILayout.Button("获取GUID", GUILayout.Width(100)))
        {
            FindGuidByFile();
        }
        GUILayout.EndHorizontal();

        if (GUILayout.Button("选择文件"))
        {
            string path = EditorUtility.OpenFilePanel("选择文件", Application.dataPath, "");
            if (!string.IsNullOrEmpty(path))
            {
                filePath = path;
                FindGuidByFile();
            }
        }
    }

    // 通过GUID查找文件
    private void FindFileByGuid()
    {
        if (string.IsNullOrEmpty(guid))
        {
            EditorUtility.DisplayDialog("错误", "请输入GUID", "确定");
            return;
        }

        string assetPath = AssetDatabase.GUIDToAssetPath(guid);
        if (string.IsNullOrEmpty(assetPath))
        {
            EditorUtility.DisplayDialog("结果", "未找到对应文件", "确定");
        }
        else
        {
            filePath = assetPath;
            EditorUtility.DisplayDialog("结果", $"找到文件:\n{assetPath}", "确定");
            // 在Project窗口中高亮显示文件
            var obj = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
            EditorGUIUtility.PingObject(obj);
        }
    }

    // 通过文件路径查找GUID
    private void FindGuidByFile()
    {
        if (string.IsNullOrEmpty(filePath))
        {
            EditorUtility.DisplayDialog("错误", "请输入文件路径", "确定");
            return;
        }

        // 确保路径是相对于Assets的路径
        string relativePath = filePath;
        if (filePath.StartsWith(Application.dataPath))
        {
            relativePath = "Assets" + filePath.Substring(Application.dataPath.Length);
        }

        string foundGuid = AssetDatabase.AssetPathToGUID(relativePath);
        if (string.IsNullOrEmpty(foundGuid))
        {
            EditorUtility.DisplayDialog("结果", "未找到对应GUID", "确定");
        }
        else
        {
            guid = foundGuid;
            EditorUtility.DisplayDialog("结果", $"找到GUID:\n{foundGuid}", "确定");
        }
    }
}
