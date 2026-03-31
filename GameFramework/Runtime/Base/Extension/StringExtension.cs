// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    StringExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 字符串的扩展实现。
// ========================================================================

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using GameFramework.Base;
using UnityEngine;

public static class StringExtension
{
    /// <summary>
    /// 空字符串数组.
    /// </summary>
    public static readonly string[] EMPTY_STRING_ARRAY =
    {
    };

    /// <summary>
    /// 分割字符串.
    /// </summary>
    /// <typeparam name="T">类型</typeparam>
    /// <param name="s">字符串</param>
    /// <param name="segment">分隔符</param>
    /// <returns></returns>
    public static T[] SplitToArray<T>(this string s, char segment = '|') where T : struct
    {
        if (string.IsNullOrEmpty(s))
        {
            return null;
        }

        try
        {
            string[] strArr = s.Split(segment);
            int count = strArr.Length;
            T[] tArray = new T[count];
            for (int i = 0; i < count; i++)
            {
                tArray[i] = (T)Convert.ChangeType(strArr[i], typeof(T));
            }

            return tArray;
        }
        catch (Exception ex)
        {
            throw new FrameworkException("{0} can't convert target {1}, {2}", s, typeof(T).Name, ex.Message);
        }
    }

    /// <summary>
    /// 将文本按行切分.
    /// </summary>
    /// <param name="sText">要切分的文本</param>
    /// <returns>按行切分后的文本</returns>
    public static string[] SplitToLines(this string sText)
    {
        List<string> texts = new List<string>();
        int position = 0;
        string rowText = null;
        while ((rowText = sText.ReadLine(ref position)) != null)
        {
            texts.Add(rowText);
        }

        return texts.ToArray();
    }

    /// <summary>
    /// 读取一行文本.
    /// </summary>
    /// <param name="text">要读取的文本</param>
    /// <param name="position">开始的位置</param>
    /// <returns>一行文本</returns>
    public static string ReadLine(this string text, ref int position)
    {
        if (text == null)
        {
            return null;
        }

        int length = text.Length;
        int offset = position;
        while (offset < length)
        {
            char ch = text[offset];
            switch (ch)
            {
                case '\r':
                case '\n':
                    string str = text.Substring(position, offset - position);
                    position = offset + 1;
                    if (((ch == '\r') && (position < length)) && (text[position] == '\n'))
                    {
                        position++;
                    }

                    return str;

                default:
                    offset++;

                    break;
            }
        }

        if (offset > position)
        {
            string str = text.Substring(position, offset - position);
            position = offset;

            return str;
        }

        return null;
    }

    /// <summary>
    /// 分割字符串为特定类型.
    /// </summary>
    /// <param name="s">字符串</param>
    /// <param name="segment">分隔符</param>
    /// <returns>返回字符串</returns>
    public static string[] SplitToArray(this string s, char segment = '|')
    {
        if (string.IsNullOrEmpty(s))
        {
            return null;
        }

        string[] array = s.Split(segment);
        for (int i = 0, len = array.Length; i < len; ++i)
        {
            array[i] = array[i].Trim();
        }

        return array;
    }

    /// <summary>
    ///  字符串首字母大写.
    /// </summary>
    /// <param name="s">字符串</param>
    /// <returns>返回字符串</returns>
    public static string ToTitleCase(this string s)
    {
        return System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(s);
    }

    private const string nullStr = "NULL"; // 表格中空的单元格在导表时会被转换成NULL，python导表脚本中进行修改！
    private const string nullStr_s = "null";
    private const char sharpStr = '#';
    private const string _Str1 = "-1";
    private const string ggN = "\\n";
    private const string gN = "\n";

    /// <summary>
    /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换int类型。
    /// </summary>
    /// <param name="spliteData">需要执行扩展方法的string数组</param>
    /// <param name="index">索引位置</param>
    public static int GetInt32(this string[] spliteData, ref int index)
    {
        if (spliteData == null || index < 0 || index >= spliteData.Length)
            return -1;
        
        string NumberStr = spliteData[index++];
        if (string.IsNullOrEmpty(NumberStr) || NumberStr == nullStr)
            return -1;
        
        int s = int.Parse(NumberStr, System.Globalization.NumberStyles.Float);
        return s;
    }

