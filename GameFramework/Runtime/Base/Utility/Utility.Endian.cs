// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Utitity.Endian.cs
// Time:        2021-06-23 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 辅助加密工具辅助类。
// ========================================================================

using System;

namespace GameFramework.Base
{
	public static partial class Utility
	{
         public static class Endian
        {
            private static readonly bool LITTLE_ENDIAN;

            static Endian()
            {
                LITTLE_ENDIAN = BitConverter.IsLittleEndian;
            }

            /// <summary>
            /// Check if is little endian
            /// </summary>
            public static bool IsLittleEndian => LITTLE_ENDIAN;

            /// <summary>
            /// Check if is big endian
            /// </summary>
            public static bool IsBigEndian => !LITTLE_ENDIAN;

            /// <summary>
            /// convert big endian bytes to int
            /// </summary>
            /// <param name="buf">big endian buf</param>
            /// <param name="offset">start offset in buf</param>
            /// <returns></returns>
            public static int FromBytesBigEndian(byte[] buf, int offset)
            {
                if (null == buf)
                    throw new ArgumentNullException(nameof(buf), "buf is null");

                if (offset >= buf.Length)
                    throw new ArgumentOutOfRangeException(nameof(offset), "offset >= buf.Length");

                if (offset > buf.Length - 4)
                    throw new ArgumentException("offset + 4 > buf.Length", nameof(offset));

                if (IsLittleEndian)
                    return buf[offset] << 24 | buf[offset + 1] << 16 | buf[offset + 2] << 8 | buf[offset + 3];

                return buf[offset] | buf[offset + 1] << 8 | buf[offset + 2] << 16 | buf[offset + 3] << 24;
            }

            /// <summary>
            /// save value to buf in big endian
            /// </summary>
            /// <param name="buf">big endian buf</param>
            /// <param name="offset">start offset in buf</param>
            /// <param name="value">input value</param>
            public static void ToBytesBigEndian(byte[] buf, int offset, int value)
            {
                if (null == buf)
                    throw new ArgumentNullException(nameof(buf), "buf is null");

                if (offset >= buf.Length)
                    throw new ArgumentOutOfRangeException(nameof(offset), "offset >= buf.Length");

                if (offset > buf.Length - 4)
                    throw new ArgumentException("offset + 4 > buf.Length", nameof(offset));

                if (IsLittleEndian)
                {
                    buf[offset] = (byte)(value >> 24);
                    buf[offset + 1] = (byte)(value >> 16);
                    buf[offset + 2] = (byte)(value >> 8);
                    buf[offset + 3] = (byte)value;
                }
                else
                {
                    buf[offset] = (byte)value;
                    buf[offset + 1] = (byte)(value >> 8);
                    buf[offset + 2] = (byte)(value >> 16);
                    buf[offset + 3] = (byte)(value >> 24);
                }
            }
        }
	}
}