// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BaseVideoPlayerComponent.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: BaseVideoPlayerComponent
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// 视频播放器组件基类，包含共同的逻辑
    /// </summary>
    public abstract class BaseVideoPlayerComponent : MonoBehaviour, IVideoPlayer
    {
        #region Events

        /// <summary>
        /// 开始播放事件
        /// </summary>
        public event Action<string> OnPlayStarted;

        #endregion

        #region Protected Fields

        /// <summary>
        /// 视频系统引用（用于资源管理）
        /// </summary>
        protected IVideoManager m_VideoSystem;

        /// <summary>
        /// 当前播放的视频名称
        /// </summary>
        protected string m_CurrentVideoName;

        /// <summary>
        /// 是否正在播放
        /// </summary>
        protected bool m_IsPlaying;

        /// <summary>
        /// 是否已初始化
        /// </summary>
        protected bool m_IsInitialized;

        /// <summary>
        /// 当前使用的视频资源
        /// </summary>
        protected VideoResource m_CurrentResource;

        /// <summary>
        /// 预定义的资源加载回调委托（避免GC）
        /// </summary>
        protected readonly VideoResourceCallback m_VideoPlayCallback;

        #endregion

        #region Public Properties

        /// <summary>
        /// 是否正在播放
        /// </summary>
        public bool IsPlaying => m_IsPlaying;

        /// <summary>
        /// 关联的GameObject
        /// </summary>
        public GameObject PlayerGameObject => gameObject;

        /// <summary>
        /// 播放器类型（子类实现）
        /// </summary>
        public abstract VideoType Type { get; }

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        protected BaseVideoPlayerComponent()
        {
            // 预创建回调委托，避免运行时GC
            m_VideoPlayCallback = OnVideoResourceLoaded;
        }

        #endregion

        #region Unity Lifecycle

        /// <summary>
        /// 组件销毁时自动清理
        /// </summary>
        protected virtual void OnDestroy()
        {
            Release();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 初始化播放器组件
        /// </summary>
        /// <param name="_videoSystem">视频系统引用</param>
        internal virtual void Initialize(IVideoManager _videoSystem)
        {
            if (m_IsInitialized)
            {
                Debug.LogWarning($"[{GetType().Name}] 播放器已经初始化: {gameObject.name}");
                return;
            }

            m_VideoSystem = _videoSystem;
            m_IsInitialized = true;
            m_IsPlaying = false;
            m_CurrentVideoName = string.Empty;

            // 调用子类初始化
            OnInitialize();

            Debug.Log($"[{GetType().Name}] 播放器初始化完成: {gameObject.name}");
        }

        /// <summary>
        /// 播放视频
        /// </summary>
        /// <param name="_videoName">视频名称</param>
        public virtual void Play(string _videoName)
        {
            // 参数验证
            if (!m_IsInitialized)
            {
                Debug.LogError($"[{GetType().Name}] 播放器未初始化: {gameObject.name}");
                return;
            }

            if (string.IsNullOrEmpty(_videoName))
            {
                Debug.LogError($"[{GetType().Name}] 视频名称不能为空: {gameObject.name}");
                return;
            }

            // 停止当前播放
            if (m_IsPlaying) Stop();

            // 如果是不同的视频，释放旧资源
            if (m_CurrentVideoName != _videoName)
            {
                ReleaseCurrentResource();
            }

            Debug.Log($"[{GetType().Name}] 开始加载视频: {_videoName}");
            m_CurrentVideoName = _videoName;

            // 通过VideoSystem加载视频资源
            m_VideoSystem.VideoResourceManager.LoadVideoResource(_videoName, m_VideoPlayCallback, _videoName);
        }

        /// <summary>
        /// 停止播放
        /// </summary>
        public virtual void Stop()
        {
            if (!m_IsPlaying)
            {
                Debug.LogWarning($"[{GetType().Name}] 没有正在播放的视频: {gameObject.name}");
                return;
            }

            Debug.Log($"[{GetType().Name}] 停止播放视频: {m_CurrentVideoName}");

            // 调用子类停止逻辑
            OnStopPlayback();

            // 只重置播放状态，保留资源和视频名称
            m_IsPlaying = false;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public virtual void Release()
        {
            if (!m_IsInitialized) return;

            Debug.Log($"[{GetType().Name}] 释放播放器资源: {gameObject.name}");

            // 停止播放
            if (m_IsPlaying) Stop();

            // 调用子类释放逻辑
            OnRelease();

            // 清理所有引用和状态
            OnPlayStarted = null;
            m_VideoSystem = null;
            m_IsInitialized = false;
            m_CurrentVideoName = string.Empty;
            m_CurrentResource = null;
        }

        #endregion

        #region Protected Virtual Methods

        /// <summary>
        /// 子类初始化逻辑
        /// </summary>
        protected virtual void OnInitialize() { }

        /// <summary>
        /// 子类停止播放逻辑
        /// </summary>
        protected abstract void OnStopPlayback();

        /// <summary>
        /// 子类释放资源逻辑
        /// </summary>
        protected virtual void OnRelease() { }

        /// <summary>
        /// 子类开始播放逻辑
        /// </summary>
        /// <param name="_resource">视频资源</param>
        /// <param name="_videoName">视频名称</param>
        /// <returns>是否成功开始播放</returns>
        protected abstract bool OnStartPlayback(VideoResource _resource, string _videoName);

        /// <summary>
        /// 检查是否可以处理该资源
        /// </summary>
        /// <param name="_resource">视频资源</param>
        /// <returns>是否可以处理</returns>
        protected abstract bool CanHandleResource(VideoResource _resource);

        #endregion

        #region Protected Methods

        /// <summary>
        /// 触发开始播放事件
        /// </summary>
        /// <param name="_videoName">视频名称</param>
        protected void TriggerPlayStartedEvent(string _videoName)
        {
            OnPlayStarted?.Invoke(_videoName);
        }

        /// <summary>
        /// 释放当前资源
        /// </summary>
        protected void ReleaseCurrentResource()
        {
            if (m_CurrentResource != null)
            {
                m_VideoSystem?.VideoResourceManager?.UnloadVideoResource(m_CurrentResource.LocalPath);
                m_CurrentResource = null;
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 视频资源加载完成回调
        /// </summary>
        /// <param name="_resource">加载的视频资源</param>
        /// <param name="_error">错误信息</param>
        /// <param name="_userData">用户数据（视频名称）</param>
        private void OnVideoResourceLoaded(VideoResource _resource, string _error, object _userData)
        {
            string videoName = _userData as string;
            
            // 检查是否还是当前要播放的视频
            if (videoName != m_CurrentVideoName)
            {
                Debug.LogWarning($"[{GetType().Name}] 视频名称不匹配，取消播放: {videoName} vs {m_CurrentVideoName}");
                return;
            }

            // 检查GameObject是否仍然有效
            if (this == null || gameObject == null)
            {
                Debug.LogWarning($"[{GetType().Name}] GameObject已被销毁，取消播放");
                return;
            }

            // 检查加载结果和资源有效性
            if (!string.IsNullOrEmpty(_error) || _resource == null || !_resource.LoadSuccess || !CanHandleResource(_resource))
            {
                string errorMsg = !string.IsNullOrEmpty(_error) ? _error : 
                                 (_resource == null || !_resource.LoadSuccess) ? "资源加载失败" : "播放器不支持该资源";
                Debug.LogError($"[{GetType().Name}] 视频播放失败: {videoName}, 错误: {errorMsg}");
                ResetPlayingState();
                return;
            }

            // 保存资源引用并开始播放
            m_CurrentResource = _resource;
            TriggerPlayStartedEvent(videoName);

            bool success = OnStartPlayback(_resource, videoName);
            if (success)
            {
                m_IsPlaying = true;
                Debug.Log($"[{GetType().Name}] 视频开始播放: {videoName}");
            }
            else
            {
                Debug.LogError($"[{GetType().Name}] 播放视频失败: {videoName}");
                ResetPlayingState();
            }
        }

        /// <summary>
        /// 重置播放状态（播放失败时使用）
        /// </summary>
        private void ResetPlayingState()
        {
            ReleaseCurrentResource();
            m_IsPlaying = false;
            m_CurrentVideoName = string.Empty;
        }

        #endregion
    }
} 
