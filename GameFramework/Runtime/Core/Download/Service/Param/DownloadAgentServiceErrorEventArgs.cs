// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadAgentServiceErrorEventArgs.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DownloadAgentServiceErrorEventArgs
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Core
{
    public class DownloadAgentServiceErrorEventArgs : FrameworkEventArgs
    {
        /// <summary>
        /// 初始化下载代理辅助器错误事件的新实例。
        /// </summary>
        public DownloadAgentServiceErrorEventArgs()
        {
            DeleteDownloading = false;
            ErrorMessage = null;
        }

        /// <summary>
        /// 获取是否需要删除正在下载的文件。
        /// </summary>
        public bool DeleteDownloading
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取错误信息。
        /// </summary>
        public string ErrorMessage
        {
            get;
            private set;
        }

        /// <summary>
        /// 创建下载代理辅助器错误事件。
        /// </summary>
        /// <param name="deleteDownloading">是否需要删除正在下载的文件。</param>
        /// <param name="errorMessage">错误信息。</param>
        /// <returns>创建的下载代理辅助器错误事件。</returns>
        public static DownloadAgentServiceErrorEventArgs Create(bool deleteDownloading, string errorMessage)
        {
            DownloadAgentServiceErrorEventArgs downloadAgentHelperErrorEventArgs = ReferencePool.Acquire<DownloadAgentServiceErrorEventArgs>();
            downloadAgentHelperErrorEventArgs.DeleteDownloading = deleteDownloading;
            downloadAgentHelperErrorEventArgs.ErrorMessage = errorMessage;
            return downloadAgentHelperErrorEventArgs;
        }

        public override void Clear()
        {
            DeleteDownloading = false;
            ErrorMessage = null;
        }
    }
}
