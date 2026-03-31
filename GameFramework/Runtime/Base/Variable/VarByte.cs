// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarByte.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarByte
// ========================================================================

namespace GameFramework.Base
{
    /// <summary>
    /// byte 变量类。
    /// </summary>
    public sealed class VarByte : Variable<byte>
    {
        /// <summary>
        /// 初始化 byte 变量类的新实例。
        /// </summary>
        public VarByte()
        {
        }

        /// <summary>
        /// 初始化 byte 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarByte(byte value) : base(value)
        {
        }

        /// <summary>
        /// 从 byte 到 byte 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarByte(byte value)
        {
            return new VarByte(value);
        }

        /// <summary>
        /// 从 byte 变量类到 byte 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator byte(VarByte value)
        {
            return value.Value;
        }
    }
}
