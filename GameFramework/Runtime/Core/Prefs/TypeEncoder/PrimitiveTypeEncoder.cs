// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PrimitiveTypeEncoder.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PrimitiveTypeEncoder 基础数据类型解码器
// ========================================================================

using System;

namespace GameFramework.Core
{
    /// <summary>
    /// 基础数据类型解码器
    /// </summary>
    public class PrimitiveTypeEncoder : ITypeEncoder
    {
        /// <summary>
        /// 基础数据类型优先级
        /// </summary>
        private int m_Priority = 1000;

        public int Priority
        {
            get { return this.m_Priority; }
            set { this.m_Priority = value; }
        }

        /// <summary>
        /// 是否支持类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool IsSupport(Type type)
        {
            TypeCode typeCode = Type.GetTypeCode(type);
            switch (typeCode)
            {
                case TypeCode.String:
                case TypeCode.Boolean:
                case TypeCode.SByte:
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Char:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                case TypeCode.DateTime:
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 基础数据类型解码器编码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public string Encode(object value)
        {
            TypeCode typeCode = Convert.GetTypeCode(value);
            switch (typeCode)
            {
                case TypeCode.String:
                case TypeCode.Boolean:
                case TypeCode.SByte:
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Char:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                case TypeCode.DateTime:
                    return Convert.ToString(value);
            }
            throw new NotSupportedException();
        }

        /// <summary>
        /// 基础数据类型解码器解码
        /// </summary>
        /// <param name="type"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public object Decode(Type type, string input)
        {
            TypeCode typeCode = Type.GetTypeCode(type);
            switch (typeCode)
            {
                case TypeCode.String:
                    return input;
                case TypeCode.Boolean:
                case TypeCode.SByte:
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Char:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                case TypeCode.DateTime:
                    return Convert.ChangeType(input, type);
            }
            throw new NotSupportedException();
        }
    }
}
