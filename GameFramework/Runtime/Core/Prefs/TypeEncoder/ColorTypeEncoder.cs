// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ColorTypeEncoder.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ColorTypeEncoder 颜色解码器
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// 颜色解码器
    /// </summary>
    public class ColorTypeEncoder : ITypeEncoder
    {
        /// <summary>
        /// 颜色默认优先级
        /// </summary>
        private int m_Priority = 997;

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
            if (type.Equals(typeof(Color)))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 颜色解码器解码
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
            Color color;
            if (ColorUtility.TryParseHtmlString(value, out color))
            {
                return color;
            }
            throw new FormatException(string.Format("The '{0}' is illegal Color.", value));
        }

        /// <summary>
        /// 颜色解码器编码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Encode(object value)
        {
            return string.Format("#{0}", ColorUtility.ToHtmlStringRGBA((Color)value));
        }
    }
}
