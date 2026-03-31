// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildPipelineXEditor.cs
// Time:        2022-03-12 14:53:31
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildPipelineXEditor (编辑器环境下，默认打Development模式)
// ========================================================================

using GameFramework.Base;
using GameFrameworkEditor;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;

public class BuildPipelineXEditor
{
    /// <summary>
    /// 默认输出路径。
    /// </summary>
    private static readonly string DefBuildPath = EditorGameDefine.BuildWorkPath;
   
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/清理AllSDK", false, 501)]
    private static void BuildAppAndroidClearSDK()
    {
        PluginUtility.ClearAllSDKFile();
    }
    
    /// <summary>
    /// 拷贝应用SDK-接口层。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/拷贝应用层SDK国内-接口层", false, 401)]
    private static void BuildAppInterfaceSDKCN()
    {
        PluginUtility.AddTargetSDKSymbol("CY_CN_SDK");
        PluginUtility.CopyAppSDKCNInterface();
    }
    
    /// <summary>
    /// 拷贝应用SDK-接口层。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/拷贝应用层SDK海外-接口层", false, 401)]
    private static void BuildAppInterfaceSDKHW()
    {
        PluginUtility.AddTargetSDKSymbol("CY_HW_SDK");
        PluginUtility.CopyAppSDKHWInterface();
    }
    
    /// <summary>
    /// 拷贝应用SDK-接口层。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/拷贝小程序SDK国内-接口层", false, 402)]
    private static void BuildMiniInterfaceSDKCN()
    {
        PluginUtility.AddTargetSDKSymbol("CY_CN_SDK_MINI");
        PluginUtility.CopyMiniGameSDKCNInterface();
    }
    
    /// <summary>
    /// 拷贝应用SDK-接口层。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/拷贝小程序SDK海外-接口层", false, 402)]
    private static void BuildMiniInterfaceSDKHW()
    {
        PluginUtility.AddTargetSDKSymbol("CY_HW_SDK_MINI");
        PluginUtility.CopyMiniGameSDKHWInterface();
    }

    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/Android-非SDK包", false, 101)]
    private static void BuildAppAndroid()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.Android, BuildModeType.Original);
    }
    
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/Android-拷贝CNSDK", false, 304)]
    private static void BuildAppAndroidCNCopySDK()
    {
        PluginUtility.AddTargetSDKSymbol("CY_CN_SDK");
        PluginUtility.CopyAndroidCYCN();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/Android-SDK国内", false, 101)]
    private static void BuildAppAndroidCN()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.Android, BuildModeType.Original, SDKType.CN_SDK);
    }
   
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/Android-拷贝HWSDK", false, 305)]
    private static void BuildAppAndroidHWCopySDK()
    {
        PluginUtility.AddTargetSDKSymbol("CY_HW_SDK");
        PluginUtility.CopyAndroidCYHW();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/Android-SDK海外", false, 101)]
    private static void BuildAppAndroidHW()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.Android, BuildModeType.Original, SDKType.HW_SDK);
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/iOS-非SDK包", false, 102)]
    private static void BuildAppiOS()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.iOS, BuildModeType.Original);
    }
    
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/iOS-拷贝CNSDK", false, 306)]
    private static void BuildAppiOSCNCopySDK()
    {
        PluginUtility.AddTargetSDKSymbol("CY_CN_SDK");
        PluginUtility.CopyIosCYCN();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/iOS-SDK国内", false, 102)]
    private static void BuildAppiOSCN()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.iOS, BuildModeType.Original, SDKType.CN_SDK);
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/iOS-拷贝HWSDK", false, 307)]
    private static void BuildAppiOSHWCopySDK()
    {
        PluginUtility.AddTargetSDKSymbol("CY_HW_SDK");
        PluginUtility.CopyIosCYHW();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/iOS-SDK海外", false, 102)]
    private static void BuildAppiOSHW()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.iOS, BuildModeType.Original, SDKType.HW_SDK);
    }

    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/MacOS-非SDK包", false, 103)]
    private static void BuildAppMacOS()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.MacOS, BuildModeType.Original);
    }

    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/Window-非SDK包", false, 104)]
    private static void BuildAppWindow()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.Window, BuildModeType.Original);
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/Harmony-非SDK包", false, 105)]
    private static void BuildAppHarmony()
    {
#if UNITY_OPENHARMONY
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.HarmonyOS, BuildModeType.Original);
#else
        Debug.LogError("Current not support HarmonyOS");
