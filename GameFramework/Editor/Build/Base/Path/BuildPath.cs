// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildPath.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildPath
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFramework.Core;
using GameFrameworkEditor;
using GameFrameworkEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 构建相关路径配置。
    /// </summary>
    public static class BuildPath
    {
        /// <summary>
        /// 获取工作导出空间根路径。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetWorkingRootPath(string rootPath, ConfigureType configureType, PlatformType platformType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string platformTypeName = platformType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/Res/{1}/{2}/", rootPath, configureTypeName, platformTypeName));
        }

        /// <summary>
        /// 获取导出资源包根路径。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetPackageRootPath(string rootPath, ConfigureType configureType, PlatformType platformType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string platformTypeName = platformType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/{1}/{2}/package/", rootPath, configureTypeName, platformTypeName));
        }

        /// <summary>
        /// 获取导出版本路径。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetVersionRootPath(string rootPath, ConfigureType configureType, PlatformType platformType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string platformTypeName = platformType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/{1}/{2}/version/", rootPath, configureTypeName, platformTypeName));
        }

        /// <summary>
        /// 获取应用临时导出应用目录。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="channelType"></param>
        /// <returns></returns>
        public static string GetVersionInstallTempPath(string rootPath, ConfigureType configureType, ChannelType channelType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string channelTypeName = channelType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/App/{1}/{2}/", rootPath, configureTypeName, channelTypeName));
        }

        /// <summary>
        /// 获取应用导出目录。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetVersionInstallPath(string rootPath, ConfigureType configureType, PlatformType platformType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string platformTypeName = platformType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/{1}/{2}/version/", rootPath, configureTypeName, platformTypeName));
        }
        
        /// <summary>
        /// 获取应用补丁目录。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetPlatformPatchPath(string rootPath, ConfigureType configureType, PlatformType platformType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string platformTypeName = platformType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/{1}/{2}/", rootPath, configureTypeName, platformTypeName));
        }

        /// <summary>
        /// 获取应用补丁目录。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetVersionPatchPath(string rootPath, ConfigureType configureType, PlatformType platformType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string platformTypeName = platformType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/{1}/{2}/version/", rootPath, configureTypeName, platformTypeName));
        }

        /// <summary>
        /// 获取导出日志路径。
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="configureType"></param>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetLogsPath(string rootPath, ConfigureType configureType, PlatformType platformType)
        {
            string configureTypeName = configureType.ToString().ToLower();
            string platformTypeName = platformType.ToString().ToLower();

            return Path.GetFullPath(string.Format("{0}/{1}/{2}/logs/", rootPath, configureTypeName, platformTypeName));
        }

        /// <summary>
        /// StreamingAssets Res路径。
        /// </summary>
        public static string GetStreamingResPath()
        {
            return Application.dataPath + "/StreamingAssets/" + ResUtility.GetResDir();
        }
        
        /// <summary>
        /// StreamingAssets 路径。
        /// </summary>
        public static string GetStreamingPath()
        {
            return Application.dataPath + "/StreamingAssets/";
        }

        /// <summary>
        /// 获取资源配置文件路径。
        /// </summary>
        /// <returns></returns>
        public static string GetManifestFilePath()
        {
            return string.Format("{0}{1}", BuildConst.ExportRootPath, "resmanifest.asset");
        }

        /// <summary>
        /// 获取资源配置文件Bundle名称。
        /// </summary>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public static string GetManifestBundleName(PlatformType platformType)
        {
            return string.Format("{0}{1}", platformType.ToString(), GDef.BundleSuffix);
        }
        
        /// <summary>
        /// 获取预加载列表。
        /// </summary>
        /// <returns></returns>
        public static string GetPreloadConfigPath()
        {
            return string.Format("{0}/{1}", Application.streamingAssetsPath, ResUtility.GetPreloadConfigName());
        }
        
        /// <summary>
        /// 获取预加载列表。
        /// </summary>
        /// <returns></returns>
        public static string GetPreloadCustomConfigPath()
        {
            return string.Format("{0}/{1}", Application.streamingAssetsPath, ResUtility.GetPreloadCustomConfigName());
        }
        
        /// <summary>
        /// 获取Code临时路径。
        /// </summary>
        /// <returns></returns>
        public static string GetCodeTempPath()
        {
            return string.Format("{0}/{1}", BuildConst.ExportRootPath, "Code");
        }
        
        /// <summary>
        /// 获取Code临时路径。
        /// </summary>
        /// <returns></returns>
        public static string GetConfigTempPath()
        {
            return string.Format("{0}/{1}", BuildConst.ExportRootPath, "Config");
        }
    }
}
