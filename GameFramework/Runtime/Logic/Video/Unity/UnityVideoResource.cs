// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UnityVideoResource.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: UnityVideoResource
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
    /// Unity视频资源，专门用于Unity VideoPlayer
    /// 只在UNITY_VIDEO_COMPILABLE宏定义时编译
    /// </summary>
    public class UnityVideoResource : VideoResource
    {
        #region Unity特定字段
        /// <summary>
        /// Unity VideoClip资源
        /// </summary>
        private readonly VideoClip m_VideoClip;
        #endregion

        #region 属性
        /// <summary>
        /// 视频剪辑
        /// </summary>
        public VideoClip VideoClip => m_VideoClip;
        #endregion

        #region 构造函数
        /// <summary>
        /// Unity视频资源构造函数
        /// </summary>
        /// <param name="loadSuccess">加载是否成功</param>
        /// <param name="videoClip">Unity VideoClip</param>
        /// <param name="filePath">文件路径</param>
        public UnityVideoResource(bool loadSuccess, VideoClip videoClip, string filePath) 
            : base(loadSuccess, filePath)
        {
            m_VideoClip = videoClip;
        }
        #endregion
    }
}
#endif 
