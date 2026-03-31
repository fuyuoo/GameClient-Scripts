using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

#region ===== 从MsgPack-cli拷贝过来的代码，用来获取float和doble类型的byte字节数据(序列化时使用) =====
// float = single = Float32Bits       
// doble = Double = Float64Bits
// safe accessor of Single/Double's underlying byte.
// This code is borrowed from MsgPack-Cli https://github.com/msgpack/msgpack-cli
[StructLayout(LayoutKind.Explicit)]
internal struct Float32Bits
{
    [FieldOffset(0)]
    public readonly float Value;

    [FieldOffset(0)]
    public readonly Byte Byte0;

    [FieldOffset(1)]
    public readonly Byte Byte1;

    [FieldOffset(2)]
    public readonly Byte Byte2;

    [FieldOffset(3)]
    public readonly Byte Byte3;

    public Float32Bits(float value)
    {
        this = default(Float32Bits);
        this.Value = value;
    }

    public Float32Bits(byte[] bigEndianBytes, int offset)
    {
        this = default(Float32Bits);

        //if (BitConverter.IsLittleEndian)
        //{
        //    this.Byte0 = bigEndianBytes[offset + 3];
        //    this.Byte1 = bigEndianBytes[offset + 2];
        //    this.Byte2 = bigEndianBytes[offset + 1];
        //    this.Byte3 = bigEndianBytes[offset];
        //}
        //else
        //{
        this.Byte0 = bigEndianBytes[offset];
        this.Byte1 = bigEndianBytes[offset + 1];
        this.Byte2 = bigEndianBytes[offset + 2];
        this.Byte3 = bigEndianBytes[offset + 3];
        //}
    }
}

[StructLayout(LayoutKind.Explicit)]
internal struct Float64Bits
{
    [FieldOffset(0)]
    public readonly double Value;

    [FieldOffset(0)]
    public readonly Byte Byte0;

    [FieldOffset(1)]
    public readonly Byte Byte1;

    [FieldOffset(2)]
    public readonly Byte Byte2;

    [FieldOffset(3)]
    public readonly Byte Byte3;

    [FieldOffset(4)]
    public readonly Byte Byte4;

    [FieldOffset(5)]
    public readonly Byte Byte5;

    [FieldOffset(6)]
    public readonly Byte Byte6;

    [FieldOffset(7)]
    public readonly Byte Byte7;

    public Float64Bits(double value)
    {
        this = default(Float64Bits);
        this.Value = value;
    }

    public Float64Bits(byte[] bigEndianBytes, int offset)
    {
        this = default(Float64Bits);

        //if (BitConverter.IsLittleEndian)
        //{
        //    this.Byte0 = bigEndianBytes[offset + 7];
        //    this.Byte1 = bigEndianBytes[offset + 6];
        //    this.Byte2 = bigEndianBytes[offset + 5];
        //    this.Byte3 = bigEndianBytes[offset + 4];
        //    this.Byte4 = bigEndianBytes[offset + 3];
        //    this.Byte5 = bigEndianBytes[offset + 2];
        //    this.Byte6 = bigEndianBytes[offset + 1];
        //    this.Byte7 = bigEndianBytes[offset];
        //}
        //else
        //{
        this.Byte0 = bigEndianBytes[offset];
        this.Byte1 = bigEndianBytes[offset + 1];
        this.Byte2 = bigEndianBytes[offset + 2];
        this.Byte3 = bigEndianBytes[offset + 3];
        this.Byte4 = bigEndianBytes[offset + 4];
        this.Byte5 = bigEndianBytes[offset + 5];
        this.Byte6 = bigEndianBytes[offset + 6];
        this.Byte7 = bigEndianBytes[offset + 7];
        //}
    }
}
#endregion

/// <summary>
/// 数据类型的标记位，用来确认读取字节的方式
/// </summary>
public static class ByteFlag
{
    public static byte UInt8 = 1;
    public static byte UInt16 = 2;
    public static byte UInt32 = 3;
    public static byte UInt64 = 4;
    public static byte Int8 = 5;
    public static byte Int16 = 6;
    public static byte Int32 = 7;
    public static byte Int64 = 8;
    public static byte List = 9;
    public static byte FixExt4 = 10;
    public static byte FixExt8 = 11;
    public static byte Ext8 = 12;
    public static byte Nil = 13;
}

// DateTime 使用的辅助类
internal static class DateTimeConstants
{
    internal static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    internal const long BclSecondsAtUnixEpoch = 62135596800;
    internal const int NanosecondsPerTick = 100;
}

/// <summary>
/// 对List<byte>类型以及byte[]进行的扩展，方便List在AddRange的时候获取对应类型的Byte数组，例如：string类型获取byte数组需要额处理些东西！以及扩展byte[]，方便读取数据
/// </summary>
public static class ByteListEx
{
    public static readonly Encoding UTF8 = new UTF8Encoding(false);

    public static void WriteByte(this byte[] bytes, byte value, ref int offset)
    {
        bytes[offset + 0] = value;
        offset += 1;
    }

    public static byte ReadByte(this byte[] bytes, ref int offset)
    {
        byte value = bytes[offset + 0];
        offset += 1;
        return value;
    }

