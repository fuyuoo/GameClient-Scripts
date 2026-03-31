// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarSByte.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarSByte
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// sbyte 变量类。
    /// </summary>
    public sealed class VarSByte : Variable<sbyte>
    {
        /// <summary>
        /// 初始化 sbyte 变量类的新实例。
        /// </summary>
        public VarSByte()
        {
        }

        /// <summary>
        /// 初始化 sbyte 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarSByte(sbyte value) : base(value)
        {
        }

        /// <summary>
        /// 从 sbyte 到 sbyte 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarSByte(sbyte value)
        {
            return new VarSByte(value);
        }

        /// <summary>
        /// 从 sbyte 变量类到 sbyte 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator sbyte(VarSByte value)
        {
            return value.Value;
        }
    }
}
