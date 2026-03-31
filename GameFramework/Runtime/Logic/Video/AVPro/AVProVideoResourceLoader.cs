// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AVProVideoResourceLoader.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: AVProVideoResourceLoader
// ========================================================================

//#if !UNITY_OPENHARMONY
#define AVPRO_COMPILABLE
//#endif

#if AVPRO_COMPILABLE
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GameFramework.Base;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Core
{
	/// <summary>
	/// AVPro视频资源加载器类，专门用于加载和处理AVPro视频资源
	/// 只在AVPRO_COMPILABLE宏定义时编译
	/// </summary>
	public class AVProVideoResourceLoader : IVideoResourceLoader
	{
		#region Private Classes

		/// <summary>
		/// 加载请求状态枚举
		/// </summary>
		private enum LoadRequestState
		{
			NotStarted, // 未开始
			Downloading, // 下载中
			Copying, // 拷贝中
			Completed, // 已完成
			Failed // 失败
		}

		private class VideoResourceCallbackObject : IReference
		{
			private VideoResourceCallback m_Callback;

			private object m_UserData;

			public static VideoResourceCallbackObject Create(VideoResourceCallback callback, object userdata)
			{
				VideoResourceCallbackObject obj = ReferencePool.Acquire<VideoResourceCallbackObject>();
				obj.Init(callback, userdata);
				return obj;
			}

			public void Init(VideoResourceCallback callback, object userdata)
			{
				m_Callback = callback;
				m_UserData = userdata;
			}

			public void Dispose()
			{
				ReferencePool.Release(this);
			}

			public void Invoke(VideoResource res, string error)
			{
				if (m_Callback != null)
				{
					m_Callback(res, error, m_UserData);
				}
			}

			public void Clear()
			{
				m_Callback = null;
				m_UserData = null;
			}
		}

		/// <summary>
		/// 加载请求
		/// </summary>
		private class LoadRequest
		{
			public string Path; // 资源路径
			public List<VideoResourceCallbackObject> Callbacks = new List<VideoResourceCallbackObject>(); // 回调列表
			public LoadRequestState State; // 请求状态
			public UnityWebRequest WebRequest; // Web请求
			public string OriginalPath; // 原始文件路径
			public string TargetPath; // 目标文件路径
			public string ErrorMessage; // 错误信息
			public Task CopyTask; // 文件拷贝任务
			public int RefCount = 0; // 引用计数
			public byte[] DownloadedData; // 下载的数据

			/// <summary>
			/// 释放
			/// </summary>
			public void Dispose()
			{
				foreach (var cb in Callbacks)
				{
					if (cb != null)
					{
						cb.Dispose();
					}
				}
			}
		}

		#endregion

		#region Constructor Method

		public AVProVideoResourceLoader()
		{
		}

		#endregion

		#region Private Fields

		/// <summary>
		/// 临时视频文件夹名
		/// </summary>
		private const string TEMP_VIDEO_FOLDER = "TempVideos";

		/// <summary>
		/// One-to-one:拷贝的资源路径|目标资源路径
		/// </summary>
		private readonly Dictionary<string, string> m_CopiedFilePathCache = new Dictionary<string, string>();

		/// <summary>
		/// 已加载资源缓存映射表
		/// </summary>
		private readonly Dictionary<string, VideoResource> m_LoadedResourceCache =
				new Dictionary<string, VideoResource>();

		/// <summary>
		/// 请求队列
		/// </summary>
		private readonly LinkedList<LoadRequest> m_LoadRequests = new LinkedList<LoadRequest>();

		/// <summary>
		/// 当前处理的请求
		/// </summary>
		private LoadRequest m_CurrentRequest;

		/// <summary>
		/// 资源路径到请求的映射
		/// </summary>
		private readonly Dictionary<string, LoadRequest> m_PathToRequestMap = new Dictionary<string, LoadRequest>();

		#endregion

		#region Public Methods

		/// <summary>
		/// 加载视频资源
		/// </summary>
		/// <param name="_path">资源路径</param>
		/// <param name="_callback">加载回调</param>
		public void LoadResource(string _path, VideoResourceCallback _callback, object userdata)
		{
			if (_callback == null) return;

			string requestKey = _path.ToLower(); // 使用路径作为键

			// 首先检查资源缓存
			if (m_LoadedResourceCache.TryGetValue(requestKey, out var cachedResource))
			{
				// 增加引用计数
				cachedResource.AddRef();

				// 直接返回缓存的资源，不需要更新缓存（因为VideoResource现在是引用类型）
				_callback(cachedResource, "", userdata);
				return;
			}

			// 检查是否已有相同资源的请求
			if (m_PathToRequestMap.TryGetValue(requestKey, out var existingRequest))
			{
				//构建回调对象
				// 将回调添加到现有请求中
				existingRequest.Callbacks.Add(VideoResourceCallbackObject.Create(_callback, userdata));

				// 增加请求的引用计数
				existingRequest.RefCount++;

				return;
			}

			// 创建新请求
			var request = new LoadRequest
			{
					Path = _path,
					State = LoadRequestState.NotStarted,
					RefCount = 1 // 初始引用计数为1
			};
			request.Callbacks.Add(VideoResourceCallbackObject.Create(_callback, userdata));

			// 添加到映射和队列
			m_PathToRequestMap[requestKey] = request;
			m_LoadRequests.AddLast(request);
		}

		/// <summary>
		/// 卸载资源，减少引用计数，当引用计数为0时释放资源
		/// </summary>
		/// <param name="_path">资源路径</param>
		public void UnloadResource(string _path)
		{
			string requestKey = _path.ToLower();

			// 1. 检查是否有正在加载的请求
			if (m_PathToRequestMap.TryGetValue(requestKey, out var existingRequest))
			{
				// 减少请求的引用计数
				existingRequest.RefCount--;

				// 如果引用计数为0，取消加载并移除请求
				if (existingRequest.RefCount <= 0)
				{
					// 如果是当前正在处理的请求，需要根据状态清理资源
					if (m_CurrentRequest == existingRequest)
					{
						switch (existingRequest.State)
						{
							case LoadRequestState.Downloading:
								// 下载阶段：取消WebRequest
								if (existingRequest.WebRequest != null && !existingRequest.WebRequest.isDone)
								{
									existingRequest.WebRequest.Abort();
									existingRequest.WebRequest.Dispose();
									existingRequest.WebRequest = null;
								}

								break;

							case LoadRequestState.Copying:
								// 复制阶段：清理下载的数据
								existingRequest.DownloadedData = null;
								break;
						}

						// 清空当前请求
						m_CurrentRequest = null;
					}

					//从队列中移除被取消的请求
					m_LoadRequests.Remove(existingRequest);
					// 从请求映射中移除
					m_PathToRequestMap.Remove(requestKey);

					Debug.Log($"Loading request canceled: {_path}, State: {existingRequest.State}");

					existingRequest.Dispose();
				}

				return;
			}

			// 2. 检查资源是否已加载到缓存中
			if (m_LoadedResourceCache.TryGetValue(requestKey, out var cachedResource))
			{
				// 减少引用计数，检查是否应该卸载
				bool shouldUnload = cachedResource.Release();

				if (shouldUnload)
				{
					// 引用计数为0，从缓存中移除
					m_LoadedResourceCache.Remove(requestKey);
					Debug.Log($"Resource unloaded: {_path}");
				}
				// 不需要更新缓存，因为VideoResource现在是引用类型
			}
		}

		/// <summary>
		/// 清理临时文件，只删除创建时间超过一周的文件
		/// </summary>
		public void CleanupTempFiles()
		{
			var tempFolder = Path.Combine(Application.persistentDataPath, TEMP_VIDEO_FOLDER);
			if (!Directory.Exists(tempFolder))
			{
				return;
			}

			try
			{
				// 定义过期时间为一周（7天）
				TimeSpan expireTime = TimeSpan.FromDays(7);
				DateTime now = DateTime.Now;
				int filesDeleted = 0;

				// 获取文件夹中的所有文件
				string[] files = Directory.GetFiles(tempFolder);

				foreach (string filePath in files)
				{
					FileInfo fileInfo = new FileInfo(filePath);

					// 检查文件是否超过一周
					if ((now - fileInfo.CreationTime) > expireTime)
					{
						try
						{
							// 从缓存映射中移除对应的条目
							foreach (var entry in m_CopiedFilePathCache.ToList())
							{
								if (entry.Value == filePath)
								{
									m_CopiedFilePathCache.Remove(entry.Key);
									break;
								}
							}

							// 删除文件
							File.Delete(filePath);
							filesDeleted++;
						}
						catch (Exception ex)
						{
							Debug.LogWarning($"Failed to delete expired file {filePath}: {ex.Message}");
						}
					}
				}

				Debug.Log($"Cleaned up {filesDeleted} expired temporary files (older than 7 days)");
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to cleanup temp files: {ex.Message}");
			}
		}

		/// <summary>
		/// 更新方法，需要在每帧调用
		/// </summary>
		public void Update()
		{
			// 如果当前没有处理中的请求，从队列中获取一个
			if (m_CurrentRequest == null && m_LoadRequests.Count > 0)
			{
				m_CurrentRequest = m_LoadRequests.First.Value;
				m_LoadRequests.RemoveFirst();
				InitializeRequest(m_CurrentRequest);
			}

			// 处理当前请求
			if (m_CurrentRequest != null)
			{
				ProcessCurrentRequest();
			}
		}

		public void OnDispose()
		{
			CleanupTempFiles();
		}

		#endregion

		#region Private Methods

		/// <summary>
		/// 获取加载资源路径
		/// </summary>
		string GetLoadAssetPath(string path)
		{
			return ("Video/" + path).ToLower();
		}

		/// <summary>
		/// 判断是否需要拷贝文件
		/// </summary>
		private bool NeedsCopyFile(string path)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
            return path.StartsWith(Application.streamingAssetsPath);
#else
			return false;
#endif
		}

		/// <summary>
		/// 初始化请求
		/// </summary>
		private void InitializeRequest(LoadRequest request)
		{
			var originalPath = GameRes.GetResPath(request.Path);
			request.OriginalPath = originalPath;

			// 判断是否需要拷贝
			if (NeedsCopyFile(originalPath))
			{
				var fileName = Path.GetFileName(originalPath);
				var tempFolder = Path.Combine(Application.persistentDataPath, TEMP_VIDEO_FOLDER);
				var tempFilePath = Path.Combine(tempFolder, fileName);
				request.TargetPath = tempFilePath;

				// 检查缓存
				if (m_CopiedFilePathCache.TryGetValue(originalPath, out var cachedPath))
				{
					if (File.Exists(cachedPath))
					{
						// 缓存中存在，直接完成
						request.TargetPath = cachedPath;
						request.State = LoadRequestState.Completed;
						return;
					}

					m_CopiedFilePathCache.Remove(originalPath);
				}

				// 确保目录存在
				Directory.CreateDirectory(tempFolder);

				// 开始下载
				request.WebRequest = UnityWebRequest.Get(originalPath);
				request.WebRequest.SendWebRequest();
				request.State = LoadRequestState.Downloading;
			}
			else
			{
				// 不需要拷贝，直接完成
				request.State = LoadRequestState.Completed;
			}
		}

		/// <summary>
		/// 处理当前请求
		/// </summary>
		private void ProcessCurrentRequest()
		{
			switch (m_CurrentRequest.State)
			{
				case LoadRequestState.Downloading:
					ProcessDownloading();
					break;

				case LoadRequestState.Copying:
					ProcessCopying();
					break;

				case LoadRequestState.Completed:
					CompleteRequest();
					break;

				case LoadRequestState.Failed:
					FailRequest();
					break;
			}
		}

		/// <summary>
		/// 处理下载阶段
		/// </summary>
		private void ProcessDownloading()
		{
			if (m_CurrentRequest.WebRequest.isDone)
			{
				if (m_CurrentRequest.WebRequest.result == UnityWebRequest.Result.Success)
				{
					// 保存下载的数据
					m_CurrentRequest.DownloadedData = m_CurrentRequest.WebRequest.downloadHandler.data;

					// 清理WebRequest资源
					m_CurrentRequest.WebRequest.Dispose();
					m_CurrentRequest.WebRequest = null;

					// 转换状态为拷贝中
					m_CurrentRequest.State = LoadRequestState.Copying;
				}
				else
				{
					// 下载失败
					m_CurrentRequest.State = LoadRequestState.Failed;
					m_CurrentRequest.ErrorMessage = $"下载失败: {m_CurrentRequest.WebRequest.error}";

					// 清理WebRequest资源
					m_CurrentRequest.WebRequest.Dispose();
					m_CurrentRequest.WebRequest = null;
				}
			}
		}

		/// <summary>
		/// 处理拷贝阶段
		/// </summary>
		private void ProcessCopying()
		{
			// 已经开始拷贝，检查是否完成
			if (m_CurrentRequest.CopyTask != null)
			{
				if (m_CurrentRequest.CopyTask.IsCompleted)
				{
					if (m_CurrentRequest.CopyTask.IsFaulted)
					{
						// 拷贝失败
						m_CurrentRequest.State = LoadRequestState.Failed;
						m_CurrentRequest.ErrorMessage =
								$"文件写入失败: {m_CurrentRequest.CopyTask.Exception?.InnerException?.Message}";
					}
					else
					{
						// 拷贝成功
						m_CopiedFilePathCache[m_CurrentRequest.OriginalPath] = m_CurrentRequest.TargetPath;
						m_CurrentRequest.State = LoadRequestState.Completed;
					}

					// 清理资源
					m_CurrentRequest.CopyTask = null;
					m_CurrentRequest.DownloadedData = null; // 清理下载数据
				}

				return;
			}

			// 开始拷贝
			var targetPath = m_CurrentRequest.TargetPath;
			var data = m_CurrentRequest.DownloadedData;

			m_CurrentRequest.CopyTask = Task.Run(() => { File.WriteAllBytes(targetPath, data); });
		}

		/// <summary>
		/// 完成请求
		/// </summary>
		private void CompleteRequest()
		{
			var finalPath = m_CurrentRequest.TargetPath ?? m_CurrentRequest.OriginalPath;

			// 修改：使用 AVProVideoResource 替代 VideoResource
			var videoResource = new AVProVideoResource(true, finalPath);

			// 调整引用计数以匹配请求中的引用计数
			// 减1是因为构造函数已初始化为1
			for (int i = 1; i < m_CurrentRequest.RefCount; i++)
			{
				videoResource.AddRef();
			}

			// 添加到资源缓存
			string cacheKey = m_CurrentRequest.Path.ToLower();
			m_LoadedResourceCache[cacheKey] = videoResource;

			// 调用所有回调
			foreach (var callback in m_CurrentRequest.Callbacks)
			{
				callback.Invoke(videoResource, "");
			}

			// 移除映射
			string requestKey = m_CurrentRequest.Path.ToLower();
			m_PathToRequestMap.Remove(requestKey);

			m_CurrentRequest.Dispose();

			m_CurrentRequest = null;
		}

		/// <summary>
		/// 请求失败
		/// </summary>
		private void FailRequest()
		{
			Debug.LogError(m_CurrentRequest.ErrorMessage);

			// 调用所有回调
			foreach (var callback in m_CurrentRequest.Callbacks)
			{
				callback.Invoke(default, m_CurrentRequest.ErrorMessage);
			}

			// 移除映射
			string requestKey = m_CurrentRequest.Path.ToLower();
			m_PathToRequestMap.Remove(requestKey);

			m_CurrentRequest.Dispose();

			m_CurrentRequest = null;
		}

		#endregion
	}
}
#endif