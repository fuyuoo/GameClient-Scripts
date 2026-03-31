// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResInfoConfigEditor.cs
// Time:        2023-03-24 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResInfoConfigEditor
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFramework.Logic;
using GameFrameworkEditor;
using GameFrameworkEditor;
using Newtonsoft.Json;

namespace GameFrameworkEditor
{
    public class ResInfoConfigEditor
    {
        /// <summary>
        /// 版本配置文件。
        /// </summary>
        private static ResInfoConfig s_ResInfoConfig;

        public static bool Exist(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }

            return File.Exists(path);
        }

        public static ResInfoConfig Load(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }
            if (s_ResInfoConfig != null)
            {
                return s_ResInfoConfig;
            }
            if (File.Exists(path))
            {
                s_ResInfoConfig = JsonConvert.DeserializeObject<ResInfoConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
            }
            return s_ResInfoConfig ?? (s_ResInfoConfig = new ResInfoConfig());
        }

        public static void Save(string path, ResInfoConfig resInfoConfig)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new FrameworkException("Version config path invalid.");
            }

            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);
            }

            File.WriteAllText(path, JsonConvert.SerializeObject(resInfoConfig, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }
    }
}
