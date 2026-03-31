// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLWeiChatCN.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLWeiChatCN 微信打包国内
// ========================================================================

using System;
using System.IO;
using System.Threading.Tasks;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if UNITY_WEBGL && UNITY_CHANNEL_WEICHAT
using WeChatWASM;
#endif

using Object = UnityEngine.Object;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGLWeiChatCN : AppBuilderWebGL
	{
		private string m_CompressPatchPath;
		private string m_CompressPatchConfigPath;
        
		public AppBuilderWebGLWeiChatCN(BuildOption option) : base(option)
		{
		}
		
		/// <summary>
		/// 获取导出路径。
		/// </summary>
		/// <returns></returns>
		public string GetDSTPath()
		{
			string dstPath = Utility.Path.GetStandardPath(Option.VersionInstallTempPath);
			if (dstPath.EndsWith('/'))
			{
				dstPath = dstPath.Substring(0, dstPath.Length - 1);
			}
			return dstPath;
		}

		/// <summary>
		/// 获取资源路径。
		/// </summary>
		/// <returns></returns>
		public string GetResPath()
		{
			return $"{GetDSTPath()}/webgl/StreamingAssets";
		}
		
		public string GetWebCDNUrl()
		{
			return string.Format("{0}{1}/{2}/version/app_{3}_{4}_patch_{5}/webgl/", 
					Option.ResURL, Option.ConfigureType, Option.PlatformType, Option.ChannelType,
					Option.PubConfig.AppVersion, Option.VerConfig.PatchVersion).ToLower();
		}

		public override void OnPreBuild()
		{
			base.OnPreBuild();
			
			PluginUtility.CopyWebGLWeiChatCN();
			
			EditorUtility.Symbols.AddDefineSymbol("CY_CN_SDK_MINI");
			PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, "_LOG;WXMINIGAME");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
			
#if UNITY_WEBGL && UNITY_CHANNEL_WEICHAT
			WXEditorScriptObject config = UnityUtil.GetEditorConf();
			config.ProjectConf.Appid = GetAppId(ChannelType.WebGLWeiChatCN);
			config.ProjectConf.CDN = GetWebCDNUrl();
			config.ProjectConf.DST = GetDSTPath();
			config.ProjectConf.projectName = Option.Config.ProductName;
			config.ProjectConf.compressDataPackage = Option.ConfigureType != ConfigureType.Development;
			config.CompileOptions.AutoProfile = Option.ConfigureType == ConfigureType.Development;
			config.CompileOptions.DevelopBuild = Option.ConfigureType != ConfigureType.Distribution;
			config.CompileOptions.enablePerfAnalysis = Option.ConfigureType != ConfigureType.Distribution;
			
			AssetDatabase.SaveAssetIfDirty(config);
			
			Debug.LogFormat("[Build] config.ProjectConf.Appid: {0}", config.ProjectConf.Appid);
			Debug.LogFormat("[Build] config.ProjectConf.CDN: {0}", config.ProjectConf.CDN);
			Debug.LogFormat("[Build] config.ProjectConf.DST: {0}", config.ProjectConf.DST);
			Debug.LogFormat("[Build] config.ProjectConf.projectName: {0}", config.ProjectConf.projectName);
			
			AssetDatabase.Refresh();
			
			Debug.LogFormat("[Build] Current platform symbols: {0}", GameFrameworkEditor.EditorUtility.Symbols.GetDefineSymbols());
#endif
		}

		public override AppBuilderResult OnBuild()
		{
#if UNITY_WEBGL && UNITY_CHANNEL_WEICHAT
			WXConvertCore.WXExportError status = WXConvertCore.DoExport();
			return new AppBuilderResult(status == WXConvertCore.WXExportError.SUCCEED);
#else
			throw new FrameworkException("[Build] appBuilder only build weiChat");
#endif
		}

		public override void OnPostBuild()
		{
			base.OnPostBuild();
			
			// 拷贝畅游SDK
			CopyChangYouSDK();
			// 上传小程序到后台
			UploadMiniGameConsole();
		}
		
		/// <summary>
		/// 拷贝畅游SDK模板文件。
		/// </summary>
		private void CopyChangYouSDK()
		{
			Debug.Log("[Build] copy changYou sdk start.");
			
#if UNITY_WEBGL && UNITY_CHANNEL_WEICHAT
			string srcGameSdkPath = string.Format("{0}/../../SDK/SDKMiniGame/WeiChat/CyCN/{1}/", Application.dataPath, "game-sdk");
			if (!Directory.Exists(srcGameSdkPath))
			{
				throw new FrameworkException("ChangyouSDK game sdk is invalid.");
			}

			WXEditorScriptObject config = UnityUtil.GetEditorConf();
			string dstGameSdkPath = string.Format("{0}/{1}/{2}", config.ProjectConf.DST, "minigame", "game-sdk");
			if (!Directory.Exists(dstGameSdkPath))
			{
				Directory.CreateDirectory(dstGameSdkPath);
			}

			EditorUtility.CopyFileOrDirectory(srcGameSdkPath, dstGameSdkPath, "*.js");

			Debug.LogFormat("[Build] copy changYou sdk srcGameSdkPath: {0}.", srcGameSdkPath);
			Debug.LogFormat("[Build] copy changYou sdk dstGameSdkPath: {0}.", dstGameSdkPath);
#endif
			
			Debug.Log("[Build] copy changYou sdk finish.");
		}
		
		/// <summary>
		/// 上传微信小程序。
		/// </summary>
		private void UploadMiniGameConsole()
		{
			if (Option.ConfigureType == ConfigureType.Development)
			{
				return;
			}
			Debug.Log("[Build] UploadMiniGameConsole start.");
			
			ChannelVO channelVO = Option.PubConfig.GetChannelByType(PlatformType.WebGL, ChannelType.WebGLWeiChatCN);
			if (channelVO == null)
			{
				Debug.LogError("[Build] not found Webgl weichat channel param.");
				return;
			}

			string appId = channelVO.GetWeiChatAppId();
			string privateKey = channelVO.GetWeiChatUploadPrivateKey();
			
			string miniGamePath = Utility.Path.GetStandardPath(string.Format("{0}{1}", Option.VersionInstallTempPath, "minigame"));
			string version = Option.PubConfig.GameVersion;
			string versionDesc = string.Format($"{Option.ConfigureType}-{Option.PlatformType}-{Option.ChannelTypeName}-{Option.PubConfig.GameVersion} (R{Option.SVNVersion}.P{Option.PubConfig.PatchVersion}) 未代码分包");
			string uploader = Option.Uploader;

			if (Option.IsStorePack)
			{
				versionDesc = string.Format("{0} TS-提审包", versionDesc);
			}
			else
			{
				versionDesc = string.Format("{0} TR-测试包", versionDesc);
			}
			
			Debug.LogFormat("[Build] upload private key: {0}", privateKey);
			Debug.LogFormat("[Build] upload minigame path: {0}", miniGamePath);
			Debug.LogFormat("[Build] upload version: {0}", version);
			Debug.LogFormat("[Build] upload versionDesc: {0}", versionDesc);
			Debug.LogFormat("[Build] upload uploader: {0}", uploader);

			// 加固代码
			if (channelVO.IsFortify)
			{
				string outputPath = Utility.Path.GetStandardPath(string.Format("{0}{1}", Option.VersionInstallTempPath, "output"));
				string idRsa = channelVO.GetWeiChatFortifyIdRSA();
				
				Debug.LogFormat("[Build] upload outputPath path: {0}", outputPath);
				Debug.LogFormat("[Build] upload idRsa path: {0}", idRsa);
				
				BuildUtility.FortifyMiniGameCode(miniGamePath, outputPath, idRsa);	
			}
			// 上传代码
			BuildUtility.UploadMiniGame(appId, privateKey, miniGamePath, version, versionDesc, uploader);
			
			Debug.Log("[Build] UploadMiniGameConsole finish.");
		}
	}
}
