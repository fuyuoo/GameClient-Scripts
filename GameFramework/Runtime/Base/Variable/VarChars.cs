// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarChars.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarChars
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// char[] 变量类。
    /// </summary>
    public sealed class VarChars : Variable<char[]>
    {
        /// <summary>
        /// 初始化 char[] 变量类的新实例。
        /// </summary>
        public VarChars()
        {
        }

        /// <summary>
        /// 初始化 char[] 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarChars(char[] value) : base(value)
        {
        }

        /// <summary>
        /// 从 char[] 到 char[] 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarChars(char[] value)
        {
            return new VarChars(value);
        }

        /// <summary>
        /// 从 char[] 变量类到 char[] 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator char[](VarChars value)
        {
            return value.Value;
        }
    }
}