    public static void WriteInt16Big(this byte[] bytes, short value, ref int offset)
    {
        bytes[offset + 0] = unchecked((byte)(value >> 8));
        bytes[offset + 1] = unchecked((byte)value);
        offset += 2;
    }

    public static short ReadInt16Big(this byte[] bytes, ref int offset)
    {
        short value = unchecked((short)(bytes[offset + 0] << 8 |
                                                          bytes[offset + 1]));
        offset += 2;
        return value;
    }

    public static void WriteInt16(this byte[] bytes, short value, ref int offset)
    {
        bytes[offset + 0] = unchecked((byte)value);
        bytes[offset +1] = unchecked((byte)(value >> 8));
        offset += 2;
    }

    public static short ReadInt16(this byte[] bytes, ref int offset)
    {
        short value = unchecked((short)(bytes[offset + 0]  |
                                                          bytes[offset + 1] << 8));
        offset += 2;
        return value;
    }

    public static void WriteUInt16(this byte[] bytes, ushort value, ref int offset)
    {
        bytes[offset + 0] = unchecked((byte)(value >> 8));
        bytes[offset + 1] = unchecked((byte)value);
        offset += 2;
    }

    public static ushort ReadUInt16(this byte[] bytes, ref int offset)
    {
        ushort value = unchecked((ushort)(bytes[offset + 0] << 8 |
                                                              bytes[offset + 1] ));
        offset += 2;
        return value;
    }
    
    /// <summary>
    /// 修正后的writeInt32，变长的，不是固定4字节，最终占用字节数 小于等于4字节
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="value"></param>
    /// <param name="offset"></param>
    public static void WriteInt32Fixed(this byte[] bytes, int value, ref int offset)
    {
        if (value > 0)
        {
            if (value <= byte.MaxValue)
            {
                bytes[offset + 0] = ByteFlag.UInt8;
                bytes[offset + 1] = unchecked((byte)value);
                offset += 2;
            }
            else if (value <= ushort.MaxValue)
            {
                bytes[offset + 0] = ByteFlag.UInt16;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                offset += 3;
            }
            else
            {
                bytes[offset + 0] = ByteFlag.UInt32;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                bytes[offset + 3] = unchecked((byte)(value >> 16));
                bytes[offset + 4] = unchecked((byte)(value >> 24));
                offset += 5;
            }
        }
        else
        {
            if (sbyte.MinValue <= value)
            {
                bytes[offset + 0] = ByteFlag.Int8;
                bytes[offset + 1] = unchecked((byte)value);
                offset += 2;
            }
            else if (short.MinValue <= value)
            {
                bytes[offset + 0] = ByteFlag.Int16;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                offset += 3;
            }
            else
            {
                bytes[offset + 0] = ByteFlag.Int32;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                bytes[offset + 3] = unchecked((byte)(value >> 16));
                bytes[offset + 4] = unchecked((byte)(value >> 24));
                offset += 5;
            }
        }
    }

    /// <summary>
    /// 修正后的ReadInt32，从变长的字节数组中读取int值，字节数组长度不是固定4字节，最终数据占用字节数 小于等于4字节 参见：WriteInt32Fixed
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="offset"></param>
    /// <returns></returns>
    public static int ReadInt32Fixed(this byte[] bytes, ref int offset)
    {
        byte flag = bytes[offset];
        Int32 value = flag;
        if (flag == ByteFlag.UInt8)
        {
            value = unchecked((Int32)(byte)(bytes[offset + 1]));
            offset += 2;
        }
        else if (flag == ByteFlag.Int8)
        {
            value = unchecked((Int32)(sbyte)(bytes[offset + 1]));
            offset += 2;
        }
        else if (flag == ByteFlag.UInt16)
        {
            value = unchecked((Int32)((UInt16)bytes[offset + 1] |
                                                     (UInt16)bytes[offset + 2] << 8));
            offset += 3;
        }
        else if (flag == ByteFlag.Int16)
        {
            value = unchecked((Int32)(Int16)(bytes[offset + 1] |
                                                    (Int16)bytes[offset + 2] << 8));
            offset += 3;
        }
        else if (flag == ByteFlag.UInt32)
        {
            value = unchecked((Int32)((UInt32)(bytes[offset + 1]) |
                                                    ((UInt32)bytes[offset + 2] << 8) |
                                                    ((UInt32)bytes[offset + 3] << 16) |
                                                    ((UInt32)bytes[offset + 4] << 24)));
            offset += 5;
        }
        else if (flag == ByteFlag.Int32)
        {
            value = unchecked((Int32)((Int32)(bytes[offset + 1]) |
                                                   ((Int32)bytes[offset + 2] << 8) |
                                                   ((Int32)bytes[offset + 3] << 16) |
                                                   ((Int32)bytes[offset + 4] << 24)));
            offset += 5;
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：数据标记Flag未定义，参见ByteFlag定义。 ByteFlag:{0}", flag));
        }
        return value;
    }

    /// <summary>
    /// 以固定4字节的形式将int32写入数据流 ，大端
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="value"></param>
    /// <param name="offset"></param>
    public static void WriteInt32Big(this byte[] bytes, int value, ref int offset)
    {
        bytes[offset + 0] = unchecked((byte)(value >> 24));
        bytes[offset + 1] = unchecked((byte)(value >> 16));
        bytes[offset + 2] = unchecked((byte)(value >> 8));
        bytes[offset + 3] = unchecked((byte)value);
        offset += 4;
    }

