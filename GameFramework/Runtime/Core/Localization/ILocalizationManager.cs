// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ILocalizationManager.cs
// Time:        2025-09-22 14:43:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ILocalizationManager 国际化接口。
// ========================================================================

using System;

namespace GameFramework.Core
{
	public interface ILocalizationManager
	{
		/// <summary>
		/// 当前语言。
		/// </summary>
		LanguageEnum CurrentLanguage
		{
			get;
			set;
		}
		
		/// <summary>
		/// 国际化服务。
		/// </summary>
		ILocalizationService Service
		{
			get;
		}

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		void SetService(ILocalizationService service);

		/// <summary>
		/// 加载资源,国际化。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		void LoadAsset<T>(int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object;
		
		/// <summary>
		/// 加载资源,国际化。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		void LoadAssetByLanguage<T>(LanguageEnum lang, int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object;

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <returns></returns>
		string GetText(int keyId);
		
		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <typeparam name="T0"></typeparam>
		/// <returns></returns>
		string GetText<T0>(int keyId, T0 arg0);

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <param name="arg1"></param>
		/// <typeparam name="T0"></typeparam>
		/// <typeparam name="T1"></typeparam>
		/// <returns></returns>
		string GetText<T0, T1>(int keyId, T0 arg0, T1 arg1);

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
		string GetText<T0, T1, T2>(int keyId, T0 arg0, T1 arg1, T2 arg2);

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
		string GetText<T0, T1, T2, T3>(int keyId, T0 arg0, T1 arg1, T2 arg2, T3 arg3);
		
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
		string GetText<T0, T1, T2, T3, T4>(int keyId, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4);

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="args"></param>
		/// <returns></returns>
		string GetText(int keyId, params object[] args);
		
		/// <summary>
		/// 根据服务器端返回的文本，进行本地化处理。
		/// </summary>
		/// <param name="text"></param>
		/// <param name="isCheckFormat"></param>
		/// <returns></returns>
		string GetTextByServer(string text, bool isCheckFormat = true);

		/// <summary>
		/// 获取指定语言的文本。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="keyId"></param>
		/// <param name="args"></param>
		/// <returns></returns>
		string GetTextByLanguage(LanguageEnum lang, int keyId, params object[] args);
	}
}