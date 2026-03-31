// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EnumTypeEncoder.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: EnumTypeEncoder 枚举解码器
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// 枚举解码器
    /// </summary>
    public class EnumTypeEncoder : ITypeEncoder
    {
        /// <summary>
        /// 枚举默认优先级
        /// </summary>
        private int m_Priority = 998;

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
            if (type.IsEnum)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 枚举解码器解码
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public object Decode(Type type, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            
            try
            {
                return Enum.Parse(type, value);
            }
            catch (ArgumentException e)
            {
                Debug.LogError(e.Message);
                return null;
            }
        }
        
        /// <summary>
        /// 枚举解码器编码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Encode(object value)
        {
            return Enum.GetName(value.GetType(), value);
        }
    }
}