    /// <summary>
    /// 自定义扩展方法：string数组读取index位置的字符串数据，并返回
    /// </summary>
    /// <param name="spliteData">需要执行扩展方法的string数组</param>
    /// <param name="index">索引位置</param>
    public static string GetString(this string[] spliteData, ref int index)
    {
        string NumberStr = spliteData[index++];
        string strTemp = NumberStr.Equals(nullStr_s) || NumberStr.Equals(_Str1) || NumberStr.Equals(nullStr)
            ? string.Empty
            : NumberStr;
        if (strTemp.Contains(ggN))
        {
            return strTemp.Replace(ggN, gN);
        }

        return strTemp;
    }


    /// <summary>
    /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换Float类型。
    /// </summary>
    /// <param name="spliteData">需要执行扩展方法的string数组</param>
    /// <param name="index">索引位置</param>
    public static float GetFloat(this string[] spliteData, ref int index)
    {
        if (spliteData == null || index < 0 || index >= spliteData.Length)
            return -1.0f;
        
        string NumberStr = spliteData[index++];
        if (string.IsNullOrEmpty(NumberStr) || NumberStr == nullStr)
            return -1.0f;
        
        return float.Parse(NumberStr);
    }


    /// <summary>
    /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换int数组类型。
    /// </summary>
    /// <param name="spliteData">需要执行扩展方法的string数组</param>
    /// <param name="index">索引位置</param>
    public static int[] GetIntArray(this string[] spliteData, ref int index)
    {
        string[] ss = spliteData[index++].Split(sharpStr);
        int[] v = new int[ss.Length];
        for (int i = 0; i < ss.Length; ++i)
        {
            string NumberStr = ss[i];
            if (NumberStr == nullStr)
                v[i] = -1;
            else
                v[i] = int.Parse(NumberStr, System.Globalization.NumberStyles.Float);
        }

        return v;
    }

    /// <summary>
    /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换Float数组类型。
    /// </summary>
    /// <param name="spliteData">需要执行扩展方法的string数组</param>
    /// <param name="index">索引位置</param>
    public static float[] GetFloatArray(this string[] spliteData, ref int index)
    {
        string[] ss = spliteData[index++].Split(sharpStr);
        float[] v = new float[ss.Length];
        for (int i = 0; i < ss.Length; ++i)
        {
            string NumberStr = ss[i];
            if (NumberStr == nullStr)
                v[i] = -1.0f;
            else
                v[i] = float.Parse(ss[i]);
        }

        return v;
    }


    /// <summary>
    /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换string数组类型。
    /// </summary>
    /// <param name="spliteData">需要执行扩展方法的string数组</param>
    /// <param name="index">索引位置</param>
    public static string[] GetStringArray(this string[] spliteData, ref int index)
    {
        string[] ss = spliteData[index++].Split(sharpStr);
        return ss;
    }

    /// <summary>
    /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换Bool类型。
    /// </summary>
    /// <param name="spliteData">需要执行扩展方法的string数组</param>
    /// <param name="index">索引位置</param>
    public static bool GetBoolArray(this string[] spliteData, ref int index)
    {
        if (spliteData == null || index < 0 || index >= spliteData.Length)
            return false;

        string NumberStr = spliteData[index++];
        if (NumberStr == null)
            return false;

        string low = NumberStr.ToLower();
        if (low == "true" || low == "1")
        {
            return true;
        }

        return false;
    }

    // 扰码所用的=队列，暂时有32个扰码。
    private readonly static int[] secretkeys = new int[]
    {
        -2453,
        1323,
        2136,
        -5745,
        1238,
        -2033,
        2056,
        3656,
        1471,
        2306,
        3335,
        -2506,
        5383,
        -4553,
        -1996,
        -1535,
        1765,
        1132,
        1324,
        -1325,
        1548,
        1657,
        1731,
        1445,
        1137,
        1396,
        1276,
        1468,
        -1321,
        1274,
        1682,
        1121,
    };

    public static int? ToInt32(this string str)
    {
        int value = 0;
        bool isOK = int.TryParse(str, out value);
        if (isOK)
            return value;
        else
            Debug.LogError("类型转换发生错误：StringEx::ToInt32('" + str + "');");
        return null;
    }

    public static float? ToFloat(this string str)
    {
        float value = 0f;
        bool isOK = float.TryParse(str, out value);
        if (isOK)
            return value;
        else
            Debug.LogError("类型转换发生错误：StringEx::ToFloat('" + str + "');");
        return null;
    }

