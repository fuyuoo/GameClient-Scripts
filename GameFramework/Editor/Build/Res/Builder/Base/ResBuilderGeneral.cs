// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBuilderGeneral.cs
// Time:        2023-04-24 16:48:54
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResBuilderGeneral
// ========================================================================

using System;
using GameFramework.Base;
using GameFrameworkEditor;

namespace GameFrameworkEditor
{
    public abstract class ResBuilderGeneral : IBuilder
    {
        public ResBuilder Builder
        {
            get;
        }

        public BuildOption Option
        {
            get;
            protected set;
        }

        public BuildResultBase Result
        {
            get;
            protected set;
        }

        public ResBuilderGeneral(ResBuilder builder)
        {
            if (builder != null)
            {
                Builder = builder;
                Option = builder.Option;    
            }
        }

        public void Build()
        {
            if (!OnPreAssetBuild())
            {
                throw new FrameworkException("Build OnPreBuild event invalid.");
            }

            if (!OnAssetBuild())
            {
                throw new FrameworkException("Build OnBuild event invalid.");
            }

            if (!OnPostAssetBuild())
            {
                throw new FrameworkException("Build OnPostBuild event invalid.");
            }
        }

        /// <summary>
        /// 构建前事件。
        /// </summary>
        public virtual bool OnPreBuild()
        {
            return true;
        }

        /// <summary>
        /// 构建后事件。
        /// </summary>
        public virtual bool OnPostBuild()
        {
            return true;
        }

        /// <summary>
        /// 资源构建前。
        /// </summary>
        /// <returns></returns>
        protected virtual bool OnPreAssetBuild()
        {
            return true;
        }

        /// <summary>
        /// 构建事件。
        /// </summary>
        protected abstract bool OnAssetBuild();

        /// <summary>
        /// 资源构建后。
        /// </summary>
        /// <returns></returns>
        protected virtual bool OnPostAssetBuild()
        {
            return true;
        }
    }
}
