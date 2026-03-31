// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResStructureBundle.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResStructureBundle
// ========================================================================

using System;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源结构中Bundle对象。
    /// </summary>
    [Serializable]
    public class ResStructureBundle
    {
        /// <summary>
        /// Bundle名称。
        /// </summary>
        public string Name;

        /// <summary>
        /// Bundle包含的资源。
        /// </summary>
        public string[] Assets;

        /// <summary>
        /// 资源构造函数。
        /// </summary>
        public ResStructureBundle()
        {
        }

        /// <summary>
        /// 重载构造函数。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="assets"></param>
        public ResStructureBundle(string name, string[] assets)
        {
            this.Name = name;
            this.Assets = assets;
        }
    }
}