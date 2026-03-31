// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameLocalization.cs
// Time:        2025-09-11 14:43:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameLocalization 国际化接口封装。
// ========================================================================

using System;
using TMPro;
using UnityEngine;

namespace GameFramework.Core
{
	public static class GameLocalization
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static ILocalizationManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static ILocalizationManager Manager
		{
			get { return s_Manager ?? (s_Manager = LocalizationManager.Inst); }
		}
		
		/// <summary>
		/// 服务。
		/// </summary>
		internal static ILocalizationService Service => s_Manager.Service;

		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(ILocalizationManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameLocalization] Don't set localization manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		public static void SetService(ILocalizationService service)
		{
			Manager.SetService(service);
		}

		/// <summary>
		/// 当前语言。
		/// </summary>
		public static LanguageEnum CurrentLanguage
		{
			get { return Manager.CurrentLanguage; }
			set { Manager.CurrentLanguage = value; }
		}

		/// <summary>
		/// 加载Sprite，国际化。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		[Obsolete]
		public static void LoadSprite(int assetId, Action<Sprite> callback)
		{
			LoadAsset<Sprite>(assetId, result => callback?.Invoke(result.GetAsset<Sprite>()));
		}

		/// <summary>
		/// 加载字体,国际化。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		[Obsolete]
		public static void LoadFont(int assetId, Action<TMP_FontAsset> callback)
		{
			LoadAsset<TMP_FontAsset>(assetId, result => callback?.Invoke(result.GetAsset<TMP_FontAsset>()));
		}
		
		/// <summary>
		/// 加载资源,国际化。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		[Obsolete]
		public static void LoadAsset<T>(int assetId, Action<T> callback) where T : UnityEngine.Object
		{
			LoadAsset<T>(assetId, result => callback?.Invoke(result.GetAsset<T>()));
		}

		/// <summary>
		/// 加载资源,国际化。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public static void LoadAsset<T>(int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object
		{
			Manager.LoadAsset<T>(assetId, callback);
		}

		/// <summary>
		/// 加载资源,国际化。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		[Obsolete]
		public static void LoadAssetByLanguage<T>(LanguageEnum lang, int assetId, Action<T> callback) where T : UnityEngine.Object
		{
			LoadAssetByLanguage<T>(lang, assetId, result => callback?.Invoke(result.GetAsset<T>()));
		}
		
		/// <summary>
		/// 加载资源,国际化。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		public static void LoadAssetByLanguage<T>(LanguageEnum lang, int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object
		{
			Manager.LoadAssetByLanguage<T>(lang, assetId, callback);
		}

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <returns></returns>
		public static string GetText(int keyId)
		{
			return Manager.GetText(keyId);
		}

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <typeparam name="T0"></typeparam>
		/// <returns></returns>
		public static string GetText<T0>(int keyId, T0 arg0)
		{
			return Manager.GetText<T0>(keyId, arg0);
		}

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <param name="arg1"></param>
		/// <typeparam name="T0"></typeparam>
		/// <typeparam name="T1"></typeparam>
		/// <returns></returns>
		public static string GetText<T0, T1>(int keyId, T0 arg0, T1 arg1)
		{
			return Manager.GetText<T0, T1>(keyId, arg0, arg1);
		}

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <param name="arg1"></param>
		/// <param name="arg2"></param>
		/// <typeparam name="T0"></typeparam>
		/// <typeparam name="T1"></typeparam>
		/// <typeparam name="T2"></typeparam>
		/// <returns></returns>
		public static string GetText<T0, T1, T2>(int keyId, T0 arg0, T1 arg1, T2 arg2)
		{
			return Manager.GetText<T0, T1, T2>(keyId, arg0, arg1, arg2);
		}

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <param name="arg1"></param>
		/// <param name="arg2"></param>
		/// <param name="arg3"></param>
		/// <typeparam name="T0"></typeparam>
		/// <typeparam name="T1"></typeparam>
		/// <typeparam name="T2"></typeparam>
		/// <typeparam name="T3"></typeparam>
		/// <returns></returns>
		public static string GetText<T0, T1, T2, T3>(int keyId, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
		{
			return Manager.GetText<T0, T1, T2, T3>(keyId, arg0, arg1, arg2, arg3);
		}
		
		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <param name="arg1"></param>
		/// <param name="arg2"></param>
		/// <param name="arg3"></param>
		/// <param name="arg4"></param>
		/// <typeparam name="T0"></typeparam>
		/// <typeparam name="T1"></typeparam>
		/// <typeparam name="T2"></typeparam>
		/// <typeparam name="T3"></typeparam>
		/// <typeparam name="T4"></typeparam>
		/// <returns></returns>
		public static string GetText<T0, T1, T2, T3, T4>(int keyId, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			return Manager.GetText<T0, T1, T2, T3, T4>(keyId, arg0, arg1, arg2, arg3, arg4);
		}

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="args"></param>
		/// <returns></returns>
		public static string GetText(int keyId, params object[] args)
		{
			return Manager.GetText(keyId, args);
		}
		
		/// <summary>
		/// 根据服务器文本获取本地化文本。
		/// </summary>
		/// <param name="text"></param>
		/// <param name="isFormat"></param>
		/// <returns></returns>
		public static string GetTextByServer(string text, bool isFormat = true)
		{
			return Manager.GetTextByServer(text, isFormat);
		}

		/// <summary>
		/// 获取指定语言的文本。一般用于编辑器，获取指定语言的文本。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="keyId"></param>
		/// <param name="args"></param>
		/// <returns></returns>
		public static string GetTextByLanguage(LanguageEnum lang, int keyId, params object[] args)
		{
			return Manager.GetTextByLanguage(lang, keyId, args);
		}
	}
}