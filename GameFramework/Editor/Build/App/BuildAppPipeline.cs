// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildAppPipeline.cs
// Time:        2021-12-29 14:33:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildAppPipeline
// ========================================================================

using GameFrameworkEditor;

public class BuildAppPipeline
{
    /// <summary>
    /// 通用的构建应用接口。
    /// </summary>
    /// <param name="option">构架选项参数。</param>
    public static void Build(BuildOption option)
    {
        AppBuilder.Build(option);
    }
}
