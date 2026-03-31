using Game.Core;
using GameFramework.Core;

namespace HotFix_Project
{
	public class LocalizationService : ILocalizationService
	{
		/// <summary>
		/// 当前语言。
		/// </summary>
		public LanguageEnum CurrentLanguage => (LanguageEnum)Context.Language;

		/// <summary>
		/// 获取国际化资源路径。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="assetId"></param>
		/// <returns></returns>
		public string GetAssetPath(LanguageEnum lang, int assetId)
		{
			TableAsset tCfg = TableAsset.GetDataByID(assetId);
			if (tCfg == null)
				return string.Empty;
			
			TableLocaleKeys localeKey = TableLocaleKeys.GetDataByID((int)lang);
			if (localeKey == null)
			{
				GameLog.LogError("LocaleKeys table is not found for language: " + lang);
				return string.Empty;
			}
			return $"LocaleLanguage/{localeKey.Local}/{tCfg.AssetPath}";
		}

		/// <summary>
		/// 获取指定国际化文本。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="keyId"></param>
		/// <returns></returns>
		public string GetText(LanguageEnum lang, int keyId)
		{
			string text;
			LanguageEnum caseLan = lang;
			TableLanguage language = TableLanguage.GetDataByID(keyId);
			switch (caseLan)
			{
				case LanguageEnum.ChineseSimplified:
					text = language?.Desc;
					break;
				case LanguageEnum.English:
					text = language?.Desc;
					break;
				default:
					text = language?.Desc;
					break;
			}
			return string.IsNullOrEmpty(text) ? $"<NoKey>: {keyId}" : text;
		}

		/// <summary>
		/// 是否检测系统语言。
		/// </summary>
		/// <returns></returns>
		public bool IsLanguageDetect()
		{
			return Context.LanguageDetect;
		}
	}
}