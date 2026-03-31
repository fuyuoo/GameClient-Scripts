// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildPipelineX.cs
// Time:        2022-03-11 11:24:24
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildPipelineX
// ========================================================================

using System;
using System.Text;
using GameFramework.Base;
using GameFrameworkEditor;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using EditorUtility = UnityEditor.EditorUtility;

public static class BuildPipelineX
{
    /// <summary>
    /// 命令行构建接口。
    /// </summary>
    /// <exception cref="FrameworkException"></exception>
    public static void Build()
    {
        if (string.IsNullOrEmpty(Environment.CommandLine))
        {
            throw new FrameworkException("Build input param is invalid.");
        }

        Debug.LogFormat("[Build] Input Infos: \n{0}", ToFormatArgs());

        BuildOption option = BuildOption.Create(Environment.GetCommandLineArgs());
        SetBuildOption(option, BuildRunType.CLI);

        PlatformConfig platformConfig;
        string configFilePath = option.PlatformVerFilePath;
        if (PlatformConfig.Exist(configFilePath))
        {
            platformConfig = PlatformConfig.Load(configFilePath);
            if (option.BuildType == BuildType.App && !option.IsStorePack)
            {
                platformConfig.LastAppVersion += (option.ConfigureType == ConfigureType.Distribution) ? 2 : 1;
            }
        }
        else
        {
            platformConfig = new PlatformConfig();
            platformConfig.LastAppVersion = option.PubConfig.AppVersion;
        }
        option.PubConfig.AppVersion = platformConfig.LastAppVersion;
        
        // 商店提审包是在TR包基础上加1
        if (option.IsStorePack)
        {
            option.PubConfig.AppVersion += 1;
        }
        
        if (option.PlatformType != PlatformType.Invalid)
        {
            GameFrameworkEditor.EditorUtility.SwitchPlatform(option.PlatformType);// 代码切换平台后直接打包存在问题
        }
        else
        {
            Debug.LogError("[Build] platform is invalid.");            
        }

        if (option.BuildType == BuildType.App)
        {
            BuildAppPipeline.Build(option);
        }
        else if (option.BuildType == BuildType.Res)
        {
            BuildResPipeline.Build(option);
        }
        else
        {
            Debug.LogFormat("Build Param Usage: \n{0}", option.ToString());
            throw new FrameworkException("[Build] BuildOption BuildType is invalid.");
        }

        platformConfig.Save(option.PlatformVerFilePath);
    }

    /// <summary>
    /// channelType
    /// </summary>
    /// <param name="outPath"></param>
    /// <param name="buildType"></param>
    /// <param name="configureType"></param>
    /// <param name="platformType"></param>
    /// <param name="sdkType"></param>
    /// <param name="modeType"></param>
    public static void BuildApp(string outPath, BuildType buildType, ConfigureType configureType, PlatformType platformType, BuildModeType modeType, SDKType sdkType = SDKType.NO_SDK)
    {
        if (!GameFrameworkEditor.EditorUtility.IsPlatformTypeTarget(platformType))
        {
            EditorUtility.DisplayDialog("提示", $"当前平台非{platformType},请先手动切换。", "确认");
            return;
        }
        
        BuildOption option = BuildOption.Create(outPath, buildType, configureType, platformType, modeType, sdkType);
        
        SetBuildOption(option, BuildRunType.GUI);
        BuildAppPipeline.Build(option);
    }

    /// <summary>
    /// 打开构建应用界面。
    /// </summary>
    public static void OpenBuildAppWindow()
    {
        AppWindow.ShowWindow();
    }

    /// <summary>
    /// 构建资源。
    /// </summary>
    /// <param name="outPath"></param>
    /// <param name="buildType"></param>
    /// <param name="configureType"></param>
    /// <param name="platformType"></param>
    /// <param name="modeType"></param>
    /// <param name="isIncrementalBuild"></param>
    public static void BuildRes(string outPath, BuildType buildType, ConfigureType configureType, PlatformType platformType, BuildModeType modeType, bool isIncrementalBuild = false)
    {
        if (!GameFrameworkEditor.EditorUtility.IsPlatformTypeTarget(platformType))
        {
            EditorUtility.DisplayDialog("提示", $"当前平台非{platformType}, 请先手动切换。", "确认");
            return;
        }
        
        BuildOption option = BuildOption.Create(outPath, buildType, configureType, platformType, modeType, SDKType.NO_SDK, false, isIncrementalBuild);
        SetBuildOption(option, BuildRunType.GUI);
        
        BuildResPipeline.Build(option);
    }

    /// <summary>
    /// 打开构建资源界面。
    /// </summary>
    public static void OpenBuildResWindow()
    {
        ResWindow.ShowWindow();
    }

    /// <summary>
    /// 设置构建配置。
    /// </summary>
    /// <param name="option"></param>
    /// <param name="runType"></param>
    private static void SetBuildOption(BuildOption option, BuildRunType runType)
    {
        if (option == null)
        {
            throw new FrameworkException("[Build] BuildOption is invalid.");
        }
        option.RunType = runType;
    }

    /// <summary>
    /// 格式化参数。
    /// </summary>
    /// <returns></returns>
    private static string ToFormatArgs()
    {
        string[] args = Environment.GetCommandLineArgs();
        StringBuilder sb = new StringBuilder();
        foreach (string arg in args)
        {
            sb.AppendLine(string.Format("\t{0}", arg));
        }

        return sb.ToString();
    }
    
    /// <summary>
    /// 仅仅打包指定平台脚本。
    /// </summary>
    /// <param name="buildTarget"></param>
    public static void BuildOnlyCSharp(BuildTarget buildTarget)
    {
        string[] scenes = GameFrameworkEditor.EditorUtility.GetEnabledScenes();
        // 只构建脚本，路径随意，但是不能为空
        string outputPath = buildTarget.ToString();

        BuildOptions options = BuildOptions.BuildScriptsOnly;

        BuildReport report = BuildPipeline.BuildPlayer(scenes, outputPath, buildTarget, options);
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.LogFormat("[Build] build {0} script success", buildTarget);
        }
        else
        {
            Debug.LogErrorFormat("[Build] build {0} script failure", buildTarget);
        }
    }
}
