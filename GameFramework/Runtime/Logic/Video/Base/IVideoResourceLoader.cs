// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IVideoResourceLoader.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: IVideoResourceLoader
// ========================================================================

using System;

namespace GameFramework.Core
{
    /// <summary>
    /// 视频资源加载回调
    /// </summary>
    /// <param name="_resource">加载的视频资源</param>
    /// <param name="_error">错误信息，成功时为null</param>
    public delegate void VideoResourceCallback(VideoResource _resource, string _error,object userdata=null);

    /// <summary>
    /// 视频资源加载器接口
    /// </summary>
    internal interface IVideoResourceLoader
    {
        /// <summary>
        /// 加载视频资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        /// <param name="_callback">加载回调</param>
        /// <param name="userdata">加载回调</param>
        void LoadResource(string _path, VideoResourceCallback _callback,object userdata=null);

        /// <summary>
        /// 卸载资源，减少引用计数，当引用计数为0时释放资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        void UnloadResource(string _path);

        /// <summary>
        /// 每帧更新函数
        /// </summary>
        void Update();
        
        /// <summary>
        /// 释放
        /// </summary>
        void OnDispose();
    } 
} 
