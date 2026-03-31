// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    RectTypeEncoder.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: RectTypeEncoder
// ========================================================================

using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// Rect解码器
    /// </summary>
    public class RectTypeEncoder : ITypeEncoder
    {
        private int m_Priority = 995;

        /// <summary>
        /// Rect解码器优先级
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
            return type.Equals(typeof(Rect));
        }

        /// <summary>
        /// Rect解码器解码
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        public object Decode(Type type, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            try
            {
                string val = Regex.Replace((value).Trim(), @"(^\()|(\)$)", "");
                string[] s = val.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (s.Length == 4)
                {
                    return new Rect(float.Parse(s[0]), float.Parse(s[1]), float.Parse(s[2]), float.Parse(s[3]));
                }
            }
            catch (Exception e)
            {
                throw new FormatException(string.Format("The '{0}' is illegal Rect.", value), e);
            }
            throw new FormatException(string.Format("The '{0}' is illegal Rect.", value));
        }

        /// <summary>
        /// Rect解码器编码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Encode(object value)
        {
            Rect rect = (Rect)value;
            return string.Format("({0:F2}, {1:F2}, {2:F2}, {3:F2})", rect.x, rect.y, rect.width, rect.height);
        }
    }
}
