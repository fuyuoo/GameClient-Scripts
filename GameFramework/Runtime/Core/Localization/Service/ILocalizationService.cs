// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ILocalizationService.cs
// Time:        2025-09-11 14:43:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ILocalizationService 国际化服务接口定义。
// ========================================================================

namespace GameFramework.Core
{
	public interface ILocalizationService
	{
		/// <summary>
		/// 获取当前语言。
		/// </summary>
		LanguageEnum CurrentLanguage
		{
			get;
		}
		
		/// <summary>
		/// 获取国际化资源路径。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="assetId"></param>
		/// <returns></returns>
		string GetAssetPath(LanguageEnum lang, int assetId);

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="keyId"></param>
		/// <returns></returns>
		string GetText(LanguageEnum lang, int keyId);
		
		/// <summary>
		/// 是否检测系统语言。
		/// </summary>
		/// <returns></returns>
		bool IsLanguageDetect();
	}
}