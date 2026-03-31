// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildConst.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildConst
// ========================================================================

using System;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 构建常量定义。
    /// </summary>
    public static class BuildConst
    {
        /// <summary>
        /// 工作目录名称。
        /// </summary>
        public static readonly string BuildWorkName = "work";
        
        /// <summary>
        /// 引擎导出资源根路径。
        /// </summary>
        public static readonly string ExportRootPath = "Assets/GameResource/";
        /// <summary>
        /// 引擎导出资源根路径。
        /// </summary>
        public static readonly string ExportRootFullPath = $"{Application.dataPath}/GameResource/";
        /// <summary>
        /// 资源包manifast后缀。
        /// </summary>
        public static readonly string ManifestSuffix = ".manifest";
        /// <summary>
        /// ShaderBundle名称。
        /// </summary>
        public static readonly string ShaderBundle = "shaders";
        
        /// <summary>
        /// 日期格式。
        /// </summary>
        public static readonly string DateTimeFormat = "yyyyMMddHHmm";
    }
}