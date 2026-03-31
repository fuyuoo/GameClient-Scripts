// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BitConverterExtension.cs
// Time:        2022-06-14 12:08:13
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BitConverterExtension
// ========================================================================

using System;
using System.Linq;
using System.Net;
using System.Text;

namespace GameFramework.Base
{
    /// <summary>
    /// 对BitConverter进行方法扩展
    /// </summary>
    public static class BitConverterExtension
    {
        /// <summary>
        /// 得到数值的网络字节序（大端模式）的字节数组
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static byte[] GetBytesNetwork(this short num)
        {
            return BitConverter.GetBytes(IPAddress.HostToNetworkOrder(num));
        }

        public static byte[] GetBytesNetwork(this ushort num)
        {
            return ((short) num).GetBytesNetwork();
        }

        public static byte[] GetBytesNetwork(this int num)
        {
            return BitConverter.GetBytes(IPAddress.HostToNetworkOrder(num));
        }

        public static byte[] GetBytesNetwork(this uint num)
        {
            return ((int) num).GetBytesNetwork();
        }

        public static byte[] GetBytesNetwork(this long num)
        {
            return BitConverter.GetBytes(IPAddress.HostToNetworkOrder(num));
        }

        public static byte[] GetBytesNetwork(this ulong num)
        {
            return ((long) num).GetBytesNetwork();
        }

        public static byte[] GetBytesNetwork(this float num)
        {
            return BitConverter.GetBytes(num).Reverse().ToArray();
        }

        public static byte[] GetBytesNetwork(this double num)
        {
            return BitConverter.GetBytes(num).Reverse().ToArray();
        }

        public static byte[] GetBytesUTF8(this string value)
        {
            return Encoding.UTF8.GetBytes(value);
        }

        /// <summary>
        /// 将网络字节序（大端模式）的字节数组转成本地字节序（小端模式）的数值
        /// </summary>
        public static short ToInt16ByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            return IPAddress.NetworkToHostOrder(BitConverter.ToInt16(networkBytes, startIndex));
        }

        public static ushort ToUInt16ByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            if (networkBytes == null || startIndex < 0 || startIndex + 1 >= networkBytes.Length)
                throw new ArgumentOutOfRangeException(nameof(startIndex));
            
            return (ushort) ((networkBytes[startIndex++] << 8) | networkBytes[startIndex]);
        }

        public static int ToInt32ByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            return IPAddress.NetworkToHostOrder(BitConverter.ToInt32(networkBytes, startIndex));
        }

        public static uint ToUInt32ByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            if (networkBytes == null || startIndex < 0 || startIndex + 3 >= networkBytes.Length)
                throw new ArgumentOutOfRangeException(nameof(startIndex));
            
            return (uint) ((networkBytes[startIndex++] << 24) | (networkBytes[startIndex++] << 16) | (networkBytes[startIndex++] << 8) | networkBytes[startIndex]);
        }

        public static long ToInt64ByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            return IPAddress.NetworkToHostOrder(BitConverter.ToInt64(networkBytes, startIndex));
        }

        public static ulong ToUInt64ByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            if (networkBytes == null || startIndex < 0 || startIndex + 7 >= networkBytes.Length)
                throw new ArgumentOutOfRangeException(nameof(startIndex));
            
            return (ulong) ((networkBytes[startIndex++] << 56) | (networkBytes[startIndex++] << 48) | (networkBytes[startIndex++] << 40) | (networkBytes[startIndex++] << 32) |
                            (networkBytes[startIndex++] << 24) | (networkBytes[startIndex++] << 16) | (networkBytes[startIndex++] << 8) | networkBytes[startIndex]);
        }

        public static float ToFloatByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            return BitConverter.ToSingle(CopyAndReverse(networkBytes, startIndex, 4), 0);
        }

        /// <summary>
        /// 拷贝反转
        /// </summary>
        private static byte[] CopyAndReverse(byte[] networkBytes, int startIndex, int len)
        {
            byte[] bs = new byte[len];
            for (int i = 0; i < len; i++)
            {
                bs[len - 1 - i] = networkBytes[startIndex + i]; //反转拷贝
            }

            return bs;
        }

        public static double ToDoubleByNetworkBytes(this byte[] networkBytes, int startIndex)
        {
            return BitConverter.ToDouble(CopyAndReverse(networkBytes, startIndex, 8), 0);
        }

        public static string GetStringUTF8(this byte[] value, int startIndex, int count)
        {
            return Encoding.UTF8.GetString(value, startIndex, count);
        }
    }
}
