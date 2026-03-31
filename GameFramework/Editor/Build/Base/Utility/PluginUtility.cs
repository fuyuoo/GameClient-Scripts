// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PluginUtility.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PluginUtility 插件工具类
// ========================================================================

using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GameFrameworkEditor;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;
using GameEditor;
using UnityEditor.Build;
using EditorUtility = GameFrameworkEditor.EditorUtility;

namespace GameFrameworkEditor
{
	public static class PluginUtility
	{
		/// <summary>
		/// 删除目录。
		/// </summary>
		/// <param name="targetDir"></param>
		public static void DeleteDirectory(string targetDir)
		{
			string[] files = Directory.GetFiles(targetDir);
			string[] dirs = Directory.GetDirectories(targetDir);

			foreach (string file in files)
			{
				File.SetAttributes(file, FileAttributes.Normal);
				File.Delete(file);
			}

			foreach (string dir in dirs)
			{
				DeleteDirectory(dir);
			}
			// Directory.Delete(target_dir, false);
		}

		/// <summary>
		/// 清理所有旧sdk文件。
		/// </summary>
		public static void ClearAllSDKFile()
		{
			// 这个方法会删除Plugins下的jar包 有的jar包是要在国内版本用的 先注释掉
			ClearScriptsCYHW();
			ClearFirebaseCrashlytics();

			ClearAndroidCYCN();
			ClearAndroidCYHW();

			ClearIosCYCN();
			ClearIosCYHW();

			ClearWebGLDouYinCN();
			ClearWebGLDouYinHW();

			ClearWebGLWeiChatCN();
			ClearWebGLWeiChatHW();
			
			ClearWebGLFacebookHW();

			ClearSDKInterface();
			
			ClearAllSDKSymbol();
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 添加sdk符号。
		/// </summary>
		/// <param name="sdkSymbolFlag"></param>
		public static void AddTargetSDKSymbol(string sdkSymbolFlag)
		{
			ClearAllSDKSymbol();
			EditorUtility.Symbols.AddDefineSymbol(sdkSymbolFlag);
		}
		
		/// <summary>
		/// 移除所有sdk符号。
		/// </summary>
		public static void ClearAllSDKSymbol()
		{ 
			EditorUtility.Symbols.RemoveDefineSymbol("CY_NO_SDK");
			EditorUtility.Symbols.RemoveDefineSymbol("CY_CN_SDK");
			EditorUtility.Symbols.RemoveDefineSymbol("CY_HW_SDK");
			EditorUtility.Symbols.RemoveDefineSymbol("CY_CN_SDK_MINI");
			EditorUtility.Symbols.RemoveDefineSymbol("CY_HW_SDK_MINI");
		}
		
		/// <summary>
		/// 拷贝国内sdk接口层。
		/// </summary>
		public static void CopySDKCNInterface()
		{
#if UNITY_WEBGL
				CopyMiniGameSDKCNInterface();
#else
				CopyAppSDKCNInterface();
#endif
		}

		/// <summary>
		/// 拷贝国内sdk接口层。
		/// </summary>
		public static void CopySDKHWInterface()
		{
#if UNITY_WEBGL
			CopyMiniGameSDKHWInterface();
#else
			CopyAppSDKHWInterface();
#endif
		}

		/// <summary>
		/// 拷贝应用sdk接口层。
		/// </summary>
		public static void CopyAppSDKCNInterface()
		{
			ClearAllSDKFile();
			
			string srcDir = Application.dataPath + "/../../SDK/SDKClient_Interface/CyCN/";
			string dstDir = Application.dataPath + "/Scripts/GameFramework/Runtime/SDK/Base/SDKInterface/";
			CopyPathFileRecursive(srcDir, dstDir);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝应用sdk接口层。
		/// </summary>
		public static void CopyAppSDKHWInterface()
		{
			ClearAllSDKFile();
			
			string srcDir = Application.dataPath + "/../../SDK/SDKClient_Interface/CyForeign/";
			string dstDir = Application.dataPath + "/Scripts/GameFramework/Runtime/SDK/Base/SDKInterface/";
			CopyPathFileRecursive(srcDir, dstDir);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝小游戏sdk接口层。
		/// </summary>
		public static void CopyMiniGameSDKCNInterface()
		{
			ClearAllSDKFile();
			
			string srcDir = Application.dataPath + "/../../SDK/SDKMiniGame_Interface/CyCN/";
			string dstDir = Application.dataPath + "/Scripts/GameFramework/Runtime/SDK/Base/SDKInterface/";
			CopyPathFileRecursive(srcDir, dstDir);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝小游戏sdk接口层。
		/// </summary>
		public static void CopyMiniGameSDKHWInterface()
		{
			ClearAllSDKFile();
			
			string srcDir = Application.dataPath + "/../../SDK/SDKMiniGame_Interface/CyForeign/";
			string dstDir = Application.dataPath + "/Scripts/GameFramework/Runtime/SDK/Base/SDKInterface/";
			CopyPathFileRecursive(srcDir, dstDir);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 拷贝ios国内sdk。
		/// </summary>
		public static void CopyIosCYCN()
		{
			ClearAllSDKFile();
			CopySDKCNInterface();

			// 增加国内sdk资源目录
			string originDir = Application.dataPath + "/../../SDK/SDKClient/IOS/CYCN/";
			string targetResDir = Application.dataPath + "/CYMGSDKIOS-V1/";

			if (Directory.Exists(targetResDir))
			{
				DeleteDirectory(targetResDir);
			}
			Debug.Log("打包国内ios  CYSDK目录不存在  开始拷贝文件");
			CopyPathFileRecursive(originDir + "CYMGSDKIOS-V1", targetResDir);
			
			string pluginsSDKDir = Application.dataPath + "/Plugins/IOS/Src";
			string chanelSDKDir = string.Format("{0}/../../SDK/SDKClient/IOS/NoSDK/Src", Application.dataPath);
			CopyPathFileRecursive(chanelSDKDir, pluginsSDKDir);

			Debug.Log("CopyIosCYCN exe end.");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 拷贝ios海外sdk。
		/// </summary>
		public static void CopyIosCYHW()
		{
			ClearAllSDKFile();
			CopySDKHWInterface();

			// 增加海外sdk资源目录
			string originDir = Application.dataPath + "/../../SDK/SDKClient/IOS/CyForeign/";
			string targetResDir = Application.dataPath + "/CYSDK/";
			string targetDependDir = Application.dataPath + "/ExternalDependencyManager";
			if (Directory.Exists(targetResDir))
			{
				DeleteDirectory(targetResDir);
			}
			Debug.Log("打包海外ios  CYSDK目录不存在  开始拷贝文件");
			CopyPathFileRecursive(originDir + "Build", targetResDir + "Build");
			if (Directory.Exists(targetDependDir))
			{
				DeleteDirectory(targetDependDir);
			}
			Debug.Log("打包海外ios  ExternalDependencyManager目录不存在  开始拷贝文件");
			CopyPathFileRecursive(originDir + "ExternalDependencyManager", targetDependDir);

			Debug.Log("CopyIosCYHW exe end.");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 拷贝android国内sdk。
		/// </summary>
		public static void CopyAndroidCYHW()
		{
			CopySDKHWInterface();
			
			//设置海外android打包所需资源以及sdk资源(androidmanifest、jar、aar等等)
			string originDir = Application.dataPath + "/../../SDK/SDKClient/Android/CyForeign/";
			string targetDir = Application.dataPath + "/Plugins/Android/";

			CopyPathFileRecursive(originDir + "files", targetDir);
			CopyPathFileRecursive(originDir + "libs", targetDir + "libs");
			CopyPathFileRecursive(originDir + "CrashSight", targetDir + "CrashSight");
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 拷贝android国内sdk。
		/// </summary>
		public static void CopyAndroidCYCN()
		{
			CopySDKCNInterface();
			
			string originDir = Application.dataPath + "/../../SDK/SDKClient/Android/CyCN/";
			string targetDir = Application.dataPath + "/Plugins/Android/";

			CopyPathFileRecursive(originDir + "files", targetDir);
			CopyPathFileRecursive(originDir + "libs", targetDir + "libs");
			//CopyPathFileRecursive(originDir + "assets", targetDir + "assets");
			CopyPathFileRecursive(originDir + "Jpush", targetDir + "Jpush");
			CopyPathFileRecursive(originDir + "CrashSight", targetDir + "CrashSight");
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
        
		/// <summary>
		/// 拷贝android的nosdk。
		/// </summary>
		public static void CopyAndroidNoSDK()
		{
			ClearAllSDKFile();
			
			string originDir = Application.dataPath + "/../../SDK/SDKClient/Android/NOSDK/";
			string targetDir = Application.dataPath + "/Plugins/Android/";

			CopyPathFileRecursive(originDir + "libs", targetDir + "libs");
			CopyPathFileRecursive(originDir + "Jpush", targetDir + "Jpush");
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝鸿蒙无sdk。
		/// </summary>
		public static void CopyHarmonyOSNoSDK()
		{ 
			ClearAllSDKFile();
			// TODO
		}

		/// <summary>
		/// 拷贝android无sdk。
		/// </summary>
		public static void CopyiOSNoSDK()
		{
			ClearAllSDKFile();
			
			CopyIosCYHW();// todo 这里之前逻辑这样，待删除
			string pluginsSDKDir = Application.dataPath + "/Plugins/IOS/Src";
			string chanelSDKDir = string.Format("{0}/../../SDK/SDKClient/IOS/NoSDK/Src", Application.dataPath);
			CopyPathFileRecursive(chanelSDKDir, pluginsSDKDir);
		}

		/// <summary>
		/// 拷贝linux无sdk。
		/// </summary>
		public static void CopyLinuxNoSDK()
		{
			ClearAllSDKFile();
		}

		/// <summary>
		/// 拷贝macos无sdk。
		/// </summary>
		public static void CopyMacOSNoSDK()
		{
			ClearAllSDKFile();
		}

		/// <summary>
		/// 拷贝webgl无sdk。
		/// </summary>
		public static void CopyWebGLNoSDK()
		{
			ClearAllSDKFile();
		}
		
		/// <summary>
		/// 拷贝window无sdk。
		/// </summary>
		public static void CopyWindowNoSDK()
		{
			ClearAllSDKFile();
		}

		/// <summary>
		/// 拷贝抖音sdk国内。
		/// </summary>
		public static void CopyWebGLDouYinCN()
		{
			ClearAllSDKFile();
			CopySDKCNInterface();

			string srcDir = Application.dataPath + "/../../SDK/SDKMiniGame/DouYin/CyCN";
			string dstDir = Application.dataPath + "/";
			CopyPathFileRecursive(srcDir, dstDir);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝抖音sdk海外。
		/// </summary>
		public static void CopyWebGLDouYinHW()
		{
			ClearAllSDKFile();
			CopySDKHWInterface();
			
			Debug.LogWarning("TODO CopyWebGLDouYinHW no sdk");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝FBsdk海外。
		/// </summary>
		public static void CopyWebGLFacebookHW()
		{
			ClearAllSDKFile();
			CopySDKHWInterface();

			string srcDir = Application.dataPath + "/../../SDK/SDKMiniGame/Facebook/CyForeign/";
			string dstDir = Application.dataPath + "/";
			
			CopyPathFileRecursive(srcDir + "Plugins", dstDir + "Plugins");
			CopyPathFileRecursive(srcDir + "SDK", dstDir + "SDK");
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝抖音sdk国内。
		/// </summary>
		public static void CopyWebGLWeiChatCN()
		{
			ClearAllSDKFile();
			CopySDKCNInterface();

			string srcDir = Application.dataPath + "/../../SDK/SDKMiniGame/WeiChat/CyCN";
			string dstDir = Application.dataPath + "/";
			CopyPathFileRecursive(srcDir, dstDir);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 拷贝抖音sdk国内。
		/// </summary>
		public static void CopyWebGLWeiChatHW()
		{
			ClearAllSDKFile();
			CopySDKHWInterface();
			
			Debug.LogError("暂时未实现海外微信的小游戏sdk对接");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理cyhw资源文件 ios端。
		/// </summary>
		private static void ClearIosCYHW()
		{
			string srcLibDir = Application.dataPath + "/Plugins/IOS/Src";
			string sdkLibDir = Application.dataPath + "/Plugins/IOS/SDK";
			string firebaseLibDir = Application.dataPath + "/Plugins/IOS/CrashSight";
			DeleteFolder(srcLibDir);
			DeleteFolder(sdkLibDir);
			DeleteFolder(firebaseLibDir);
			
			if (Directory.Exists(Application.dataPath + "/CYSDK"))
			{
				Debug.Log("删除国内sdk资源目录 CYMGSDKIOS-V1目录存在  删除目录");
				DeleteFolder(Application.dataPath + "/CYSDK");
			}
			if (Directory.Exists(Application.dataPath + "/CYMGSDKIOS-V1"))
			{
				Debug.Log("删除国内sdk资源目录 CYMGSDKIOS-V1目录存在  删除目录");
				DeleteFolder(Application.dataPath + "/CYMGSDKIOS-V1");
			}
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理CYCN IOS资源文件。
		/// </summary>
		private static void ClearIosCYCN()
		{
			if (Directory.Exists(Application.dataPath + "/CYSDK"))
			{
				Debug.Log("删除国内sdk资源目录 CYMGSDKIOS-V1目录存在  删除目录");
				DeleteFolder(Application.dataPath + "/CYSDK");
			}
			if (Directory.Exists(Application.dataPath + "/CYMGSDKIOS-V1"))
			{
				Debug.Log("删除国内sdk资源目录 CYMGSDKIOS-V1目录存在  删除目录");
				DeleteFolder(Application.dataPath + "/CYMGSDKIOS-V1");
			}
			if (Directory.Exists(Application.dataPath + "/ExternalDependencyManager"))
			{
				Debug.Log("删除海外sdk资源目录 ExternalDependencyManager目录存在  删除目录");
				DeleteFolder(Application.dataPath + "/ExternalDependencyManager");
			}
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理sdk.
		/// </summary>
		private static void ClearWebGLDouYinCN()
		{
			string pluginPath = Application.dataPath + "/Plugins/ByteGame";
			DeleteFolder(pluginPath);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理sdk.
		/// </summary>
		private static void ClearWebGLDouYinHW()
		{
			Debug.LogWarning("TODO ClearWebGLDouYinHW sdk.");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理sdk.
		/// </summary>
		private static void ClearWebGLWeiChatCN()
		{
			string webglTpl = Application.dataPath + "/WebGLTemplates";
			string pluginPath = Application.dataPath + "/WX-WASM-SDK-V2";
			DeleteFolder(webglTpl);
			DeleteFolder(pluginPath);
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理sdk.
		/// </summary>
		private static void ClearWebGLWeiChatHW()
		{
			Debug.LogWarning("TODO ClearWebGLWeiChatHW sdk.");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理WebGL Facebook 海外, 注意别误删除。
		/// </summary>
		private static void ClearWebGLFacebookHW()
		{
			string webglTpl = Application.dataPath + "/Plugin/WebGL";
			string pluginPath = Application.dataPath + "/SDK";
			DeleteFolder(webglTpl);
			DeleteFolder(pluginPath);
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理sdk接口。
		/// </summary>
		private static void ClearSDKInterface()
		{
			string sdk = Application.dataPath + "/Scripts/GameFramework/Runtime/SDK/Base/SDKInterface";
			DeleteFolder(sdk);
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理FirebaseCrashlytics相关。
		/// </summary>
		private static void ClearFirebaseCrashlytics()
		{
			string editorScrDir = Application.dataPath;
			DeleteFolder(editorScrDir + "/Plugins/Android/FirebaseCrashlyticsLibs");
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理cyhw资源文件。
		/// </summary>
		private static void ClearAndroidCYHW()
		{
			List<string> cyhwFileNameList = new List<string>();
			cyhwFileNameList.Add("AndroidManifest.xml");
			cyhwFileNameList.Add("baseProjectTemplate.gradle");
			cyhwFileNameList.Add("gradleTemplate.properties");
			cyhwFileNameList.Add("launcherTemplate.gradle");
			cyhwFileNameList.Add("libs/CyChannel-Test-1.0.0.aar");
			cyhwFileNameList.Add("libs/CyCommonSdk-1.4.5.aar");
			cyhwFileNameList.Add("libs/CyPlugin-GooglePay.aar");

			string pluginsAnroid = Application.dataPath + "/Plugins/Android/";
			foreach (string file in cyhwFileNameList)
			{
				DeleteFile(pluginsAnroid + file);
			}
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理是cycn资源文件。
		/// </summary>
		private static void ClearAndroidCYCN()
		{
			List<string> cyhwFileNameList = new List<string>();
			cyhwFileNameList.Add("AndroidManifest.xml");
			cyhwFileNameList.Add("libs/CYPlatformBase4.1.5.jar");

			string pluginsAnroid = Application.dataPath + "/Plugins/Android/";
			foreach (string file in cyhwFileNameList)
			{
				DeleteFile(pluginsAnroid + file);
			}

			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 清理cyhw脚本文件。
		/// </summary>
		private static void ClearScriptsCYHW()
		{
			string scriptsDir = Application.dataPath + "/Plugins/Android/";
			DeleteDirectory(scriptsDir);
		}

		/// <summary>
		/// 拷贝一个路径下所有的文件，包含子目录
		/// </summary>
		/// <param name="srcPath"></param>
		/// <param name="distPath"></param>
		public static void CopyPathFileRecursive(string srcPath, string distPath)
		{
			if (!Directory.Exists(srcPath))
			{
				return;
			}

			if (!Directory.Exists(distPath))
			{
				Directory.CreateDirectory(distPath);
			}

			string[] strLocalFile = System.IO.Directory.GetFiles(srcPath);

			for (int i = 0; i < strLocalFile.Length; ++i)
			{
				string localfile = strLocalFile[i].Replace("\\", "/");
				System.IO.File.Copy(localfile, distPath + "/" + Path.GetFileName(localfile), true);
			}

			string[] strLocalDir = System.IO.Directory.GetDirectories(srcPath);
			for (int i = 0; i < strLocalDir.Length; ++i)
			{
				string localdir = strLocalDir[i].Replace("\\", "/");
				if (localdir == ".svn")
				{
					continue;
				}

				CopyPathFileRecursive(localdir, distPath + "/" + Path.GetFileName(localdir));
			}
		}

		/// <summary>
		/// 删除一个目录
		/// </summary>
		/// <param name="path"></param>
		public static void DeleteFolder(string path)
		{
			if (!Directory.Exists(path))
			{
				return;
			}

			// UnityEngine.Debug.Log("del folder" + path);
			string[] strTemp;
			//先删除该目录下的文件
			strTemp = System.IO.Directory.GetFiles(path);
			foreach (string str in strTemp)
			{
				System.IO.File.Delete(str);
			}

			//删除子目录，递归
			strTemp = System.IO.Directory.GetDirectories(path);
			foreach (string str in strTemp)
			{
				DeleteFolder(str);
			}

			System.IO.Directory.Delete(path);
			if (File.Exists(path + ".meta"))
			{
				DeleteFile(path + ".meta");
			}
		}

		/// <summary>
		/// 删除一个文件
		/// </summary>
		/// <param name="filepath"></param>
		public static void DeleteFile(string filepath)
		{
			if (System.IO.File.Exists(filepath))
			{
				System.IO.File.Delete(filepath);
			}
		}

		/// <summary>
		/// 设置HarmonyOS无sdk配置。
		/// </summary>
		/// <param name="package"></param>
		public static void SetHarmonyOSNOSDKConfig(string package)
		{
			// PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.OpenHarmonary, package);
#if UNITY_OPENHARMONY
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.OpenHarmony, package);
#endif
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 设置iOS无sdk配置。
		/// </summary>
		/// <param name="package"></param>
		public static void SetiOSNOSDKConfig(string package)
		{
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, package);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 设置Standalone无sdk配置。
		/// </summary>
		/// <param name="package"></param>
		public static void SetStandaloneNOSDKConfig(string package)
		{
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, package);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 设置android签名等信息。
		/// </summary>
		public static void SetAndroidNoSDKConfig(string package)
		{
			PlayerSettings.Android.useCustomKeystore = false;
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, package);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 设置android签名等信息。
		/// </summary>
		/// <param name="package"></param>
		public static void SetAndroidCYHWConfig(string package)
		{
			string signfile = string.Format("{0}/../../SDK/SDKClient/Android/CyForeign/{1}", Application.dataPath, "tcforeign.keystore");

			PlayerSettings.Android.keystoreName = signfile;
			PlayerSettings.Android.keyaliasName = "tcforeign";
			PlayerSettings.keystorePass = "123456";
			PlayerSettings.keyaliasPass = "123456";

			PlayerSettings.Android.useCustomKeystore = true;
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, package);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
		
		/// <summary>
		/// 设置android签名等信息。
		/// </summary>
		/// <param name="package"></param>
		public static void SetAndroidCYCNConfig(string package)
		{
			string signFile = string.Format("{0}/../../SDK/SDKClient/Android/CyCN/{1}", Application.dataPath, "tcgame.keystore");

			PlayerSettings.Android.keystoreName = signFile;
			PlayerSettings.Android.keyaliasName = "tcgame";
			PlayerSettings.keystorePass = "tcgame";
			PlayerSettings.keyaliasPass = "tcgame";

			PlayerSettings.Android.useCustomKeystore = true;
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, package);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}

		/// <summary>
		/// 设置webgl签名等信息。
		/// </summary>
		/// <param name="package"></param>
		public static void SetWebGLNOSDKConfig(string package)
		{
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.WebGL, package);
			
			AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
		}
	}
}
