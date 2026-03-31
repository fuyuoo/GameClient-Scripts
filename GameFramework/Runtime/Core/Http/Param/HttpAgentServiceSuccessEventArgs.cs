// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpAgentServiceSuccessEventArgs.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpAgentServiceSuccessEventArgs
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public class HttpAgentServiceSuccessEventArgs : BaseEventArgs
    {
        public static readonly int EventId = typeof(HttpAgentServiceSuccessEventArgs).GetHashCode();

        private byte[] m_ResponseBytes;
        private long m_Code;

        public HttpAgentServiceSuccessEventArgs()
        {
            m_ResponseBytes = null;
            m_Code = 0;
        }

        public override int Id
        {
            get
            {
                return EventId;
            }
        }

        public long Code
        {
            get
            {
                return m_Code;
            }
        }

        public static HttpAgentServiceSuccessEventArgs Create(byte[] responseBytes, long code)
        {
            HttpAgentServiceSuccessEventArgs args = ReferencePool.Acquire<HttpAgentServiceSuccessEventArgs>();
            args.m_ResponseBytes = responseBytes;
            args.m_Code = code;

            return args;
        }

        public override void Clear()
        {
            m_ResponseBytes = null;
            m_Code = 0;
        }

        public byte[] GetResponseBytes()
        {
            return m_ResponseBytes;
        }

        public string GetResponseText()
        {
            return m_ResponseBytes == null ? string.Empty : m_ResponseBytes.GetStringUTF8(0, m_ResponseBytes.Length);
        }
    }
}
