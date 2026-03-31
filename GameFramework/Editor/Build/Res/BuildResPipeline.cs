// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildResPipeline.cs
// Time:        2022-03-01 13:12:30
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildResPipeline
// ========================================================================

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GameFrameworkEditor
{
    public class BuildResPipeline
    {
        /// <summary>
        /// 构建资源统一结构。
        /// </summary>
        /// <param name="option"></param>
        public static void Build(BuildOption option)
        {
            ResBuilder.Build(option);
        }
    }
}
