// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VarTransform.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VarTransform
// ========================================================================

using UnityEngine;

namespace GameFramework.Base
{
    /// <summary>
    /// UnityEngine.Transform 变量类。
    /// </summary>
    public sealed class VarTransform : Variable<Transform>
    {
        /// <summary>
        /// 初始化 UnityEngine.Transform 变量类的新实例。
        /// </summary>
        public VarTransform()
        {
        }

        /// <summary>
        /// 初始化 UnityEngine.Transform 变量类的新实例。
        /// </summary>
        /// <param name="value">值。</param>
        public VarTransform(Transform value) : base(value)
        {
        }

        /// <summary>
        /// 从 UnityEngine.Transform 到 UnityEngine.Transform 变量类的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator VarTransform(Transform value)
        {
            return new VarTransform(value);
        }

        /// <summary>
        /// 从 UnityEngine.Transform 变量类到 UnityEngine.Transform 的隐式转换。
        /// </summary>
        /// <param name="value">值。</param>
        public static implicit operator Transform(VarTransform value)
        {
            return value.Value;
        }
    }
}
