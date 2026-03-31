// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarUShort.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarUShort
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// ushort 变量类。
    /// </summary>
    public sealed class VarUShort : Variable<ushort>
    {
        /// <summary>
        /// 初始化 ushort 变量类的新实例。
        /// </summary>
        public VarUShort()
        {
        }

        /// <summary>
        /// 初始化 ushort 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarUShort(ushort value) : base(value)
        {
        }

        /// <summary>
        /// 从 ushort 到 ushort 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarUShort(ushort value)
        {
            return new VarUShort(value);
        }

        /// <summary>
        /// 从 ushort 变量类到 ushort 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator ushort(VarUShort value)
        {
            return value.Value;
        }
    }
}
