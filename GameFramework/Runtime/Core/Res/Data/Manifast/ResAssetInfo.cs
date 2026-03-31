// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResAssetInfo.cs
// Time:        2021-12-29 14:33:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResAssetInfo
// ========================================================================

using System;

namespace GameFramework.Core
{
    [Serializable]
    public class ResAssetInfo
    {
        /// <summary>
        /// Asset名称。
        /// </summary>
        public string Name;
        /// <summary>
        /// 路径索引。
        /// </summary>
        public int Dir;
        /// <summary>
        /// 所属Bundle。
        /// </summary>
        public int Bundle;
    }
}