// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PreloadConfig.cs
// Time:        2023-03-24 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PreloadConfig 预加载列表配置文件
// ========================================================================

using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace GameFrameworkEditor
{
	public class PreloadConfig
	{
		/// <summary>
		/// 默认配置路径。
		/// </summary>
		private static readonly string s_ConfigDefaultPath = BuildPath.GetPreloadConfigPath();
		
		public List<string> list = new List<string>();

		/// <summary>
		/// 清理。
		/// </summary>
		public void Clear()
		{
			list.Clear();
		}
		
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
        public static PreloadConfig Load(string path = "")
        {
            path = string.IsNullOrEmpty(path) ? s_ConfigDefaultPath : path;
            if (!File.Exists(path))
            {
	            return new PreloadConfig();
            }
            return JsonConvert.DeserializeObject<PreloadConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
        }

        /// <summary>
        /// 保存配置文件。
        /// </summary>
        /// <param name="path">配置文件路径。</param>
        public void Save(string path = "")
        {
            path = string.IsNullOrEmpty(path) ? s_ConfigDefaultPath : path;
            
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
	            Directory.CreateDirectory(directory);
            }
            File.WriteAllText(path, JsonConvert.SerializeObject(this, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }

        /// <summary>
        /// 返回配置文件的字符串表示形式。
        /// </summary>
        /// <returns>配置文件的字符串表示形式。</returns>
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
	}
}