#endif
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/WebGL-网页版", false, 106)]
    private static void BuildAppWebGL()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Original);
    }
    
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/WebGL-拷贝微信CNSDK", false, 308)]
    private static void BuildAppWebGLWeiChatCNCopySDK()
    {
        PluginUtility.CopyWebGLWeiChatCN();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/WebGL-微信CN小游戏", false, 106)]
    private static void BuildAppWebGLWeiChatCN()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Original, SDKType.CN_WX_MINI_SDK);
    }
    
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/WebGL-拷贝微信HWSDK", false, 309)]
    private static void BuildAppWebGLWeiChatHWCopySDK()
    {
        PluginUtility.CopyWebGLWeiChatHW();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/WebGL-微信HW小游戏", false, 106)]
    private static void BuildAppWebGLWeiChatHW()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Original, SDKType.HW_WX_MINI_SDK);
    }
    
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/WebGL-拷贝抖音CNSDK", false, 310)]
    private static void BuildAppWebGLDouYinCopySDK()
    {
        PluginUtility.CopyWebGLDouYinCN();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/WebGL-抖音CN小游戏", false, 106)]
    private static void BuildAppWebGLDouYinCN()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Original, SDKType.CN_DY_MINI_SDK);
    }
    
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/WebGL-拷贝抖音HWSDK", false, 312)]
    private static void BuildAppWebGLDouYinHWCopySDK()
    {
        PluginUtility.CopyWebGLDouYinHW();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/WebGL-抖音HW小游戏", false, 106)]
    private static void BuildAppWebGLDouYinHW()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Original, SDKType.HW_DY_MINI_SDK);
    }
    
    /// <summary>
    /// 拷贝指定平台SDK。
    /// </summary>
    [MenuItem("Tools/Build/Build-SDK/WebGL-拷贝FBHWSDK", false, 313)]
    private static void BuildAppWebGLFacebookHWCopySDK()
    {
        PluginUtility.CopyWebGLFacebookHW();
    }
    
    /// <summary>
    /// 构建指定平台的版本。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/WebGL-FBHW小游戏", false, 107)]
    private static void BuildAppWebGLFacebookHW()
    {
        BuildPipelineX.BuildApp(DefBuildPath, BuildType.App, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Original, SDKType.HW_FB_MINI_SDK);
    }
    
    /// <summary>
    /// 构建应用图形界面。
    /// </summary>
    [MenuItem("Tools/Build/Build-App/GUI(All)", false, 151)]
    private static void BuildAppGUI()
    {
        BuildPipelineX.OpenBuildAppWindow();
    }

    /// <summary>
    /// 编辑构建Android资源包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Android", false, 201)]
    private static void BuildResAndroid()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.Android, BuildModeType.Original);
    }
    
    /// <summary>
    /// 构建iOS资源包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/iOS", false, 202)]
    private static void BuildResiOS()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.iOS, BuildModeType.Original);
    }
    
    /// <summary>
    /// 构建MacOS资源包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/MacOS", false, 203)]
    private static void BuildResMacOS()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.MacOS, BuildModeType.Original);
    }
    
    /// <summary>
    /// 构建平台资源包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Window", false, 204)]
    private static void BuildWindowRes()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.Window, BuildModeType.Original);
    }
    
    /// <summary>
    /// 构建平台资源包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Harmony", false, 205)]
    private static void BuildHarmonyRes()
    {
#if UNITY_OPENHARMONY
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.HarmonyOS, BuildModeType.Original);
#else
        Debug.LogError("Current not support HarmonyOS");
