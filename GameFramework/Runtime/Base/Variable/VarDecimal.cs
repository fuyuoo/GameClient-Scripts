// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarDecimal.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarDecimal
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// decimal 变量类。
    /// </summary>
    public sealed class VarDecimal : Variable<decimal>
    {
        /// <summary>
        /// 初始化 decimal 变量类的新实例。
        /// </summary>
        public VarDecimal()
        {
        }

        /// <summary>
        /// 初始化 decimal 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarDecimal(decimal value) : base(value)
        {
        }

        /// <summary>
        /// 从 decimal 到 decimal 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarDecimal(decimal value)
        {
            return new VarDecimal(value);
        }

        /// <summary>
        /// 从 decimal 变量类到 decimal 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator decimal(VarDecimal value)
        {
            return value.Value;
        }
    }
}
