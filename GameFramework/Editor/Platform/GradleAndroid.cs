// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GradleAndroid.cs
// Time:        2024-06-28 15:32:03
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: GradleAndroid android导入后处理组件。
// ========================================================================

using System;
using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor.Android;
using UnityEngine;

public class GradleAndroid : IPostGenerateGradleAndroidProject
{
    public int callbackOrder
    {
        get { return 999; }
    }

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        Debug.Log("GradleAndroid.OnPostGenerateGradleAndroidProject:"+path);
        string buildFilePath = GetAndroidBuildFilesPath();
        if (buildFilePath != null)
        {
            string sdkClientDir = Environment.CurrentDirectory + buildFilePath;
            //处理plugin/Android/assets目录，放到gradle项目合适位置
            CopyDirectory(sdkClientDir+"/assets", path + "/src/main");
            //处理plugin/Android/res目录，放到gradle项目合适位置
            CopyDirectory(sdkClientDir+"/res", path + "/src/main");
            //处理plugin/Android/res目录，放到gradle项目合适位置
            CopyDirectory(sdkClientDir+"/drawable", path + "/src/main/res");
            //处理firebase的google-services.json文件，放到gradle项目合适位置
            path = path.Replace("unityLibrary", "launcher");
            if (File.Exists(sdkClientDir + "/google-services.json"))
            {
                File.Copy(sdkClientDir+"/google-services.json", path + "/google-services.json", true);   
            } 
        }
        else
        {
            Debug.Log("GradleAndroid.OnPostGenerateGradleAndroidProject:GetAndroidBuildFilesPath not found");
        }
    }

    private string GetAndroidBuildFilesPath()
    {
        AppConfig appConfig = AppConfigEditor.Load();
        SDKType curSDKType = appConfig.SDKType.ToEnum<SDKType>();
        if (curSDKType == SDKType.CN_SDK)
        {
            return "/../SDK/SDKClient/Android/CyCN/AndroidBuildFiles";
        }
        if (curSDKType == SDKType.HW_SDK)
        {
            return "/../SDK/SDKClient/Android/CyForeign/AndroidBuildFiles";
        }
        return null;
    }

    private void CopyDirectory(string sourcePath, string destPath)
    {
        string folderName = Path.GetFileName(sourcePath);
        DirectoryInfo di = Directory.CreateDirectory(Path.Combine(destPath, folderName));
        string[] files = Directory.GetFileSystemEntries(sourcePath);

        foreach (string file in files)
        {
            if (Directory.Exists(file))
            {
                CopyDirectory(file, di.FullName);
            }
            else
            {
                File.Copy(file, Path.Combine(di.FullName, Path.GetFileName(file)), true);
            }
        }
    }
}