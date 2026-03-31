// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResLoadType.cs
// Time:        2022-03-10 15:37:53
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResLoadType
// ========================================================================

namespace GameFramework.Core
{
    public enum ResLoadType
    {
        /// <summary>
        /// 无效。
        /// </summary>
        Invalid = -1,
        
        /// <summary>
        /// 使用文件方式加载。
        /// </summary>
        LoadFromFile = 0,

        /// <summary>
        /// 使用Web方式加载。
        /// </summary>
        LoadFromWeb = 1,
    }
}
