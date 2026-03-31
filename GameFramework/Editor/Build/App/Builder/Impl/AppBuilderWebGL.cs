// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGL.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGL WebGL平台构建类
// ========================================================================

using System;
using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGL : IAppBuilderPlatform
	{
		protected readonly BuildOption m_Option;
		public BuildOption Option => m_Option;
		
		private string m_CompressPatchPath;
		private string m_CompressPatchConfigPath;

		public AppBuilderWebGL()
		{
		}
		
		public AppBuilderWebGL(BuildOption option)
		{
			m_Option = option;
		}
		
		public virtual void OnPreBuild()
		{
			// 优化下IL2cpp执行速度
			PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
			EditorUtility.Symbols.AddDefineSymbol("_LOG");
		}

		public virtual AppBuilderResult OnBuild()
		{
			BuildPlayerOptions playerOptions = new BuildPlayerOptions();
			playerOptions.locationPathName = Option.VersionInstallTempPath;
			playerOptions.scenes = EditorUtility.GetEnabledScenes();
			playerOptions.target = BuildTarget.WebGL;
			playerOptions.options = BuildOptions.None;
			
			BuildReport report = BuildPipeline.BuildPlayer(playerOptions);
			bool isSuccess = report.summary.result == BuildResult.Succeeded;
			return new AppBuilderResult(isSuccess, null, report);
		}

		public virtual void OnPostBuild()
		{
			if (!Directory.Exists(Option.VersionInstallTempPath))
			{
				Debug.LogError("Build app dir temp is null.");
				return;
			}
			
			// 创建小程序版本包
			CreateMiniGameVersion();
			// 上传小程序版本包CDN
			// UploadMiniGameCDN();
			// 创建最新版本版本包
			CreateMiniGameLastVersion();
		}
		
		private void CreateMiniGameVersion()
		{
			Debug.Log($"[Build] CreateMiniGameVersion, ConfigureType:{Option.ConfigureType}, PlatformType:{Option.PlatformType}, ChannelType:{Option.ChannelType}");

			if (!Directory.Exists(Option.VersionInstallTempPath))
			{
				throw new Exception("[Build] not found version install tmp file.");
			}
			if (Directory.Exists(Option.VersionPatchInstallPath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionPatchInstallPath);
			}
			EditorUtility.CopyFileOrDirectory(Option.VersionInstallTempPath, Option.VersionPatchInstallPath);
			
			// 压缩版本包
			m_CompressPatchPath = BuildUtility.CompressPatch(this);
			m_CompressPatchConfigPath = BuildUtility.CompressPatchConfig(this);
			
			Debug.Log("[Build] CreateMiniGameVersion finish.");
		}
		
		/// <summary>
		/// 部署CDN，根据版本上传, 目前开发版本暂时不上传正式cdn。
		/// </summary>
		private void UploadMiniGameCDN()
		{
			if (Option.IsDevelopment())
			{
				return;
			}

			Debug.Log("[Build] UploadMiniGameCDN start.");
			
			GlobalSettings globalConfig = FrameworkSettings.instance.GetConfig<GlobalSettings>();

			string server = globalConfig.DevCDNFTP.FTPServer;
			string username = globalConfig.DevCDNFTP.FTPServerUsername;
			string password = globalConfig.DevCDNFTP.FTPServerPassword;
			if (Option.ConfigureType == ConfigureType.Distribution)
			{
				server = globalConfig.DisCDNFTP.FTPServer;
				username = globalConfig.DisCDNFTP.FTPServerUsername;
				password = globalConfig.DisCDNFTP.FTPServerPassword;
			}
			
			Debug.LogFormat("[Build] upload cdn server: {0}", server);
			Debug.LogFormat("[Build] upload cdn name: {0}", username);
			Debug.LogFormat("[Build] upload cdn file path: {0}", m_CompressPatchPath);
			
			if (File.Exists(m_CompressPatchPath))
			{
				BuildUtility.UploadFileCDN(server, username, password, m_CompressPatchPath);
			}
			else
			{
				Debug.LogErrorFormat("[Build] not found patch compress file, {0}", m_CompressPatchPath);
				Debug.LogErrorFormat("[Build] not found patch config compress file, {0}", m_CompressPatchConfigPath);
			}
			
			Debug.Log("[Build] UploadMiniGameCDN finish.");
		}

		/// <summary>
		/// 制作信息版本包。
		/// </summary>
		private void CreateMiniGameLastVersion()
		{
			Debug.Log("[Build] MiniGameFileBack start.");
			
			// 拷贝到版本目录
			if (Directory.Exists(Option.VersionInstallLastPath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallLastPath);
			}
			EditorUtility.CopyFileOrDirectory(Option.VersionInstallTempPath, Option.VersionInstallLastPath);
			
			// 压缩文件
			if (File.Exists(Option.VersionInstallFileTempZipPath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallFileTempZipPath);
			}
			bool isSuccess = EditorUtility.Compress.Zip(Option.VersionInstallTempPath, Option.VersionInstallFileTempZipPath);
			if (isSuccess)
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallTempPath);
			}

			// 拷贝到最新目录
			if (File.Exists(Option.VersionInstallLastFilePath))
			{
				FileUtil.DeleteFileOrDirectory(Option.VersionInstallLastFilePath);
			}
			EditorUtility.CopyFileOrDirectory(Option.VersionInstallFileTempZipPath, Option.VersionInstallLastFilePath);
			
			Debug.Log("[Build] MiniGameFileBack finish.");
		}
		
		/// <summary>
		/// 获取小程序Id。
		/// </summary>
		/// <returns></returns>
		protected string GetAppId(ChannelType channelType)
		{
			ChannelVO channelVo = Option.PubConfig.GetChannelByType(PlatformType.WebGL, channelType);
			if (channelVo != null)
			{
				return channelVo.GetWeiChatAppId();
			}
			else
			{
				throw new FrameworkException($"{Option.ConfigureType}-{Option.PlatformType}-{Option.ChannelType} Not found appId param.");
			}
		}
	}
}
