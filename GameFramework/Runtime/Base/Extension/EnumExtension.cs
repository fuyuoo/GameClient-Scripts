// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EnumExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 枚举的扩展实现。
// ========================================================================

using System;
using UnityEngine;

public static class EnumExtension
{
    /// <summary>转换为枚举(该函数效率低下)</summary>
    /// <typeparam name="T">枚举类型</typeparam>
    /// <param name="val">值</param>
    /// <param name="ignoreCase">是否忽略大小写</param>
    /// <returns></returns>
    public static T ToEnum<T>(this int val, bool ignoreCase = true)
    {
        try
        {
            return (T)Enum.Parse(typeof(T), val.ToString(), ignoreCase);
        }
        catch (Exception)
        {
            Debug.LogError($"{val} is invalid enum value.");
            return default(T);
        }
    }

    /// <summary>转换为枚举(该函数效率低下)</summary>
    /// <typeparam name="T">枚举类型</typeparam>
    /// <param name="val">值</param>
    /// <param name="ignoreCase">是否忽略大小写</param>
    /// <returns></returns>
    public static T ToEnum<T>(this string val, bool ignoreCase = true)
    {
        try
        {
            return (T)Enum.Parse(typeof(T), val, ignoreCase);
        }
        catch (Exception)
        {
            Debug.LogError($"{val} is invalid enum value.");
            return default(T);
        }
    }
}