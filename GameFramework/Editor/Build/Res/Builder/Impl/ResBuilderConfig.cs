// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBuilderOrignal.cs
// Time:        2023-04-24 16:07:22
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResBuilderOrignal
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Kernel;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    public class ResBuilderConfig : ResBuilderGeneral
    {
        public ResBuilderConfig(ResBuilder builder) : base(builder)
        {
        }

        public override bool OnPreBuild()
        {
            return base.OnPreBuild();
        }

        protected override bool OnAssetBuild()
        {
            // 计算配置文件的MD5
            if (!CalcConfigMd5())
            {
                Debug.LogError("[Build] create configMd5 failure.");
                return false;
            }
            
            // 创建资源配置文件
            if (!CreateResConfig())
            {
                Debug.LogError("[Build] create resConfig failure.");
                return false;
            }
            
            return true;
        }
        
        /// <summary>
        /// 创建资源信息。
        /// </summary>
        /// <returns></returns>
        private bool CreateResConfig()
        {
            // 资源版本配置文件
            string resConfigPath = Option.ResConfigFilePath;
            if (File.Exists(resConfigPath))
            {
                FileUtil.DeleteFileOrDirectory(resConfigPath);
            }
            ResConfig resConfig = new ResConfig();
            resConfig.MajorVersion = Option.PubConfig.MajorVersion;
            resConfig.AppVersion = Option.VerConfig.AppVersion;
            resConfig.MinorVersion = Option.VerConfig.MajorVersion;
            resConfig.PatchVersion = Option.VerConfig.PatchVersion;
            resConfig.SVNVersion = Option.SVNVersion;
            resConfig.ResInfoMd5 = Option.ResInfoMd5;
            resConfig.ManifestMd5 = Option.ManifestMd5;
            ResConfigEditor.Save(resConfigPath, resConfig);
            
            Debug.LogFormat("[Build] resConfig: {0}", resConfig);
            
            return true;
        }

        /// <summary>
        /// 计算资源信息MD5和ManifestMD5。
        /// </summary>
        private bool CalcConfigMd5()
        {
            string resInfoPath = Option.ResInfoFilePath;
            if (File.Exists(resInfoPath))
            {
                Option.ResInfoMd5 = VerifierMd5Utility.GetFileMD5(resInfoPath).ToLower();
            }
            else
            {
                throw new Exception($"[Res] not found resInfo, path: {resInfoPath}");
            }
            string manifestPath = Option.ResManifestFilePath;
            if (File.Exists(manifestPath))
            {
                Option.ManifestMd5 = VerifierMd5Utility.GetFileMD5(manifestPath).ToLower();
            }
            else
            {
                throw new Exception($"[Res] not found manifest, path: {manifestPath}");
            }
            return true;
        }

        public override bool OnPostBuild()
        {
            // 制作Package包
            string packagePath = "";
            if (Option.ModeType == BuildModeType.Original)
            {
                packagePath = Option.GetPackagePath(Option.PubConfig.PatchVersion);
            }
            else if (Option.ModeType == BuildModeType.Patch)
            {
                packagePath = Option.GetPackagePath(Option.VerConfig.PatchVersion);
            }
            if (string.IsNullOrEmpty(packagePath))
            {
                throw new FrameworkException("[Res] res package path is empty.");
            }
            
            // 拷贝到Package目录下
            CopyWorking2Package(packagePath);
            
            // 拷贝到StreamingAssets目录下
            if (Option.ModeType == BuildModeType.Original)
            {
                CopyPackage2Streaming(packagePath);
            }
            
            return base.OnPostBuild();
        }

        /// <summary>
        /// 拷贝资源到Package目录下。
        /// </summary>
        /// <param name="packagePath"></param>
        private void CopyWorking2Package(string packagePath)
        {
            if (Directory.Exists(packagePath))
            {
                FileUtil.DeleteFileOrDirectory(packagePath);
            }
            Directory.CreateDirectory(packagePath);
            string[] files = Directory.GetFiles(Option.WorkingPath, $"*{GDef.BundleSuffix}", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                // 计算相对路径以保持目录结构
                string relativePath = file.Substring(Option.WorkingPath.Length);
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(relativePath);
                string extension = Path.GetExtension(relativePath);
                string directory = Path.GetDirectoryName(relativePath);

                string fileMd5 = VerifierMd5Utility.GetFileMD5(file).ToLower();
        
                // 在文件名后添加固定字符串
                string newFileName = $"{fileNameWithoutExtension}_{fileMd5}{extension}";
        
                // 构建目标路径
                string dstDirectory = Path.Combine(packagePath, directory);
                string dstFilePath = Path.Combine(dstDirectory, newFileName);
        
                // 确保目标目录存在
                if (!Directory.Exists(dstDirectory))
                {
                    Directory.CreateDirectory(dstDirectory);
                }
        
                // 拷贝文件
                FileUtil.CopyFileOrDirectory(file, dstFilePath);
            }

            // 拷贝resConfig配置文件
            string dstResConfigPath = $"{packagePath}/{ResUtility.GetResConfigName()}";
            if (File.Exists(dstResConfigPath))
            {
                FileUtil.DeleteFileOrDirectory(dstResConfigPath);
            }
            FileUtil.CopyFileOrDirectory(Option.ResConfigFilePath, dstResConfigPath);
            
            Debug.LogFormat("[Build] copy working to package: {0}", packagePath);
        }

        /// <summary>
        /// 拷贝资源到StreamingAssets目录下。
        /// </summary>
        private void CopyPackage2Streaming(string packagePath)
        {
            // 清理StreamingAssets资源版本文件
            if (File.Exists(Option.ResConfigStreamingFilePath))
                FileUtil.DeleteFileOrDirectory(Option.ResConfigStreamingFilePath);
            // 清理StreamingAssets下res资源文件
            if (Directory.Exists(Option.StreamingResPath))
                FileUtil.DeleteFileOrDirectory(Option.StreamingResPath);
            
            EditorUtility.CopyFileOrDirectory(packagePath, Option.StreamingPath, string.Format("*{0}", GDef.BundleSuffix));
            EditorUtility.CopyFileOrDirectory(packagePath, Option.StreamingPath, "*.json");
        }
    }
}