    /// <summary>
    /// 固定按照4字节从数据流中读取Int32数据，按照大端的顺序
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="offset"></param>
    /// <returns></returns>
    public static int ReadInt32Big(this byte[] bytes, ref int offset)
    {
        int value = unchecked((Int32)((Int32)(bytes[offset + 0] << 24) |
                                                  ((Int32)bytes[offset + 1] << 16 ) |
                                                  ((Int32)bytes[offset + 2] << 8) |
                                                  ((Int32)bytes[offset + 3] )));
        offset += 4;
        return value;
    }

    public static void WriteUInt32Fixed(this byte[] bytes, uint value, ref int offset)
    {
        if (value <= byte.MaxValue)
        {
            bytes[offset + 0] = ByteFlag.UInt8;
            bytes[offset + 1] = unchecked((byte)value);
            offset += 2;
        }
        else if (value <= ushort.MaxValue)
        {
            bytes[offset + 0] = ByteFlag.UInt16;
            bytes[offset + 1] = unchecked((byte)value);
            bytes[offset + 2] = unchecked((byte)(value >> 8));
            offset += 3;
        }
        else
        {
            bytes[offset + 0] = ByteFlag.UInt32;
            bytes[offset + 1] = unchecked((byte)value);
            bytes[offset + 2] = unchecked((byte)(value >> 8));
            bytes[offset + 3] = unchecked((byte)(value >> 16));
            bytes[offset + 4] = unchecked((byte)(value >> 24));
            offset += 5;
        }
    }

    public static UInt32 ReadUInt32Fixed(this byte[] bytes, ref int offset)
    {
        byte flag = bytes[offset];
        UInt32 value = flag;
        if (flag == ByteFlag.UInt8)
        {
            value = unchecked((UInt32)(bytes[offset + 1]));
            offset += 2;
        }
        else if (flag == ByteFlag.UInt16)
        {
            value = unchecked((UInt32)bytes[offset + 1] | (UInt32)bytes[offset + 2] << 8);
            offset += 3;
        }
        else if (flag == ByteFlag.UInt32)
        {
            value = unchecked((UInt32)((UInt32)bytes[offset + 1] | (UInt32)bytes[offset + 2] << 8 | (UInt32)bytes[offset + 3] << 16 | (UInt32)bytes[offset + 4] << 24));
            offset += 5;
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：数据标记Flag未定义，参见ByteFlag定义。 ByteFlag:{1}", flag));
        }
        return value;
    }

    public static void WriteInt64Fixed(this byte[] bytes, long value, ref int offset)
    {
        if (value > 0)
        {
            if (value <= byte.MaxValue)
            {
                bytes[offset + 0] = ByteFlag.UInt8;
                bytes[offset + 1] = unchecked((byte)value);
                offset += 2;
            }
            else if (value <= ushort.MaxValue)
            {
                bytes[offset + 0] = ByteFlag.UInt16;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                offset += 3;
            }
            else if (value <= uint.MaxValue)
            {
                bytes[offset + 0] = ByteFlag.UInt32;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                bytes[offset + 3] = unchecked((byte)(value >> 16));
                bytes[offset + 4] = unchecked((byte)(value >> 24));
                offset += 5;
            }
            else
            {
                bytes[offset + 0] = ByteFlag.UInt64;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                bytes[offset + 3] = unchecked((byte)(value >> 16));
                bytes[offset + 4] = unchecked((byte)(value >> 24));
                bytes[offset + 5] = unchecked((byte)(value >> 32));
                bytes[offset + 6] = unchecked((byte)(value >> 40));
                bytes[offset + 7] = unchecked((byte)(value >> 48));
                bytes[offset + 8] = unchecked((byte)(value >> 56));
                offset += 9;
            }
        }
        else
        {
            if (sbyte.MinValue <= value)
            {
                bytes[offset + 0] = ByteFlag.Int8;
                bytes[offset + 1] = unchecked((byte)value);
                offset += 2;
            }
            else if (short.MinValue <= value)
            {
                bytes[offset + 0] = ByteFlag.Int16;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                offset += 3;
            }
            else if (int.MinValue <= value)
            {
                bytes[offset + 0] = ByteFlag.Int32;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                bytes[offset + 3] = unchecked((byte)(value >> 16));
                bytes[offset + 4] = unchecked((byte)(value >> 24));
                offset += 5;
            }
            else
            {
                bytes[offset + 0] = ByteFlag.Int64;
                bytes[offset + 1] = unchecked((byte)value);
                bytes[offset + 2] = unchecked((byte)(value >> 8));
                bytes[offset + 3] = unchecked((byte)(value >> 16));
                bytes[offset + 4] = unchecked((byte)(value >> 24));
                bytes[offset + 5] = unchecked((byte)(value >> 32));
                bytes[offset + 6] = unchecked((byte)(value >> 40));
                bytes[offset + 7] = unchecked((byte)(value >> 48));
                bytes[offset + 8] = unchecked((byte)(value >> 56));
                offset += 9;
            }
        }
    }

