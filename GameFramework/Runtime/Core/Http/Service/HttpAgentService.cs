// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpAgentService.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpAgentService
// ========================================================================

using System;
using System.Text;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Core
{
    public sealed class HttpAgentService : HttpAgentServiceBase, IDisposable
    {
        /// <summary>
        /// 请求对象。
        /// </summary>
        private UnityWebRequest m_WebRequest;
        /// <summary>
        /// 对象是否释放。
        /// </summary>
        private bool m_Disposed = false;

        private EventHandler<HttpAgentServiceSuccessEventArgs> m_HttpAgentServiceSuccessHandler;
        private EventHandler<HttpAgentServiceFailureEventArgs> m_HttpAgentServiceFailureHandler;

        public override event EventHandler<HttpAgentServiceSuccessEventArgs> HttpAgentServiceSuccess
        {
            add
            {
                m_HttpAgentServiceSuccessHandler += value;
            }
            remove
            {
                m_HttpAgentServiceSuccessHandler -= value;
            }
        }

        public override event EventHandler<HttpAgentServiceFailureEventArgs> HttpAgentServiceFailure
        {
            add
            {
                m_HttpAgentServiceFailureHandler += value;
            }
            remove
            {
                m_HttpAgentServiceFailureHandler -= value;
            }
        }

        /// <summary>
        /// 请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="userData"></param>
        public override void Get(string url, object userData)
        {
            if (m_HttpAgentServiceSuccessHandler == null || m_HttpAgentServiceFailureHandler == null)
            {
                Debug.LogError("Http agent service handler is invalid.");
                return;
            }
            
            if (string.IsNullOrEmpty(url))
            {
                Debug.LogError("Http agent service url is invalid.");
                return;
            }

            if (m_WebRequest != null)
            {
                Debug.LogError("m_WebRequest(UnityWebRequest) is not finished!!!");
            }
            
            m_WebRequest = UnityWebRequest.Get(url);
            m_WebRequest.certificateHandler = new HttpVerifyCertificate();
            m_WebRequest.SendWebRequest();
        }

        /// <summary>
        /// 请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="userData"></param>
        public override void Post(string url, byte[] postData, object userData)
        {
            if (m_HttpAgentServiceSuccessHandler == null || m_HttpAgentServiceFailureHandler == null)
            {
                Debug.LogError("Http agent service handler is invalid.");
                return;
            }
            
            if (string.IsNullOrEmpty(url))
            {
                Debug.LogError("Http agent service url is invalid.");
                return;
            }
            if (postData == null)
            {
                Debug.LogError("Http agent service post data is invalid.");
                return;
            }

            m_WebRequest = new UnityWebRequest(url, "POST");
            m_WebRequest.SetRequestHeader("Content-Type", "application/json");
            // m_WebRequest.SetRequestHeader("Accept", "application/proto_pg");
            m_WebRequest.downloadHandler = new DownloadHandlerBuffer();
            m_WebRequest.uploadHandler = new UploadHandlerRaw(postData);
            m_WebRequest.certificateHandler = new HttpVerifyCertificate();
            m_WebRequest.SendWebRequest();
        }

        /// <summary>
        /// 更新。
        /// </summary>
        /// <param name="elapseSeconds"></param>
        /// <param name="realElapseSeconds"></param>
        public override void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (m_WebRequest == null || !m_WebRequest.isDone)
            {
                return;
            }

            bool isError = m_WebRequest.result == UnityWebRequest.Result.ConnectionError || m_WebRequest.result == UnityWebRequest.Result.ProtocolError ||
                           m_WebRequest.result == UnityWebRequest.Result.DataProcessingError;

            if (isError)
            {
                HttpAgentServiceFailureEventArgs args = HttpAgentServiceFailureEventArgs.Create(m_WebRequest.responseCode, m_WebRequest.error);
                m_HttpAgentServiceFailureHandler(this, args);
                ReferencePool.Release(args);
            }
            else if (m_WebRequest.downloadHandler.isDone)
            {
                HttpAgentServiceSuccessEventArgs args = HttpAgentServiceSuccessEventArgs.Create(m_WebRequest.downloadHandler.data, m_WebRequest.responseCode);
                m_HttpAgentServiceSuccessHandler(this, args);
                ReferencePool.Release(args);
            }
        }

        /// <summary>
        /// 重置服务。
        /// </summary>
        public override void Reset()
        {
            if (m_WebRequest != null)
            {
                m_WebRequest.Dispose();
                m_WebRequest = null;
            }
        }

        /// <summary>
        /// 释放对象。
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放。
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (m_Disposed)
            {
                return;
            }

            if (disposing)
            {
                if (m_WebRequest != null)
                {
                    m_WebRequest.Dispose();
                    m_WebRequest = null;
                }
            }

            m_Disposed = true;
        }
    }
}
