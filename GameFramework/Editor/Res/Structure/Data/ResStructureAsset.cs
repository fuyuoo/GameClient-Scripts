// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResStructureAsset.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResStructureAsset
// ========================================================================

using System;
using GameFramework.Core;
using GameFrameworkEditor;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源结构中Asset对象。
    /// </summary>
    [Serializable]
    public class ResStructureAsset
    {
        /// <summary>
        /// 资源路径。
        /// </summary>
        public string Path;

        /// <summary>
        /// 资源类型，0-Bundle资源，1-Normal普通资源。
        /// </summary>
        public int Type = (int)ResType.Invalid;

        /// <summary>
        /// 资源对应Bundle。
        /// </summary>
        public string Bundle;

        /// <summary>
        /// 构造函数。
        /// </summary>
        public ResStructureAsset()
        {
        }

        /// <summary>
        /// 重载构造函数。
        /// </summary>
        /// <param name="bundle"></param>
        /// <param name="path"></param>
        /// <param name="resType"></param>
        public ResStructureAsset(string bundle, string path, int resType)
        {
            this.Bundle = bundle;
            this.Path = path;
            this.Type = resType;
        }
    }
}