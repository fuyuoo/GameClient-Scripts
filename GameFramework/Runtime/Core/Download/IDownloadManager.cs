// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IDownloadManager.cs
// Time:        2021-12-27 20:35:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IDownloadManager
// ========================================================================

namespace GameFramework.Core
{
    public interface IDownloadManager
    {
        bool IsPaused
        {
            get;
            set;
        }

        int TotalAgentCount
        {
            get;
        }

        int FreeAgentCount
        {
            get;
        }

        int WorkingAgentCount
        {
            get;
        }

        int FlushSize
        {
            get;
            set;
        }

        float TimeOut
        {
            get;
            set;
        }

        float CurrentSpeed
        {
            get;
        }

        /// <summary>
        /// 增加下载任务。
        /// </summary>
        /// <param name="downloadPath">下载后存放路径</param>
        /// <param name="downloadUri">原始下载地址</param>
        /// <returns>新增下载任务的序列编号</returns>
        int AddDownload(string downloadPath, string downloadUri);

        /// <summary>
        /// 增加下载任务。
        /// </summary>
        /// <param name="downloadPath">下载后存放路径</param>
        /// <param name="downloadUri">原始下载地址</param>
        /// <param name="userData">用户自定义数据</param>
        /// <returns>新增下载任务的序列编号</returns>
        int AddDownload(string downloadPath, string downloadUri, object userData);

        /// <summary>
        /// 增加下载任务。
        /// </summary>
        /// <param name="downloadPath">下载后存放路径</param>
        /// <param name="downloadUri">原始下载地址</param>
        /// <param name="userData">用户自定义数据</param>
        /// <returns>新增下载任务的序列编号</returns>
        int AddDownload(string downloadPath, string downloadUri, int priority, object userData);

        /// <summary>
        /// 移除下载任务。
        /// </summary>
        /// <param name="id">要移除下载任务的序列编号</param>
        /// <returns>是否移除下载任务成功</returns>
        bool RemoveDownload(int id);

        /// <summary>
        /// 移除所有下载任务。
        /// </summary>
        void RemoveAllDownload();
    }
}
