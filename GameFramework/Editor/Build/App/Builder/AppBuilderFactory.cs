// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderFactory.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderFactory 应用构造器实例生成工厂。
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;

namespace GameFrameworkEditor
{
	public static class AppBuilderFactory
	{
		private static readonly Dictionary<KeyValuePair<PlatformType, SDKType>, Type> s_Builders = new();

		static AppBuilderFactory()
		{
			RegisterBuilder(PlatformType.Android, SDKType.NO_SDK, typeof(AppBuilderAndroidNoSDK));
			RegisterBuilder(PlatformType.Android, SDKType.HW_SDK, typeof(AppBuilderAndroidHW));
			RegisterBuilder(PlatformType.Android, SDKType.CN_SDK, typeof(AppBuilderAndroidCN));

			RegisterBuilder(PlatformType.iOS, SDKType.NO_SDK, typeof(AppBuilderiOSNoSDK));
			RegisterBuilder(PlatformType.iOS, SDKType.HW_SDK, typeof(AppBuilderiOSHW));
			RegisterBuilder(PlatformType.iOS, SDKType.CN_SDK, typeof(AppBuilderiOSCN));

			RegisterBuilder(PlatformType.Window, SDKType.NO_SDK, typeof(AppBuilderWindowNoSDK));
			RegisterBuilder(PlatformType.MacOS, SDKType.NO_SDK, typeof(AppBuilderMacOSNoSDK));
			RegisterBuilder(PlatformType.Linux, SDKType.NO_SDK, typeof(AppBuilderLinuxNoSDK));

			RegisterBuilder(PlatformType.WebGL, SDKType.NO_SDK, typeof(AppBuilderWebGLNoSDK));
			RegisterBuilder(PlatformType.WebGL, SDKType.CN_WX_MINI_SDK, typeof(AppBuilderWebGLWeiChatCN));
			RegisterBuilder(PlatformType.WebGL, SDKType.HW_WX_MINI_SDK, typeof(AppBuilderWebGLWeiChatHW));
			RegisterBuilder(PlatformType.WebGL, SDKType.CN_DY_MINI_SDK, typeof(AppBuilderWebGLDouYinCN));
			RegisterBuilder(PlatformType.WebGL, SDKType.HW_DY_MINI_SDK, typeof(AppBuilderWebGLDouYinHW));
			RegisterBuilder(PlatformType.WebGL, SDKType.HW_FB_MINI_SDK, typeof(AppBuilderWebGLFacebookHW));

			RegisterBuilder(PlatformType.HarmonyOS, SDKType.NO_SDK, typeof(AppBuilderHarmonyOSNoSDK));
		}

		/// <summary>
		/// 注册指定类型的构建器。
		/// </summary>
		/// <param name="platformType"></param>
		/// <param name="sdkType"></param>
		/// <param name="builderType"></param>
		private static void RegisterBuilder(PlatformType platformType, SDKType sdkType, Type builderType)
		{
			s_Builders[new KeyValuePair<PlatformType, SDKType>(platformType, sdkType)] = builderType;
		}

		/// <summary>
		/// 获取平台构造器。
		/// </summary>
		/// <param name="option"></param>
		/// <returns></returns>
		public static IAppBuilderPlatform GetBuilder(BuildOption option)
		{
			return GetBuilder(option.PlatformType, option.SDKType, option);
		}

		/// <summary>
		/// 根据平台和市场获取指定类型的构造器。
		/// </summary>
		/// <param name="platform"></param>
		/// <param name="sdkType"></param>
		/// <param name="option"></param>
		public static IAppBuilderPlatform GetBuilder(PlatformType platform, SDKType sdkType, BuildOption option)
		{
			var key = new KeyValuePair<PlatformType, SDKType>(platform, sdkType);
			Type builderType;
			if (!s_Builders.TryGetValue(key, out builderType))
			{
				throw new FrameworkException($"[Build] not found {platform}, {sdkType} builder.");
			}
			return Activator.CreateInstance(builderType, option) as IAppBuilderPlatform;
		}

		/// <summary>
		/// 获取平台默认构造器。
		/// </summary>
		/// <param name="platform"></param>
		public static IAppBuilderPlatform GetDefaultBuilder(PlatformType platform)
		{
			var key = new KeyValuePair<PlatformType, SDKType>(platform, SDKType.NO_SDK);
			Type builderType;
			if (!s_Builders.TryGetValue(key, out builderType))
			{
				throw new FrameworkException($"[Build] not found {platform}, {SDKType.NO_SDK} builder.");
			}
			return Activator.CreateInstance(builderType) as IAppBuilderPlatform;
		}
	}
}