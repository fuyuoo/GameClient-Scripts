// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilder.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilder
// ========================================================================

using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Content;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppBuilderWindow : IAppBuilderPlatform
    {
        protected readonly BuildOption m_Option;
        public BuildOption Option => m_Option;

        public AppBuilderWindow()
        {
        }
		
        public AppBuilderWindow(BuildOption option)
        {
            m_Option = option;
        }
        
        public virtual void OnPreBuild()
        {
            // 优化下IL2cpp执行速度
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Standalone, Il2CppCodeGeneration.OptimizeSize);
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, Option.ScriptingBackend);
            EditorUtility.Symbols.AddDefineSymbol("_LOG");
        }

        public virtual AppBuilderResult OnBuild()
        {
            BuildPlayerOptions playerOptions = new BuildPlayerOptions();
            playerOptions.locationPathName = Option.VersionInstallFileTempPath;
            playerOptions.scenes = EditorUtility.GetEnabledScenes();
            playerOptions.target = BuildTarget.StandaloneWindows64;
            playerOptions.options = BuildOptions.None;

            BuildReport report = BuildPipeline.BuildPlayer(playerOptions);
            return new AppBuilderResult(report);
        }

        public virtual void OnPostBuild()
        {
            if (!Directory.Exists(Option.VersionInstallTempPath))
            {
                Debug.LogError("Build app file temp is null.");
                return;
            }
            
            // 压缩版本文件
            if (File.Exists(Option.VersionInstallFileTempZipPath))
            {
                FileUtil.DeleteFileOrDirectory(Option.VersionInstallFileTempZipPath);
            }
            bool isSuccess = EditorUtility.Compress.Zip(Option.VersionInstallTempPath, Option.VersionInstallFileTempZipPath);
            if (isSuccess)
            {
                FileUtil.DeleteFileOrDirectory(Option.VersionInstallTempPath);    
            }
            
            // 拷贝到最新目录
            if (File.Exists(Option.VersionInstallLastFilePath))
            {
                FileUtil.DeleteFileOrDirectory(Option.VersionInstallLastFilePath);
            }
            EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempZipPath, Option.VersionInstallLastFilePath);

            // 拷贝到版本目录
            if (File.Exists(Option.VersionInstallFilePath))
            {
                FileUtil.DeleteFileOrDirectory(Option.VersionInstallFilePath);
            }
            FileUtil.CopyFileOrDirectory(Option.VersionInstallFileTempZipPath, Option.VersionInstallFilePath);
        }
    }
}
