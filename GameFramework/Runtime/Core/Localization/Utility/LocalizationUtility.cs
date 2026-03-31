using UnityEngine;

namespace GameFramework.Core
{
	public static class LocalizationUtility
	{
		public static LanguageEnum SystemLanguage
		{
			get
			{
				switch (Application.systemLanguage)
				{
					case UnityEngine.SystemLanguage.ChineseSimplified:
						return LanguageEnum.ChineseSimplified;
					case UnityEngine.SystemLanguage.English:
						return LanguageEnum.English;
					case UnityEngine.SystemLanguage.Japanese:
						return LanguageEnum.Japanese;
					case UnityEngine.SystemLanguage.Korean:
						return LanguageEnum.Korean;
					case UnityEngine.SystemLanguage.French:
						return LanguageEnum.French;
					case UnityEngine.SystemLanguage.German:
						return LanguageEnum.German;
					case UnityEngine.SystemLanguage.Italian:
						return LanguageEnum.Italian;
					case UnityEngine.SystemLanguage.Spanish:
						return LanguageEnum.Spanish;
					case UnityEngine.SystemLanguage.Russian:
						return LanguageEnum.Russian;
					case UnityEngine.SystemLanguage.Portuguese:
						return LanguageEnum.Portuguese;
					case UnityEngine.SystemLanguage.Arabic:
						return LanguageEnum.Arabic;
					case UnityEngine.SystemLanguage.Dutch:
						return LanguageEnum.Dutch;
					case UnityEngine.SystemLanguage.Greek:
						return LanguageEnum.Greek;
					case UnityEngine.SystemLanguage.Hungarian:
						return LanguageEnum.Hungarian;
					case UnityEngine.SystemLanguage.Polish:
						return LanguageEnum.Polish;
					case UnityEngine.SystemLanguage.Swedish:
						return LanguageEnum.Swedish;
					case UnityEngine.SystemLanguage.Turkish:
						return LanguageEnum.Turkish;
					case UnityEngine.SystemLanguage.Vietnamese:
						return LanguageEnum.Vietnamese;
					case UnityEngine.SystemLanguage.Thai:
						return LanguageEnum.Thai;
					case UnityEngine.SystemLanguage.Indonesian:
						return LanguageEnum.Indonesian;
					case UnityEngine.SystemLanguage.Danish:
						return LanguageEnum.Danish;
					case UnityEngine.SystemLanguage.Finnish:
						return LanguageEnum.Finnish;
					case UnityEngine.SystemLanguage.Norwegian:
						return LanguageEnum.Norwegian;
					case UnityEngine.SystemLanguage.Hebrew:
						return LanguageEnum.Hebrew;
					case UnityEngine.SystemLanguage.Ukrainian:
						return LanguageEnum.Ukrainian;
					case UnityEngine.SystemLanguage.Romanian:
						return LanguageEnum.Romanian;
					case UnityEngine.SystemLanguage.Bulgarian:
						return LanguageEnum.Bulgarian;
					case UnityEngine.SystemLanguage.Catalan:
						return LanguageEnum.Catalan;
					case UnityEngine.SystemLanguage.Czech:
						return LanguageEnum.Czech;
					case UnityEngine.SystemLanguage.Estonian:
						return LanguageEnum.Estonian;
					case UnityEngine.SystemLanguage.Icelandic:
						return LanguageEnum.Icelandic;
					case UnityEngine.SystemLanguage.Latvian:
						return LanguageEnum.Latvian;
					case UnityEngine.SystemLanguage.Lithuanian:
						return LanguageEnum.Lithuanian;
					case UnityEngine.SystemLanguage.Slovak:
						return LanguageEnum.Slovak;
					case UnityEngine.SystemLanguage.Slovenian:
						return LanguageEnum.Slovenian;
					case UnityEngine.SystemLanguage.Afrikaans:
						return LanguageEnum.Afrikaans;
					case UnityEngine.SystemLanguage.Basque:
						return LanguageEnum.Basque;
					case UnityEngine.SystemLanguage.Belarusian:
						return LanguageEnum.Belarusian;
					default:
						return LanguageEnum.None;
				}
			}
		}
	}
}