#endif
    }
    
    /// <summary>
    /// 构建平台资源包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Linux", false, 205)]
    private static void BuildLinuxRes()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.Linux, BuildModeType.Original);
    }
    
    /// <summary>
    /// 构建平台资源包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/WebGL", false, 206)]
    private static void BuildWebGLRes()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Original);
    }
    
    /// <summary>
    /// 编辑构建Android资源补丁包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Android(Patch)", false, 221)]
    private static void BuildResAndroidPatch()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.Android, BuildModeType.Patch);
    }

    /// <summary>
    /// 构建iOS资源补丁包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/iOS(Patch)", false, 222)]
    private static void BuildResiOSPatch()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.iOS, BuildModeType.Patch);
    }

    /// <summary>
    /// 构建MacOS资源补丁包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/MacOS(Patch)", false, 223)]
    private static void BuildResMacOSPatch()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.MacOS, BuildModeType.Patch);
    }

    /// <summary>
    /// 构建Window资源补丁包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Window(Patch)", false, 224)]
    private static void BuildResWindowPatch()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.Window, BuildModeType.Patch);
    }
    
    /// <summary>
    /// 构建HarmonyOS资源补丁包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Harmony(Patch)", false, 225)]
    private static void BuildResHarmonyPatch()
    {
#if UNITY_OPENHARMONY
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.HarmonyOS, BuildModeType.Patch);
#else
        Debug.LogError("Current not support HarmonyOS");
#endif
    }
    
    /// <summary>
    /// 构建WebGL资源补丁包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/WebGL(Patch)", false, 226)]
    private static void BuildResWebGLPatch()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.WebGL, BuildModeType.Patch);
    }
    
    /// <summary>
    /// 构建Linux资源补丁包。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/Linux(Patch)", false, 226)]
    private static void BuildResLinuxPatch()
    {
        BuildPipelineX.BuildRes(DefBuildPath, BuildType.Res, ConfigureType.Development, PlatformType.Linux, BuildModeType.Patch);
    }
    
    /// <summary>
    /// 构建资源窗口界面。
    /// </summary>
    [MenuItem("Tools/Build/Build-Res/GUI(All)", false, 251)]
    private static void BuildResGUI()
    {
        BuildPipelineX.OpenBuildResWindow();
    }
    
    [MenuItem("Tools/Build/Build-CSharp/CompileScript-Window", false, 2000)]
    private static void BuildWindowScript()
    {
        BuildPipelineX.BuildOnlyCSharp(BuildTarget.StandaloneWindows);
    }

    [MenuItem("Tools/Build/Build-CSharp/CompileScript-MacOSX", false, 2001)]
    private static void BuildMacOSXScript()
    {
        BuildPipelineX.BuildOnlyCSharp(BuildTarget.StandaloneOSX);
    }

    [MenuItem("Tools/Build/Build-CSharp/CompileScript-iOS", false, 1001)]
    private static void BuildIOSScript()
    {
        BuildPipelineX.BuildOnlyCSharp(BuildTarget.iOS);
    }

    [MenuItem("Tools/Build/Build-CSharp/CompileScript-Android", false, 1000)]
    private static void BuildAndroidScript()
    {
        BuildPipelineX.BuildOnlyCSharp(BuildTarget.Android);
    }
    
    [MenuItem("Tools/Build/Build-CSharp/CompileScript-WebGL", false, 1000)]
    private static void BuildWebGLScript()
    {
        BuildPipelineX.BuildOnlyCSharp(BuildTarget.WebGL);
    }

    [MenuItem("Tools/Build/Build-CSharp/CompileScript-Linux", false, 1000)]
    private static void BuildLinuxScript()
    {
        BuildPipelineX.BuildOnlyCSharp(BuildTarget.StandaloneLinux64);
    }
    
    [MenuItem("Tools/Build/Build-CSharp/CompileScript-HarmonyOS", false, 1000)]
    private static void BuildHarmonyOSScript()
    {
#if UNITY_OPENHARMONY
        BuildPipelineX.BuildOnlyCSharp(BuildTarget.OpenHarmony);
#else
        Debug.LogError("Current not support HarmonyOS");
#endif
    }
}