    public static long ReadInt64Fixed(this byte[] bytes, ref int offset)
    {
        byte flag = bytes[offset];
        long value = flag;
        if (flag == ByteFlag.UInt8)
        {
            value = unchecked((Int64)(byte)(bytes[offset + 1]));
            offset += 2;
        }
        else if (flag == ByteFlag.Int8)
        {
            value = unchecked((Int64)(sbyte)(bytes[offset + 1]));
            offset += 2;
        }
        else if (flag == ByteFlag.UInt16)
        {
            value = unchecked((Int64)((UInt16)bytes[offset + 1] |
                                                     (UInt16)bytes[offset + 2] << 8));
            offset += 3;
        }
        else if (flag == ByteFlag.Int16)
        {
            value = unchecked((Int64)(Int16)(bytes[offset + 1] |
                                                    (Int16)bytes[offset + 2] << 8));
            offset += 3;
        }
        else if (flag == ByteFlag.UInt32)
        {
            value = unchecked((Int64)((UInt32)(bytes[offset + 1]) |
                                                    ((UInt32)bytes[offset + 2] << 8) |
                                                    ((UInt32)bytes[offset + 3] << 16) |
                                                    ((UInt32)bytes[offset + 4] << 24)));
            offset += 5;
        }
        else if (flag == ByteFlag.Int32)
        {
            value = unchecked((Int64)((Int32)(bytes[offset + 1]) |
                                                   ((Int32)bytes[offset + 2] << 8) |
                                                   ((Int32)bytes[offset + 3] << 16) |
                                                   ((Int32)bytes[offset + 4] << 24)));
            offset += 5;
        }
        else if (flag == ByteFlag.UInt64)
        {
            value = unchecked((Int64)((UInt64)bytes[offset + 1] |
                                                     (UInt64)bytes[offset + 2] << 8 |
                                                     (UInt64)bytes[offset + 3] << 16 |
                                                     (UInt64)bytes[offset + 4] << 24 |
                                                     (UInt64)bytes[offset + 5] << 32 |
                                                     (UInt64)bytes[offset + 6] << 40 |
                                                     (UInt64)bytes[offset + 7] << 48 |
                                                     (UInt64)bytes[offset + 8] << 56));
            offset += 9;
        }
        else if (flag == ByteFlag.Int64)
        {
            value = unchecked((Int64)((Int64)bytes[offset + 1] |
                                                     (Int64)bytes[offset + 2] << 8 |
                                                     (Int64)bytes[offset + 3] << 16 |
                                                     (Int64)bytes[offset + 4] << 24 |
                                                     (Int64)bytes[offset + 5] << 32 |
                                                     (Int64)bytes[offset + 6] << 40 |
                                                     (Int64)bytes[offset + 7] << 48 |
                                                     (Int64)bytes[offset + 8] << 56));
            offset += 9;
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：数据标记Flag未定义，参见ByteFlag定义。 ByteFlag:{1}", flag));
        }
        return value;
    }

    public static void WriteUInt64Fixed(this byte[] bytes, ulong value, ref int offset)
    {
        if (value <= byte.MaxValue)
        {
            bytes[offset + 0] = ByteFlag.UInt8;
            bytes[offset + 1] = unchecked((byte)value);
            offset += 2;
        }
        else if (value <= ushort.MaxValue)
        {
            bytes[offset + 0] = ByteFlag.UInt16;
            bytes[offset + 1] = unchecked((byte)value);
            bytes[offset + 2] = unchecked((byte)(value >> 8));
            offset += 3;
        }
        else if (value <= uint.MaxValue)
        {
            bytes[offset + 0] = ByteFlag.UInt32;
            bytes[offset + 1] = unchecked((byte)value);
            bytes[offset + 2] = unchecked((byte)(value >> 8));
            bytes[offset + 3] = unchecked((byte)(value >> 16));
            bytes[offset + 4] = unchecked((byte)(value >> 24));
            offset += 5;
        }
        else
        {
            bytes[offset + 0] = ByteFlag.UInt64;
            bytes[offset + 1] = unchecked((byte)value);
            bytes[offset + 2] = unchecked((byte)(value >> 8));
            bytes[offset + 3] = unchecked((byte)(value >> 16));
            bytes[offset + 4] = unchecked((byte)(value >> 24));
            bytes[offset + 5] = unchecked((byte)(value >> 32));
            bytes[offset + 6] = unchecked((byte)(value >> 40));
            bytes[offset + 7] = unchecked((byte)(value >> 48));
            bytes[offset + 8] = unchecked((byte)(value >> 56));
            offset += 9;
        }
    }

