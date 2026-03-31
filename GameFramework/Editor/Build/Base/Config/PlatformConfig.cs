// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformConfig.cs
// Time:        2023-03-24 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformConfig 平台配置信息
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using Newtonsoft.Json;

namespace GameFrameworkEditor
{
	public class PlatformConfig
	{
		/// <summary>
		/// 应用版本号。
		/// </summary>
		public int LastAppVersion
		{
			get;
			set;
		}

		public static bool Exist(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new FrameworkException("Version config path invalid.");
			}
			return File.Exists(path);
		}

		public static PlatformConfig Load(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new FrameworkException("Version config path invalid.");
			}
			return JsonConvert.DeserializeObject<PlatformConfig>(File.ReadAllText(path, EditorUtility.UTF8WithoutBom));
		}

		public void Save(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new FrameworkException("Version config path invalid.");
			}
			if (!Directory.Exists(Path.GetDirectoryName(path)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);
			}
			File.WriteAllText(path, JsonConvert.SerializeObject(this, Formatting.Indented), EditorUtility.UTF8WithoutBom);
		}
        
		public override string ToString()
		{
			return JsonConvert.SerializeObject(this);
		}
	}
}