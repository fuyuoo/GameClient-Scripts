// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuilderBase.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuilderBase
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using GameFrameworkEditor;
using UnityEditor.Build.Reporting;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 命令行构建基类。
    /// </summary>
    public abstract class BuilderBase : IBuilder
    {
        protected BuildOption m_Option;
        
        /// <summary>
        /// 构建参数。
        /// </summary>
        public BuildOption Option => m_Option;

        /// <summary>
        /// 构建结果。
        /// </summary>
        public BuildResultBase Result
        {
            get;
            protected set;
        }

        /// <summary>
        /// 构建报告。
        /// </summary>
        protected BuildReport Report
        {
            get;
            set;
        }

        /// <summary>
        ///  构建执行器。
        /// </summary>
        /// <exception cref="FrameworkException"></exception>
        public virtual void Build()
        {
            if (!OnPreBuild())
            {
                throw new FrameworkException("Build OnPreBuild event invalid.");
            }

            if (!OnBuild())
            {
                throw new FrameworkException("Build OnBuild event invalid.");
            }

            if (!OnPostBuild())
            {
                throw new FrameworkException("Build OnPostBuild event invalid.");
            }
        }

        /// <summary>
        /// 构建前事件。
        /// </summary>
        protected abstract bool OnPreBuild();

        /// <summary>
        /// 构建事件。
        /// </summary>
        protected abstract bool OnBuild();

        /// <summary>
        /// 构建后事件。
        /// </summary>
        protected abstract bool OnPostBuild();
        
        /// <summary>
        /// 文件类型。
        /// </summary>
        public enum PathType
        {
            File,
            Directory,
            NotExist
        }

        /// <summary>
        /// 检查目录或文件是否存在。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public PathType CheckPathType(string path)
        {
            if (File.Exists(path))
                return PathType.File;
            if (Directory.Exists(path))
                return PathType.Directory;
            return PathType.NotExist;
        }
        
        /// <summary>
        /// 获取CDN地址, todo 目前只能微信小游戏， 其他平台需要略作修改。
        /// </summary>
        /// <returns></returns>
        public string GetWebCDNUrl()
        {
            string webgl = "";
            if (Option.ChannelType == ChannelType.WebGLWeiChatCN)
            {
                webgl = "webgl/";
            }
            return string.Format("{0}{1}/{2}/version/app_{3}_{4}_patch_{5}/{6}", 
                    Option.ResURL, Option.ConfigureType, Option.PlatformType, Option.ChannelType,
                    Option.PubConfig.AppVersion, Option.VerConfig.PatchVersion, webgl).ToLower();
        }
    }
}
