// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadAgentServiceSuccessEventArgs.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadAgentServiceSuccessEventArgs
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public class DownloadAgentServiceSuccessEventArgs : FrameworkEventArgs
    {
        /// <summary>
        /// 初始化下载代理辅助器完成事件的新实例。
        /// </summary>
        public DownloadAgentServiceSuccessEventArgs()
        {
            Length = 0;
        }

        /// <summary>
        /// 获取下载的数据大小。
        /// </summary>
        public int Length
        {
            get;
            private set;
        }

        /// <summary>
        /// 创建下载代理辅助器完成事件。
        /// </summary>
        /// <param name="length">下载的数据大小。</param>
        /// <returns>创建的下载代理辅助器完成事件。</returns>
        public static DownloadAgentServiceSuccessEventArgs Create(int length)
        {
            if (length < 0)
            {
                throw new FrameworkException("Length is invalid.");
            }

            DownloadAgentServiceSuccessEventArgs downloadAgentHelperCompleteEventArgs = ReferencePool.Acquire<DownloadAgentServiceSuccessEventArgs>();
            downloadAgentHelperCompleteEventArgs.Length = length;

            return downloadAgentHelperCompleteEventArgs;
        }

        public override void Clear()
        {
            Length = 0;
        }
    }
}
