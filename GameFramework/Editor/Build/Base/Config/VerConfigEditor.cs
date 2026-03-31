// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VerConfigEditor.cs
// Time:        2023-03-24 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VerConfigEditor  版本配置文件编辑器
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFramework.Logic;
using GameFrameworkEditor;
using GameFrameworkEditor;
using Newtonsoft.Json;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 版本配置文件，
    /// </summary>
    public class VerConfigEditor
    {
        /// <summary>
        /// 版本配置文件。
        /// </summary>
        private static VerConfig s_VerConfig;
        
        /// <summary>
        /// 配置文件是否存在。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public static bool Exist(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            return File.Exists(path);
        }

        /// <summary>
        /// 加载版本配置文件。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public static VerConfig Load(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (s_VerConfig != null)
            {
                return s_VerConfig;
            }
            if (File.Exists(path))
            {
                s_VerConfig = JsonConvert.DeserializeObject<VerConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
            }
            return s_VerConfig ?? (s_VerConfig = new VerConfig());
        }
        
        /// <summary>
        /// 加载版本配置信息新。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public static VerConfig LoadNew(string path)
        {
            VerConfig verConfig = null;
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (File.Exists(path))
            {
                verConfig = JsonConvert.DeserializeObject<VerConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
            }

            return verConfig ?? new VerConfig();
        }

        /// <summary>
        /// 保存版本配置文件。
        /// </summary>
        /// <param name="path"></param>
        /// <exception cref="FrameworkException"></exception>
        public static void Save(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);
            }
            File.WriteAllText(path, JsonConvert.SerializeObject(s_VerConfig, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }

        /// <summary>
        /// 保存版本配置文件。
        /// </summary>
        /// <param name="path"></param>
        /// <param name="verConfig"></param>
        /// <exception cref="FrameworkException"></exception>
        public static void Save(string path, VerConfig verConfig)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);
            }
            File.WriteAllText(path, JsonConvert.SerializeObject(verConfig, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }
        
        /// <summary>
        /// 返回配置文件的字符串表示形式。
        /// </summary>
        /// <returns>配置文件的字符串表示形式。</returns>
        public override string ToString()
        {
            return JsonConvert.SerializeObject(s_VerConfig, Formatting.Indented);
        }
    }
}
