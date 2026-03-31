// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Utitity.Text.cs
// Time:        2021-06-23 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 辅助文本操作辅助类。
// ========================================================================

using System;
using System.Text;

namespace GameFramework.Base
{
	public static partial class Utility
	{
		public static class Text
		{
			[ThreadStatic] private static StringBuilder s_CachedStringBuilder;

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T">字符串参数的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg">字符串参数。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T>(string format, T arg)
			{
				if (string.IsNullOrEmpty(format))
				{
					throw new Exception("Format is IsNullOrEmpty.");
				}
				
				return string.Format(format, arg);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2>(string format, T1 arg1, T2 arg2)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <typeparam name="T4">字符串参数 4 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <param name="arg4">字符串参数 4。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3, arg4);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <typeparam name="T4">字符串参数 4 的类型。</typeparam>
			/// <typeparam name="T5">字符串参数 5 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <param name="arg4">字符串参数 4。</param>
			/// <param name="arg5">字符串参数 5。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3, arg4, arg5);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <typeparam name="T4">字符串参数 4 的类型。</typeparam>
			/// <typeparam name="T5">字符串参数 5 的类型。</typeparam>
			/// <typeparam name="T6">字符串参数 6 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <param name="arg4">字符串参数 4。</param>
			/// <param name="arg5">字符串参数 5。</param>
			/// <param name="arg6">字符串参数 6。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3, T4, T5, T6>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4,
					T5 arg5, T6 arg6)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3, arg4, arg5, arg6);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <typeparam name="T4">字符串参数 4 的类型。</typeparam>
			/// <typeparam name="T5">字符串参数 5 的类型。</typeparam>
			/// <typeparam name="T6">字符串参数 6 的类型。</typeparam>
			/// <typeparam name="T7">字符串参数 7 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <param name="arg4">字符串参数 4。</param>
			/// <param name="arg5">字符串参数 5。</param>
			/// <param name="arg6">字符串参数 6。</param>
			/// <param name="arg7">字符串参数 7。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3, T4, T5, T6, T7>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4,
					T5 arg5, T6 arg6, T7 arg7)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <typeparam name="T4">字符串参数 4 的类型。</typeparam>
			/// <typeparam name="T5">字符串参数 5 的类型。</typeparam>
			/// <typeparam name="T6">字符串参数 6 的类型。</typeparam>
			/// <typeparam name="T7">字符串参数 7 的类型。</typeparam>
			/// <typeparam name="T8">字符串参数 8 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <param name="arg4">字符串参数 4。</param>
			/// <param name="arg5">字符串参数 5。</param>
			/// <param name="arg6">字符串参数 6。</param>
			/// <param name="arg7">字符串参数 7。</param>
			/// <param name="arg8">字符串参数 8。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3, T4, T5, T6, T7, T8>(string format, T1 arg1, T2 arg2, T3 arg3,
					T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
			}

			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <typeparam name="T4">字符串参数 4 的类型。</typeparam>
			/// <typeparam name="T5">字符串参数 5 的类型。</typeparam>
			/// <typeparam name="T6">字符串参数 6 的类型。</typeparam>
			/// <typeparam name="T7">字符串参数 7 的类型。</typeparam>
			/// <typeparam name="T8">字符串参数 8 的类型。</typeparam>
			/// <typeparam name="T9">字符串参数 9 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <param name="arg4">字符串参数 4。</param>
			/// <param name="arg5">字符串参数 5。</param>
			/// <param name="arg6">字符串参数 6。</param>
			/// <param name="arg7">字符串参数 7。</param>
			/// <param name="arg8">字符串参数 8。</param>
			/// <param name="arg9">字符串参数 9。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string format, T1 arg1, T2 arg2, T3 arg3,
					T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
			}
			
			/// <summary>
			/// 获取格式化字符串。
			/// </summary>
			/// <typeparam name="T1">字符串参数 1 的类型。</typeparam>
			/// <typeparam name="T2">字符串参数 2 的类型。</typeparam>
			/// <typeparam name="T3">字符串参数 3 的类型。</typeparam>
			/// <typeparam name="T4">字符串参数 4 的类型。</typeparam>
			/// <typeparam name="T5">字符串参数 5 的类型。</typeparam>
			/// <typeparam name="T6">字符串参数 6 的类型。</typeparam>
			/// <typeparam name="T7">字符串参数 7 的类型。</typeparam>
			/// <typeparam name="T8">字符串参数 8 的类型。</typeparam>
			/// <typeparam name="T9">字符串参数 9 的类型。</typeparam>
			/// <typeparam name="T10">字符串参数 10 的类型。</typeparam>
			/// <param name="format">字符串格式。</param>
			/// <param name="arg1">字符串参数 1。</param>
			/// <param name="arg2">字符串参数 2。</param>
			/// <param name="arg3">字符串参数 3。</param>
			/// <param name="arg4">字符串参数 4。</param>
			/// <param name="arg5">字符串参数 5。</param>
			/// <param name="arg6">字符串参数 6。</param>
			/// <param name="arg7">字符串参数 7。</param>
			/// <param name="arg8">字符串参数 8。</param>
			/// <param name="arg9">字符串参数 9。</param>
			/// <param name="arg10">字符串参数 10。</param>
			/// <returns>格式化后的字符串。</returns>
			public static string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string format, T1 arg1, T2 arg2, T3 arg3,
					T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
			{
				if (format == null)
				{
					throw new Exception("Format is invalid.");
				}

				return string.Format(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
			}

			/// <summary>
			/// 取该文本最大长度的一半，然后往后推算下一个字要多少字节，直到文本长度超出的前一个字
			/// </summary>
			/// <param name="textStr">初始文本</param>
			/// <param name="maxLen">最大长度</param>
			/// <param name="ellipsis">替换去掉文本的内容</param>
			public static string ShowTextInLimitLength(string textStr, int maxLen, string ellipsis = "...")
			{
				int len = Encoding.Default.GetBytes(textStr).Length;
				int realLength = textStr.Length;
				int limitLength = maxLen / 2;
				string limitName = "";
				while (limitLength > realLength)
				{
					limitLength--;
				}

				if (limitLength == realLength)
				{
					return textStr;
				}

				if (len > maxLen)
				{
					len = 0;
					while (len < maxLen)
					{
						limitName = textStr.Substring(0, limitLength);
						len = Encoding.Default.GetBytes(limitName).Length;
						limitLength++;
					}

					return limitName + ellipsis;
				}

				return textStr;
			}

			/// <summary>
			/// 解码字符。
			/// </summary>
			/// <param name="str"></param>
			/// <returns></returns>
			public static string Unescape(string str)
			{
				if (string.IsNullOrEmpty(str))
				{
					return null;
				}
				return System.Text.RegularExpressions.Regex.Unescape(str);
			}
			
			/// <summary>
			/// 判断字符串是否包含中文。 
			/// </summary>
			/// <param name="str"></param>
			/// <returns></returns>
			public static bool ContainsChinese(string str)
			{
				if (string.IsNullOrEmpty(str))
				{
					return false;
				}
				return System.Text.RegularExpressions.Regex.IsMatch(str, @"[\u4e00-\u9fa5]");
			}
		}
	}
}