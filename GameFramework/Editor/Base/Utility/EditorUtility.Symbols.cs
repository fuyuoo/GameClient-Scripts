// ========================================================================
// Copyright (c) 2024 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EditorUtilityX.Symbols.cs
// Time:        2024-11-5 08:43:21
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2024.3.30
// Description: 编辑器辅助类，宏定义设置相关组件。
// ========================================================================

using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	public static partial class EditorUtility
	{
		public static class Symbols
		{
			/// <summary>
			/// 添加宏定义。
			/// </summary>
			/// <param name="symbol">要添加的宏定义</param>
			public static void AddDefineSymbol(string symbol)
			{
				var targetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
				string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup);

				if (!defines.Contains(symbol))
				{
					defines = string.IsNullOrEmpty(defines) ? symbol : $"{defines};{symbol}";
					PlayerSettings.SetScriptingDefineSymbolsForGroup(targetGroup, defines);
					// 强制重新导入所有资源，确保宏定义生效
					AssetDatabase.Refresh();
					Debug.Log($"AddDefineSymbol: {symbol} finish.");
				}
				else
				{
					Debug.LogWarning($"DefineSymbol: {symbol} exist");
				}
			}

			/// <summary>
			/// 移除宏定义。
			/// </summary>
			/// <param name="symbol">要移除的宏定义</param>
			public static void RemoveDefineSymbol(string symbol)
			{
				var targetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
				string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup);

				if (defines.Contains(symbol))
				{
					defines = defines.Replace(symbol, string.Empty);
					defines = defines.Replace(";;", ";"); // 清除多余的分号
					defines = defines.Trim(';'); // 去除两边的分号

					PlayerSettings.SetScriptingDefineSymbolsForGroup(targetGroup, defines);
					Debug.Log($"RemoveDefineSymbol: {symbol} finish");
				}
				else
				{
					Debug.LogWarning($"DefineSymbol: {symbol} not found.");
				}
			}

			/// <summary>
			/// 获取当前平台宏定义。
			/// </summary>
			/// <returns></returns>
			public static string GetDefineSymbols()
			{
				var targetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
				return PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup);
			}

			/// <summary>
			/// 检查当前平台宏定义是否包含指定宏定义。
			/// </summary>
			/// <param name="symbols"></param>
			/// <returns></returns>
			public static bool HasDefineSymbols(string symbols)
			{
				return GetDefineSymbols().Contains(symbols);
			}
		}
	}
}

