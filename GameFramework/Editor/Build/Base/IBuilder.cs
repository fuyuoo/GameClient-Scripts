// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuilderInterface.cs
// Time:        2023-04-24 16:53:59
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuilderInterface
// ========================================================================

namespace GameFrameworkEditor
{
    public interface IBuilderBase
    {
        /// <summary>
        /// 构建选项。
        /// </summary>
        BuildOption Option
        {
            get;
        }
    }
    
    public interface IBuilder : IBuilderBase
    {
        /// <summary>
        /// 构建结果。
        /// </summary>
        BuildResultBase Result
        {
            get;
        }
        
        /// <summary>
        /// 构建接口。
        /// </summary>
        void Build();
    }
}
