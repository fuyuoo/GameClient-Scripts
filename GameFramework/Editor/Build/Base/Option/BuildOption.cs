// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildOption.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildOption
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using GameFrameworkEditor;
using GameFrameworkEditor;
using NDesk.Options;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	/// <summary>
	/// 构建选项，支持界面设置，也支持命令行参数。
	/// </summary>
	public sealed partial class BuildOption
	{
		[Description("应用配置文件, for sample: app_config.json, 应用配置信息")]
		[IgnoreProperty]
		public AppConfig AppConfig { get; private set; }
		
		[Description("发布配置文件, for sample: 不同类型发布配置信息")]
		[IgnoreProperty]
		public PublishConfig PubConfig { get; private set; }
		
		[Description("版本配置文件, for sample: app_channel_appver_ver.json, 版本配置信息")]
		[IgnoreProperty]
		public VerConfig VerConfig { get; set; }
		public VerConfig VerConfigClone { get; private set; }

		/// <summary>
		/// 公司名称。
		/// </summary>
		[Description("CompanyName, for sample: CYou, No configuration required.")]
		[IgnoreProperty]
		public string CompanyName { get; }

		/// <summary>
		/// 构建类型。
		/// </summary>
		[Description("ConfigureType, for sample: Development | DevelopmentTest | Distribution | DistributionTest")]
		public ConfigureType ConfigureType { get; set; }

		[IgnoreProperty]
		public string ConfigureTypeName => ConfigureType.ToString().ToLower();

		/// <summary>
		/// 构建平台。
		/// </summary>
		[Description("BuildPlatformType, for sample: iOS | Android | MacOS | Window")]
		public PlatformType PlatformType { get; set; }

		/// <summary>
		/// 平台类型名称。
		/// </summary>
		[IgnoreProperty]
		public string PlatformTypeName => PlatformType.ToString().ToLower();

		/// <summary>
		/// 构建类型。
		/// </summary>
		[Description("BuildType, for sample: App | Res")]
		public BuildType BuildType { get; set; }

		/// <summary>
		/// 构建模式。
		/// </summary>
		[Description("BuildModeType, for sample: Original | Patch")]
		public BuildModeType ModeType { get; set; }

		/// <summary>
		/// 构建执行类型。
		/// </summary>
		[IgnoreProperty]
		public BuildRunType RunType { get; set; }

		/// <summary>
		/// 当前渠道类型。
		/// </summary>
		public ChannelType ChannelType { get; set; }

		/// <summary>
		/// 渠道名称。
		/// </summary>
		[IgnoreProperty]
		public string ChannelTypeName => ChannelType.ToString().ToLower();

		/// <summary>
		/// 脚本编译类型。
		/// </summary>
		[Description("ScriptingImplementation, for sample: App | Res")]
		public ScriptingImplementation ScriptingBackend { get; set; }

		/// <summary>
		/// 是否自动增加资源版本号。
		/// </summary>
		[Description("IsIncreaseResVersion, for sample: resVersion++")]
		public bool IsIncreaseResVersion { get; set; }

		/// <summary>
		/// 构建时间。
		/// </summary>
		[Description("BuildTime, for sample: 4646488787814545")]
		[IgnoreProperty]
		public string Time { get; private set; }

		/// <summary>
		/// 构建时间。
		/// </summary>
		[Description("AssetBundleOption")]
		[IgnoreProperty]
		public BuildAssetBundleOptions AssetBundleOption { get; set; }

		/// <summary>
		/// 构建版本根路径。
		/// </summary>
		[Description("RootPath, for sample: default-D:/publish")]
		public string RootPath { get; set; }

		/// <summary>
		/// 临时版本根路径。
		/// </summary>
		[IgnoreProperty]
		public string TempRootPath { get; private set; }

		/// <summary>
		/// Android参数。
		/// </summary>
		public Android OptAndroid { get; set; }

		/// <summary>
		/// 平台参数
		/// </summary>
		public string PlatformParam { get; set; }

		/// <summary>
		/// 默认Web服务器。
		/// </summary>
		public string DefaultServer { get; set; }

		/// <summary>
		/// 是否是命令行模式。
		/// </summary>
		public bool IsCLIMode { get; set; }

		/// <summary>
		/// 是否为调试模式。
		/// </summary>
		public bool IsDebug { get; set; }

		/// <summary>
		/// 是否打开GM。
		/// </summary>
		public bool IsOpenGM { get; set; }

		/// <summary>
		/// 是否日志。
		/// </summary>
		public bool IsLogger { get; set; }

		/// <summary>
		/// SDK类型。
		/// </summary>
		public SDKType SDKType { get; set; }

		/// <summary>
		/// 是否加密AssetBundle。
		/// </summary>
		public bool IsEncrypted { get; set; }

		/// <summary>
		/// Res地址。
		/// </summary>
		public string ResURL { get; set; }

		/// <summary>
		/// svn版本号。
		/// </summary>
		public string SVNVersion
		{
			get;
			set;
		}

		/// <summary>
		/// 应用上传者, 只能传递1-30数字。
		/// </summary>
		public string Uploader { get; set; }

		/// <summary>
		/// todo 暂时直接使用上传者来判断是否是提审包。
		/// </summary>
		public bool IsStorePack
		{
			get
			{
				if (ConfigureType == ConfigureType.Distribution)
				{
					return Uploader.Equals("2");
				}
				return false;
			}
		}

		/// <summary>
		/// 资源映射文件MD5
		/// </summary>
		public string ManifestMd5 { get; set; }
		
		/// <summary>
		/// 记录资源的列表MD5
		/// </summary>
		public string ResInfoMd5 { get; set; }

		/// <summary>
		/// 是否增量构建。
		/// </summary>
		public bool IsIncrementalBuild {get; set; }

		/// <summary>
		/// iOS参数。
		/// </summary>
		public iOS OptiOS { get; set; }

		/// <summary>
		/// Window参数。
		/// </summary>
		public Window OptWindow { get; set; }

		/// <summary>
		/// MacOS参数。
		/// </summary>
		public MacOS OptMacOS { get; set; }

		/// <summary>
		/// WebGL参数。
		/// </summary>
		public WebGL OptWebGL { get; set; }

		/// <summary>
		/// OptHarmonyOS参数。
		/// </summary>
		public HarmonyOS OptHarmonyOS { get; set; }
		
		/// <summary>
		/// OptLinux参数。
		/// </summary>
		public Linux OptLinux { get; set; }

		/// <summary>
		/// 构建目标平台。
		/// </summary>
		public BuildTarget Target
		{
			get
			{
				if (PlatformType == PlatformType.Android)
					return BuildTarget.Android;
				if (PlatformType == PlatformType.iOS)
					return BuildTarget.iOS;
				if (PlatformType == PlatformType.MacOS)
					return BuildTarget.StandaloneOSX;
				if (PlatformType == PlatformType.Window)
					return BuildTarget.StandaloneWindows64;
				if (PlatformType == PlatformType.HarmonyOS)
#if UNITY_OPENHARMONY
					return BuildTarget.OpenHarmony;
#else
					return BuildTarget.NoTarget;
#endif
				if (PlatformType == PlatformType.WebGL)
					return BuildTarget.WebGL;
				return BuildTarget.NoTarget;
			}
		}
		
		/// <summary>
		/// 项目包名称，暂时没用。
		/// </summary>
		public string PackageName => EditorUtility.GetPackageName(ConfigureType, CompanyName, PubConfig.ProductCodeName);

		/// <summary>
		/// StreamingAssets Res路径。
		/// </summary>
		public string StreamingResPath => BuildPath.GetStreamingResPath();

		/// <summary>
		///  StreamingAssets路径。
		/// </summary>
		public string StreamingPath => BuildPath.GetStreamingPath();

		/// <summary>
		/// 工作根路径。
		/// </summary>
		public string WorkingPath => BuildPath.GetWorkingRootPath(TempRootPath, ConfigureType, PlatformType);

		/// <summary>
		/// 工作根路径。
		/// </summary>
		public string WorkingResPath => string.Format("{0}res/", WorkingPath);

		/// <summary>
		/// 打包资源工作路径。
		/// </summary>
		public string WorkingResBundlePath => string.Format("{0}res/bundle/", WorkingPath);
		
		/// <summary>
		/// package包根路径。
		/// </summary>
		public string PackagePath => BuildPath.GetPackageRootPath(RootPath, ConfigureType, PlatformType);
		
		/// <summary>
		/// 版本package路径。
		/// </summary>
		/// <param name="resVersion"></param>
		/// <returns></returns>
		public string GetPackagePath(int resVersion)
		{
			return string.Format("{0}res_{1}_patch_{2}", PackagePath, PubConfig.AppVersion, resVersion).ToLower();
		}

		/// <summary>
		/// 当前时间格式化。
		/// </summary>
		public string CurrentTimeYYYYMMDD => DateTime.Now.ToString("yyyyMMdd");

		/// <summary>
		/// 版本根路径。
		/// </summary>
		public string VersionPath => BuildPath.GetVersionRootPath(RootPath, ConfigureType, PlatformType);

		/// <summary>
		/// 获取版本文件路径。
		/// </summary>
		public string VersionConfigPath => string.Format("{0}/app_{1}_{2}_ver.json", VersionPath, ChannelTypeName, PubConfig.AppVersion);
		
		/// <summary>
		/// 版本安装包临时目录。
		/// </summary>
		public string VersionInstallTempPath => BuildPath.GetVersionInstallTempPath(TempRootPath, ConfigureType, ChannelType);

		/// <summary>
		/// 版本安装文件临时路径。
		/// </summary>
		public string VersionInstallFileTempPath
		{
			get
			{
				string installPrefix = EditorUtility.GetApplicationPrefix(PlatformType);
				if (PlatformType == PlatformType.Android)
				{
					installPrefix = OptAndroid.IsAppBundle ? ".aab" : installPrefix;
				}

				return string.Format("{0}{1}{2}", VersionInstallTempPath, ChannelTypeName, installPrefix);
			}
		}

		/// <summary>
		/// 符号文件临时路径。
		/// </summary>
		public string VersionInstallSymbolsFileTempPath
		{
			get
			{
				string fileDir = Path.GetDirectoryName(VersionInstallFileTempPath);
				string fileName = Path.GetFileNameWithoutExtension(VersionInstallFileTempPath);
				string installFileTempPath = string.Format("{0}/{1}", fileDir, fileName);

				return string.Format("{0}-{1}-r{2}.symbols.zip", installFileTempPath, PubConfig.AppVersion, SVNVersion);
			}
		}

		/// <summary>
		/// 版本枷锁文件路径, 特别注意压缩文件路径。
		/// </summary>
		public string VersionInstallFileTempZipPath
		{
			get
			{
				string installName = EditorUtility.GetApplicationName(ConfigureType, PubConfig.ProductCodeName, ChannelType, PubConfig.GameVersion, SVNVersion, Time);
				string installPrefix = EditorUtility.GetApplicationCompressPrefix();

				return string.Format("{0}../{1}.{2}", VersionInstallTempPath, installName, installPrefix);
			}
		}

		/// <summary>
		/// 版本补丁包根路径。
		/// </summary>
		public string PlatformRootPath => BuildPath.GetPlatformPatchPath(RootPath, ConfigureType, PlatformType);

		/// <summary>
		/// 补丁日志包。
		/// </summary>
		public string PlatformLogFilePath => string.Format("{0}/log.txt", PlatformRootPath);
		/// <summary>
		/// 版本记录包。
		/// </summary>
		public string PlatformVerFilePath => string.Format("{0}/ver.txt", BuildPath.GetPlatformPatchPath(RootPath, ConfigureType, PlatformType));

		/// <summary>
		/// 版本补丁包根路径。
		/// </summary>
		public string VersionPatchRootPath => BuildPath.GetVersionPatchPath(RootPath, ConfigureType, PlatformType);

		/// <summary>
		/// 资源信息文件路径。
		/// </summary>
		public string ResInfoFilePath => string.Format("{0}res_info.txt", WorkingResPath);
		/// <summary>
		/// 资源版本文件工作路径。
		/// </summary>
		public string ResConfigFilePath => string.Format("{0}res_config.json", WorkingPath);
		
		/// <summary>
		/// Manifest路径
		/// </summary>
		public string ResManifestFilePath => string.Format("{0}res/{1}{2}", WorkingPath, PlatformTypeName, GDef.BundleSuffix);
		
		/// <summary>
		/// 资源版本包内路径。
		/// </summary>
		public string ResConfigStreamingFilePath => string.Format("{0}/res_config.json", StreamingPath);
		
		/// <summary>
		/// 获取版本补丁的路径。
		/// </summary>
		/// <param name="resVersion"></param>
		/// <returns></returns>
		public string GetVersionPatchPath(int resVersion)
		{
			return string.Format("{0}app_{1}_{2}_patch_{3}/", VersionPatchRootPath, ChannelTypeName, PubConfig.AppVersion, resVersion);
		}

		/// <summary>
		/// 获取版本补丁的路径。
		/// </summary>
		/// <param name="resVersion"></param>
		/// <returns></returns>
		public string GetVersionPatchWebGLPath(int resVersion)
		{
			return string.Format("{0}app_{1}_{2}_patch_{3}/webgl/StreamingAssets/", VersionPatchRootPath, ChannelTypeName, PubConfig.AppVersion, resVersion);
		}

		/// <summary>
		/// 获取版本补丁的路径。
		/// </summary>
		/// <param name="resVersion"></param>
		/// <returns></returns>
		public string GetVersionResConfigPath(int resVersion)
		{
			return string.Format("{0}/app_{1}_patch_{2}/{3}", VersionPatchRootPath, PubConfig.AppVersion, resVersion, ResUtility.GetResConfigName());
		}

		/// <summary>
		/// 版本安装的根路径。
		/// </summary>
		public string VersionInstallPath => BuildPath.GetVersionInstallPath(RootPath, ConfigureType, PlatformType);

		/// <summary>
		/// 版本控制的路径。
		/// </summary>
		public string VersionPatchInstallPath => string.Format("{0}app_{1}_{2}_patch_{3}", VersionInstallPath, ChannelTypeName, PubConfig.AppVersion, PubConfig.PatchVersion);

		/// <summary>
		/// 版本安装文件路径。
		/// </summary>
		public string VersionInstallFilePath
		{
			get
			{
				string installName;
				if (ConfigureType == ConfigureType.Distribution)
				{
					installName = EditorUtility.GetApplicationName(ConfigureType, PubConfig.ProductCodeName, ChannelType, PubConfig.GameVersion, SVNVersion);
				}
				else
				{
					installName = EditorUtility.GetApplicationName(ConfigureType, PubConfig.ProductCodeName, ChannelType, PubConfig.GameVersion, SVNVersion, Time);
				}

				string installPrefix = EditorUtility.GetApplicationPrefix(PlatformType, false);
				if (PlatformType == PlatformType.Android)
				{
					installPrefix = OptAndroid.IsAppBundle ? ".aab" : installPrefix;
				}
				return string.Format("{0}{1}{2}", VersionInstallPath, installName, installPrefix);
			}
		}

		/// <summary>
		/// 最新安装目录路径。
		/// </summary>
		public string VersionInstallLastPath => Path.GetFullPath(string.Format("{0}/{1}/{2}/last/{3}/", RootPath, ConfigureType, PlatformType, ChannelType)).ToLower();

		/// <summary>
		/// 最新安装文件路径。
		/// </summary>
		public string VersionInstallLastFilePath
		{
			get
			{
				string prefix = EditorUtility.GetApplicationPrefix(PlatformType, false);
				return Path.GetFullPath(string.Format("{0}/{1}/{2}/last/app_{5}_{3}{4}", RootPath, ConfigureType, PlatformType, ChannelType, prefix, PubConfig.ProductCodeName)).ToLower();
			}
		}

		/// <summary>
		/// 符号文件路径。
		/// </summary>
		public string VersionInstallSymbolsFilePath => string.Format("{0}.symbols.zip", VersionInstallFilePath);

		/// <summary>
		/// 日志文件路径。
		/// </summary>
		public string LogsPath => BuildPath.GetLogsPath(RootPath, ConfigureType, PlatformType);

		/// <summary>
		/// Code 临时目录， 存放HridCLR目录。
		/// </summary>
		public string CodeTempPath => BuildPath.GetCodeTempPath();

		/// <summary>
		/// Config 临时目录， 存放适配配置目录。
		/// </summary>
		public string ConfigTempPath => BuildPath.GetConfigTempPath();

		/// <summary>
		/// 是否未开发环境。
		/// </summary>
		/// <returns></returns>
		public bool IsDevelopment()
		{
			return ConfigureType == ConfigureType.Development || ConfigureType == ConfigureType.DevelopmentTest;
		}

		/// <summary>
		/// 是否未发布环境。
		/// </summary>
		/// <returns></returns>
		public bool IsDistribution()
		{
			return ConfigureType == ConfigureType.Distribution || ConfigureType == ConfigureType.DistributionTest;
		}

		/// <summary>
		/// 参数构造函数。
		/// </summary>
		/// <param name="isArgs"></param>
		public BuildOption(bool isArgs = false)
		{
			Time = DateTime.Now.ToString(BuildConst.DateTimeFormat);

			if (!isArgs)
			{
				PubConfig = PublishConfig.Load();
				DefaultServer = PubConfig.DefaultServer;
				ResURL = PubConfig.ResURL;
			}

			CompanyName = PlayerSettings.companyName;

			ScriptingBackend = ScriptingImplementation.IL2CPP;

			BuildType = BuildType.Invalid;
			PlatformType = PlatformType.Invalid;
			ConfigureType = ConfigureType.Invalid;
			ModeType = BuildModeType.Invalid;
			ChannelType = ChannelType.Invalid;

			RootPath = EditorUtility.Path.GetBuildRootPath();
			TempRootPath = EditorUtility.Path.GetBuildTempRootPath();

			PlatformParam = "";
			IsDebug = true;
			IsOpenGM = true;
			IsCLIMode = true;
			SVNVersion = "0";
			IsEncrypted = false;

			IsIncrementalBuild = false;
		}

		/// <summary>
		/// 重载构造函数。
		/// </summary>
		/// <param name="args"></param>
		/// <exception cref="FrameworkException"></exception>
		public BuildOption(string[] args) : this(true)
		{
			if (args == null)
			{
				throw new FrameworkException("Build command param invalid.");
			}
			PropertyInfo[] propertyInfos = GetTypeAllProperty(typeof(BuildOption));
			if (propertyInfos == null)
			{
				throw new FrameworkException("Build Option property invalid.");
			}
			OptionSet optionSet = new OptionSet()
			{
					{ "BuildType=", "BuildType", s => { BuildType = s.ToEnum<BuildType>(); } },
					{ "ConfigureType=", "ConfigureType", s => { ConfigureType = s.ToEnum<ConfigureType>(); } },
					{ "PlatformType=", "PlatformType", s => { PlatformType = s.ToEnum<PlatformType>(); } },
					{ "ModeType=", "ModeType", s => { ModeType = s.ToEnum<BuildModeType>(); } },
					{ "PlatformParam=", "PlatformParam", s => { PlatformParam = s ?? ""; } },
					{ "DefaultServer=", "DefaultServer", s => { DefaultServer = s ?? ""; } },
					{ "IsDebug=", "IsDebug", s => { IsDebug = Convert.ToBoolean(s); } },
					{ "IsOpenGM=", "IsOpenGM", s => { IsOpenGM = Convert.ToBoolean(s); } },
					{ "IsLogger=", "IsLogger", s => { IsLogger = Convert.ToBoolean(s); } },
					{ "SDKType=", "SDKType", s => { SDKType = s.ToEnum<SDKType>(); } },
					{ "ResURL=", "ResURL", s => { ResURL = StringArgIsEmpty(s) ?? ""; } },
					{ "SVNVersion=", "SVNVersion", s => { SVNVersion = StringArgIsEmpty(s) ?? "1"; } },
					{ "Uploader=", "Uploader", s => { Uploader = StringArgIsEmpty(s) ?? "1"; } },
					{ "IsEncrypted=", "IsEncrypted", s => { IsEncrypted = Convert.ToBoolean(s); } }
			};
			try
			{
				optionSet.Parse(args);
			}
			catch (Exception e)
			{
				throw new FrameworkException(e.Message);
			}
			InitAllConfig();
		}

		/// <summary>
		/// 构造函数。
		/// </summary>
		/// <param name="rootPath"></param>
		/// <param name="buildType"></param>
		/// <param name="configureType"></param>
		/// <param name="platformType"></param>
		/// <param name="sdkType"></param>
		/// <param name="modeType"></param>
		/// <param name="isCLIMode"></param>
		/// <param name="isIsIncrementalBuild"></param>
		public BuildOption(string rootPath, BuildType buildType, ConfigureType configureType, PlatformType platformType,
				BuildModeType modeType, SDKType sdkType, bool isCLIMode, bool isIsIncrementalBuild) : this()
		{
			RootPath = rootPath;
			BuildType = buildType;
			ConfigureType = configureType;
			PlatformType = platformType;
			ModeType = modeType;
			SDKType = sdkType;
			ChannelType = ChannelUtility.GetChannel(platformType, sdkType);
			IsCLIMode = isCLIMode;
			IsIncrementalBuild = isIsIncrementalBuild;

			InitAllConfig();
		}

		/// <summary>
		/// 初始化配置。
		/// </summary>
		/// <exception cref="FrameworkException"></exception>
		private void InitAllConfig()
		{
			// 初始化配置
			PubConfig = PublishConfig.LoadByConfigureType(ConfigureType);
			// 初始化渠道
			ChannelType = ChannelUtility.GetChannel(PlatformType, SDKType);
			
			// 初始化平台参数
			try
			{
				InitPlatformOption(true);
			}
			catch (Exception e)
			{
				throw new FrameworkException(e.Message);
			}

			AppConfig = AppConfigEditor.Load();
			
			VerConfigClone = VerConfigEditor.LoadNew(VersionConfigPath);
			VerConfig = VerConfigEditor.Load(VersionConfigPath);
		}

		/// <summary>
		/// 初始化平台参数，构建中。
		/// </summary>
		/// <param name="isCmdArgs"></param>
		public void InitPlatformOption(bool isCmdArgs = false)
		{
			AssetBundleOption = BuildAssetBundleOptions.ChunkBasedCompression;
			switch (PlatformType)
			{
				case PlatformType.Android:
					OptAndroid = isCmdArgs ? new Android(PlatformParam) : new Android();
					break;
				case PlatformType.Window:
					OptWindow = isCmdArgs ? new Window(PlatformParam) : new Window();
					break;
				case PlatformType.iOS:
					OptiOS = isCmdArgs ? new iOS(PlatformParam) : new iOS();
					break;
				case PlatformType.MacOS:
					OptMacOS = isCmdArgs ? new MacOS(PlatformParam) : new MacOS();
					break;
				case PlatformType.WebGL:
					OptWebGL = isCmdArgs ? new WebGL(PlatformParam) : new WebGL();
					break;
				case PlatformType.HarmonyOS:
					OptHarmonyOS = isCmdArgs ? new HarmonyOS(PlatformParam) : new HarmonyOS();
					break;
				case PlatformType.Linux:
					OptLinux = isCmdArgs ? new Linux(PlatformParam) : new Linux();
					break;
				default:
					GameLog.LogError("[Option] platformType is invalid.");
					break;
			}
		}

		/// <summary>
		/// 字符串参数是否等于空。
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		private string StringArgIsEmpty(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return null;
			}
			if (s.Equals("-"))
			{
				return null;
			}
			return s;
		}

		/// <summary>
		/// 获取所有可写属性信息数组。
		/// </summary>
		/// <param name="type"></param>
		/// <returns></returns>
		private PropertyInfo[] GetTypeAllProperty(Type type)
		{
			if (type == null)
			{
				return null;
			}

			List<PropertyInfo> propertyList = new List<PropertyInfo>();
			PropertyInfo[] propertyInfos = type.GetProperties();
			foreach (PropertyInfo propertyInfo in propertyInfos)
			{
				if (propertyInfo.CanWrite)
				{
					propertyList.Add(propertyInfo);
				}
			}

			return propertyList.ToArray();
		}

		/// <summary>
		/// 克隆对象。
		/// </summary>
		/// <returns></returns>
		public BuildOption Clone()
		{
			return (BuildOption)MemberwiseClone();
		}

		/// <summary>
		/// 重写ToString函数。
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			PropertyInfo[] propertyInfos = GetTypeAllProperty(typeof(BuildOption));
			if (propertyInfos != null)
			{
				StringBuilder sb = new StringBuilder();
				foreach (PropertyInfo propertyInfo in propertyInfos)
				{
					if (propertyInfo == null)
						continue;
					IgnorePropertyAttribute ignoreProperty = (IgnorePropertyAttribute)propertyInfo.GetCustomAttribute(typeof(IgnorePropertyAttribute));
					if (ignoreProperty != null)
					{
						continue;
					}
					sb.AppendLine($"\t-{propertyInfo.Name}");
					DescriptionAttribute description =
							(DescriptionAttribute)propertyInfo.GetCustomAttribute(typeof(DescriptionAttribute));
					if (description != null)
					{
						sb.AppendLine($"\t\tParam type: {propertyInfo.PropertyType}, {description.Description}");
					}
					else
					{
						sb.AppendLine($"\t\tParam type: {propertyInfo.PropertyType}, {propertyInfo.Name}");
					}
				}
				return sb.ToString();
			}
			return "";
		}

		/// <summary>
		/// 创建参数对象。
		/// </summary>
		/// <param name="args"></param>
		/// <returns></returns>
		public static BuildOption Create(string[] args)
		{
			return new BuildOption(args);
		}

		/// <summary>
		/// 创建参数对象。
		/// </summary>
		/// <param name="rootPath"></param>
		/// <param name="buildType"></param>
		/// <param name="configureType"></param>
		/// <param name="platformType"></param>
		/// <param name="modeType"></param>
		/// <param name="sdkType"></param>
		/// <param name="isCLIMode"></param>
		/// <param name="isIsIncrementalBuild"></param>
		/// <returns></returns>
		public static BuildOption Create(string rootPath, BuildType buildType, ConfigureType configureType,
				PlatformType platformType, BuildModeType modeType = BuildModeType.Original, SDKType sdkType = SDKType.NO_SDK, bool isCLIMode = false, bool isIsIncrementalBuild = false)
		{
			return new BuildOption(rootPath, buildType, configureType, platformType, modeType, sdkType, isCLIMode, isIsIncrementalBuild);
		}
	}
}