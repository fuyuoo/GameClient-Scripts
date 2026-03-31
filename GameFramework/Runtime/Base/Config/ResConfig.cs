// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResConfig.cs
// Tag:         应用配置
// Time:        2025-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResConfig 版本配置文件
// ========================================================================

using LitJson;
using System;

namespace GameFramework.Base
{
	public class ResConfig
	{
		/// <summary>
		/// 主版本号。
		/// </summary>
		public int MajorVersion { get; set; }

		/// <summary>
		/// 应用版本号，递增。
		/// </summary>
		public int AppVersion { get; set; }

		/// <summary>
		/// 次版本号。
		/// </summary>
		public int MinorVersion { get; set; }

		/// <summary>
		/// 补丁版本号。
		/// </summary>
		public int PatchVersion { get; set; }
		
		/// <summary>
		/// svn版本号。
		/// </summary>
		public string SVNVersion { get; set; }

		/// <summary>
		/// 资源信息配置Md5。
		/// </summary>
		public string ResInfoMd5 { get; set; }
		
		/// <summary>
		/// 资源映射配置Md5。
		/// </summary>
		public string ManifestMd5 { get; set; }

		/// <summary>
		/// 获取版本字符串。
		/// </summary>
		/// <returns></returns>
		public string GetVersionStr()
		{
			return string.Format("{0}.{1}.{2}.{3}", MajorVersion, AppVersion, MinorVersion, PatchVersion);
		}

		/// <summary>
		/// 重载ToString接口。
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
            try
            {
                return JsonMapper.ToJson(this);
            }
            catch (Exception ex)
            {
                // 记录异常日志
                UnityEngine.Debug.LogError("序列化失败:" + ex.Message);
                return "{}";
            }
        }
	}
}