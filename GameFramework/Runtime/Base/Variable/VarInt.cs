// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarInt.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarInt
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// int 变量类。
    /// </summary>
    public sealed class VarInt : Variable<int>
    {
        /// <summary>
        /// 初始化 int 变量类的新实例。
        /// </summary>
        public VarInt()
        {
        }

        /// <summary>
        /// 初始化 int 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarInt(int value) : base(value)
        {
        }

        /// <summary>
        /// 从 int 到 int 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarInt(int value)
        {
            return new VarInt(value);
        }

        /// <summary>
        /// 从 int 变量类到 int 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator int(VarInt value)
        {
            return value.Value;
        }
    }
}
