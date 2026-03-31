// using System;
// using System.Text;
// using System.Text.RegularExpressions;
// using UnityEngine;
//
// /// <summary>
// /// 全局的 String类的扩展
// /// </summary>
// public static class StringEx
// {
//     // 扰码所用的=队列，暂时有32个扰码。
//     private readonly static int[] secretkeys = new int[]
//     {
//         -2453,
//         1323,
//         2136,
//         -5745,
//         1238,
//         -2033,
//         2056,
//         3656,
//         1471,
//         2306,
//         3335,
//         -2506,
//         5383,
//         -4553,
//         -1996,
//         -1535,
//         1765,
//         1132,
//         1324,
//         -1325,
//         1548,
//         1657,
//         1731,
//         1445,
//         1137,
//         1396,
//         1276,
//         1468,
//         -1321,
//         1274,
//         1682,
//         1121,
//     };
//
//     public static int? ToInt32(this string str)
//     {
//         int value = 0;
//         bool isOK = int.TryParse(str, out value);
//         if (isOK)
//             return value;
//         else
//             GameLog.LogError("类型转换发生错误：StringEx::ToInt32('" + str + "');");
//         return null;
//     }
//
//     public static float? ToFloat(this string str)
//     {
//         float value = 0f;
//         bool isOK = float.TryParse(str, out value);
//         if (isOK)
//             return value;
//         else
//             GameLog.LogError("类型转换发生错误：StringEx::ToFloat('" + str + "');");
//         return null;
//     }
//
//     public static bool? ToBool(this string str)
//     {
//         bool value = false;
//         bool isOK = bool.TryParse(str, out value);
//         if (isOK)
//             return value;
//         else
//             GameLog.LogError("类型转换发生错误：StringEx::ToFloat('" + str + "');");
//         return null;
//     }
//
//
//     public static unsafe void ToUpperEx(this string str)
//     {
//         fixed (char* pfixed = str)
//             for (char* p = pfixed; *p != 0; p++)
//             {
//                 *p = char.ToUpper(*p);
//             }
//     }
//
//     public static unsafe void ToLowerEx(this string str)
//     {
//         fixed (char* pfixed = str)
//             for (char* p = pfixed; *p != 0; p++)
//             {
//                 *p = char.ToLower(*p);
//             }
//     }
//
//     public static unsafe bool IsContainLabelEX(this string str)
//     {
//         Regex reg = new Regex("<[^>]*>");
//         Match m = reg.Match(str);
//         if (m.Success)
//             return true;
//         return false;
//     }
//
//     /// <summary>
//     /// 去除所有的标签
//     /// </summary>
//     /// <param name="str"></param>
//     public static unsafe string FilterLabelEX(this string str)
//     {
//         return Regex.Replace(str, @"<[^>]*>", string.Empty, RegexOptions.IgnoreCase);
//     }
//
//     /// <summary>
//     /// 过滤字符串 只保留 汉字 数字 字母 下划线
//     /// </summary>
//     /// <param name="str"></param>
//     public static unsafe string FilterStrEX(this string str)
//     {
//         string strRet = "";
//         MatchCollection results = Regex.Matches(str, "[A-Za-z0-9_\u4e00-\u9fa5-]+");
//         foreach (var v in results)
//         {
//             strRet += v.ToString();
//         }
//         return strRet;
//     }
//
//     /// <summary>
//     /// 获取字符串的真实长度 汉字算2 英文算1 数字算1 
//     /// </summary>
//     /// <param name="str"></param>
//     /// <returns></returns>
//     public static unsafe int GetStrLen(this string str)
//     {
//         if (str.Length == 0)
//             return 0;
//         ASCIIEncoding ascii = new ASCIIEncoding();
//         int tempLen = 0;
//         byte[] s = ascii.GetBytes(str);
//         for (int i = 0; i < s.Length; i++)
//         {
//             if ((int)s[i] == 63)
//                 tempLen += 2;
//             else
//                 tempLen += 1;
//         }
//         return tempLen;// Encoding.Default.GetBytes(str).Length;
//     }
//
//
//
//     /// <summary>
//     /// 字符串加密
//     /// </summary>
//     /// <param name="str"></param>
//     /// <returns></returns>
//     public static unsafe string Encrypt(this string str)
//     {
//         fixed (char* pfixed = str)
//         {
//             //// 移动
//             if (str.Length > 2)
//             {
//                 char start = *pfixed;
//                 char end = *(pfixed + str.Length - 1);
//                 *pfixed = end;
//                 *(pfixed + str.Length - 1) = start;
//             }
//             // 加密
//             int pos = 0;
//             for (char* p = pfixed; *p != 0; p++)
//             {
//                 int xx = *p;
//                 xx = xx ^ secretkeys[pos];
//                 *p = (char)xx;
//                 if (++pos >= secretkeys.Length)
//                     pos = 0;
//             }
//         }
//         return str;
//     }
//
//     /// <summary>
//     /// 字符串解密
//     /// </summary>
//     /// <param name="str"></param>
//     /// <returns></returns>
//     public static unsafe string Decrypt(this string str)
//     {
//         fixed (char* pfixed = str)
//         {
//             // 解密
//             int pos = 0;
//             for (char* p = pfixed; *p != 0; p++)
//             {
//                 int xx = *p;
//                 xx = xx ^ secretkeys[pos];
//                 *p = (char)xx;
//                 if (++pos >= secretkeys.Length)
//                     pos = 0;
//             }
//             // 移动
//             if (str.Length > 2)
//             {
//                 char start = *pfixed;
//                 char end = *(pfixed + str.Length - 1);
//                 *pfixed = end;
//                 *(pfixed + str.Length - 1) = start;
//             }
//         }
//         return str;
//     }
//
//     /// <summary>
//     /// 是否包含子字符串;
//     /// </summary>
//     /// <param name="subtext">子字符串</param>
//     /// <returns>True:包含子字符串 False:不包含字符串</returns>
//     public static bool ContainString(this string text, string subtext)
//     {
//         if (null == text || null == subtext)
//             return false;
//
//         int length = text.Length;
//         int sublength = subtext.Length;
//
//         if (length <= 0 || sublength <= 0)
//             return false;
//
//         if (length < sublength)
//             return false;
//
//         bool isContain = false;
//
//         for (int i = 0; i < length; i++)
//         {
//             if (length - i < sublength)
//                 break;
//
//             if (text[i] == subtext[0])
//             {
//                 int j = 1;
//                 for (; j < sublength; j++)
//                 {
//                     if (text[i + j] != subtext[j])
//                         break;
//                 }
//
//                 if (j >= subtext.Length)
//                 {
//                     isContain = true;
//                     break;
//                 }
//             }
//         }
//
//         return isContain;
//     }
//
//
//
//     //public static int[] ToIntArray(this string str)
//     //{
//     //    return null;
//     //}
// }
