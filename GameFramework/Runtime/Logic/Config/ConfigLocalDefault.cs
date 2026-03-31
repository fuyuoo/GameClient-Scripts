// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ConfigLocalDefault.cs
// Time:        2022-05-19 17:01:04
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ConfigLocalDefault
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Logic
{
	public class ConfigLocalDefault
	{
		private static readonly Dictionary<int, string> s_LangDict = new();
		public static Dictionary<int, string> LangDict => s_LangDict;

		public static string Get(int key)
		{
			string val;
			s_LangDict.TryGetValue(key, out val);
			return val;
		}
		
		public static string Get<T>(int key, T arg1)
		{
			string val;
			s_LangDict.TryGetValue(key, out val);
			if (val != null)
			{
				try
				{
					return Utility.Text.Format(val, arg1);
				}
				catch (FormatException e)
				{
					GameLog.LogError($"{e.Message}");
					return null;
				}
			}
			return null;
		}
		
		public static string Get<T1, T2>(int key, T1 arg1, T2 arg2)
		{
			string val;
			s_LangDict.TryGetValue(key, out val);
			if (val != null)
			{
				try
				{
					return Utility.Text.Format(val, arg1, arg2);
				}
				catch (FormatException e)
				{
					GameLog.LogError($"{e.Message}");
					return null;
				}
			}
			return null;
		}
        
		public static string Get<T1, T2, T3>(int key, T1 arg1, T2 arg2, T3 arg3)
		{
			string val;
			s_LangDict.TryGetValue(key, out val);
			if (val != null)
			{
				try
				{
					return Utility.Text.Format(val, arg1, arg2, arg3);
				}
				catch (FormatException e)
				{
					GameLog.LogError($"{e.Message}");
					return null;
				}
			}
			return null;
		}
	}
}