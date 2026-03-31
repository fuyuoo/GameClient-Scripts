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

using GameFramework.Base;
using UnityEngine.Networking;

namespace GameFramework.Core
{
    public sealed partial class DownloadAgentService
    {
        private class DownloadAgentHandler : DownloadHandlerScript
        {
            private readonly DownloadAgentService m_Owner;

            public DownloadAgentHandler(DownloadAgentService owner) : base(owner.m_CachedBytes)
            {
                m_Owner = owner;
            }

            protected override bool ReceiveData(byte[] buffer, int dataLength)
            {
                if (m_Owner != null && m_Owner.m_UnityWebRequest != null && dataLength > 0)
                {
                    DownloadAgentServiceUpdateBufferEventArgs downloadAgentHelperUpdateBytesEventArgs = DownloadAgentServiceUpdateBufferEventArgs.Create(buffer, 0, dataLength);
                    m_Owner.m_DownloadAgentHelperUpdateBytesEventHandler(this, downloadAgentHelperUpdateBytesEventArgs);
                    ReferencePool.Release(downloadAgentHelperUpdateBytesEventArgs);
                   
                    DownloadAgentServiceUpdateLengthEventArgs downloadAgentHelperUpdateLengthEventArgs = DownloadAgentServiceUpdateLengthEventArgs.Create(dataLength);
                    m_Owner.m_DownloadAgentHelperUpdateLengthEventHandler(this, downloadAgentHelperUpdateLengthEventArgs);
                    ReferencePool.Release(downloadAgentHelperUpdateLengthEventArgs);
                }

                return base.ReceiveData(buffer, dataLength);
            }
        }
    }
}