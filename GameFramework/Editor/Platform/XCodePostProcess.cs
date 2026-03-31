// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    XCodePostProcess.cs
// Time:        2024-06-28 15:32:03
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: XCodePostProcess ios导入后处理组件。
// ========================================================================

#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;


public class XCodePostProcess
{
    [PostProcessBuild(9999)]
    public static void OnPostProcessBuild(BuildTarget target, string xcodePath)
    {
        if(target != BuildTarget.iOS)return;
        Debug.Log("<------------XCodePostProcess.OnPostProcessBuild.begin------------>"+xcodePath);

        string projectPath = xcodePath + "/Unity-iPhone.xcodeproj/project.pbxproj";
        PBXProject xcodeProject = new PBXProject();
        xcodeProject.ReadFromFile(projectPath);

        string fileProjectPath = "Libraries/CYISDKIOS/GoogleService-Info.plist";

        if (xcodeProject.ContainsFileByProjectPath(fileProjectPath))
        {
            string rmFilePath = Path.Combine(xcodePath,fileProjectPath);
            if (File.Exists(rmFilePath))
            {
                File.Delete(rmFilePath);
            }
            string fileGuid = xcodeProject.FindFileGuidByProjectPath(fileProjectPath);
            if (!string.IsNullOrEmpty(fileGuid))
            {
                xcodeProject.RemoveFile(fileGuid);
                xcodeProject.WriteToFile(projectPath);
            }
            Debug.Log("remove "+fileProjectPath+" success, fileGuid: "+fileGuid);
        }
        else
        {
            Debug.LogError("not find file: "+fileProjectPath);
        }
        Debug.Log("<------------XCodePostProcess.OnPostProcessBuild.end------------>");
    }

    /*public void OnPostprocessBuild(BuildReport report)
    {
#if UNITY_IOS || true
        UnityEngine.Debug.Log("OnPostprocessBuild-----------------------------------------------");
        if (report.summary.platform != BuildTarget.iOS)
            return;
        // 配置文件路径
        string projectPath = report.summary.outputPath + "/Unity-iPhone.xcodeproj/project.pbxproj";
        // 实例化工具类

        PBXProject pbxProject = new PBXProject();

        UnityEngine.Debug.Log("OnPostprocessBuild-----------------------------------------------::" + projectPath);
        // 读取当前配置
        pbxProject.ReadFromFile(projectPath);
        // 关闭 UnityFramework 中的 bitcode
        string framework = pbxProject.TargetGuidByName("UnityFramework");
        pbxProject.SetBuildProperty(framework, "ENABLE_BITCODE", "NO");
        pbxProject.SetBuildProperty(framework, "CODE_SIGN_STYLE", "Manual");
        pbxProject.SetBuildProperty(framework, "SUPPORTS_MACCATALYST", "NO");

        // 按环境设置项目配置中的 CODE_SIGN_IDENTITY
        string unityIphone = pbxProject.GetUnityMainTargetGuid();
        // 如果环境是debug 则传入 iPhone Developer
        //pbxProject.SetBuildProperty(unityIphone, "CODE_SIGN_IDENTITY", "iPhone Developer");
        // 否则传入 iPhone Distribution
        pbxProject.SetBuildProperty(unityIphone, "CODE_SIGN_IDENTITY", "iPhone Distribution: Beijing Gamease Age Digital Technology Co., Ltd.");
        pbxProject.SetBuildProperty(unityIphone, "DEVELOPMENT_TEAM", "639S9R72A5");
        pbxProject.SetBuildProperty(unityIphone, "PROVISIONING_PROFILE_SPECIFIER", "Anchor");
        pbxProject.SetBuildProperty(unityIphone, "CODE_SIGN_IDENTITY[sdk=iphoneos*]", "iPhone Distribution: Beijing Gamease Age Digital Technology Co., Ltd.");
        pbxProject.SetBuildProperty(unityIphone, "PRODUCT_NAME_APP", "inhouse");
        // 写入配置文件
        pbxProject.WriteToFile (projectPath);
        // UnityEngine.Debug.Log("OnPostprocessBuild  deal  info.plist");
        // projectPath = report.summary.outputPath + "/Info.plist";
        // PlistDocument plist = new PlistDocument();
        // plist.ReadFromFile(projectPath);
        // plist.root.SetString("EXECUTABLE_NAME", "inhouse.app");
        // plist.WriteToFile(projectPath);
        UnityEngine.Debug.Log("OnPostprocessBuild end-----------------------------------------------");
#endif
    }*/

}
#endif
