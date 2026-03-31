// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadAgent.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadAgent
// ========================================================================

using System;
using System.IO;
using GameFramework.Base;

namespace GameFramework.Core
{
    public class DownloadAgent : ITaskAgent<DownloadTask>, IDisposable
    {
        private readonly IDownloadAgentService m_Service;

        private DownloadTask m_Task;
        private FileStream m_FileStream;
        private int m_WaitFlushSize;
        private float m_WaitTime;
        private int m_StartLength;
        private int m_DownloadedLength;
        private int m_SavedLength;
        private bool m_Disposed;

        public FrameworkAction<DownloadAgent> DownloadAgentStart;
        public FrameworkAction<DownloadAgent, int> DownloadAgentUpdate;
        public FrameworkAction<DownloadAgent, int> DownloadAgentSuccess;
        public FrameworkAction<DownloadAgent, string> DownloadAgentFailure;

        public DownloadAgent(IDownloadAgentService agentService)
        {
            if (agentService == null)
            {
                throw new FrameworkException("Download agent service is null.");
            }

            m_Service = agentService;
            m_Task = null;
            m_FileStream = null;
            m_WaitFlushSize = 0;
            m_WaitTime = 0f;
            m_StartLength = 0;
            m_DownloadedLength = 0;
            m_SavedLength = 0;
            m_Disposed = false;
            DownloadAgentStart = null;
            DownloadAgentUpdate = null;
            DownloadAgentSuccess = null;
            DownloadAgentFailure = null;
        }

        public DownloadTask Task
        {
            get
            {
                return m_Task;
            }
        }

        /// <summary>
        /// 获取已经等待时间。
        /// </summary>
        public float WaitTime
        {
            get
            {
                return m_WaitTime;
            }
        }

        /// <summary>
        /// 获取开始下载时已经存在的大小。
        /// </summary>
        public int StartLength
        {
            get
            {
                return m_StartLength;
            }
        }

        /// <summary>
        /// 获取本次已经下载的大小。
        /// </summary>
        public int DownloadedLength
        {
            get
            {
                return m_DownloadedLength;
            }
        }

        /// <summary>
        /// 获取当前的大小。
        /// </summary>
        public int CurrentLength
        {
            get
            {
                return m_StartLength + m_DownloadedLength;
            }
        }

        /// <summary>
        /// 获取已经存盘的大小。
        /// </summary>
        public int SavedLength
        {
            get
            {
                return m_SavedLength;
            }
        }

        public void Init()
        {
            m_Service.DownloadAgentHelperUpdateBytes += OnDownloadAgentHelperUpdateBytes;
            m_Service.DownloadAgentHelperUpdateLength += OnDownloadAgentHelperUpdateLength;
            m_Service.DownloadAgentHelperComplete += OnDownloadAgentHelperComplete;
            m_Service.DownloadAgentHelperError += OnDownloadAgentHelperError;
        }

        public TaskStatus Start(DownloadTask task)
        {
            if (task == null)
            {
                throw new FrameworkException("Task is invalid.");
            }

            m_Task = task;
            m_Task.Status = DownloadStatus.Doing;
            string downloadFile = $"{m_Task.DownloadPath}.downloading";
            try
            {
                if (File.Exists(downloadFile))
                {
                    m_FileStream = File.OpenWrite(downloadFile);
                    m_FileStream.Seek(0, SeekOrigin.End);
                    m_StartLength = m_SavedLength = (int) m_FileStream.Length;
                    m_DownloadedLength = 0;
                }
                else
                {
                    string directory = Path.GetDirectoryName(m_Task.DownloadPath);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    m_FileStream = new FileStream(downloadFile, FileMode.Create, FileAccess.Write);
                    m_StartLength = m_SavedLength = m_DownloadedLength = 0;
                }

                if (DownloadAgentStart != null)
                {
                    DownloadAgentStart(this);
                }

                if (m_StartLength > 0)
                {
                    m_Service.Download(m_Task.DownloadUri, m_StartLength, m_Task.UserData);
                }
                else
                {
                    m_Service.Download(m_Task.DownloadUri, m_Task.UserData);
                }

                return TaskStatus.CanResume;
            }
            catch (Exception exception)
            {
                DownloadAgentServiceErrorEventArgs downloadAgentHelperErrorEventArgs = DownloadAgentServiceErrorEventArgs.Create(false, exception.ToString());
                OnDownloadAgentHelperError(this, downloadAgentHelperErrorEventArgs);
                ReferencePool.Release(downloadAgentHelperErrorEventArgs);

                return TaskStatus.UnknownError;
            }
        }

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (m_Task.Status == DownloadStatus.Doing)
            {
                m_WaitTime += realElapseSeconds;
                if (m_WaitTime >= m_Task.Timeout)
                {
                    DownloadAgentServiceErrorEventArgs downloadAgentHelperErrorEventArgs = DownloadAgentServiceErrorEventArgs.Create(false, "Timeout");
                    OnDownloadAgentHelperError(this, downloadAgentHelperErrorEventArgs);
                    ReferencePool.Release(downloadAgentHelperErrorEventArgs);
                }
            }

