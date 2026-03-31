// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VideoResource.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: VideoResource
// ========================================================================

using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// 视频资源抽象基类，包含通用功能
    /// </summary>
    public abstract class VideoResource
    {
        #region 通用字段
        /// <summary>
        /// 引用计数
        /// </summary>
        private int m_RefCount;
        
        /// <summary>
        /// 加载是否成功
        /// </summary>
        private readonly bool m_LoadSuccess;
        
        /// <summary>
        /// 文件路径
        /// </summary>
        private readonly string m_FilePath;
        #endregion

        #region 构造函数
        /// <summary>
        /// 基类构造函数
        /// </summary>
        /// <param name="loadSuccess">加载是否成功</param>
        /// <param name="filePath">文件路径</param>
        protected VideoResource(bool loadSuccess, string filePath)
        {
            m_LoadSuccess = loadSuccess;
            m_FilePath = filePath;
            m_RefCount = 1;  // 初始引用计数为1
        }
        #endregion

        #region 通用方法和属性
        /// <summary>
        /// 增加引用计数
        /// </summary>
        public void AddRef()
        {
            m_RefCount++;
        }

        /// <summary>
        /// 减少引用计数，返回是否应该卸载资源
        /// </summary>
        /// <returns>如果引用计数为0则返回true，表示应该卸载资源</returns>
        public bool Release()
        {
            m_RefCount--;
            return m_RefCount <= 0;
        }

        /// <summary>
        /// 获取当前引用计数
        /// </summary>
        /// <returns>当前引用计数</returns>
        public int GetRefCount()
        {
            return m_RefCount;
        }
        
        /// <summary>
        /// 本地文件路径
        /// </summary>
        public string LocalPath => m_FilePath;
        
        /// <summary>
        /// 是否加载成功
        /// </summary>
        public bool LoadSuccess => m_LoadSuccess;
        #endregion
    }
} 
