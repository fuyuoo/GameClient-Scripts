// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadTask.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadTask
// ========================================================================

using System;
using GameFramework.Base;

namespace GameFramework.Core
{
    public class DownloadTask : TaskBase
    {
        private static int s_Serial = 0;

        private DownloadStatus m_Status;
        private string m_DownloadPath;
        private string m_DownloadUri;
        private int m_FlushSize;
        private float m_Timeout;
        private object m_UserData;

        public DownloadTask()
        {
            m_Status = DownloadStatus.Todo;
            m_DownloadPath = null;
            m_DownloadUri = null;
            m_FlushSize = 0;
            m_Timeout = 0f;
            m_UserData = null;
        }

        public DownloadStatus Status
        {
            get
            {
                return m_Status;
            }
            set
            {
                m_Status = value;
            }
        }

        /// <summary>
        /// 获取下载后存放路径。
        /// </summary>
        public string DownloadPath
        {
            get
            {
                return m_DownloadPath;
            }
        }

        /// <summary>
        /// 获取原始下载地址。
        /// </summary>
        public string DownloadUri
        {
            get
            {
                return m_DownloadUri;
            }
        }

        /// <summary>
        /// 获取将缓冲区写入磁盘的临界大小。
        /// </summary>
        public int FlushSize
        {
            get
            {
                return m_FlushSize;
            }
        }

        /// <summary>
        /// 获取下载超时时长，以秒为单位。
        /// </summary>
        public float Timeout
        {
            get
            {
                return m_Timeout;
            }
        }

        /// <summary>
        /// 获取用户自定义数据。
        /// </summary>
        public object UserData
        {
            get
            {
                return m_UserData;
            }
        }

        public static DownloadTask Create(string downloadPath, string downloadUri, int priority, int flushSize, float timeout, object userData)
        {
            if (string.IsNullOrEmpty(downloadPath))
                throw new ArgumentException("Download path cannot be null or empty.");
            if (string.IsNullOrEmpty(downloadUri))
                throw new ArgumentException("Download URI cannot be null or empty.");

            DownloadTask downloadTask = ReferencePool.Acquire<DownloadTask>();
            downloadTask.Init(++s_Serial, priority);
            downloadTask.m_DownloadPath = downloadPath;
            downloadTask.m_DownloadUri = downloadUri;
            downloadTask.m_FlushSize = flushSize;
            downloadTask.m_Timeout = timeout;
            downloadTask.m_UserData = userData;

            return downloadTask;
        }

        public override void Clear()
        {
            base.Clear();
            m_Status = DownloadStatus.Todo;
            m_DownloadPath = null;
            m_DownloadUri = null;
            m_FlushSize = 0;
            m_Timeout = 0f;
            m_UserData = null;
        }
    }
}