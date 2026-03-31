// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ArrayExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 数组类的扩展实现。
// ========================================================================

using System;
using System.Text;

public static class ArrayExtension
{
    /// <summary>
    /// 合并数组。
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array1"></param>
    /// <param name="array2"></param>
    /// <returns></returns>
    public static T[] Merge<T>(this T[] array1, T[] array2)
    {
        T[] result = new T[array1.Length + array2.Length];
        array1.CopyTo(result, 0);
        array2.CopyTo(result, array1.Length);

        return result;
    }

    /// <summary>
    /// 数组转换至指定类型。
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <returns></returns>
    public static T[] To<T>(this object[] array)
    {
        int len = array.Length;
        T[] returnList = new T[len];
        for (int i = 0; i < len; i++)
        {
            if (array[i] is T)
            {
                returnList[i] = (T)array[i];
            }
            else
            {
                throw new InvalidCastException($"Cannot cast {array[i].GetType()} to {typeof(T)}");
            }
        }

        return returnList;
    }

    /// <summary>
    /// 随机数组。
    /// 采用Fisher-Yates洗牌算法，确保每个元素都有相等的概率出现在任意位置。
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    public static void Shuffle<T>(params T[] array)
    {
        if (array == null || array.Length <= 1) return;

        for (var i = array.Length - 1; i > 0; i--)
        {
            var j = UnityEngine.Random.Range(0, i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }

    /// <summary>
    /// 获取随机元素。
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <returns></returns>
    public static T GetRandom<T>(params T[] array)
    {
        return array[UnityEngine.Random.Range(0, array.Length)];
    }

    /// <summary>
    /// 判断数组是否为空。
    /// </summary>
    /// <param name="array"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static Boolean IsNullOrEmpty<T>(this T[] array)
    {
        return array == null || array.Length <= 0;
    }

    /// <summary>
    /// 将数组转换为字符串数字格式。
    /// </summary>
    /// <param name="array"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static String ArrayToString<T>(this T[] array)
    {
        if (array == null || array.Length <= 0)
        {
            return null;
        }

        var sb = new StringBuilder();
        var count = array.Length;
        sb.Append('[');
        for (var i = 0; i < count; i++)
        {
            sb.Append(array[i]);
            sb.Append(',');
        }

        sb.Append(']');
        return sb.ToString();
    }
}