// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    JsonTypeEncoder.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: JsonTypeEncoder JSON解码器
// ========================================================================

using System;
using System.Collections;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// JSON解码器
    /// </summary>
    public class JsonTypeEncoder : ITypeEncoder
    {

        /// <summary>
        /// JSON默认优先级
        /// </summary>
        private int m_Priority = -1000;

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
            if (typeof(IList).IsAssignableFrom(type) || typeof(IDictionary).IsAssignableFrom(type) || typeof(Rect).Equals(type))
            {
                return false;
            }
            if (type.IsPrimitive)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// JSON解码器编码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public string Encode(object value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            try
            {
                return JsonUtility.ToJson(value);
            }
            catch (Exception e)
            {
                throw new NotSupportedException($"Failed to encode object of type {value.GetType()}", e);
            }
        }

        /// <summary>
        /// JSON解码器解码
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public object Decode(Type type, string value)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Value cannot be null or empty.", nameof(value));
            }
            
            try
            {
                return JsonUtility.FromJson(value, type);
            }
            catch (Exception e)
            {
                throw new NotSupportedException($"Failed to decode JSON string into type {type.FullName}", e);
            }
        }
    }
}
