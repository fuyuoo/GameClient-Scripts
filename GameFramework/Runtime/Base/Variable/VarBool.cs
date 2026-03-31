// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarBool.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarBool
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// bool 变量类。
    /// </summary>
    public sealed class VarBool : Variable<bool>
    {
        /// <summary>
        /// 初始化 bool 变量类的新实例。
        /// </summary>
        public VarBool()
        {
        }

        /// <summary>
        /// 初始化 bool 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarBool(bool value) : base(value)
        {
        }

        /// <summary>
        /// 从 bool 到 bool 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarBool(bool value)
        {
            return new VarBool(value);
        }

        /// <summary>
        /// 从 bool 变量类到 bool 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator bool(VarBool value)
        {
            return value.Value;
        }
    }
}
