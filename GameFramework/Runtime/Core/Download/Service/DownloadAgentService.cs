// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadAgentService.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadAgentService
// ========================================================================

using System;
using GameFramework.Base;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Core
{
    public sealed partial class DownloadAgentService : IDownloadAgentService
    {
        /// <summary>
        /// 范围不适用错误码。
        /// </summary>
        private const int RangeNotSatisfiableErrorCode = 416;
        private const int TimeOut = 30;

        private const int CachedBytesLength = 4096; // 缓冲区大小为4KB
        private readonly byte[] m_CachedBytes = new byte[CachedBytesLength];

        private UnityWebRequest m_UnityWebRequest = null;
        private bool m_Disposed = false;

        private EventHandler<DownloadAgentServiceUpdateBufferEventArgs> m_DownloadAgentHelperUpdateBytesEventHandler = null;
        private EventHandler<DownloadAgentServiceUpdateLengthEventArgs> m_DownloadAgentHelperUpdateLengthEventHandler = null;
        private EventHandler<DownloadAgentServiceSuccessEventArgs> m_DownloadAgentHelperCompleteEventHandler = null;
        private EventHandler<DownloadAgentServiceErrorEventArgs> m_DownloadAgentHelperErrorEventHandler = null;

        /// <summary>
        /// 下载代理辅助器更新数据流事件。
        /// </summary>
        public event EventHandler<DownloadAgentServiceUpdateBufferEventArgs> DownloadAgentHelperUpdateBytes
        {
            add
            {
                m_DownloadAgentHelperUpdateBytesEventHandler += value;
            }
            remove
            {
                m_DownloadAgentHelperUpdateBytesEventHandler -= value;
            }
        }

        /// <summary>
        /// 下载代理辅助器更新数据大小事件。
        /// </summary>
        public event EventHandler<DownloadAgentServiceUpdateLengthEventArgs> DownloadAgentHelperUpdateLength
        {
            add
            {
                m_DownloadAgentHelperUpdateLengthEventHandler += value;
            }
            remove
            {
                m_DownloadAgentHelperUpdateLengthEventHandler -= value;
            }
        }

        /// <summary>
        /// 下载代理辅助器完成事件。
        /// </summary>
        public event EventHandler<DownloadAgentServiceSuccessEventArgs> DownloadAgentHelperComplete
        {
            add
            {
                m_DownloadAgentHelperCompleteEventHandler += value;
            }
            remove
            {
                m_DownloadAgentHelperCompleteEventHandler -= value;
            }
        }

        /// <summary>
        /// 下载代理辅助器错误事件。
        /// </summary>
        public event EventHandler<DownloadAgentServiceErrorEventArgs> DownloadAgentHelperError
        {
            add
            {
                m_DownloadAgentHelperErrorEventHandler += value;
            }
            remove
            {
                m_DownloadAgentHelperErrorEventHandler -= value;
            }
        }

        /// <summary>
        /// 通过下载代理辅助器下载指定地址的数据。
        /// </summary>
        /// <param name="downloadUri">下载地址。</param>
        /// <param name="userData">用户自定义数据。</param>
        public void Download(string downloadUri, object userData)
        {
            if (!ValidateEventHandlers()) return;
            
            if (string.IsNullOrEmpty(downloadUri))
            {
                Debug.LogError("Download URI is invalid.");
                return;
            }

            m_UnityWebRequest = new UnityWebRequest(downloadUri);
            m_UnityWebRequest.downloadHandler = new DownloadAgentHandler(this);
            m_UnityWebRequest.SendWebRequest();
        }

        /// <summary>
        /// 通过下载代理辅助器下载指定地址的数据。
        /// </summary>
        /// <param name="downloadUri">下载地址。</param>
        /// <param name="fromPosition">下载数据起始位置。</param>
        /// <param name="userData">用户自定义数据。</param>
        public void Download(string downloadUri, int fromPosition, object userData)
        {
            if (!ValidateEventHandlers()) return;
            
            if (fromPosition < 0)
            {
                Debug.LogError("Invalid fromPosition: must be non-negative.");
                return;
            }

            m_UnityWebRequest = new UnityWebRequest(downloadUri);
            m_UnityWebRequest.SetRequestHeader("Range", Base.Utility.Text.Format("bytes={0}-", fromPosition.ToString()));
            m_UnityWebRequest.downloadHandler = new DownloadAgentHandler(this);
            m_UnityWebRequest.SendWebRequest();
        }

        /// <summary>
        /// 通过下载代理辅助器下载指定地址的数据。
        /// </summary>
        /// <param name="downloadUri">下载地址。</param>
        /// <param name="fromPosition">下载数据起始位置。</param>
        /// <param name="toPosition">下载数据结束位置。</param>
        /// <param name="userData">用户自定义数据。</param>
        public void Download(string downloadUri, int fromPosition, int toPosition, object userData)
        {
            if (!ValidateEventHandlers()) return;
            
            if (fromPosition < 0 || toPosition < fromPosition)
            {
                Debug.LogError("Invalid range parameters: fromPosition must be >= 0 and toPosition must be >= fromPosition.");
                return;
            }

            m_UnityWebRequest = new UnityWebRequest(downloadUri);
            m_UnityWebRequest.SetRequestHeader("Range", Base.Utility.Text.Format("bytes={0}-{1}", fromPosition.ToString(), toPosition.ToString()));
            m_UnityWebRequest.downloadHandler = new DownloadAgentHandler(this);
            m_UnityWebRequest.SendWebRequest();
        }
        
        private bool ValidateEventHandlers()
        {
            if (m_DownloadAgentHelperUpdateBytesEventHandler == null || 
                m_DownloadAgentHelperUpdateLengthEventHandler == null ||
                m_DownloadAgentHelperCompleteEventHandler == null || 
                m_DownloadAgentHelperErrorEventHandler == null)
            {
                Debug.LogError("Download agent helper handler is invalid.");
                return false;
            }
            return true;
        }

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (m_UnityWebRequest == null)
            {
                return;
            }

            bool isError = false;
            isError = m_UnityWebRequest.isNetworkError || m_UnityWebRequest.isHttpError;
            if (isError)
            {
                DownloadAgentServiceErrorEventArgs args =
                        DownloadAgentServiceErrorEventArgs.Create(m_UnityWebRequest.responseCode == RangeNotSatisfiableErrorCode, m_UnityWebRequest.error);

                m_DownloadAgentHelperErrorEventHandler(this, args);
                ReferencePool.Release(args);
            }
            else
            {
                if (m_UnityWebRequest.isDone)
                {
                    DownloadAgentServiceSuccessEventArgs args = DownloadAgentServiceSuccessEventArgs.Create((int) m_UnityWebRequest.downloadedBytes);
                    m_DownloadAgentHelperCompleteEventHandler(this, args);
                    ReferencePool.Release(args);
                }
            }
        }

        /// <summary>
        /// 重置下载代理辅助器。
        /// </summary>
        public void Reset()
        {
            if (m_UnityWebRequest != null)
            {
                m_UnityWebRequest.Abort();
                m_UnityWebRequest.Dispose();
                m_UnityWebRequest = null;
            }

            Array.Clear(m_CachedBytes, 0, CachedBytesLength);
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        /// <param name="disposing">释放资源标记。</param>
        private void Dispose(bool disposing)
        {
            if (m_Disposed)
            {
                return;
            }

            if (disposing)
            {
                if (m_UnityWebRequest != null)
                {
                    m_UnityWebRequest.Dispose();
                    m_UnityWebRequest = null;
                }
            }

            m_Disposed = true;
        }
    }
}
