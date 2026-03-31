// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarUInt.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarUInt
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// uint 变量类。
    /// </summary>
    public sealed class VarUInt : Variable<uint>
    {
        /// <summary>
        /// 初始化 uint 变量类的新实例。
        /// </summary>
        public VarUInt()
        {
        }

        /// <summary>
        /// 初始化 uint 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarUInt(uint value) : base(value)
        {
        }

        /// <summary>
        /// 从 uint 到 uint 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarUInt(uint value)
        {
            return new VarUInt(value);
        }

        /// <summary>
        /// 从 uint 变量类到 uint 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator uint(VarUInt value)
        {
            return value.Value;
        }
    }
}
