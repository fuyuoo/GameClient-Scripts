// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpAgentServiceFailureEventArgs.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpAgentServiceFailureEventArgs
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public class HttpAgentServiceFailureEventArgs : BaseEventArgs
    {
        public static readonly int EventId = typeof(HttpAgentServiceFailureEventArgs).GetHashCode();

        private long m_Code;
        private string m_Error;

        public HttpAgentServiceFailureEventArgs()
        {
            m_Code = 0;
            m_Error = string.Empty;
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

        public string Error
        {
            get
            {
                return m_Error;
            }
        }

        public static HttpAgentServiceFailureEventArgs Create(long code, string error)
        {
            HttpAgentServiceFailureEventArgs args = ReferencePool.Acquire<HttpAgentServiceFailureEventArgs>();
            args.m_Code = code;
            args.m_Error = error;

            return args;
        }

        public override void Clear()
        {
            m_Code = 0;
            m_Error = string.Empty;
        }
    }
}
