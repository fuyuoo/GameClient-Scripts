// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResUpdateUtility.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: ResUpdateUtility 资源更新辅助类。
// ========================================================================

using GameFramework.Core;
using GameFramework.SDK;
using UnityEngine;

namespace GameFramework.Logic
{
	public static class ResUpdateUtility
	{
		/// <summary>
		/// 获取挡墙网络类型名称。
		/// </summary>
		/// <returns></returns>
		public static string GetNetworkTypeName()
		{
			string netWorkType = "";
			if (Application.internetReachability == NetworkReachability.NotReachable)
				netWorkType = "Unavailable"; //"不可用";
			else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
				netWorkType = "Mobile network"; //""移动网络";
			else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
				netWorkType = "WIFI";
			return netWorkType;
		}

		/// <summary>
		/// 获取平台名称。后续重新处理。
		/// </summary>
		/// <returns></returns>
		public static string GetPlatform()
		{
			if (Application.isEditor)
			{
				return "editor";
			}

			return Application.platform switch
			{
					RuntimePlatform.IPhonePlayer => "ios",
					RuntimePlatform.Android => "android",
					RuntimePlatform.WebGLPlayer => "webgl",
					RuntimePlatform.WindowsPlayer => "pc",
#if UNITY_OPENHARMONY
                    RuntimePlatform.OpenHarmony => "editor",
#endif
					RuntimePlatform.OSXPlayer => "mac",
					_ => "unknown"
			};
		}

		/// <summary>
		/// 获取渠道名称。后续重新处理。
		/// </summary>
		/// <returns></returns>
		public static string GetChannel()
		{
#if UNITY_EDITOR
			return "editor";
			//return "3073";
#elif UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX
                return "pc";
#elif UNITY_WIN8
                return 1001.ToString();
#elif UNITY_ANDROID || UNITY_IPHONE
//             if (GameRecord.Instance.HasKey(GAME_STORE_KEY))
//             {
//                 return GameRecord.Instance.GetString(GAME_STORE_KEY);
//             }
                return "3073";
#elif UNITY_WEBGL
                return "webgl";
#elif UNITY_OPENHARMONY
                // TODO:鸿蒙测试中, 正式版需要修改
                return "editor";
#else
                return (1001).ToString();
#endif
		}

		/// <summary>
		/// 打开AppStore更新
		/// </summary>
		/// <param name="updater"></param>
		/// <param name="msgId"></param>
		public static void OpenAppStoreUpdate(GameResUpdater updater, int msgId)
		{
			void OnConfirm()
			{
				SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.DownloadPackStart);
				Application.OpenURL(GameResUpdater.AppDownloadURL);
			}

			void OnCancel()
			{
				updater.QuitGame();
			}

			string tipStr = ConfigLocalDefault.Get(msgId);
			// 当前客户端版本过低，请前往Google商店更新
			updater.ShowMsgBox(PauseState.HasNewBigVer, "", msgContent: tipStr, doConfirm: OnConfirm, doCancel: OnCancel);
		}
		
		/// <summary>
		/// 获取CDN文件路径。
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public static string GetCdnFilePath(string fileName)
		{
			//return $"{ResUpdateHelper.WWWServerPath}developmenttest/android/version/app_androidcustom_{Context.AppVersion}_patch_1/{fileName}";

			string cdnUrl = ResUpdateHelper.WWWServerPath;
			string configure = Context.ConfigureTypeName.ToLower();
			string platform = Context.PlatformTypeName.ToLower();
			string channel = Context.ChannelTypeName.ToLower();
			int resVer = GameResUpdater.CurServerResVersion;
			
			string cdnFilePath = $"{cdnUrl}{configure}/{platform}/version/app_{channel}_{Context.AppVersion}_patch_{resVer}/{fileName}";
			GameLog.Info($"GetCdnFilePath fileName:{fileName} cdnFilePath:{cdnFilePath}");
			return cdnFilePath;
		}
	}
}