// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AVProVideoPlayerComponent.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: AVProVideoPlayerComponent
// ========================================================================

//#if !UNITY_OPENHARMONY
#define AVPRO_COMPILABLE
//#endif

#if AVPRO_COMPILABLE
using RenderHeads.Media.AVProVideo;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// AVPro视频播放器组件
    /// 只在AVPRO_COMPILABLE宏定义时编译
    /// </summary>
    public class AVProVideoPlayerComponent : BaseVideoPlayerComponent
    {
        #region Private Fields

        /// <summary>
        /// AVPro MediaPlayer组件
        /// </summary>
        private MediaPlayer m_MediaPlayer;

        #endregion

        #region Public Properties

        /// <summary>
        /// 播放器类型
        /// </summary>
        public override VideoType Type => VideoType.AVPro;

        #endregion

        #region Protected Override Methods

        /// <summary>
        /// 初始化AVPro播放器
        /// </summary>
        protected override void OnInitialize()
        {
            // 获取或添加MediaPlayer组件
            m_MediaPlayer = GetComponent<MediaPlayer>();
            if (m_MediaPlayer == null)
            {
                m_MediaPlayer = gameObject.AddComponent<MediaPlayer>();
                Debug.Log($"[AVProVideoPlayerComponent] 添加MediaPlayer组件: {gameObject.name}");
            }

            // 设置MediaPlayer基本配置
            ConfigureMediaPlayer();
        }

        /// <summary>
        /// 检查是否可以处理该资源
        /// </summary>
        /// <param name="_resource">视频资源</param>
        /// <returns>是否可以处理</returns>
        protected override bool CanHandleResource(VideoResource _resource)
        {
            if (_resource == null || !_resource.LoadSuccess)
            {
                return false;
            }

            // AVPro主要处理文件路径播放
            return !string.IsNullOrEmpty(_resource.LocalPath);
        }

        /// <summary>
        /// 开始播放视频
        /// </summary>
        /// <param name="_resource">视频资源</param>
        /// <param name="_videoName">视频名称</param>
        /// <returns>是否成功开始播放</returns>
        protected override bool OnStartPlayback(VideoResource _resource, string _videoName)
        {
            try
            {
                if (m_MediaPlayer == null)
                {
                    Debug.LogError("[AVProVideoPlayerComponent] MediaPlayer组件为空");
                    return false;
                }

                if (string.IsNullOrEmpty(_resource.LocalPath))
                {
                    Debug.LogError("[AVProVideoPlayerComponent] 视频文件路径为空");
                    return false;
                }

                // 激活播放器GameObject
                gameObject.SetActive(true);

                // Android平台设置原生API
#if UNITY_ANDROID && !UNITY_EDITOR
                m_MediaPlayer.PlatformOptionsAndroid.videoApi = Android.VideoApi.MediaPlayer;
                m_MediaPlayer.PlatformOptionsAndroid.preferSoftwareDecoder = true;
#endif
                // 设置播放源并开始播放
                m_MediaPlayer.OpenMedia(MediaPathType.AbsolutePathOrURL, _resource.LocalPath, false);
                m_MediaPlayer.Play();

                Debug.Log($"[AVProVideoPlayerComponent] AVPro播放器开始播放: {_videoName}, 路径: {_resource.LocalPath}");
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[AVProVideoPlayerComponent] 播放失败: {_videoName}, 错误: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 停止播放
        /// </summary>
        protected override void OnStopPlayback()
        {
            try
            {
                if (m_MediaPlayer != null && m_MediaPlayer.Control != null)
                {
                    m_MediaPlayer.Control.Stop();
                    Debug.Log($"[AVProVideoPlayerComponent] AVPro播放器已停止: {gameObject.name}");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[AVProVideoPlayerComponent] 停止播放时发生异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        protected override void OnRelease()
        {
            if (m_MediaPlayer != null)
            {
                // 清理MediaPlayer
                if (m_MediaPlayer.Control != null)
                {
                    m_MediaPlayer.Control.Stop();
                }
                m_MediaPlayer = null;
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 配置MediaPlayer基本设置
        /// </summary>
        private void ConfigureMediaPlayer()
        {
            if (m_MediaPlayer == null)
                return;

            // 设置基本播放选项
            m_MediaPlayer.AutoOpen = false;
            m_MediaPlayer.AutoStart = false;
            m_MediaPlayer.Loop = false;

            // 可以添加更多AVPro特定的配置
            Debug.Log($"[AVProVideoPlayerComponent] MediaPlayer配置完成: {gameObject.name}");
        }

        #endregion
    }
}
#endif 
