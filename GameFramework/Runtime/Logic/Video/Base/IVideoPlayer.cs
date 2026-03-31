// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IVideoPlayer.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: IVideoPlayer
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// 视频播放器接口
    /// </summary>
    public interface IVideoPlayer
    {
        /// <summary>
        /// 开始播放事件，参数为视频名称
        /// </summary>
        event Action<string> OnPlayStarted;

        /// <summary>
        /// 播放视频
        /// </summary>
        /// <param name="_videoName">视频名称</param>
        void Play(string _videoName);

        /// <summary>
        /// 停止播放
        /// </summary>
        void Stop();

        /// <summary>
        /// 是否正在播放
        /// </summary>
        bool IsPlaying { get; }

        /// <summary>
        /// 关联的GameObject
        /// </summary>
        GameObject PlayerGameObject { get; }

        /// <summary>
        /// 播放器类型
        /// </summary>
        VideoType Type { get; }

        /// <summary>
        /// 释放资源（内部使用）
        /// </summary>
        void Release();
    }

    public enum VideoType
    {
        /// <summary>
        /// AVPro视频播放器
        /// </summary>
        AVPro,
        
        /// <summary>
        /// Unity原生视频播放器
        /// </summary>
        Unity
    }
} 
