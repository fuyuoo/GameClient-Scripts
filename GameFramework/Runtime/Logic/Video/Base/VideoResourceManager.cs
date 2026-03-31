// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VideoResourceManager.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: VideoResourceManager
// ========================================================================

#if !UNITY_IOS
#define AVPRO_COMPILABLE
#endif

//#if !UNITY_OPENHARMONY
#define UNITY_VIDEO_COMPILABLE  
//#endif

using System;
using DG.Tweening.Plugins.Core.PathCore;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// 视频资源管理类
    /// </summary>
    public class VideoResourceManager
    {
        #region Private Fields

        /// <summary>
        /// 资源加载器
        /// </summary>
        private readonly IVideoResourceLoader m_ResourceLoader;

        #endregion

        #region Constructor

        internal VideoResourceManager()
        {
            m_ResourceLoader = CreateResourceLoader();
        }

        #endregion

        #region Public Methods
        
        /// <summary>
        /// 更新
        /// </summary>
        public void Update()
        {
            if (m_ResourceLoader != null)
            {
                m_ResourceLoader.Update();
            }
        }
        
        /// <summary>
        /// 加载视频资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        /// <param name="_callback">加载回调</param>
        /// <param name="userdata">加载回调</param>
        public void LoadVideoResource(string _path, VideoResourceCallback _callback,object userdata)
        {
            if (string.IsNullOrEmpty(_path))
            {
                _callback?.Invoke(default, "Resource path is invalid");
                return;
            }
            m_ResourceLoader.LoadResource(_path, _callback,userdata);
        }

        /// <summary>
        /// 卸载视频资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        public void UnloadVideoResource(string _path)
        {
            if (!string.IsNullOrEmpty(_path))
            {
                m_ResourceLoader.UnloadResource(_path);
            }
        }
        
        /// <summary>
        /// 释放
        /// </summary>
        public void OnDispose()
        {
            if (m_ResourceLoader != null)
            {
                m_ResourceLoader.OnDispose();
            }
        }
        
        #endregion

        #region Private Methods
        
        /// <summary>
        /// 创建资源加载器
        /// </summary>
        private IVideoResourceLoader CreateResourceLoader()
        {
            VideoType type = VideoManager.DetermineVideoType();
            switch (type)
            {
                case VideoType.AVPro:
#if UNITY_EDITOR
                return new AVProVideoResourceLoaderEditor();
#else
    #if AVPRO_COMPILABLE
                return new AVProVideoResourceLoader();
    #else
                Debug.LogError("[VideoSystem] AVPro资源加载器在当前平台不支持");
                return null;
    #endif
#endif
                case VideoType.Unity:
#if UNITY_EDITOR
                    return new UnityVideoResourceLoaderEditor();
#else
    #if UNITY_VIDEO_COMPILABLE
                    return new UnityVideoResourceLoader();
    #else
                    Debug.LogError("[VideoSystem] Unity资源加载器在当前平台不支持");
                    return null;
    #endif
#endif
            }
            Debug.LogError($"[VideoSystem] 资源加载器不支持类型{type}");
            return null;
        }

        #endregion
    }
}
