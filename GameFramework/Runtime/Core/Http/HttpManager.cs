// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpManager.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpManager
// ========================================================================

using System;
using System.Text;
using GameFramework.Base;

namespace GameFramework.Core
{
	public class HttpManager : FrameworkManagerBase<HttpManager>, IHttpManager
	{
		private static readonly ILog log = GameLog.GetLogger(typeof(HttpManager));
		/// <summary>
		/// 默认优先级。
		/// </summary>
		private const int DEFAULT_PRIORITY = 0;

		private readonly TaskPool<HttpTask> m_TaskPool;
		private float m_Timeout;

		public HttpManager()
		{
			m_TaskPool = new TaskPool<HttpTask>();

			HttpAgent agent = new HttpAgent();
			m_TaskPool.AddAgent(agent);

			m_Timeout = 10f;
		}

		/// <summary>
		/// 总共的代理数量。
		/// </summary>
		public int TotalAgentCount
		{
			get { return m_TaskPool.TotalAgentCount; }
		}

		/// <summary>
		/// 空闲的任务代理数量。
		/// </summary>
		public int FreeAgentCount
		{
			get { return m_TaskPool.FreeAgentCount; }
		}

		/// <summary>
		/// 任务代理数量。
		/// </summary>
		public int WorkingAgentCount
		{
			get { return m_TaskPool.WorkingAgentCount; }
		}

		/// <summary>
		/// 等待请求任务数量。
		/// </summary>
		public int WaitingTaskCount
		{
			get { return m_TaskPool.WaitingTaskCount; }
		}

		/// <summary>
		/// 请求超时时间。
		/// </summary>
		public float Timeout
		{
			get { return m_Timeout; }
			set { m_Timeout = value; }
		}

		/// <summary>
		/// 发送Get请求，重载函数。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		public int Get(string url, Action<ResponseResult> callback)
		{
			return this.Get(url, callback, DEFAULT_PRIORITY, null);
		}

		/// <summary>
		/// 发送Get请求，重载函数。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public int Get(string url, Action<ResponseResult> callback, object userData)
		{
			return this.Get(url, callback, DEFAULT_PRIORITY, userData);
		}

		/// <summary>
		/// 发送Get请求。
		/// </summary>
		/// <param name="url">请求地址</param>
		/// <param name="callback">完成回调</param>
		/// <param name="priority">请求优先级</param>
		/// <param name="userData">透传参数</param>
		/// <returns></returns>
		/// <exception cref="FrameworkException">触发异常</exception>
		public int Get(string url, Action<ResponseResult> callback, int priority, object userData)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new FrameworkException("Http request uri is empty.");
			}

			if (TotalAgentCount <= 0)
			{
				throw new FrameworkException("You must add http request agent first.");
			}

			if (log.IsDebugEnabled)
				log.DebugFormat("[Http]请求消息： --> Get请求地址： {0}", url);

			HttpTask requestTask = HttpTask.CreateGet(url, (result) =>
			{
				if (log.IsDebugEnabled)
					log.DebugFormat("[Http]收到消息: <-- 消息数据：{0}", result.Text);

				callback?.Invoke(result);
			}, priority, m_Timeout, userData);
			m_TaskPool.AddTask(requestTask);

			return requestTask.SerialId;
		}

		/// <summary>
		/// 发送Post请求，重载函数。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		public int Post(string url, string postData, Action<ResponseResult> callback)
		{
			return this.Post(url, postData, callback, DEFAULT_PRIORITY, null);
		}

		/// <summary>
		/// 发送Post请求，重载函数。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public int Post(string url, string postData, Action<ResponseResult> callback, object userData)
		{
			return this.Post(url, postData, callback, DEFAULT_PRIORITY, userData);
		}

		/// <summary>
		/// 发送Post请求，重载函数。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <param name="priority"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public int Post(string url, string postData, Action<ResponseResult> callback, int priority, object userData)
		{
			return this.Post(url, postData.GetBytesUTF8(), callback, priority, userData);
		}

		/// <summary>
		/// 发送Post请求，重载函数。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		public int Post(string url, byte[] postData, Action<ResponseResult> callback)
		{
			return this.Post(url, postData, callback, DEFAULT_PRIORITY, null);
		}

		/// <summary>
		/// 发送Post请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public int Post(string url, byte[] postData, Action<ResponseResult> callback, object userData)
		{
			return this.Post(url, postData, callback, DEFAULT_PRIORITY, userData);
		}

		/// <summary>
		/// 发送Post请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <param name="priority"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public int Post(string url, byte[] postData, Action<ResponseResult> callback, int priority, object userData)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new FrameworkException("Http request uri is invalid.");
			}

			if (TotalAgentCount <= 0)
			{
				throw new FrameworkException("You must add http request agent first.");
			}

			if (log.IsDebugEnabled)
				log.DebugFormat("[Http]请求消息： --> Post请求地址： {0}, 消息数据：{1}", url, Encoding.UTF8.GetString(postData));

			HttpTask requestTask = HttpTask.CreatePost(url, postData, (result) =>
			{
				if (log.IsDebugEnabled)
					log.DebugFormat("[Http]收到消息: <-- 消息数据：{0}", result.Text);

				callback?.Invoke(result);
			}, priority, m_Timeout, userData);
			m_TaskPool.AddTask(requestTask);

			return requestTask.SerialId;
		}

		/// <summary>
		/// 清理Http请求。
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public bool ClearRequest(int id)
		{
			return m_TaskPool.RemoveTask(id);
		}

		/// <summary>
		/// 清理所有Http请求。
		/// </summary>
		public void ClearAllRequest()
		{
			m_TaskPool.RemoveAllTask();
		}

		/// <summary>
		/// 模块心跳。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			m_TaskPool.Update(deltaTime, unscaledDeltaTime);
		}

		protected override void OnInit()
		{
		}

		protected override void OnClear()
		{
			m_TaskPool.Shutdown();
		}
	}
}
