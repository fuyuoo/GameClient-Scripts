// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBuilderPatch.cs
// Time:        2023-04-24 16:07:22
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResBuilderPatch
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	/// <summary>
	/// 构建补丁包。
	/// </summary>
	public class ResBuilderPatch : ResBuilderGeneral
	{
		public ResBuilderPatch(ResBuilder builder) : base(builder)
		{
		}

		public override bool OnPreBuild()
		{
			return base.OnPreBuild();
		}

		protected override bool OnAssetBuild()
		{
			return true;
		}

		public override bool OnPostBuild()
		{
			if (Option.PlatformType == PlatformType.Invalid)
			{
				Debug.LogError("Current Platform is invalid.");
				return false;
			}
			
			if (Option.PlatformType == PlatformType.WebGL)
			{
				GenVersionPatchForWebGL();
			}
			else
			{
				GenVersionPatch();
			}
			
			return base.OnPostBuild();
		}

		/// <summary>
		/// 制作WebGL补丁包。
		/// </summary>
		private void GenVersionPatchForWebGL()
		{
			string patchOriginalPath = Option.GetVersionPatchPath(0);
			string patchCurrentPath = Option.GetVersionPatchPath(Option.VerConfig.PatchVersion);
			if (Directory.Exists(patchCurrentPath))
			{
				FileUtil.DeleteFileOrDirectory(patchCurrentPath);
			}
			BuildUtility.CopyResFileAndDirectory(patchOriginalPath, patchCurrentPath);

			// 制作patch包
			string srcPatchDir = Option.GetPackagePath(Option.VerConfig.PatchVersion);
			string dstPatchDir = Option.GetVersionPatchWebGLPath(Option.VerConfig.PatchVersion);
			if (Directory.Exists(dstPatchDir))
			{
				FileUtil.DeleteFileOrDirectory(dstPatchDir);
			}
			BuildUtility.CopyResFileAndDirectory(srcPatchDir, dstPatchDir);

			string patchPath = BuildUtility.CompressPatch(Builder);
			// UpdatePatchCDN(patchPath); // todo 暂时不上传CDN
			BuildUtility.CompressPatchConfig(Builder);
		}
		
		/// <summary>
		/// 制作平台补丁包。
		/// </summary>
		private void GenVersionPatch()
		{ 
			// 制作patch包
			string srcPatchDir = Option.GetPackagePath(Option.VerConfig.PatchVersion);
			string dstPatchDir = Option.GetVersionPatchPath(Option.VerConfig.PatchVersion);
			if (Directory.Exists(dstPatchDir))
			{
				FileUtil.DeleteFileOrDirectory(dstPatchDir);
			}
			BuildUtility.CopyResFileAndDirectory(srcPatchDir, dstPatchDir);

			string patchPath = BuildUtility.CompressPatch(Builder);
			// UpdatePatchCDN(patchPath);// todo 暂时不上传CDN
			BuildUtility.CompressPatchConfig(Builder);
		}

		/// <summary>
		/// 上传补丁包到CDN。
		/// </summary>
		/// <param name="patchPath"></param>
		private void UpdatePatchCDN(string patchPath)
		{
			GlobalSettings globalConfig = FrameworkSettings.instance.GetConfig<GlobalSettings>();
			if (globalConfig == null)
			{
				throw new Exception("FrameworkSetting GlobalSettings is null, Please go to the framework settings to add the GlobalSettings file ");
			}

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
			Debug.LogFormat("[Build] upload cdn name : {0}", username);
			Debug.LogFormat("[Build] upload cdn file path: {0}", patchPath);
			
			BuildUtility.UploadFileCDN(server, username, password, patchPath);
		}
	}
}