// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ChannelUtility.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ChannelUtility 渠道工具类
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFrameworkEditor;

namespace GameFrameworkEditor
{
	public static class ChannelUtility
	{
		private static readonly Dictionary<KeyValuePair<PlatformType, SDKType>, ChannelType> s_Channels = new();

		static ChannelUtility()
		{
			RegisterBuilder(PlatformType.Android, SDKType.NO_SDK, ChannelType.AndroidCustom);
			RegisterBuilder(PlatformType.Android, SDKType.HW_SDK, ChannelType.AndroidHW);
			RegisterBuilder(PlatformType.Android, SDKType.CN_SDK, ChannelType.AndroidCN);

			RegisterBuilder(PlatformType.iOS, SDKType.NO_SDK, ChannelType.iOSCustom);
			RegisterBuilder(PlatformType.iOS, SDKType.HW_SDK, ChannelType.iOSHW);
			RegisterBuilder(PlatformType.iOS, SDKType.CN_SDK, ChannelType.iOSCN);

			RegisterBuilder(PlatformType.Window, SDKType.NO_SDK, ChannelType.WindowCustom);
			RegisterBuilder(PlatformType.MacOS, SDKType.NO_SDK, ChannelType.MacOSCustom);
			RegisterBuilder(PlatformType.Linux, SDKType.NO_SDK, ChannelType.LinuxCustom);

			RegisterBuilder(PlatformType.WebGL, SDKType.NO_SDK, ChannelType.WebGLCustom);
			RegisterBuilder(PlatformType.WebGL, SDKType.CN_WX_MINI_SDK, ChannelType.WebGLWeiChatCN);
			RegisterBuilder(PlatformType.WebGL, SDKType.HW_WX_MINI_SDK, ChannelType.WebGLWeiChatHW);
			RegisterBuilder(PlatformType.WebGL, SDKType.CN_DY_MINI_SDK, ChannelType.WebGLDouYinCN);
			RegisterBuilder(PlatformType.WebGL, SDKType.HW_DY_MINI_SDK, ChannelType.WebGLDouYinHW);
			RegisterBuilder(PlatformType.WebGL, SDKType.HW_FB_MINI_SDK, ChannelType.WebGLFacebook);

			RegisterBuilder(PlatformType.HarmonyOS, SDKType.NO_SDK, ChannelType.HarmonyOSCustom);
		}

		/// <summary>
		/// 注册指定类型的构建器。
		/// </summary>
		/// <param name="platformType"></param>
		/// <param name="sdkType"></param>
		/// <param name="channelType"></param>
		private static void RegisterBuilder(PlatformType platformType, SDKType sdkType, ChannelType channelType)
		{
			s_Channels[new KeyValuePair<PlatformType, SDKType>(platformType, sdkType)] = channelType;
		}

		/// <summary>
		/// 获取平台构造器。
		/// </summary>
		/// <param name="option"></param>
		/// <returns></returns>
		public static ChannelType GetChannel(BuildOption option)
		{
			return GetChannel(option.PlatformType, option.SDKType);
		}

		/// <summary>
		/// 根据平台和市场获取指定类型的构造器。
		/// </summary>
		/// <param name="platform"></param>
		/// <param name="sdkType"></param>
		public static ChannelType GetChannel(PlatformType platform, SDKType sdkType)
		{
			var key = new KeyValuePair<PlatformType, SDKType>(platform, sdkType);
			ChannelType channelType;
			if (!s_Channels.TryGetValue(key, out channelType))
			{
				throw new FrameworkException($"[Build] not found {platform}, {sdkType} channelType.");
			}
			return channelType;
		}
	}
}