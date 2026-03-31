// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ByteExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 字节操作扩展。
// ========================================================================

using System.Text;

namespace GameFramework.Base
{
    public static class ByteExtension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="b"></param>
        /// <returns></returns>
        public static string ToHex(this byte b)
        {
            return b.ToString("X2");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static string ToHex(this byte[] bytes)
        {
            StringBuilder string_builder = new StringBuilder();
            foreach (byte b in bytes)
                string_builder.Append(b.ToString("X2"));

            return string_builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string ToHex(this byte[] bytes, string format)
        {
            StringBuilder string_builder = new StringBuilder();
            foreach (byte b in bytes)
                string_builder.Append(b.ToString(format));

            return string_builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="offset"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static string ToHex(this byte[] bytes, int offset, int count)
        {
            StringBuilder string_builder = new StringBuilder();
            for (int i = offset; i < offset + count; ++i)
                string_builder.Append(bytes[i].ToString("X2"));

            return string_builder.ToString();
        }
    }
}