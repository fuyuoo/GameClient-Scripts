// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarLong.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarLong
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// long 变量类。
    /// </summary>
    public sealed class VarLong : Variable<long>
    {
        /// <summary>
        /// 初始化 long 变量类的新实例。
        /// </summary>
        public VarLong()
        {
        }

        /// <summary>
        /// 初始化 long 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarLong(long value) : base(value)
        {
        }

        /// <summary>
        /// 从 long 到 long 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarLong(long value)
        {
            return new VarLong(value);
        }

        /// <summary>
        /// 从 long 变量类到 long 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator long(VarLong value)
        {
            return value.Value;
        }
    }
}
