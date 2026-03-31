// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    LogWriter.cs
// Tag:         游戏日志控制器
// Time:        2025-08-26 16:00:00
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: LogWriter 游戏日志1.0.0 日志输出
// ========================================================================

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.Concurrent;
using UnityEngine;

namespace GameFramework.Core
{
	public class LogWriter
	{
		private static readonly ConcurrentQueue<List<string>> s_LogMsgQueue = new ConcurrentQueue<List<string>>();

		private static Task s_WriteTask;
		private static CancellationTokenSource s_Cts;
		private static readonly object s_FileLock = new object();

		public static Task InitAsync()
		{
			s_Cts = new CancellationTokenSource();
			s_WriteTask = Task.Run(() => WriteLoop(s_Cts.Token));
			return Task.CompletedTask;
		}

		private static async Task WriteLoop(CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				if (s_LogMsgQueue.IsEmpty)
				{
					try
					{
						await Task.Delay(1000, token);
					}
					catch (OperationCanceledException)
					{
						break;
					}

					continue;
				}

				try
				{
					while (s_LogMsgQueue.TryDequeue(out var log))
					{
						lock (s_FileLock)
						{
							for (int i = 0; i < GameDebugger.PushList.Count; i++)
							{
								GameDebugger.Writer.WriteLine(log[i]);
							}

							GameDebugger.Writer.Flush();
							GameDebugger.PushList.Clear();
						}

						// 在每次处理后检查取消请求
						if (token.IsCancellationRequested)
							break;
					}
				}
				catch (Exception e)
				{
					Debug.LogException(e);
				}
			}
		}

		public static async Task CloseLog()
		{
			// 取消任务
			s_Cts?.Cancel();

			// 等待任务完成（带有超时）
			if (s_WriteTask != null)
			{
				try
				{
					// 使用ConfigureAwait(false)避免死锁
					await s_WriteTask.ConfigureAwait(false);
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					Debug.LogException(ex);
				}
			}

			// 清理资源
			s_Cts?.Dispose();
			s_Cts = null;
			s_WriteTask = null;
		}

		public static void EnqueueLog(List<string> message)
		{
			s_LogMsgQueue.Enqueue(message);
		}

		/// <summary>
		/// 写日志文件。
		/// </summary>
		public static void WriteLog()
		{
			OnWriteAsync();
		}

		/// <summary>
		/// 异步写日志文件。
		/// </summary>
		public static void OnWriteAsync()
		{
			if (GameDebugger.FileInfo == null)
			{
				GameDebugger.FileInfo = new FileInfo(GameDebugger.filePath);
				if (GameDebugger.FileInfo == null)
				{
					Debug.LogError("[Log] m_fileInfo is null in OnWrite");
					return;
				}
			}

			if (GameDebugger.FileInfo.Exists && GameDebugger.PushList.Count > 0)
			{
				EnqueueLog(GameDebugger.PushList);
			}
		}
	}
}