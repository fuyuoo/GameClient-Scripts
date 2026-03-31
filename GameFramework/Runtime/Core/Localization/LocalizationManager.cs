// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    LocalizationManager.cs
// Time:        2022-03-11 14:43:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: LocalizationManager 国际化实现。
// ========================================================================

using System;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
	public class LocalizationManager : FrameworkManagerBase<LocalizationManager>, ILocalizationManager
	{
		/// <summary>
		/// 缓存中的多语言字符串
		/// </summary>
		private LanguageEnum m_Language;

		/// <summary>
		/// 本地化 服务。
		/// </summary>
		private ILocalizationService m_Service;

		/// <summary>
		/// 当前使用的语言。
		/// </summary>
		public LanguageEnum CurrentLanguage
		{
			get => m_Language;
			set
			{
				if (m_Language != value)
				{
					m_Language = value;
					OnLanguageChanged();
				}
			}
		}

		/// <summary>
		/// 本地化服务。
		/// </summary>
		public ILocalizationService Service => m_Service;

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		public void SetService(ILocalizationService service)
		{
			m_Service = service;
		}

		private void OnLanguageChanged()
		{
			GamePrefs.Global.SetInt("USE_LANGUAGE", (int)m_Language);
			GameEvent.DispatchEvent(CE_LanguageChange.ID);
		}

		protected override void OnInit()
		{
			CurrentLanguage = EnsureCurrLanguage();
		}

		/// <summary>
		/// 确保当前使用的语言。
		/// </summary>
		/// <returns></returns>
		private LanguageEnum EnsureCurrLanguage()
		{
			var localUse = (LanguageEnum)(GamePrefs.Global.GetInt("USE_LANGUAGE", 0));
			if (!Enum.IsDefined(typeof(LanguageEnum), localUse))
			{
				localUse = LanguageEnum.None;
			}

			if (localUse == LanguageEnum.None)
			{
				// 使用默认语言设置
				localUse = (LanguageEnum)Context.Language;
				if (!Enum.IsDefined(typeof(LanguageEnum), localUse) || localUse == LanguageEnum.None)
				{
					Debug.LogError("打包时未指定语言设置！看一下打包流程");
					localUse = LanguageEnum.ChineseSimplified;
				}
				// 检测系统语言
				if (Context.LanguageDetect)
				{
					localUse = LocalizationUtility.SystemLanguage;
				}
			}
			return localUse;
		}

		/// <summary>
		/// 加载语言资源。
		/// </summary>
		/// <typeparam name="T">资源类型</typeparam>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public void LoadAsset<T>(int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object
		{
			LoadAssetByLanguage<T>(m_Language, assetId, callback);
		}
		
		/// <summary>
		/// 加载语言资源。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="lang"></param>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <exception cref="FrameworkException"></exception>
		public void LoadAssetByLanguage<T>(LanguageEnum lang, int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object
		{
			if (Service == null)
			{
				throw new FrameworkException("Not set ILocalizationService instance.");
			}
			string assetPath = Service.GetAssetPath(lang, assetId);
			GameRes.LoadAssetAsync<T>(assetPath, (result) =>
			{
				if (result.isDone)
				{
					callback?.Invoke(result);
				}
			});
		}
		
		public string GetText(int keyId)
		{
			return m_Service.GetText(CurrentLanguage, keyId);
		}

		/// <summary>
		/// 获取国际化文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="arg0"></param>
		/// <typeparam name="T0"></typeparam>
		/// <returns></returns>
		public string GetText<T0>(int keyId, T0 arg0)
		{
			return Utility.Text.Format(GetText(keyId), arg0);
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
		public string GetText<T0, T1>(int keyId, T0 arg0, T1 arg1)
		{
			return Utility.Text.Format(GetText(keyId), arg0, arg1);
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
		public string GetText<T0, T1, T2>(int keyId, T0 arg0, T1 arg1, T2 arg2)
		{
			return Utility.Text.Format(GetText(keyId), arg0, arg1, arg2);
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
		public string GetText<T0, T1, T2, T3>(int keyId, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
		{
			return Utility.Text.Format(GetText(keyId), arg0, arg1, arg2, arg3);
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
		public string GetText<T0, T1, T2, T3, T4>(int keyId, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			return Utility.Text.Format(GetText(keyId), arg0, arg1, arg2, arg3, arg4);
		}

		/// <summary>
		/// 获取多参数文本。
		/// </summary>
		/// <param name="keyId"></param>
		/// <param name="args"></param>
		/// <returns></returns>
		public string GetText(int keyId, params object[] args)
		{
			if (args == null || args.Length <= 0)
			{
				return GetText(keyId);
			}
			return string.Format(GetText(keyId), args);
		}
		
		// todo GetTextByServer  方法 为了兼容以前内容实现，大家尽量避免使用，尽量后端只发国际化keyId
		private readonly string m_LineCharOld = "#r";
		private readonly string m_LineCharOld2 = "\\n";
		private readonly string m_LineCharNew = "\n";
		
		/// <summary>
		/// 根据服务器返回的文本，进行格式化。
		/// </summary>
		/// <param name="text"></param>
		/// <param name="isCheckFormat"></param>
		/// <returns></returns>
		public string GetTextByServer(string text, bool isCheckFormat = true)
		{
			if (string.IsNullOrEmpty(text))
			{
				return "[DicError]--ServerDictionaryFormat ERROR(20)";
			}
            int strLength = text.Length;
            //非字典格式开头
            if (text.Length > 1 && text[0] != '#' && text[1] != '{')
            {
                if (isCheckFormat)
                {
                    return text + "[DicError]--ServerDictionaryFormat ERROR(21):Start is not #";
                }
                text = ProcessLineBreaks(text);
                // Unity 的 Text 组件在处理多行文本时，可能会忽略行首的空格。
                // 使用 Unicode 不换行空格 \u00A0 来代替普通空格，这样可以确保空格不会被忽略。
                text = text.Replace(" ", "\u00A0"); 
                //不符字典规则则 显示原数据
                return text;
            }

            //字典格式开头
            int dicEndPos = text.IndexOf('*');
            //#{} 固定长度3
            if (dicEndPos > 3)
            {
                //#{12345}*hello*newWorld格式
                string dictionaryStr = text.Substring(2, dicEndPos - 3);
                string elementStr = text.Substring(dicEndPos + 1, strLength - dicEndPos - 1);
                string[] allElements = elementStr.Split('*');
                for (int i = 0; i <= allElements.Length - 1; i++)
                {
                    if (allElements[i].Contains("#"))
                    {
                        if ((allElements[i][0] == '#') && (allElements[i][1] == '{') &&
                            (allElements[i][allElements[i].Length - 1] == '}'))
                        {
                            string dicIdStr = allElements[i].Substring(2, allElements[i].Length - 3);
                            int dicID = Int32.Parse(dicIdStr);
                            string fullStr = string.Format(GetText(dicID));
                            fullStr.Replace(m_LineCharOld, m_LineCharNew); //支持换行符
                            allElements[i] = fullStr;
                        }
                    }
                }

                string retDataStr = "";
                try
                {
                    int dictionaryID = Int32.Parse(dictionaryStr);
                    retDataStr = string.Format(GetText(dictionaryID), allElements);
                }
                catch
                {
                    retDataStr = text;
                }
                return retDataStr;
            }
            else
            {
	            //#{12345}格式
	            if (strLength < 4)
	            {
		            GameLog.LogWarning(text + "[DicError]--ServerDictionaryFormat ERROR(22):  Length < 3");
		            return text;
	            }

	            string retDataStr = "";
	            try
	            {
		            string dicIdStr = text.Substring(2, strLength - 3);
		            int dicID = Int32.Parse(dicIdStr);
		            retDataStr = GetText(dicID);
	            }
	            catch
	            {
		            retDataStr = text;
	            }
	            return retDataStr;
            }
		}
		
		private string ProcessLineBreaks(string input)
		{
			// #r -> \n
			if (input.Contains(m_LineCharOld))
			{
				input = input.Replace(m_LineCharOld, m_LineCharNew);
			}
            
			// \\n -> \n
			if (input.Contains(m_LineCharOld2))
			{
				input = input.Replace(m_LineCharOld2, m_LineCharNew);
			}
            
			return input;
		}
		
		/// <summary>
		/// 获取指定语言的文本。一般在编辑器下使用。
		/// </summary>
		/// <param name="lang"></param>
		/// <param name="keyId"></param>
		/// <param name="args"></param>
		/// <returns></returns>
		public string GetTextByLanguage(LanguageEnum lang, int keyId, params object[] args)
		{
			string result;
			LanguageEnum preLang = m_Language;
			try
			{
				m_Language = lang;
				result = GetText(keyId, args);
			}
			finally
			{
				m_Language = preLang;
			}
			return result;
		}

		protected override void OnClear()
		{
		}
	}
}