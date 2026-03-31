// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadManager.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadManager
// ========================================================================

using GameFramework.Base;

namespace GameFramework.Core
{
    public class DownloadManager : FrameworkManagerBase<DownloadManager>, IDownloadManager
    {
        /// <summary>
        /// 下载任务池。
        /// </summary>
        private readonly TaskPool<DownloadTask> m_TaskPool;

        /// <summary>
        /// 下载代理数量。
        /// </summary>
        private int m_AgentCount;
        /// <summary>
        /// 缓冲大小。
        /// </summary>
        private int m_FlushSize;
        /// <summary>
        /// 下载超时时间。
        /// </summary>
        private float m_Timeout;

        /// <summary>
        /// 事件模块。
        /// </summary>
        private IEventManager m_EventModule;

        public DownloadManager()
        {
            m_TaskPool = new TaskPool<DownloadTask>();
            m_AgentCount = 3;
            m_FlushSize = 1024 * 1024;
            m_Timeout = 30f;
            m_EventModule = FrameworkManagerFactory.Inst.GetManager<EventManager>();
            InitAgentService();
        }

        public bool IsPaused
        {
            get
            {
                return m_TaskPool.IsPaused;
            }
            set
            {
                m_TaskPool.IsPaused = value;
            }
        }

        public int TotalAgentCount
        {
            get
            {
                return m_TaskPool.TotalAgentCount;
            }
        }

        public int FreeAgentCount
        {
            get
            {
                return m_TaskPool.FreeAgentCount;
            }
        }

        public int WorkingAgentCount
        {
            get
            {
                return m_TaskPool.WorkingAgentCount;
            }
        }

        public int AgentCount
        {
            get
            {
                return m_AgentCount;
            }
            set
            {
                m_AgentCount = value;
            }
        }

        public int FlushSize
        {
            get
            {
                return m_FlushSize;
            }
            set
            {
                m_FlushSize = value;
            }
        }

        public float TimeOut
        {
            get
            {
                return m_Timeout;
            }
            set
            {
                m_Timeout = value;
            }
        }

        public float CurrentSpeed
        {
            get
            {
                return 0.5f;
            }
        }

        private void InitAgentService()
        {
            if (m_AgentCount <= 0)
            {
                throw new FrameworkException("Download agent count is error.");
            }

            for (int i = 0; i < m_AgentCount; i++)
            {
                DownloadAgent agent = new DownloadAgent(new DownloadAgentService());
                agent.DownloadAgentStart += OnDownloadAgentStart;
                agent.DownloadAgentUpdate += OnDownloadAgentUpdate;
                agent.DownloadAgentSuccess += OnDownloadAgentSuccess;
                agent.DownloadAgentFailure += OnDownloadAgentFailure;
                m_TaskPool.AddAgent(agent);
            }
        }

        public int AddDownload(string downloadPath, string downloadUri)
        {
            return AddDownload(downloadPath, downloadUri, 0, null);
        }

        public int AddDownload(string downloadPath, string downloadUri, object userData)
        {
            return AddDownload(downloadPath, downloadUri, 0, userData);
        }

        public int AddDownload(string downloadPath, string downloadUri, int priority, object userData)
        {
            if (string.IsNullOrEmpty(downloadPath))
            {
                throw new FrameworkException("Download path is invalid.");
            }

            if (string.IsNullOrEmpty(downloadUri))
            {
                throw new FrameworkException("Download uri is invalid.");
            }

            if (TotalAgentCount <= 0)
            {
                throw new FrameworkException("You must add download agent first.");
            }

            DownloadTask downloadTask = DownloadTask.Create(downloadPath, downloadUri, priority, m_FlushSize, m_Timeout, userData);
            m_TaskPool.AddTask(downloadTask);

            return downloadTask.SerialId;
        }

        public void RemoveAllDownload()
        {
            m_TaskPool.RemoveAllTask();
        }

        public bool RemoveDownload(int id)
        {
            return m_TaskPool.RemoveTask(id);
        }

        protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
        {
            m_TaskPool.Update(deltaTime, unscaledDeltaTime);
        }

        private void OnDownloadAgentStart(DownloadAgent sender)
        {
            m_EventModule.DispatchEvent(DownloadStartEventArgs.ID,
                    DownloadStartEventArgs.Create(sender.Task.SerialId, sender.Task.DownloadPath, sender.Task.DownloadUri, sender.CurrentLength, sender.Task.UserData));
        }

        private void OnDownloadAgentUpdate(DownloadAgent sender, int lastDownloadedLength)
        {
            m_EventModule.DispatchEvent(DownloadUpdateEventArgs.ID, DownloadUpdateEventArgs.Create(sender.Task.SerialId, sender.Task.DownloadPath, sender.Task.DownloadUri, sender.CurrentLength, sender.Task.UserData));
        }

        private void OnDownloadAgentSuccess(DownloadAgent sender, int lastDownloadedLength)
        {
            m_EventModule.DispatchEvent(DownloadSuccessEventArgs.ID, DownloadSuccessEventArgs.Create(sender.Task.SerialId, sender.Task.DownloadPath, sender.Task.DownloadUri, sender.CurrentLength, sender.Task.UserData));
        }

        private void OnDownloadAgentFailure(DownloadAgent sender, string errorMessage)
        {
            m_EventModule.DispatchEvent(DownloadFailureEventArgs.ID, DownloadFailureEventArgs.Create(sender.Task.SerialId, sender.Task.DownloadPath, sender.Task.DownloadUri, errorMessage, sender.Task.UserData));
        }

        protected override void OnInit()
        {
        }

        protected override void OnClear()
        {
            m_TaskPool.Shutdown();
        }
    }
}
