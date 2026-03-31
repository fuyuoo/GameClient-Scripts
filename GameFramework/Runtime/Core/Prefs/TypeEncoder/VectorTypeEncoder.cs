// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VectorTypeEncoder.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VectorTypeEncoder
// ========================================================================

using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// Vector解码器
    /// </summary>
    public class VectorTypeEncoder : ITypeEncoder
    {
        private static readonly char[] COMMA_SEPARATOR = new char[] { ',' };
        private static readonly string PATTERN = @"(^\()|(\)$)";

        private int m_Priority = 996;

        /// <summary>
        /// Vector解码器优先级
        /// </summary>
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
            if (type.Equals(typeof(Vector2)) || type.Equals(typeof(Vector3)) || type.Equals(typeof(Vector4)))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Vector解码器解码
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        /// <exception cref="NotSupportedException"></exception>
        public object Decode(Type type, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            string val = Regex.Replace((value).Trim(), PATTERN, "");
            if (type.Equals(typeof(Vector2)))
            {
                try
                {
                    string[] s = val.Split(COMMA_SEPARATOR, StringSplitOptions.RemoveEmptyEntries);
                    if (s.Length == 2)
                    {
                        return new Vector2(float.Parse(s[0]), float.Parse(s[1]));
                    }
                }
                catch (Exception e)
                {
                    throw new FormatException(string.Format("The '{0}' is illegal Vector2.", value), e);
                }
                throw new FormatException(string.Format("The '{0}' is illegal Vector2.", value));
            }

            if (type.Equals(typeof(Vector3)))
            {
                try
                {
                    string[] s = val.Split(COMMA_SEPARATOR, StringSplitOptions.RemoveEmptyEntries);
                    if (s.Length == 3)
                    {
                        return new Vector3(float.Parse(s[0]), float.Parse(s[1]), float.Parse(s[2]));
                    }
                }
                catch (Exception e)
                {
                    throw new FormatException(string.Format("The '{0}' is illegal Vector3.", value), e);
                }
                throw new FormatException(string.Format("The '{0}' is illegal Vector3.", value));
            }

            if (type.Equals(typeof(Vector4)))
            {
                try
                {
                    string[] s = val.Split(COMMA_SEPARATOR, StringSplitOptions.RemoveEmptyEntries);
                    if (s.Length == 4)
                    {
                        return new Vector4(float.Parse(s[0]), float.Parse(s[1]), float.Parse(s[2]), float.Parse(s[3]));
                    }
                }
                catch (Exception e)
                {
                    throw new FormatException(string.Format("The '{0}' is illegal Vector4.", value), e);
                }
                throw new FormatException(string.Format("The '{0}' is illegal Vector4.", value));
            }
            throw new NotSupportedException();
        }

        /// <summary>
        /// Vector解码器编码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Encode(object value)
        {
            return value.ToString();
        }
    }
}
