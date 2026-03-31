// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Context.cs
// Tag:         游戏上下文
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: Context 游戏框架上下文
// ========================================================================

using GameFramework.Base;
using LitJson;
using UnityEngine;

namespace GameFramework.Core
{
	public static class Context
	{
		private static AppConfig m_AppConfig;
		private static ResConfig s_ResConfig;
		
		private static string s_SvnVersion;

		private static string s_ResInfoMd5;
		private static string s_ManifestMd5;

		public static AppConfig appConfig => m_AppConfig;
		public static ResConfig ResConfig => s_ResConfig;
		
		public static bool IsDebug => appConfig.IsDebug;
		public static bool IsOpenGM => appConfig.IsOpenGM;
		public static bool IsLogger => appConfig.IsLogger;
		public static SDKType SDKType => appConfig.SDKType.ToEnum<SDKType>();

		public static bool IsSDK => SDKType != SDKType.NO_SDK;

		public static int AppVersion => ResConfig.AppVersion;
		public static int MajorVersion => ResConfig.MajorVersion;
		public static int MinorVersion => ResConfig.MinorVersion;
		public static int PatchVersion => ResConfig.PatchVersion;

		public static string DefaultServer => appConfig.DefaultServer;
		public static string ResURL => appConfig.ResURL;
		
		public static ConfigureType ConfigureType => appConfig.ConfigureType.ToEnum<ConfigureType>();
		public static string ConfigureTypeName => appConfig.ConfigureType;
		
		public static PlatformType PlatformType => appConfig.PlatformType.ToEnum<PlatformType>();
		public static string PlatformTypeName => appConfig.PlatformType;
		
		public static ChannelType ChannelType => appConfig.ChannelType.ToEnum<ChannelType>();
		public static string ChannelTypeName => appConfig.ChannelType;
		
		public static bool IsDevelopment => ConfigureType == ConfigureType.Development;
		public static bool IsDevelopmentTest => ConfigureType == ConfigureType.DevelopmentTest;
		public static bool IsDistribution => ConfigureType == ConfigureType.Distribution;
		public static bool IsDistributionTest => ConfigureType == ConfigureType.DistributionTest;

		public static int Language => appConfig.Language;
		public static bool LanguageDetect => appConfig.LanguageDetect;
		public static bool IsEncrypted => appConfig.IsEncrypted;
		
		/// <summary>
		/// 游戏版本号。
		/// </summary>
		public static string BuildVersion => $"{MajorVersion}.{AppVersion}.{MinorVersion}";
		/// <summary>
		/// 游戏版本号。
		/// </summary>
		public static string GameVersion => $"{BuildVersion}.{PatchVersion}";
		/// <summary>
		/// 展示版本号。
		/// </summary>
		public static string DisplayVersion => $"{GameVersion}_(S{SvnVersion})";
		
		/// <summary>
		/// 是否开启引导。
		/// </summary>
		public static bool IsOpenGuide
		{
			get => m_AppConfig.IsOpenGuide;
			set => m_AppConfig.IsOpenGuide = value;
		}
		
		/// <summary>
		/// 当前版本SVN号。
		/// </summary>
		public static string SvnVersion
		{
			get { return s_SvnVersion ?? (s_SvnVersion = ResConfig.SVNVersion); }
			set => s_SvnVersion = value;
		}
		
		/// <summary>
		/// 资源列表信息md5。
		/// </summary>
		public static string ResInfoMd5
		{
			get { return s_ResInfoMd5 ?? (s_ResInfoMd5 = ResConfig.ResInfoMd5); }
			set => s_ResInfoMd5 = value;
		}
		
		/// <summary>
		/// 资源映射文件md5。
		/// </summary>
		public static string ManifestMd5
		{
			get { return s_ManifestMd5 ?? (s_ManifestMd5 = ResConfig.ManifestMd5); }
			set => s_ManifestMd5 = value;
		}
        
		/// <summary>
		/// 是否是编辑器资源模式。
		/// </summary>
		public static bool IsEditorRes => FrameworkManagerFactory.IsEditorRes;
		
		/// <summary>
		/// 是否是编辑器代码模式。
		/// </summary>
		public static bool IsEditorCode => FrameworkManagerFactory.IsEditorCode;

		/// <summary>
		/// 获取cdn根路径。
		/// </summary>
		public static string CDNRootURL => $"{appConfig.ResURL}{appConfig.ConfigureType}/{appConfig.PlatformType}/version".ToLower();
		/// <summary>
		/// 补丁包名称。
		/// </summary>
		public static string PatchName => $"app_{appConfig.ChannelType}_{ResConfig.AppVersion}".ToLower();
		/// <summary>
		/// 版本配置文件URL。
		/// </summary>
		public static string VersionConfigURL => $"{CDNRootURL}/{PatchName}_ver.json".ToLower();

		/// <summary>
		/// 初始化。
		/// </summary>
		static Context()
		{
			Init();
		}

		/// <summary>
		/// 获取补丁包cdn地址。
		/// </summary>
		/// <param name="resVersion"></param>
		/// <returns></returns>
		public static string GetPatchURL(int resVersion)
		{
			if (PlatformType == PlatformType.WebGL)
			{
				return $"{CDNRootURL}/{PatchName}_patch_{resVersion}/webgl/".ToLower();
			}
			return $"{CDNRootURL}/{PatchName}_patch_{resVersion}/".ToLower();
		}
		
		/// <summary>
		/// 设置客户端版本号。
		/// </summary>
		/// <param name="config"></param>
		public static void InitVer(ResConfig config)
		{
			s_ResConfig = config;
		}

		/// <summary>
		/// 初始化应用配置文件。
		/// </summary>
		/// <exception cref="FrameworkException"></exception>
		private static void Init()
		{
			TextAsset appConfigAsset = Resources.Load<TextAsset>("app_config");
			if (appConfigAsset != null)
				m_AppConfig = JsonMapper.ToObject<AppConfig>(appConfigAsset.text);
			else
				throw new FrameworkException("[Context] load app_config is failure.");
		}
	}
}