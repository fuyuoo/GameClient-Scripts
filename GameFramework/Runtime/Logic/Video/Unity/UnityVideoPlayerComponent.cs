// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UnityVideoPlayerComponent.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: UnityVideoPlayerComponent
// ========================================================================

//#if !UNITY_OPENHARMONY
#define UNITY_VIDEO_COMPILABLE 
//#endif

#if UNITY_VIDEO_COMPILABLE
using UnityEngine;
using UnityEngine.Video;

namespace GameFramework.Core
{
    /// <summary>
    /// Unity原生视频播放器组件
    /// 只在UNITY_VIDEO_COMPILABLE宏定义时编译
    /// </summary>
    public class UnityVideoPlayerComponent : BaseVideoPlayerComponent
    {
        #region Private Fields

        /// <summary>
        /// Unity VideoPlayer组件
        /// </summary>
        private VideoPlayer m_VideoPlayer;

        #endregion

        #region Public Properties

        /// <summary>
        /// 播放器类型
        /// </summary>
        public override VideoType Type => VideoType.Unity;

        #endregion

        #region Protected Override Methods

        /// <summary>
        /// 初始化Unity播放器
        /// </summary>
        protected override void OnInitialize()
        {
            // 获取或添加VideoPlayer组件
            m_VideoPlayer = GetComponent<VideoPlayer>();
            if (m_VideoPlayer == null)
            {
                m_VideoPlayer = gameObject.AddComponent<VideoPlayer>();
                Debug.Log($"[UnityVideoPlayerComponent] 添加VideoPlayer组件: {gameObject.name}");
            }

            // 设置VideoPlayer基本配置
            ConfigureVideoPlayer();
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

            // Unity播放器需要VideoClip，直接转换访问
            var unityResource = (UnityVideoResource)_resource;
            return unityResource.VideoClip != null;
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
                if (m_VideoPlayer == null)
                {
                    Debug.LogError("[UnityVideoPlayerComponent] VideoPlayer组件为空");
                    return false;
                }

                // 激活播放器GameObject
                gameObject.SetActive(true);

                // 直接转换为Unity资源类型
                var unityResource = (UnityVideoResource)_resource;
                
                if (unityResource.VideoClip != null)
                {
                    // 使用VideoClip
                    m_VideoPlayer.source = VideoSource.VideoClip;
                    m_VideoPlayer.clip = unityResource.VideoClip;
                }
                else
                {
                    Debug.LogError("[UnityVideoPlayerComponent] VideoClip为空");
                    return false;
                }

                // 开始播放
                m_VideoPlayer.Play();

                Debug.Log($"[UnityVideoPlayerComponent] Unity播放器开始播放: {_videoName}");
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[UnityVideoPlayerComponent] 播放失败: {_videoName}, 错误: {ex.Message}");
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
                if (m_VideoPlayer != null)
                {
                    m_VideoPlayer.Stop();
                    Debug.Log($"[UnityVideoPlayerComponent] Unity播放器已停止: {gameObject.name}");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[UnityVideoPlayerComponent] 停止播放时发生异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        protected override void OnRelease()
        {
            if (m_VideoPlayer != null)
            {
                // 清理VideoPlayer
                m_VideoPlayer.Stop();
                m_VideoPlayer.clip = null;
                m_VideoPlayer.url = string.Empty;
                m_VideoPlayer = null;
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 配置VideoPlayer基本设置
        /// </summary>
        private void ConfigureVideoPlayer()
        {
            if (m_VideoPlayer == null)
                return;

            // 设置基本播放选项
            m_VideoPlayer.playOnAwake = false;
            m_VideoPlayer.isLooping = false;
            m_VideoPlayer.skipOnDrop = true;

            // 可以添加更多Unity VideoPlayer特定的配置
            Debug.Log($"[UnityVideoPlayerComponent] VideoPlayer配置完成: {gameObject.name}");
        }

        #endregion
    }
}
#endif 
