// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBundleMode.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResBundleMode
// ========================================================================

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源Bundle构建模式。
    /// </summary>
    public enum ResBundleMode
    {
        /// <summary>
        /// 独立文件
        /// </summary>
        Single,

        /// <summary>
        /// 目录的
        /// </summary>
        Directory,

        /// <summary>
        /// 顶层目录
        /// </summary>
        TopDirectory,
        
        /// <summary>
        /// 根目录
        /// </summary>
        RootDirectory,
    }
}