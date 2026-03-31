// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ITypeEncoder.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ITypeEncoder
// ========================================================================

using System;

namespace GameFramework.Core
{
    public interface ITypeEncoder
    {
        /// <summary>
        /// 优先级。
        /// </summary>
        int Priority { get; set; }

        /// <summary>
        /// 是否支持类型解码器
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        bool IsSupport(Type type);

        /// <summary>
        /// 解码器编码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        string Encode(object value);

        /// <summary>
        /// 解码器解码
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        object Decode(Type type, string value);
    }
}