    public static UInt64 ReadUInt64Fixed(this byte[] bytes, ref int offset)
    {
        byte flag = bytes[offset];
        UInt64 value = flag;
        if (flag == ByteFlag.UInt8)
        {
            value = unchecked((UInt64)(bytes[offset + 1]));
            offset += 2;
        }
        else if (flag == ByteFlag.UInt16)
        {
            value = unchecked((UInt64)bytes[offset + 1] | (UInt64)bytes[offset + 2] << 8);
            offset += 3;
        }
        else if (flag == ByteFlag.UInt32)
        {
            value = unchecked((UInt64)bytes[offset + 1] | (UInt64)bytes[offset + 2] << 8 | (UInt64)bytes[offset + 3] << 16 | (UInt64)bytes[offset + 4] << 24);
            offset += 5;
        }
        else if (flag == ByteFlag.UInt64)
        {
            value = unchecked((UInt64)bytes[offset + 1] | (UInt64)bytes[offset + 2] << 8 | (UInt64)bytes[offset + 3] << 16 | (UInt64)bytes[offset + 4] << 24 |
                                          (UInt64)bytes[offset + 5] << 32 | (UInt64)bytes[offset + 6] << 40 | (UInt64)bytes[offset + 7] << 48 | (UInt64)bytes[offset + 8] << 56);
            offset += 9;
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：数据标记Flag未定义，参见ByteFlag定义。 ByteFlag:{1}", flag));
        }
        return value;
    }

    // True:123  False:132
    public static void WriteBooleanFixed(this byte[] bytes, bool value, ref int offset)
    {
        bytes[offset + 0] = value ? unchecked((byte)123) : unchecked((byte)132);
        offset += 1;
    }

    // True:123  False:132
    public static bool ReadBooleanFixed(this byte[] bytes, ref int offset)
    {
        bool value = bytes[offset + 0] == 123;     // True:123  False:132
        offset += 1;
        return value;
    }

    public static void WriteStringFixed(this byte[] bytes, string str, ref int offset)
    {
        //int len = UTF8.GetMaxByteCount(str.Length);
        byte[] val = UTF8.GetBytes(str);
        bytes.WriteUInt16((ushort)val.Length, ref offset);
        Buffer.BlockCopy(val, 0, bytes, offset, val.Length);
        offset += val.Length;
    }

    public static string ReadStringFixed(this byte[] bytes, ref int offset)
    {
        UInt16 strLen = bytes.ReadUInt16(ref offset);
        string value = UTF8.GetString(bytes, offset, strLen);
        offset += strLen;
        return value;
    }


    public static void WriteEnumFixed(this byte[] bytes, int value, ref int offset)
    {
        // 枚举类型全部转成Int32.
        bytes.WriteInt32Fixed(value, ref offset);
    }

    public static int ReadEnumFixed(this byte[] bytes, ref int offset)
    {
        return bytes.ReadInt32Fixed(ref offset);
    }

    public static void WriteFloatFixed(this byte[] bytes, float value, ref int offset)
    {
        var num = new Float32Bits(value);
        bytes[offset + 0] = num.Byte0;
        bytes[offset + 1] = num.Byte1;
        bytes[offset + 2] = num.Byte2;
        bytes[offset + 3] = num.Byte3;
        offset += 4;
    }

    public static float ReadFloatFixed(this byte[] bytes, ref int offset)
    {
        Float32Bits temp = new Float32Bits(bytes, offset);
        float value = temp.Value;
        offset += 4;
        return value;
    }

    public static void WriteDoubleFixed(this byte[] bytes, double value, ref int offset)
    {
        var num = new Float64Bits(value);
        bytes[offset + 0] = num.Byte0;
        bytes[offset + 1] = num.Byte1;
        bytes[offset + 2] = num.Byte2;
        bytes[offset + 3] = num.Byte3;
        bytes[offset + 4] = num.Byte4;
        bytes[offset + 5] = num.Byte5;
        bytes[offset + 6] = num.Byte6;
        bytes[offset + 7] = num.Byte7;
        offset += 8;
    }

    public static double ReadDoubleFixed(this byte[] bytes, ref int offset)
    {
        Float64Bits temp = new Float64Bits(bytes, offset);
        double value = temp.Value;
        offset += 8;
        return value;
    }

    public static void WriteListFixed<T>(this byte[] bytes, List<T> value, ref int offset)
    {
        int count = value.Count;
        // 写入数据长度
        bytes.WriteInt32Fixed(count, ref offset);
        // 根据类型写入数据
        if (typeof(T) == typeof(Int32))
        {
            for (int i = 0; i < count; i++)
            {
                bytes.WriteInt32Fixed(unchecked((Int32)(object)value[i]), ref offset);
            }
        }
        else if (typeof(T) == typeof(string))
        {
            for (int i = 0; i < count; i++)
            {
                bytes.WriteStringFixed(unchecked((string)(object)value[i]), ref offset);
            }
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：WriteList没有实现类型为[{0}]的List序列化操作。", typeof(T)));
        }
    }

    public static void ReadListFixed<T>(this byte[] bytes, List<T> targetList, ref int offset)
    {
        // 读取数据长度
        int count = bytes.ReadInt32Fixed(ref offset);
        // 根据类型写入数据
        if (typeof(T) == typeof(Int32))
        {
            for (int i = 0; i < count; i++)
            {
                targetList.Add(unchecked((T)(object)bytes.ReadInt32Fixed(ref offset)));
            }
        }
        else if (typeof(T) == typeof(string))
        {
            for (int i = 0; i < count; i++)
            {
                targetList.Add(unchecked((T)(object)bytes.ReadStringFixed(ref offset)));
            }
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：ReadList没有实现类型为[{0}]的List序列化操作。", typeof(T)));
        }
    }