    public static bool? ToBool(this string str)
    {
        bool value = false;
        bool isOK = bool.TryParse(str, out value);
        if (isOK)
            return value;
        else
            Debug.LogError("类型转换发生错误：StringEx::ToFloat('" + str + "');");
        return null;
    }


    public static unsafe void ToUpperEx(this string str)
    {
        fixed (char* pfixed = str)
            for (char* p = pfixed; *p != 0; p++)
            {
                *p = char.ToUpper(*p);
            }
    }

    public static string ToLowerEx(this string str)
    {
        return str?.ToLower();
    }

    public static unsafe bool IsContainLabelEX(this string str)
    {
        Regex reg = new Regex("<[^>]*>");
        Match m = reg.Match(str);
        if (m.Success)
            return true;
        return false;
    }

    /// <summary>
    /// 去除所有的标签
    /// </summary>
    /// <param name="str"></param>
    public static unsafe string FilterLabelEX(this string str)
    {
        return Regex.Replace(str, @"<[^>]*>", string.Empty, RegexOptions.IgnoreCase);
    }

    /// <summary>
    /// 过滤字符串 只保留 汉字 数字 字母 下划线
    /// </summary>
    /// <param name="str"></param>
    public static unsafe string FilterStrEX(this string str)
    {
        string strRet = "";
        MatchCollection results = Regex.Matches(str, "[A-Za-z0-9_\u4e00-\u9fa5-]+");
        foreach (var v in results)
        {
            strRet += v.ToString();
        }

        return strRet;
    }

    /// <summary>
    /// 获取字符串的真实长度 汉字算2 英文算1 数字算1 
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static unsafe int GetStrLen(this string str)
    {
        if (str.Length == 0)
            return 0;
        ASCIIEncoding ascii = new ASCIIEncoding();
        int tempLen = 0;
        byte[] s = ascii.GetBytes(str);
        for (int i = 0; i < s.Length; i++)
        {
            if ((int)s[i] == 63)
                tempLen += 2;
            else
                tempLen += 1;
        }

        return tempLen; // Encoding.Default.GetBytes(str).Length;
    }


    /// <summary>
    /// 字符串加密
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static unsafe string Encrypt(this string str)
    {
        fixed (char* pfixed = str)
        {
            //// 移动
            if (str.Length > 2)
            {
                char start = *pfixed;
                char end = *(pfixed + str.Length - 1);
                *pfixed = end;
                *(pfixed + str.Length - 1) = start;
            }

            // 加密
            int pos = 0;
            for (char* p = pfixed; *p != 0; p++)
            {
                int xx = *p;
                xx = xx ^ secretkeys[pos];
                *p = (char)xx;
                if (++pos >= secretkeys.Length)
                    pos = 0;
            }
        }

        return str;
    }

    /// <summary>
    /// 字符串解密
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static unsafe string Decrypt(this string str)
    {
        fixed (char* pfixed = str)
        {
            // 解密
            int pos = 0;
            for (char* p = pfixed; *p != 0; p++)
            {
                int xx = *p;
                xx = xx ^ secretkeys[pos];
                *p = (char)xx;
                if (++pos >= secretkeys.Length)
                    pos = 0;
            }

            // 移动
            if (str.Length > 2)
            {
                char start = *pfixed;
                char end = *(pfixed + str.Length - 1);
                *pfixed = end;
                *(pfixed + str.Length - 1) = start;
            }
        }

        return str;
    }

    /// <summary>
    /// 是否包含子字符串;
    /// </summary>
    /// <param name="subtext">子字符串</param>
    /// <returns>True:包含子字符串 False:不包含字符串</returns>
    public static bool ContainString(this string text, string subtext)
    {
        if (null == text || null == subtext)
            return false;

        int length = text.Length;
        int sublength = subtext.Length;

        if (length <= 0 || sublength <= 0)
            return false;

        if (length < sublength)
            return false;

        bool isContain = false;

        for (int i = 0; i < length; i++)
        {
            if (length - i < sublength)
                break;

            if (text[i] == subtext[0])
            {
                int j = 1;
                for (; j < sublength; j++)
                {
                    if (text[i + j] != subtext[j])
                        break;
                }

                if (j >= subtext.Length)
                {
                    isContain = true;
                    break;
                }
            }
        }

        return isContain;
    }
}