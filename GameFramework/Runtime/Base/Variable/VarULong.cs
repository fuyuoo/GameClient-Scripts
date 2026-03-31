// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarULong.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarULong
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// ulong 变量类。
    /// </summary>
    public sealed class VarULong : Variable<ulong>
    {
        /// <summary>
        /// 初始化 ulong 变量类的新实例。
        /// </summary>
        public VarULong()
        {
        }

        /// <summary>
        /// 初始化 ulong 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarULong(ulong value) : base(value)
        {
        }

        /// <summary>
        /// 从 ulong 到 ulong 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarULong(ulong value)
        {
            return new VarULong(value);
        }

        /// <summary>
        /// 从 ulong 变量类到 ulong 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator ulong(VarULong value)
        {
            return value.Value;
        }
    }
}