    public static void WriteArrayFixed<T>(this byte[] bytes, T[] value, ref int offset)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }
        
        int count = value.Length;
        // 写入数据长度
        bytes.WriteInt32Fixed(count, ref offset);
        // 根据类型写入数据
        if (typeof(T) == typeof(Int32))
        {
            for (int i = 0; i < count; i++)
            {
                bytes.WriteInt32Fixed(unchecked((Int32)(object)value[i]), ref offset);
            }
        }
        else if (typeof(T) == typeof(string))
        {
            for (int i = 0; i < count; i++)
            {
                bytes.WriteStringFixed(unchecked((string)(object)value[i]), ref offset);
            }
        }
        else if (typeof(T) == typeof(Int32?))
        {
            for (int i = 0; i < count; i++)
            {
                bytes.WriteInt32NullFixed(unchecked((Int32?)(object)value[i]), ref offset);
            }
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：WriteList没有实现类型为[{0}]的List序列化操作。", typeof(T)));
        }
    }

    public static void ReadArrayFixed<T>(this byte[] bytes, T[] targetArray, ref int offset, int startArrayIndex = 0)
    {
        // 读取数据长度
        int count = bytes.ReadInt32Fixed(ref offset);
        // 数组容量检查
        if (startArrayIndex + count > targetArray.Length)
        {
            throw new IndexOutOfRangeException(string.Format("数组从起始索引{0}开始向后的容量不够容纳数据长度[{1}], 建议使用List<T>", startArrayIndex, count));
        }
        // 根据类型写入数据
        if (typeof(T) == typeof(Int32))
        {
            for (int i = startArrayIndex; i < count; i++)
            {
                targetArray[i] = unchecked((T)(object)bytes.ReadInt32Fixed(ref offset));
            }
        }
        else if (typeof(T) == typeof(string))
        {
            for (int i = startArrayIndex; i < count; i++)
            {
                targetArray[i] = unchecked((T)(object)bytes.ReadStringFixed(ref offset));
            }
        }
        else if (typeof(T) == typeof(Int32?))
        {
            for (int i = 0; i < count; i++)
            {
                targetArray[i] = unchecked((T)(object)bytes.ReadInt32NullFixed(ref offset));
            }
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效的数据类型：ReadList没有实现类型为[{0}]的List序列化操作。", typeof(T)));
        }
    }




    public static void WriteDictionaryFixed<T1, T2>(this byte[] bytes, Dictionary<T1, T2> dic, ref int offset)
    {
        int count = dic.Count;
        // 写入数据长度
        bytes.WriteInt32Fixed(count, ref offset);
        // 循环写入数据
        foreach (var item in dic)
        {
            T1 key = item.Key;
            T2 value = item.Value;
            // 先写入Key
            if (typeof(T1) == typeof(Int32))
            {
                bytes.WriteInt32Fixed(unchecked((Int32)(object)key), ref offset);
            }
            else if (typeof(T1) == typeof(string))
            {
                bytes.WriteStringFixed(unchecked((string)(object)key), ref offset);
            }
            else
            {
                throw new InvalidOperationException(string.Format("无效的数据类型：WriteDictionary没有实现类型为[{0}]的List序列化操作。", typeof(T1)));
            }
            
            // 然后写入value
            if (typeof(T2) == typeof(Int32))
            {
                bytes.WriteInt32Fixed(unchecked((Int32)(object)key), ref offset);
            }
            else if (typeof(T2) == typeof(string))
            {
                bytes.WriteStringFixed(unchecked((string)(object)key), ref offset);
            }
            else
            {
                throw new InvalidOperationException(string.Format("无效的数据类型：WriteDictionary没有实现类型为[{0}]的List序列化操作。", typeof(T2)));
            }
        }
    }

    public static void ReadDictionaryFixed<T1, T2>(this byte[] bytes, Dictionary<T1, T2> targetDic, ref int offset)
    {
        // 读取数据长度
        int count = bytes.ReadInt32Fixed(ref offset);
        for (int i = 0; i < count; i++)
        {
            T1 key = default(T1);
            T2 value = default(T2);
            // 读取key赋值
            if (typeof(T1) == typeof(Int32))
            {
                key = unchecked((T1)(object)bytes.ReadInt32Fixed(ref offset));
            }
            else if (typeof(T1) == typeof(string))
            {
                key = unchecked((T1)(object)bytes.ReadStringFixed(ref offset));
            }
            else
            {
                throw new InvalidOperationException(string.Format("无效的数据类型：ReadDictionary 没有实现类型为[{0}]的List序列化操作。", typeof(T1)));
            }
            
            // 读取value值
            if (typeof(T2) == typeof(Int32))
            {
                value = unchecked((T2)(object)bytes.ReadInt32Fixed(ref offset));
            }
            else if (typeof(T2) == typeof(string))
            {
                value = unchecked((T2)(object)bytes.ReadStringFixed(ref offset));
            }
            else
            {
                throw new InvalidOperationException(string.Format("无效的数据类型：ReadDictionary 没有实现类型为[{0}]的List序列化操作。", typeof(T2)));
            }
            
            targetDic.Add(key, value);
        }
    }

    // Timestamp spec
    // https://github.com/msgpack/msgpack/pull/209
    // FixExt4(-1) => seconds |  [1970-01-01 00:00:00 UTC, 2106-02-07 06:28:16 UTC) range
    // FixExt8(-1) => nanoseconds + seconds | [1970-01-01 00:00:00.000000000 UTC, 2514-05-30 01:53:04.000000000 UTC) range
    // Ext8(12,-1) => nanoseconds + seconds | [-584554047284-02-23 16:59:44 UTC, 584554051223-11-09 07:00:16.000000000 UTC) range
    /// <summary>
    /// 注意这里使用的DateTime将被序列化转换成UniversalTime（世界时间），Read反序列化操作之后根据需要转换到LocalTime本地时间。
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="dateTime"></param>
    /// <param name="offset"></param>
    public static void WriteDateTimeFixed(this byte[] bytes, DateTime dateTime, ref int offset)
    {
        dateTime = dateTime.ToUniversalTime();

        var secondsSinceBclEpoch = dateTime.Ticks / TimeSpan.TicksPerSecond;
        var seconds = secondsSinceBclEpoch - DateTimeConstants.BclSecondsAtUnixEpoch;
        var nanoseconds = (dateTime.Ticks % TimeSpan.TicksPerSecond) * DateTimeConstants.NanosecondsPerTick;

        if ((seconds >> 34) == 0)
        {
            var data64 = unchecked((ulong)((nanoseconds << 34) | seconds));
            if ((data64 & 0xffffffff00000000L) == 0)
            {
                // timestamp 32(seconds in 32-bit unsigned int)
                var data32 = (UInt32)data64;
                bytes[offset] = ByteFlag.FixExt4;
                bytes[offset + 1] = unchecked((byte)data32);
                bytes[offset + 2] = unchecked((byte)(data32 >> 8));
                bytes[offset + 3] = unchecked((byte)(data32 >> 16));
                bytes[offset + 4] = unchecked((byte)(data32 >> 24));
                offset += 5;
            }
            else
            {
                // timestamp 64(nanoseconds in 30-bit unsigned int | seconds in 34-bit unsigned int)
                bytes[offset] = ByteFlag.FixExt8;
                bytes[offset + 1] = unchecked((byte)data64);
                bytes[offset + 2] = unchecked((byte)(data64 >> 8));
                bytes[offset + 3] = unchecked((byte)(data64 >> 16));
                bytes[offset + 4] = unchecked((byte)(data64 >> 24));
                bytes[offset + 5] = unchecked((byte)(data64 >> 32));
                bytes[offset + 6] = unchecked((byte)(data64 >> 40));
                bytes[offset + 7] = unchecked((byte)(data64 >> 48));
                bytes[offset + 8] = unchecked((byte)(data64 >> 56));
                offset += 9;
            }
        }
        else
        {
            // timestamp 96( nanoseconds in 32-bit unsigned int | seconds in 64-bit signed int )
            bytes[offset] = ByteFlag.Ext8;
            bytes[offset + 1] = unchecked((byte)seconds);
            bytes[offset + 2] = unchecked((byte)(seconds >> 8));
            bytes[offset + 3] = unchecked((byte)(seconds >> 16));
            bytes[offset + 4] = unchecked((byte)(seconds >> 24));
            bytes[offset + 5] = unchecked((byte)(seconds >> 32));
            bytes[offset + 6] = unchecked((byte)(seconds >> 40));
            bytes[offset + 7] = unchecked((byte)(seconds >> 48));
            bytes[offset + 8] = unchecked((byte)(seconds >> 56));
            bytes[offset + 9] = unchecked((byte)nanoseconds);
            bytes[offset + 10] = unchecked((byte)(nanoseconds >> 8));
            bytes[offset + 11] = unchecked((byte)(nanoseconds >> 16));
            bytes[offset + 12] = unchecked((byte)(nanoseconds >> 24));
            offset += 13;
        }
    }

    public static DateTime ReadDateTimeFixed(this byte[] bytes, ref int offset)
    {
        var byteFlag = bytes[offset];
        DateTime returnValue;
        if (byteFlag == ByteFlag.FixExt4)
        {
            var seconds = unchecked((UInt32)((UInt32)bytes[offset + 1] |
                              (UInt32)bytes[offset + 2] << 8 |
                              (UInt32)bytes[offset + 3] << 16 |
                              (UInt32)bytes[offset + 4] << 24));
            offset += 5;
            returnValue = DateTimeConstants.UnixEpoch.AddSeconds(seconds);
            return returnValue;
        }
        else if (byteFlag == ByteFlag.FixExt8)
        {
            var data64 = (UInt64)bytes[offset + 1] |
                                (UInt64)bytes[offset + 2] << 8 |
                                (UInt64)bytes[offset + 3] << 16 |
                                (UInt64)bytes[offset + 4] << 24 |
                                (UInt64)bytes[offset + 5] << 32 |
                                (UInt64)bytes[offset + 6] << 40 |
                                (UInt64)bytes[offset + 7] << 48 |
                                (UInt64)bytes[offset + 8] << 56;
            offset += 9;

            var nanoseconds = (long)(data64 >> 34);
            var seconds = data64 & 0x00000003ffffffffL;
            returnValue = DateTimeConstants.UnixEpoch.AddSeconds(seconds).AddTicks(nanoseconds / DateTimeConstants.NanosecondsPerTick);
            return returnValue;
        }
        else if (byteFlag == ByteFlag.Ext8)
        {
            var seconds = unchecked((long)((long)bytes[offset + 1] |
                                                              (long)bytes[offset + 2] << 8 |
                                                              (long)bytes[offset + 3] << 16 |
                                                              (long)bytes[offset + 4] << 24 |
                                                              (long)bytes[offset + 5] << 32 |
                                                              (long)bytes[offset + 6] << 40 |
                                                              (long)bytes[offset + 7] << 48 |
                                                              (long)bytes[offset + 8] << 56));

            var nanoseconds = unchecked((UInt32)((UInt32)bytes[offset + 9] |
                                                            (UInt32)bytes[offset + 10] << 8 |
                                                            (UInt32)bytes[offset + 11] << 16 |
                                                            (UInt32)bytes[offset + 12] << 24));

            offset += 13;
            return DateTimeConstants.UnixEpoch.AddSeconds(seconds).AddTicks(nanoseconds / DateTimeConstants.NanosecondsPerTick);
        }
        else
        {
            throw new InvalidOperationException(string.Format("无效时间类型标记位，ByteFlag = [{0}]", byteFlag));
        }
    }

    public static void WriteInt16NullFixed(this byte[] bytes, Int16? value, ref int offset)
    {
        if (value == null)
        {
            bytes[offset] = ByteFlag.Nil;
            offset += 1;
        }
        else
        {
            WriteInt16(bytes, unchecked((Int16)(object)value), ref offset);
        }
    }

    public static Int16? ReadInt16NullFixed(this byte[] bytes, ref int offset)
    {
        byte flag = bytes[offset];
        if (flag == ByteFlag.Nil)
        {
            offset += 1;
            return null; //NullAble类型的default<T>就是null
        }
        else
        {
            return ReadInt16(bytes, ref offset);
        }
    }

    public static void WriteInt32NullFixed(this byte[] bytes, Int32? value, ref int offset)
    {
        if (value == null)
        {
            bytes[offset] = ByteFlag.Nil;
            offset += 1;
        }
        else
        {
            WriteInt32Fixed(bytes, unchecked((Int32)(object)value), ref offset);
        }
    }

    public static Int32? ReadInt32NullFixed(this byte[] bytes, ref int offset)
    {
        byte flag = bytes[offset];
        if (flag == ByteFlag.Nil)
        {
            offset += 1;
            return null; //NullAble类型的default<T>就是null
        }
        else
        {
            return ReadInt32Fixed(bytes, ref offset);
        }
    }
    
    public static void ClearRange(this byte[] bytes, int startOffset, int length)
    {
        int endOffset = startOffset + length;
        for (int i = startOffset; i < endOffset; i++)
        {
            bytes[i] = 0;
        }
    }

    public static void ClearEx(this byte[] bytes, ref int offset)
    {
        for (int i = 0; i < offset; i++)
        {
            bytes[i] = 0;
        }
        offset = 0;
    }

    public static void ClearAll(this byte[] bytes)
    {
        int count = bytes.Length;
        for (int i = 0; i < count; ++i)
        {
            bytes[i] = 0;
        }
    }



    public static void Log<T>(this List<T> list)
    {
        Debug.Log(typeof(List<T>).ToString());
        for (int i = 0; i < list.Count; i++)
        {
            Debug.Log(i + " : " + list[i]);
        }
    }

    public static void Log<T1, T2>(this Dictionary<T1, T2> dic)
    {
        Debug.Log(typeof(Dictionary<T1, T2>).ToString());
        foreach (var item in dic)
        {
            Debug.Log("key= " + item.Key + " , value= " + item.Value);
        }
    }

    public static void Log<T>(this T[] array, int leng = 0, int startIndex = 0)
    {
        int len = (leng == 0) ? array.Length : startIndex + leng;
        string value = "";
        for (int i = startIndex; i < len; i++)
        {
            value += array[i] + ",";
        }
        Debug.Log(typeof(T[]).ToString() + " ==>> " + value);
    }

    //乱序数组
    public static void RandomList<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
        {
            return;
        }
        List<T> random = new List<T>(list.Count);
		var rd = new System.Random((Int32)DateTime.Now.Ticks);
        do
        {
			int index = Math.Abs(rd.Next(list.Count));
            random.Add(list[index]);
            list.RemoveAt(index);

        } while (list.Count > 0);
        list.AddRange(random);
    }

	public static T GetRandomItem<T> (this List<T> list)
	{
		if(list.Count <= 0)
		{
			return default(T);
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}
	public static T GetRandomItem_Array<T>(this T[] array)
	{
		if (array.Length <= 0)
		{
			return default(T);
		}
		return array[UnityEngine.Random.Range(0, array.Length)];
	}
	public static Int32 GetItemIndex<T>(this T[] array, T tar)
	{
		if (array.Length <= 0)
		{
			return -1;
		}
		for (var i = 0; i < array.Length; i++)
		{
			if(array[i].Equals(tar))
			{
				return i;
			}
		}
		return -1;
	}
}
