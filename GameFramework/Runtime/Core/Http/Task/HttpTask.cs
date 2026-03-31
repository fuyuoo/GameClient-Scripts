// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpTask.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpTask
// ========================================================================

using System;
using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public class HttpTask : TaskBase
    {
        private static int s_Serial = 0;

        private HttpTaskStatus m_Status;
        private string m_Url;
        private bool m_IsPost;
        private Action<ResponseResult> m_Callback;
        private byte[] m_PostData;
        private float m_Timeout;
        private object m_UserData;

        public HttpTask()
        {
            m_Status = HttpTaskStatus.Todo;
            m_Url = null;
            m_IsPost = false;
            m_PostData = null;
            m_Timeout = 0f;
            m_UserData = null;
        }

        public HttpTaskStatus Status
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

        public bool IsPost
        {
            get
            {
                return m_IsPost;
            }
        }

        public Action<ResponseResult> Callback
        {
            get
            {
                return m_Callback;
            }
        }

        public string Url
        {
            get
            {
                return m_Url;
            }
        }

        public float Timeout
        {
            get
            {
                return m_Timeout;
            }
        }

        public object UserData
        {
            get
            {
                return m_UserData;
            }
        }

        public static HttpTask CreatePost(string url, byte[] postData, Action<ResponseResult> callback, int priority, float timeout, object userData)
        {
            if (string.IsNullOrEmpty(url)) throw new ArgumentException("URL cannot be null or empty.");
            if (callback == null) throw new ArgumentNullException(nameof(callback));

            HttpTask task = ReferencePool.Acquire<HttpTask>();
            task.Init(++s_Serial, priority);
            task.m_Url = url;
            task.m_IsPost = true;
            task.m_Callback = callback;
            task.m_PostData = postData;
            task.m_Timeout = timeout;
            task.m_UserData = userData;

            return task;
        }

        public static HttpTask CreateGet(string url, Action<ResponseResult> callback, int priority, float timeout, object userData)
        {
            if (string.IsNullOrEmpty(url)) throw new ArgumentException("URL cannot be null or empty.");
            if (callback == null) throw new ArgumentNullException(nameof(callback));

            HttpTask task = ReferencePool.Acquire<HttpTask>();
            task.Init(++s_Serial, priority);
            task.m_Url = url;
            task.m_IsPost = false;
            task.m_Callback = callback;
            task.m_PostData = null;
            task.m_Timeout = timeout;
            task.m_UserData = userData;

            return task;
        }

        public override void Clear()
        {
            base.Clear();
            m_Status = HttpTaskStatus.Todo;
            m_Url = null;
            m_IsPost = false;
            m_Callback = null;
            m_PostData = null;
            m_Timeout = 0f;
            m_UserData = null;
        }

        public byte[] GetPostData()
        {
            return m_PostData;
        }
    }
}
