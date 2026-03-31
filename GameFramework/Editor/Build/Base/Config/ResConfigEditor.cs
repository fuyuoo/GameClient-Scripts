// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResVersionEditor.cs
// Time:        2023-03-24 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResVersionEditor 资源版本配置文件编辑器。
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFramework.Logic;
using GameFrameworkEditor;
using GameFrameworkEditor;
using Newtonsoft.Json;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 版本配置文件，
    /// </summary>
    public class ResConfigEditor
    {
        /// <summary>
        /// 版本配置文件。
        /// </summary>
        private static ResConfig s_ResConfig;
        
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
        public static ResConfig Load(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (s_ResConfig != null)
            {
                return s_ResConfig;
            }
            if (File.Exists(path))
            {
                s_ResConfig = JsonConvert.DeserializeObject<ResConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
            }
            return s_ResConfig ?? (s_ResConfig = new ResConfig());
        }
        
        /// <summary>
        /// 加载版本配置信息新。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="FrameworkException"></exception>
        public static ResConfig LoadNew(string path)
        {
            ResConfig resConfig = null;
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (File.Exists(path))
            {
                resConfig = JsonConvert.DeserializeObject<ResConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
            }

            return resConfig ?? new ResConfig();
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
            File.WriteAllText(path, JsonConvert.SerializeObject(s_ResConfig, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }

        /// <summary>
        /// 保存版本配置文件。
        /// </summary>
        /// <param name="path"></param>
        /// <param name="resConfig"></param>
        /// <exception cref="FrameworkException"></exception>
        public static void Save(string path, ResConfig resConfig)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);
            }
            File.WriteAllText(path, JsonConvert.SerializeObject(resConfig, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }
        
        /// <summary>
        /// 返回配置文件的字符串表示形式。
        /// </summary>
        /// <returns>配置文件的字符串表示形式。</returns>
        public override string ToString()
        {
            return JsonConvert.SerializeObject(s_ResConfig, Formatting.Indented);
        }
    }
}
