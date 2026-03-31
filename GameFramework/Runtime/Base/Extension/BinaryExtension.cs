// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BinaryExtension.cs
// Time:        2022-07-01 17:09:39
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BinaryExtension
// ========================================================================

using System;
using System.IO;
using GameFramework.Kernel;

namespace GameFramework.Base
{
    public static class BinaryExtension
    {
        private static readonly byte[] s_CachedBytes = new byte[byte.MaxValue + 1];

        /// <summary>
        /// 从二进制流读取编码后的 32 位有符号整数。
        /// </summary>
        /// <param name="binaryReader">要读取的二进制流。</param>
        /// <returns>读取的 32 位有符号整数。</returns>
        public static int Read7BitEncodedInt32(this BinaryReader binaryReader)
        {
            int value = 0;
            int shift = 0;
            byte b;
            do
            {
                if (shift >= 35)
                {
                    throw new FrameworkException("7 bit encoded int is invalid.");
                }

                b = binaryReader.ReadByte();
                value |= (b & 0x7f) << shift;
                shift += 7;
            }
            while ((b & 0x80) != 0);

            return value;
        }

        /// <summary>
        /// 向二进制流写入编码后的 32 位有符号整数。
        /// </summary>
        /// <param name="binaryWriter">要写入的二进制流。</param>
        /// <param name="value">要写入的 32 位有符号整数。</param>
        public static void Write7BitEncodedInt32(this BinaryWriter binaryWriter, int value)
        {
            uint num = (uint) value;
            while (num >= 0x80)
            {
                binaryWriter.Write((byte) (num | 0x80));
                num >>= 7;
            }

            binaryWriter.Write((byte) num);
        }

        /// <summary>
        /// 从二进制流读取编码后的 32 位无符号整数。
        /// </summary>
        /// <param name="binaryReader">要读取的二进制流。</param>
        /// <returns>读取的 32 位无符号整数。</returns>
        public static uint Read7BitEncodedUInt32(this BinaryReader binaryReader)
        {
            return (uint) Read7BitEncodedInt32(binaryReader);
        }

        /// <summary>
        /// 向二进制流写入编码后的 32 位无符号整数。
        /// </summary>
        /// <param name="binaryWriter">要写入的二进制流。</param>
        /// <param name="value">要写入的 32 位无符号整数。</param>
        public static void Write7BitEncodedUInt32(this BinaryWriter binaryWriter, uint value)
        {
            Write7BitEncodedInt32(binaryWriter, (int) value);
        }

        /// <summary>
        /// 从二进制流读取编码后的 64 位有符号整数。
        /// </summary>
        /// <param name="binaryReader">要读取的二进制流。</param>
        /// <returns>读取的 64 位有符号整数。</returns>
        public static long Read7BitEncodedInt64(this BinaryReader binaryReader)
        {
            long value = 0L;
            int shift = 0;
            byte b;
            do
            {
                if (shift >= 70)
                {
                    throw new FrameworkException("7 bit encoded int is invalid.");
                }

                b = binaryReader.ReadByte();
                value |= (b & 0x7fL) << shift;
                shift += 7;
            }
            while ((b & 0x80) != 0);

            return value;
        }

        /// <summary>
        /// 向二进制流写入编码后的 64 位有符号整数。
        /// </summary>
        /// <param name="binaryWriter">要写入的二进制流。</param>
        /// <param name="value">要写入的 64 位有符号整数。</param>
        public static void Write7BitEncodedInt64(this BinaryWriter binaryWriter, long value)
        {
            ulong num = (ulong) value;
            while (num >= 0x80)
            {
                binaryWriter.Write((byte) (num | 0x80));
                num >>= 7;
            }

            binaryWriter.Write((byte) num);
        }

        /// <summary>
        /// 从二进制流读取编码后的 64 位无符号整数。
        /// </summary>
        /// <param name="binaryReader">要读取的二进制流。</param>
        /// <returns>读取的 64 位无符号整数。</returns>
        public static ulong Read7BitEncodedUInt64(this BinaryReader binaryReader)
        {
            return (ulong) Read7BitEncodedInt64(binaryReader);
        }

