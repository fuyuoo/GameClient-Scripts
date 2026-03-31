// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ISerializer.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ISerializer
// ========================================================================

using System;

namespace GameFramework.Core
{
    public interface ISerializer
    {
        /// <summary>
        /// 添加类型编码器。
        /// </summary>
        /// <param name="encoder"></param>
        void AddTypeEncoder(ITypeEncoder encoder);

        /// <summary>
        /// 移除编码器。
        /// </summary>
        /// <param name="encoder"></param>
        void RemoveTypeEncoder(ITypeEncoder encoder);

        /// <summary>
        /// 反序列化对象。
        /// </summary>
        /// <param name="input"></param>
        /// <param name="type"></param>
        /// <exception cref="NotSupportedException"></exception>
        /// <returns></returns>
        object Deserialize(string input, Type type);

        /// <summary>
        /// 序列化对象。
        /// </summary>
        /// <param name="value"></param>
        /// <exception cref="NotSupportedException"></exception>
        /// <returns></returns>
        string Serialize(object value);
    }
}