            if (m_Service != null)
            {
                m_Service.Update(elapseSeconds, realElapseSeconds);
            }
        }

        private void OnDownloadAgentHelperUpdateBytes(object sender, DownloadAgentServiceUpdateBufferEventArgs e)
        {
            m_WaitTime = 0f;
            try
            {
                m_FileStream.Write(e.GetBytes(), e.Offset, e.Length);
                m_WaitFlushSize += e.Length;
                m_SavedLength += e.Length;
                if (m_WaitFlushSize >= m_Task.FlushSize)
                {
                    m_FileStream.Flush();
                    m_WaitFlushSize = 0;
                }
            }
            catch (Exception exception)
            {
                DownloadAgentServiceErrorEventArgs downloadAgentHelperErrorEventArgs = DownloadAgentServiceErrorEventArgs.Create(false, exception.ToString());
                OnDownloadAgentHelperError(this, downloadAgentHelperErrorEventArgs);
                ReferencePool.Release(downloadAgentHelperErrorEventArgs);
            }
        }

        private void OnDownloadAgentHelperUpdateLength(object sender, DownloadAgentServiceUpdateLengthEventArgs e)
        {
            m_WaitTime = 0f;
            m_DownloadedLength += e.DeltaLength;
            if (DownloadAgentUpdate != null)
            {
                DownloadAgentUpdate(this, e.DeltaLength);
            }
        }

        private void OnDownloadAgentHelperComplete(object sender, DownloadAgentServiceSuccessEventArgs e)
        {
            m_WaitTime = 0f;
            m_DownloadedLength = e.Length;
            if (m_SavedLength != CurrentLength)
            {
                throw new FrameworkException("Internal download error.");
            }

            m_Service.Reset();
            m_FileStream.Close();
            m_FileStream = null;
            if (File.Exists(m_Task.DownloadPath))
            {
                File.Delete(m_Task.DownloadPath);
            }

            File.Move(Utility.Text.Format("{0}.downloading", m_Task.DownloadPath), m_Task.DownloadPath);
            m_Task.Status = DownloadStatus.Done;
            if (DownloadAgentSuccess != null)
            {
                DownloadAgentSuccess(this, e.Length);
            }

            m_Task.IsDone = true;
        }

        private void OnDownloadAgentHelperError(object sender, DownloadAgentServiceErrorEventArgs e)
        {
            m_Service.Reset();
            if (m_FileStream != null)
            {
                m_FileStream.Close();
                m_FileStream = null;
            }

            if (e.DeleteDownloading)
            {
                File.Delete(Utility.Text.Format("{0}.downloading", m_Task.DownloadPath));
            }

            m_Task.Status = DownloadStatus.Error;
            if (DownloadAgentFailure != null)
            {
                DownloadAgentFailure(this, e.ErrorMessage);
            }

            m_Task.IsDone = true;
        }

        public void Reset()
        {
            m_Service.Reset();
            if (m_FileStream != null)
            {
                m_FileStream.Close();
                m_FileStream = null;
            }

            m_Task = null;
            m_WaitFlushSize = 0;
            m_WaitTime = 0f;
            m_StartLength = 0;
            m_DownloadedLength = 0;
            m_SavedLength = 0;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (m_Disposed)
            {
                return;
            }

            if (disposing)
            {
                if (m_FileStream != null)
                {
                    m_FileStream.Dispose();
                    m_FileStream = null;
                }
            }

            m_Disposed = true;
        }

        public void Shutdown()
        {
            Dispose();
            m_Service.DownloadAgentHelperUpdateBytes -= OnDownloadAgentHelperUpdateBytes;
            m_Service.DownloadAgentHelperUpdateLength -= OnDownloadAgentHelperUpdateLength;
            m_Service.DownloadAgentHelperComplete -= OnDownloadAgentHelperComplete;
            m_Service.DownloadAgentHelperError -= OnDownloadAgentHelperError;
        }
    }
}