        /// <summary>
        /// 向二进制流写入编码后的 64 位无符号整数。
        /// </summary>
        /// <param name="binaryWriter">要写入的二进制流。</param>
        /// <param name="value">要写入的 64 位无符号整数。</param>
        public static void Write7BitEncodedUInt64(this BinaryWriter binaryWriter, ulong value)
        {
            Write7BitEncodedInt64(binaryWriter, (long) value);
        }

        /// <summary>
        /// 从二进制流读取加密字符串。
        /// </summary>
        /// <param name="binaryReader">要读取的二进制流。</param>
        /// <param name="encryptBytes">密钥数组。</param>
        /// <returns>读取的字符串。</returns>
        public static string ReadEncryptedString(this BinaryReader binaryReader, byte[] encryptBytes)
        {
            byte length = binaryReader.ReadByte();
            if (length <= 0)
            {
                return null;
            }

            for (byte i = 0; i < length; i++)
            {
                s_CachedBytes[i] = binaryReader.ReadByte();
            }
            
            EncryptionUtility.GetSelfXorBytes(s_CachedBytes, 0, length, encryptBytes);
            string value = Utility.Convert.GetString(s_CachedBytes, 0, length);
            Array.Clear(s_CachedBytes, 0, length);

            return value;
        }
        
        /// <summary>
        /// 从二进制流读取字符串。
        /// </summary>
        /// <param name="binaryReader">要读取的二进制流。</param>
        /// <returns>读取的字符串。</returns>
        public static string ReadStringV2(this BinaryReader binaryReader)
        {
            byte length = binaryReader.ReadByte();
            if (length <= 0)
            {
                return null;
            }

            for (byte i = 0; i < length; i++)
            {
                s_CachedBytes[i] = binaryReader.ReadByte();
            }

            string value = Utility.Convert.GetString(s_CachedBytes, 0, length);
            Array.Clear(s_CachedBytes, 0, length);

            return value;
        }

        /// <summary>
        /// 向二进制流写入加密字符串。
        /// </summary>
        /// <param name="binaryWriter">要写入的二进制流。</param>
        /// <param name="value">要写入的字符串。</param>
        /// <param name="encryptBytes">密钥数组。</param>
        public static void WriteEncryptedString(this BinaryWriter binaryWriter, string value, byte[] encryptBytes)
        {
            if (string.IsNullOrEmpty(value))
            {
                binaryWriter.Write((byte) 0);

                return;
            }

            int length = Utility.Convert.GetBytes(value, s_CachedBytes);
            if (length > byte.MaxValue)
            {
                throw new FrameworkException(Utility.Text.Format("String '{0}' is too long.", value));
            }

            EncryptionUtility.GetSelfXorBytes(s_CachedBytes, encryptBytes);
            binaryWriter.Write((byte) length);
            binaryWriter.Write(s_CachedBytes, 0, length);
        }

        /// <summary>
        /// 向二进制流文件中写入写入字符串。
        /// </summary>
        /// <param name="binaryWriter"></param>
        /// <param name="value"></param>
        /// <exception cref="FrameworkException"></exception>
        public static void WriteStringV2(this BinaryWriter binaryWriter, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                binaryWriter.Write((byte) 0);
                return;
            }

            int length = Utility.Convert.GetBytes(value, s_CachedBytes);
            if (length > byte.MaxValue)
            {
                throw new FrameworkException(Utility.Text.Format("String '{0}' is too long.", value));
            }

            binaryWriter.Write((byte) length);
            binaryWriter.Write(s_CachedBytes, 0, length);
        }
        
        /// <summary>
        /// Read all bytes from stream by len
        /// </summary>
        /// <param name="fs">input stream</param>
        /// <param name="buffer">target buffer</param>
        /// <param name="len">len</param>
        /// <returns>false when buffer.Length less than len</returns>
        public static bool ReadAllByLen(this Stream fs, byte[] buffer, int len)
        {
            if (buffer.Length < len)
                return false;

            int num_to_read = len;
            int num_read = 0;

            while (num_to_read > 0)
            {
                int read = fs.Read(buffer, num_read, num_to_read);

                // end of file
                if (0 == read)
                    break;

                num_read += read;
                num_to_read -= read;
            }

            return true;
        }
    }
}
