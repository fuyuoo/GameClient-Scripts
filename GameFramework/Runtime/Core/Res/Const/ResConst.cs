// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResConst.cs
// Time:        2022-03-10 15:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResConst
// ========================================================================

namespace GameFramework.Core
{
    public class ResConst
    {
        /// <summary>
        /// 导出根目录。
        /// </summary>
        public static readonly string RootDir = "Assets/GameResource/";
        /// <summary>
        /// 导出目录名称。
        /// </summary>
        public static readonly string RootDirName = "GameResource";
        
        /// <summary>
        /// 忽略构建标记。
        /// </summary>
        public const string IgnoreBuildLabel = "IgnoreBuild";
        /// <summary>
        /// 普通资源标记。
        /// </summary>
        public const string NormalBuildLabel = "NormalBuild";
        
        /// <summary>
        /// 是否仅加载Streaming。
        /// </summary>
        public static readonly bool IsStreamingOnly = false;

        /// <summary>
        /// 默认Bundle偏移量
        /// </summary>
        public static readonly ulong BundleStreamOffset = 8;
    }
}
