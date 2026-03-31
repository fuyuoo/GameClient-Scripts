// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarShort.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarShort
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// short 变量类。
    /// </summary>
    public sealed class VarShort : Variable<short>
    {
        /// <summary>
        /// 初始化 short 变量类的新实例。
        /// </summary>
        public VarShort()
        {
        }

        /// <summary>
        /// 初始化 short 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarShort(short value) : base(value)
        {
        }

        /// <summary>
        /// 从 short 到 short 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarShort(short value)
        {
            return new VarShort(value);
        }

        /// <summary>
        /// 从 short 变量类到 short 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator short(VarShort value)
        {
            return value.Value;
        }
    }
}
