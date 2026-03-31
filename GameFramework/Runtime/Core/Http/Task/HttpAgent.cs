// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpAgent.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpAgent
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public class HttpAgent : ITaskAgent<HttpTask>
    {
        private static readonly byte[] EmptyByteArray = new byte[]{ };
        
        private readonly IHttpAgentService m_AgentService;

        private HttpTask m_Task;
        private float m_WaitTime;

        public HttpAgent()
        {
            m_AgentService = new HttpAgentService();
            m_Task = null;
            m_WaitTime = 0f;
        }

        public HttpTask Task
        {
            get
            {
                return m_Task;
            }
        }

        public float WaitTime
        {
            get
            {
                return m_WaitTime;
            }
        }

        public void Init()
        {
            m_AgentService.HttpAgentServiceSuccess -= OnHttpAgentServiceSuccess;
            m_AgentService.HttpAgentServiceFailure -= OnHttpAgentServiceFailure;
            m_AgentService.HttpAgentServiceSuccess += OnHttpAgentServiceSuccess;
            m_AgentService.HttpAgentServiceFailure += OnHttpAgentServiceFailure;
        }

        public void Reset()
        {
            m_AgentService.Reset();
            m_Task = null;
            m_WaitTime = 0f;
        }

        public void Shutdown()
        {
            Reset();
            m_AgentService.HttpAgentServiceSuccess -= OnHttpAgentServiceSuccess;
            m_AgentService.HttpAgentServiceFailure -= OnHttpAgentServiceFailure;
        }

        public TaskStatus Start(HttpTask task)
        {
            if (task == null)
            {
                throw new FrameworkException("Task is invalid.");
            }

            m_Task = task;
            m_Task.Status = HttpTaskStatus.Doing;

            if (!m_Task.IsPost)
            {
                m_AgentService.Get(m_Task.Url, m_Task.UserData);
            }
            else
            {
                byte[] postData = m_Task.GetPostData();
                m_AgentService.Post( m_Task.Url, postData, m_Task.UserData);
            }

            m_WaitTime = 0f;

            return TaskStatus.CanResume;
        }

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (m_AgentService != null)
            {
                m_AgentService.Update(elapseSeconds, realElapseSeconds);
            }

            if (m_Task.Status == HttpTaskStatus.Doing)
            {
                m_WaitTime += realElapseSeconds;
                if (m_WaitTime >= m_Task.Timeout)
                {
                    HttpAgentServiceFailureEventArgs args = HttpAgentServiceFailureEventArgs.Create((int)HttpStatusCode.GatewayTimeout, "Timeout");
                    OnHttpAgentServiceFailure(this, args);
                    ReferencePool.Release(args);
                }
            }
        }

        private void OnHttpAgentServiceSuccess(object sender, HttpAgentServiceSuccessEventArgs args)
        {
            m_AgentService.Reset();
            m_Task.Status = HttpTaskStatus.Done;

            if (m_Task.Callback != null)
            {
                ResponseResult result = new ResponseResult();
                result.Id = m_Task.SerialId;
                result.Code = args.Code;
                result.IsSuccess = true;
                result.Error = "";
                result.Bytes = args.GetResponseBytes();
                result.Text = args.GetResponseText();
                
                m_Task.Callback(result);
            }

            m_Task.IsDone = true;
        }

        private void OnHttpAgentServiceFailure(object sender, HttpAgentServiceFailureEventArgs args)
        {
            m_AgentService.Reset();
            m_Task.Status = HttpTaskStatus.Error;

            GameLog.LogError("Http request URL: {0} error: {1}", m_Task.Url, args.Error);

            if (m_Task.Callback != null)
            {
                ResponseResult result = new ResponseResult();
                result.Id = m_Task.SerialId;
                result.Code = args.Code;
                result.IsSuccess = false;
                result.Error = args.Error;
                result.Bytes = EmptyByteArray;
                result.Text = "";
                
                m_Task.Callback(result);
            }

            m_Task.IsDone = true;
        }
    }
}
