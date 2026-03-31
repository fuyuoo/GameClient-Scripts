// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildUtility.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildUtility 构建工具类
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFramework.Kernel;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	/// <summary>
	/// 构建辅助类。
	/// </summary>
	public static class BuildUtility
	{
		/// <summary>
		/// 是否是有效资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static bool AssetIsValid(string assetPath)
		{
			if (assetPath.Contains("ResManifest.asset"))
			{
				return false;
			}
			string suffix = Path.GetExtension(assetPath).ToLower();
			if (suffix == ".dll" || suffix == ".cs" || suffix == ".meta" || suffix == ".js" || suffix == ".boo")
			{
				return false;
			}
			string stdPath = Utility.Path.GetStandardPath(assetPath);
			if (stdPath.Contains("/Gizmos/") || stdPath.Contains("/Editor/") || stdPath.Contains(".svn") || stdPath.Contains(".DS_Store"))
			{
				return false;
			}
			return true;
		}

		/// <summary>
		/// 资源是否需要剔除。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static bool IsAssetStrip(string assetPath)
		{
			AssetSettings assetSettings = FrameworkSettings.instance.GetConfig<AssetSettings>();
			if (assetSettings == null)
			{
				throw new Exception("FrameworkSetting AssetSettings is null, Please go to the framework settings to add the AssetSettings file ");
			}
			if (assetSettings.DontBuildAssets != null && assetSettings.DontBuildAssets.Contains(assetPath))
			{
				return true;
			}
			return false;
		}

		/// <summary>
		/// 资源是否是场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static bool AssetIsScene(string assetPath)
		{
			if (!assetPath.StartsWith("Assets/"))
			{
				return false;
			}

			return assetPath.EndsWith(".unity");
		}

		/// <summary>
		/// 资源是否是Shader。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static bool AssetIsShader(string assetPath)
		{
			return assetPath.EndsWith(".shader") || assetPath.EndsWith(".shadervariants");
		}

		/// <summary>
		/// 获取Res名称。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static string GetResName(string assetPath)
		{
			return Utility.Path.GetStandardPath(string.Format("{0}{1}", assetPath, GDef.BundleSuffix)).ToLower().Replace(BuildConst.ExportRootPath.ToLower(), string.Empty);
		}

		/// <summary>
		/// 获取依赖Bundle名称。
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		public static string GetDepBundleName(string name)
		{
			return Utility.Text.Format("deps/deps_{0}{1}", name, GDef.BundleSuffix).ToLower();
		}

		/// <summary>
		/// 获取依赖Shader的Bundle名称, 注意这个名字必须与变体文件目录及名称完全一致。
		/// </summary>
		/// <returns></returns>
		public static string GetDepShaderBundleName()
		{
			return Utility.Text.Format("{0}{1}", BuildConst.ShaderBundle, GDef.BundleSuffix).ToLower();
		}

		/// <summary>
		/// 拷贝游戏资源。
		/// </summary>
		/// <param name="srcPath"></param>
		/// <param name="dstPath"></param>
		public static void CopyResFileAndDirectory(string srcPath, string dstPath)
		{
			if (Directory.Exists(dstPath))
			{
				FileUtil.DeleteFileOrDirectory(dstPath);
			}
			EditorUtility.CopyFileOrDirectory(srcPath, dstPath, string.Format("*{0}", GDef.BundleSuffix));
			EditorUtility.CopyFileOrDirectory(srcPath, dstPath, "*.json");
		}

		/// <summary>
		/// 检查构建是否有效。
		/// </summary>
		/// <param name="option"></param>
		/// <param name="verConfig"></param>
		/// <returns></returns>
		public static string CheckedValid(BuildOption option, VerConfig verConfig)
		{
			if (option == null)
			{
				return "Option is null.";
			}
			if (option.BuildType == BuildType.Invalid)
			{
				return "BuildType is invalid.";
			}
			if (option.ConfigureType == ConfigureType.Invalid)
			{
				return "ConfigureType is invalid.";
			}
			if (option.PlatformType == PlatformType.Invalid)
			{
				return "PlatformType is invalid.";
			}

			if (option.ModeType == BuildModeType.Invalid)
			{
				return "ModeType is invalid.";
			}
			if (option.BuildType == BuildType.App)
			{
				if (option.ChannelType == ChannelType.Invalid)
				{
					return "ChannelType is invalid.";
				}
				if (option.ModeType == BuildModeType.Original)
				{
					if (option.PubConfig.PatchVersion > 0)
					{
						return string.Format("BuildApp ModeType=Original pubConfig patchVersion= {0} is invalid.", option.PubConfig.PatchVersion);
					}
				}

				if (option.ModeType == BuildModeType.Patch)
				{
					if (option.PubConfig.PatchVersion <= 0)
					{
						return string.Format("BuildApp ModeType=Patch pubConfig patchVersion= {0} is invalid.", option.PubConfig.PatchVersion);
					}

					if (option.PubConfig.PatchVersion != verConfig.PatchVersion)
					{
						return string.Format("BuildApp ModeType=Patch pubConfig patchVersion= {0}, verConfig patchVersion={1} is invalid.", option.PubConfig.PatchVersion, verConfig.PatchVersion);
					}

					if (option.PubConfig.MajorVersion < verConfig.MajorVersion || option.PubConfig.MinorVersion < verConfig.MinorVersion)
					{
						return string.Format("BuildApp ModeType=Patch pubConfig majorVersion= {0}, verConfig minorVersion={1} is invalid.", option.PubConfig.MinorVersion, verConfig.MinorVersion);
					}
				}
			}
			else if (option.BuildType == BuildType.Res)
			{
				if (option.ModeType == BuildModeType.Original)
				{
					if (option.PubConfig.PatchVersion != verConfig.PatchVersion)
					{
						return string.Format("BuildApp ModeType=Patch pubConfig patchVersion= {0}, verWConfig patchVersion={1} is invalid.", option.PubConfig.PatchVersion, verConfig.PatchVersion);
					}
				}
			}
			return string.Empty;
		}

		/// <summary>
		/// 获取命令行参数数组。
		/// </summary>
		/// <param name="args"></param>
		/// <returns></returns>
		public static string[] GetCommandLineArgs(string args)
		{
			List<string> tmp = new List<string>();
			if (String.IsNullOrEmpty(args))
			{
				return tmp.ToArray();
			}

			string[] lineArgs = args.Split(' ');
			foreach (string lineArg in lineArgs)
			{
				tmp.Add(lineArg.Trim());
			}

			return tmp.ToArray();
		}
		
		/// <summary>
		/// 压缩补丁包, 特表留意压缩的目录界面，相对比较负责。
		/// </summary>
		public static string CompressPatch(IBuilderBase builder)
		{
			string dstRootCompressDir = string.Format("{0}{1}/", builder.Option.VersionPatchRootPath, BuildConst.BuildWorkName);
			if (Directory.Exists(dstRootCompressDir))
			{
				Directory.Delete(dstRootCompressDir);
			}

			// 配置信息
			string patchRootPath = builder.Option.VersionPatchRootPath;
			string configureTypeName = builder.Option.ConfigureTypeName;
			string platformTypeName = builder.Option.PlatformTypeName;
			string channelTypeName = builder.Option.ChannelTypeName;
			int appVersion = builder.Option.PubConfig.AppVersion;

			// 拷贝补丁包
			int patchVersionTest = builder.Option.VerConfig.PatchVersion;
			string srcPatchDir = builder.Option.GetVersionPatchPath(patchVersionTest);
			string dstPatchDir = string.Format("{0}{1}/{2}/{3}/version/app_{4}_{5}_patch_{6}",
					patchRootPath, BuildConst.BuildWorkName, configureTypeName, platformTypeName, channelTypeName, appVersion, patchVersionTest);
			if (Directory.Exists(dstPatchDir))
			{
				Directory.Delete(dstPatchDir);
			}

			Directory.CreateDirectory(dstPatchDir);
			EditorUtility.CopyFileOrDirectory(srcPatchDir, dstPatchDir);
			
			// 覆盖版本文件
			string dstVersionPath = string.Format("{0}{1}/{2}/{3}/version/app_{4}_{5}_ver.json",
					patchRootPath, BuildConst.BuildWorkName, configureTypeName, platformTypeName, channelTypeName, appVersion);
			if (File.Exists(dstVersionPath))
			{
				FileUtil.DeleteFileOrDirectory(dstVersionPath);
			}
			VerConfigEditor.Save(dstVersionPath, builder.Option.VerConfigClone);

			// 压缩补丁包
			string srcCompressPath = string.Format("{0}{1}/", builder.Option.VersionPatchRootPath, BuildConst.BuildWorkName);
			string dstCompressPath = string.Format("{0}{1}", builder.Option.VersionPatchRootPath, GetZipFileName(builder,false));

			EditorUtility.Compress.Zip(srcCompressPath, dstCompressPath);
			FileUtil.DeleteFileOrDirectory(dstRootCompressDir);

			// 记录版本
			string platformLogFilePath = builder.Option.PlatformLogFilePath;
			WriteLogFile(platformLogFilePath, dstCompressPath, builder.Option.PubConfig.GameVersion, "auto_upload_cdn_config");

			return dstCompressPath;
		}

		/// <summary>
		/// 压缩补丁配置, 压缩包结构比较复杂，可以自定义，可自行优化。
		/// </summary>
		public static string CompressPatchConfig(IBuilderBase builder)
		{
			string dstRootCompressDir = string.Format("{0}{1}/", builder.Option.VersionPatchRootPath, BuildConst.BuildWorkName);
			if (Directory.Exists(dstRootCompressDir))
			{
				Directory.Delete(dstRootCompressDir);
			}

			// 修改发布配置文件
			string srcVersionPath = builder.Option.VersionConfigPath;
			string patchRootPath = builder.Option.VersionPatchRootPath;
			string configureTypeName = builder.Option.ConfigureTypeName;
			string platformTypeName = builder.Option.PlatformTypeName;
			string channelTypeName = builder.Option.ChannelTypeName;
			int appVersion = builder.Option.PubConfig.AppVersion;
			string dstVersionPath = string.Format("{0}{1}/{2}/{3}/version/app_{4}_{5}_ver.json",
					patchRootPath, BuildConst.BuildWorkName, configureTypeName, platformTypeName, channelTypeName, appVersion);

			string dstVersionDir = Path.GetDirectoryName(dstVersionPath);
			if (dstVersionDir != null)
			{
				if (Directory.Exists(dstVersionDir))
				{
					Directory.Delete(dstVersionDir);
				}
				Directory.CreateDirectory(dstVersionDir);
			}
			else
			{
				throw new FrameworkException("Patch compress version config path is invalid.");
			}

			EditorUtility.CopyFileOrDirectory(srcVersionPath, dstVersionPath);

			// 保存版本配置
			if (File.Exists(dstVersionPath))
			{
				FileUtil.DeleteFileOrDirectory(dstVersionPath);
			}
			VerConfigEditor.Save(dstVersionPath);

			// 压缩配置文件			
			string srcCompressPath = string.Format("{0}{1}/", patchRootPath, BuildConst.BuildWorkName);
			string dstCompressPath = string.Format("{0}{1}", patchRootPath, GetZipFileName(builder, true));
			EditorUtility.Compress.Zip(srcCompressPath, dstCompressPath);
			FileUtil.DeleteFileOrDirectory(dstRootCompressDir);
			
			string platformLogPath = builder.Option.PlatformLogFilePath;
			WriteLogFile(platformLogPath, dstCompressPath, builder.Option.PubConfig.GameVersion, "auto_upload_cdn_config");

			return dstCompressPath;
		}

		/// <summary>
		/// 写简单日志文件。
		/// </summary>
		/// <param name="logFilePath"></param>
		/// <param name="filePath"></param>
		/// <param name="version"></param>
		/// <param name="ex"></param>
		private static void WriteLogFile(string logFilePath, string filePath, string version, string ex)
		{
			if (File.Exists(logFilePath))
			{
				FileUtil.DeleteFileOrDirectory(logFilePath);
			}

			StringBuilder sb = new StringBuilder();
			sb.AppendLine(ex);
			sb.AppendLine(filePath);
			sb.AppendLine(version);
			File.WriteAllText(logFilePath, sb.ToString(), GameFrameworkEditor.EditorUtility.UTF8WithoutBom);
		}

		/// <summary>
		/// 获取压缩包名称。
		/// </summary>
		/// <param name="isConfig"></param>
		/// <param name="builder"></param>
		/// <returns></returns>
		private static string GetZipFileName(IBuilderBase builder, bool isConfig)
		{
			string isConfigFlag = isConfig ? "_config" : "";
			return string.Format("app_{0}_{1}_patch_{2}_{3}_{4}_r{5}_{6}{7}.zip", builder.Option.ChannelTypeName, builder.Option.PubConfig.AppVersion,
					builder.Option.VerConfig.PatchVersion, builder.Option.ConfigureTypeName, builder.Option.PlatformTypeName,
					builder.Option.SVNVersion, builder.Option.CurrentTimeYYYYMMDD, isConfigFlag);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="miniGamePath"></param>
		/// <param name="outputPath"></param>
		/// <param name="idRsa"></param>
		public static void FortifyMiniGameCode(string miniGamePath, string outputPath, string idRsa)
		{
			Debug.Log("[Build] FortifyMiniGameCode start.");

			if (string.IsNullOrEmpty(miniGamePath) || string.IsNullOrEmpty(outputPath) || string.IsNullOrEmpty(idRsa))
			{
				Debug.Log("[Build] FortifyMiniGameCode error, Fortify param invalid.");
				return;
			}
			
			bool isSuccess = false;
			try
			{
				UnityEditor.EditorUtility.DisplayProgressBar("Fortify miniGame Code", "Running Script...", 0.5f);
				string shellPath = Utility.Path.GetStandardPath($"{Application.dataPath}/../../../tools/MiniBuild/run_fortify.bat");
				isSuccess = EditorUtility.Shell.RunCmdScript(shellPath, new[] { miniGamePath, outputPath, idRsa });
				UnityEditor.EditorUtility.DisplayProgressBar("Fortify miniGame Code", "Finalizing...", 0.9f);
			}
			catch (Exception e)
			{
				Debug.LogErrorFormat("[Build] FortifyMiniGameCode error: {0}", e.Message);
				Debug.LogErrorFormat("[Build] FortifyMiniGameCode error: {0}", e.StackTrace);
			}
			finally
			{
				UnityEditor.EditorUtility.ClearProgressBar();
			}

			if (isSuccess)
			{
				Debug.Log("[Build] FortifyMiniGameCode success.");
			}
			else
			{
				throw new FrameworkException("[Build] FortifyMiniGameCode failure, Please check fortify script.");
			}
		}
		
		/// <summary>
		/// 上传文件到微信后台。
		/// </summary>
		/// <param name="appId"></param>
		/// <param name="privateKey"></param>
		/// <param name="miniGamePath"></param>
		/// <param name="version"></param>
		/// <param name="versionDesc"></param>
		/// <param name="uploader"></param>
		public static void UploadMiniGame(string appId, string privateKey, string miniGamePath, string version, string versionDesc, string uploader = "1")
		{
			Debug.Log("[Build] UploadMiniGame start.");

			if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(privateKey) || 
			    string.IsNullOrEmpty(miniGamePath) || string.IsNullOrEmpty(version) || string.IsNullOrEmpty(versionDesc))
			{
				Debug.Log("[Build] UploadMiniGame error, upload param invalid.");
				return;
			}
			
			bool isSuccess = false;
			try
			{
				UnityEditor.EditorUtility.DisplayProgressBar("Exporting Upload miniGame", "Running Script...", 0.5f);
				string shellPath = Utility.Path.GetStandardPath($"{Application.dataPath}/../../../tools/MiniBuild/run_upload.bat");
				isSuccess = EditorUtility.Shell.RunCmdScript(shellPath, new[] { appId, privateKey, miniGamePath, version, versionDesc, uploader });
				UnityEditor.EditorUtility.DisplayProgressBar("Exporting Upload miniGame", "Finalizing...", 0.9f);
			}
			catch (Exception e)
			{
				Debug.LogErrorFormat("[Build] UploadMiniGame error: {0}", e.Message);
				Debug.LogErrorFormat("[Build] UploadMiniGame error: {0}", e.StackTrace);
			}
			finally
			{
				UnityEditor.EditorUtility.ClearProgressBar();
			}

			if (isSuccess)
			{
				Debug.Log("[Build] UploadMiniGame success.");
			}
			else
			{
				throw new FrameworkException("[Build] UploadMiniGame failure, Please check upload script.");
			}
		}
		
		/// <summary>
		/// 上传文件到cdn。
		/// </summary>
		/// <param name="server">127.0.0.0:2121</param>
		/// <param name="username"></param>
		/// <param name="password">密码有@!特殊字符需要转码</param>
		/// <param name="srcFilePath"></param>
		/// <param name="dstFileDir">默认是跟目录/</param>
		public static void UploadFileCDN(string server, string username, string password, string srcFilePath, string dstFileDir = "/")
		{
			Debug.Log("[Build] UploadFileCDN start.");
			
			if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(username) || 
			    string.IsNullOrEmpty(password) || string.IsNullOrEmpty(srcFilePath) || string.IsNullOrEmpty(dstFileDir))
			{
				Debug.Log("[Build] UploadFileCDN error, upload param invalid.");
				return;
			}
			
			bool isSuccess = false;
			try
			{
				UnityEditor.EditorUtility.DisplayProgressBar("Exporting UploadFileCDN", "Running Script...", 0.5f);
				string shellPath = Utility.Path.GetStandardPath($"{Application.dataPath}/../../../tools/FTP/ftp_upload_winscp.bat");
				isSuccess = GameFrameworkEditor.EditorUtility.Shell.RunCmdScript(shellPath, new[] { server, username, password, srcFilePath, dstFileDir });
				UnityEditor.EditorUtility.DisplayProgressBar("Exporting UploadFileCDN", "Finalizing...", 0.9f);
			}
			catch (Exception e)
			{
				Debug.LogErrorFormat("[Build] UploadFileCDN error: {0}", e.Message);
				Debug.LogErrorFormat("[Build] UploadFileCDN error: {0}", e.StackTrace);
			}
			finally
			{
				UnityEditor.EditorUtility.ClearProgressBar();
			}
			
			if (isSuccess)
			{
				Debug.Log("[Build] UploadFileCDN success.");
			}
			else
			{
				throw new FrameworkException("[Build] UploadFileCDN failure, Please check upload script.");
			}
		}
		
		/// <summary>
		/// 更新应用信息。
		/// </summary>
		/// <param name="option"></param>
		public static void UpdateAppConfig(BuildOption option)
		{
			option.AppConfig.IsDebug = option.IsDebug;
			option.AppConfig.IsOpenGM = option.IsOpenGM;
			option.AppConfig.IsLogger = option.IsLogger;
			option.AppConfig.SDKType = option.SDKType.ToString();
            
			option.AppConfig.ResModeType = option.PubConfig.ResModeType;
			option.AppConfig.PlatformType = option.PlatformType.ToString();
			option.AppConfig.ConfigureType = option.ConfigureType.ToString();
			option.AppConfig.DefaultServer = option.PubConfig.DefaultServer;
			if (!string.IsNullOrEmpty(option.DefaultServer))
			{
				option.AppConfig.DefaultServer = option.DefaultServer;
			}
			option.AppConfig.ChannelType = option.ChannelType.ToString();
			option.AppConfig.ResURL = option.ResURL;
			option.AppConfig.BuildTime = option.Time;
			option.AppConfig.Zone = "CN";
			option.AppConfig.SVNVersion = option.SVNVersion;
			option.AppConfig.IsEncrypted = option.IsEncrypted;
            
			Debug.LogFormat("[Build] app app config: {0}", option.AppConfig.ToString());
            
			AppConfigEditor.Save();
		}

		/// <summary>
		/// 更新版本配置文件。
		/// </summary>
		public static void UpdateVerConfig(BuildOption option, bool isUpdatePatchVersion = true)
		{
			option.VerConfig.MajorVersion = option.PubConfig.MajorVersion;
			option.VerConfig.AppVersion = option.PubConfig.AppVersion;
			option.VerConfig.MinorVersion = option.PubConfig.MinorVersion;

			if (isUpdatePatchVersion)
			{
				option.VerConfig.PatchVersion = (option.BuildType == BuildType.App || option.ModeType == BuildModeType.Original) ?
						option.PubConfig.PatchVersion : option.VerConfig.PatchVersion + 1;	
			}
			
			VerConfigEditor.Save(option.VersionConfigPath, option.VerConfig);
		}
		
		/// <summary>
		/// 解析资源信息。
		/// </summary>
		/// <param name="packagePath"></param>
		/// <param name="bundleInfos"></param>
		/// <exception cref="FrameworkException"></exception>
		public static void ParseResInfos(string packagePath, Dictionary<string, BuilderBundleInfo> bundleInfos)
		{
			if (bundleInfos == null)
			{
				throw new FrameworkException("[Res] Bundle dict is invalid.");
			}

			string[] files = Directory.GetFiles(packagePath, $"*{GDef.BundleSuffix}", SearchOption.AllDirectories);
			foreach (string file in files)
			{
				string filePath = Utility.Path.GetStandardPath(Path.GetFullPath(file));

				FileInfo fileInfo = new FileInfo(filePath);
				string md5 = VerifierMd5Utility.GetFileMD5(filePath).ToLower();
				long length = fileInfo.Length;
				string fileWithoutName = Utility.Path.GetStandardPath(filePath.Substring(packagePath.Length));
				string path = fileWithoutName.Substring(0, fileWithoutName.Length - GDef.BundleSuffix.Length);

				BuilderBundleInfo bundleInfo = new BuilderBundleInfo()
				{
						Md5 = md5,
						Length = length,
						Path = path,
						FullPath = filePath
				};

				bundleInfos.Add(path, bundleInfo);
			}
		}
	}
}