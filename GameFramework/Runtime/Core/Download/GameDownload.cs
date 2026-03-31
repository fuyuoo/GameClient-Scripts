// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameDownload.cs
// Time:        2025-05-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameDownload 下载对外封装
// ========================================================================

namespace GameFramework.Core
{
	public static class GameDownload
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IDownloadManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IDownloadManager Manager
		{
			get { return s_Manager ?? (s_Manager = DownloadManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IDownloadManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameDownload] Don't set download manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 是否暂停下载
		/// </summary>
		public static bool IsPaused
		{
			get { return Manager.IsPaused; }
			set { Manager.IsPaused = value; }
		}

		/// <summary>
		/// 获取下载代理总数量
		/// </summary>
		public static int TotalAgentCount
		{
			get { return Manager.TotalAgentCount; }
		}

		/// <summary>
		/// 获取可用下载代理数量
		/// </summary>
		public static int FreeAgentCount
		{
			get { return Manager.FreeAgentCount; }
		}

		/// <summary>
		/// 获取工作中下载代理数量
		/// </summary>
		public static int WorkingAgentCount
		{
			get { return Manager.WorkingAgentCount; }
		}

		/// <summary>
		/// 获取或设置将缓冲区写入磁盘的临界大小
		/// </summary>
		public static int FlushSize
		{
			get { return Manager.FlushSize; }
			set { Manager.FlushSize = value; }
		}

		/// <summary>
		/// 获取或设置下载超时时间
		/// </summary>
		public static float TimeOut
		{
			get { return Manager.TimeOut; }
			set { Manager.TimeOut = value; }
		}

		/// <summary>
		/// 获取当前下载速度
		/// </summary>
		public static float CurrentSpeed
		{
			get { return Manager.CurrentSpeed; }
		}

		/// <summary>
		/// 增加下载任务
		/// </summary>
		/// <param name="downloadPath">下载后存放路径</param>
		/// <param name="downloadUri">原始下载地址</param>
		/// <returns>新增下载任务的序列编号</returns>
		public static int AddDownload(string downloadPath, string downloadUri)
		{
			return Manager.AddDownload(downloadPath, downloadUri);
		}

		/// <summary>
		/// 增加下载任务
		/// </summary>
		/// <param name="downloadPath">下载后存放路径</param>
		/// <param name="downloadUri">原始下载地址</param>
		/// <param name="userData">用户自定义数据</param>
		/// <returns>新增下载任务的序列编号</returns>
		public static int AddDownload(string downloadPath, string downloadUri, object userData)
		{
			return Manager.AddDownload(downloadPath, downloadUri, userData);
		}

		/// <summary>
		/// 增加下载任务
		/// </summary>
		/// <param name="downloadPath">下载后存放路径</param>
		/// <param name="downloadUri">原始下载地址</param>
		/// <param name="userData">用户自定义数据</param>
		/// <returns>新增下载任务的序列编号</returns>
		public static int AddDownload(string downloadPath, string downloadUri, int priority, object userData)
		{
			return Manager.AddDownload(downloadPath, downloadUri, priority, userData);
		}

		/// <summary>
		/// 移除下载任务
		/// </summary>
		/// <param name="id">要移除下载任务的序列编号</param>
		/// <returns>是否移除下载任务成功</returns>
		public static bool RemoveDownload(int id)
		{
			return Manager.RemoveDownload(id);
		}

		/// <summary>
		/// 移除所有下载任务
		/// </summary>
		public static void RemoveAllDownload()
		{
			Manager.RemoveAllDownload();
		}
	}
}