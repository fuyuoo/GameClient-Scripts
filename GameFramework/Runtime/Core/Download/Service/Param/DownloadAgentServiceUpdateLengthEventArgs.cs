// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadAgentServiceUpdateLengthEventArgs.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadAgentServiceUpdateLengthEventArgs
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public class DownloadAgentServiceUpdateLengthEventArgs : FrameworkEventArgs
    {
        /// <summary>
        /// 初始化下载代理辅助器更新数据大小事件的新实例。
        /// </summary>
        public DownloadAgentServiceUpdateLengthEventArgs()
        {
            DeltaLength = 0;
        }

        /// <summary>
        /// 获取下载的增量数据大小。
        /// </summary>
        public int DeltaLength
        {
            get;
            private set;
        }

        /// <summary>
        /// 创建下载代理辅助器更新数据大小事件。
        /// </summary>
        /// <param name="deltaLength">下载的增量数据大小。</param>
        /// <returns>创建的下载代理辅助器更新数据大小事件。</returns>
        public static DownloadAgentServiceUpdateLengthEventArgs Create(int deltaLength)
        {
            if (deltaLength <= 0)
            {
                throw new FrameworkException("Delta length is invalid.");
            }

            DownloadAgentServiceUpdateLengthEventArgs downloadAgentHelperUpdateLengthEventArgs = ReferencePool.Acquire<DownloadAgentServiceUpdateLengthEventArgs>();
            downloadAgentHelperUpdateLengthEventArgs.DeltaLength = deltaLength;

            return downloadAgentHelperUpdateLengthEventArgs;
        }

        /// <summary>
        /// 清理下载代理辅助器更新数据大小事件。
        /// </summary>
        public override void Clear()
        {
            DeltaLength = 0;
        }
    }
}
