// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppConfig.cs
// Tag:         应用配置
// Time:        2025-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppConfig 应用默认配置
// ========================================================================

using LitJson;
using System;

namespace GameFramework.Base
{
	public class AppConfig
	{
		/// <summary>
		/// 是否为调试模式。
		/// </summary>
		public bool IsDebug { get; set; }
		/// <summary>
		/// 是否打开GM。
		/// </summary>
		public bool IsOpenGM { get; set; }
		/// <summary>
		/// 是否显示日志。
		/// </summary>
		public bool IsLogger { get; set; }
		/// <summary>
		/// 日志开关。
		/// </summary>
		public bool IsOpenGuide { get; set; }
		/// <summary>
		/// 是否走sdk模式。
		/// </summary>
		public string SDKType { get; set; }
		/// <summary>
		/// 资源模式。
		/// </summary>
		public string ResModeType { get; set; }
		/// <summary>
		/// 版本类型。
		/// </summary>
		public string ConfigureType { get; set; }

		/// <summary>
		/// 平台类型。
		/// </summary>
		public string PlatformType { get; set; }

		/// <summary>
		/// 渠道类型。
		/// </summary>
		public string ChannelType { get; set; }

		/// <summary>
		/// 默认服务器。
		/// </summary>
		public string DefaultServer { get; set; }

		/// <summary>
		/// 资源更新地址。
		/// </summary>
		public string ResURL { get; set; }

		/// <summary>
		/// 构建时间。
		/// </summary>
		public string BuildTime { get; set; }

		/// <summary>
		/// 区域。
		/// </summary>
		public string Zone { get; set; }
		
		/// <summary>
		/// 包SVN版本号。
		/// </summary>
		public string SVNVersion {get; set;}

		/// <summary>
		/// 默认语言。
		/// </summary>
		public int Language { get; set; }

		/// <summary>
		/// 启动是否自动切换语言。
		/// </summary>
		public bool LanguageDetect { get; set; }

		/// <summary>
		/// 是否加密。
		/// </summary>
		public bool IsEncrypted { get; set; }

		/// <summary>
		/// 重载ToString函数。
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
                // 记录日志
                return "{}";
            }
		}
	}
}