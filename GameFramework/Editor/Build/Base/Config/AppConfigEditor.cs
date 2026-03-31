// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppConfigEditor.cs
// Time:        2023-03-24 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppConfigEditor
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using GameFrameworkEditor;
using GameFrameworkEditor;
using Newtonsoft.Json;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 应用配置文件，包含在默认包的版本配置文件，自动创建，无需手动维护。
    /// </summary>
    public class AppConfigEditor
    {
        /// <summary>
        /// 默认配置路径。
        /// </summary>
        private static readonly string s_ConfigDefaultPath = string.Format("{0}/Resources/{1}", Application.dataPath, ResUtility.GetAppConfigName());
        /// <summary>
        /// 版本配置文件。
        /// </summary>
        private static AppConfig s_AppConfig;
        
        /// <summary>
        /// 检查配置文件是否存在。
        /// </summary>
        /// <param name="path">配置文件路径。</param>
        /// <returns>是否存在。</returns>
        public static bool Exist(string path = "")
        {
            path = string.IsNullOrEmpty(path) ? s_ConfigDefaultPath : path;
            return File.Exists(path);
        }

        /// <summary>
        /// 加载配置文件。
        /// </summary>
        /// <param name="path">配置文件路径。</param>
        /// <returns>加载的配置。</returns>
        public static AppConfig Load(string path = "")
        {
            path = string.IsNullOrEmpty(path) ? s_ConfigDefaultPath : path;
            if (s_AppConfig != null)
            {
                return s_AppConfig;
            }
            if (File.Exists(path))
            {
                s_AppConfig = Utility.Json.ToObject<AppConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
            }
            return s_AppConfig ?? (s_AppConfig = new AppConfig());
        }

        /// <summary>
        /// 保存配置文件。
        /// </summary>
        /// <param name="path">配置文件路径。</param>
        public static void Save(string path = "")
        {
            path = string.IsNullOrEmpty(path) ? s_ConfigDefaultPath : path;
            
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            File.WriteAllText(path, JsonConvert.SerializeObject(s_AppConfig, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }

        /// <summary>
        /// 返回配置文件的字符串表示形式。
        /// </summary>
        /// <returns>配置文件的字符串表示形式。</returns>
        public override string ToString()
        {
            return JsonConvert.SerializeObject(s_AppConfig, Formatting.Indented);
        }
    }
}
