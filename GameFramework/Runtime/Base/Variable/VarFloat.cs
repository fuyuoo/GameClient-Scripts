// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarFloat.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarFloat
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// float 变量类。
    /// </summary>
    public sealed class VarFloat : Variable<float>
    {
        /// <summary>
        /// 初始化 float 变量类的新实例。
        /// </summary>
        public VarFloat()
        {
        }

        /// <summary>
        /// 初始化 float 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarFloat(float value) : base(value)
        {
        }

        /// <summary>
        /// 从 float 到 float 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarFloat(float value)
        {
            return new VarFloat(value);
        }

        /// <summary>
        /// 从 float 变量类到 float 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator float(VarFloat value)
        {
            return value.Value;
        }
    }
}
