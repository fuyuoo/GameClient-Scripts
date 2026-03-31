// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameHttp.cs
// Time:        2025-05-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameHttp Http对外封装
// ========================================================================

using System;

namespace GameFramework.Core
{
	public static class GameHttp
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IHttpManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IHttpManager Manager
		{
			get { return s_Manager ?? (s_Manager = HttpManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IHttpManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameHttp] Don't set http manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 总共的代理数量。
		/// </summary>
		public static int TotalAgentCount
		{
			get { return Manager.TotalAgentCount; }
		}

		/// <summary>
		/// 空闲的任务代理数量。
		/// </summary>
		public static int FreeAgentCount
		{
			get { return Manager.FreeAgentCount; }
		}

		/// <summary>
		/// 任务代理数量。
		/// </summary>
		public static int WorkingAgentCount
		{
			get { return Manager.WorkingAgentCount; }
		}

		/// <summary>
		/// 等待请求任务数量。
		/// </summary>
		public static int WaitingTaskCount
		{
			get { return Manager.WaitingTaskCount; }
		}

		/// <summary>
		/// 请求超时时间。
		/// </summary>
		public static float Timeout
		{
			get { return Manager.Timeout; }
			set { Manager.Timeout = value; }
		}

		/// <summary>
		/// 发送get请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		public static int Get(string url, Action<ResponseResult> callback)
		{
			return Manager.Get(url, callback);
		}

		/// <summary>
		/// 发送get请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public static int Get(string url, Action<ResponseResult> callback, object userData)
		{
			return Manager.Get(url, callback, userData);
		}

		/// <summary>
		/// 发送get请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="callback"></param>
		/// <param name="priority"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public static int Get(string url, Action<ResponseResult> callback, int priority, object userData)
		{
			return Manager.Get(url, callback, priority, userData);
		}

		/// <summary>
		/// 发送Post请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		public static int Post(string url, string postData, Action<ResponseResult> callback)
		{
			return Manager.Post(url, postData, callback);
		}
		
		/// <summary>
		/// 发送Post请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public static int Post(string url, string postData, Action<ResponseResult> callback, object userData)
		{
			return Manager.Post(url, postData, callback, userData);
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
		public static int Post(string url, string postData, Action<ResponseResult> callback, int priority, object userData)
		{
			return Manager.Post(url, postData, callback, priority, userData);
		}

		/// <summary>
		/// 发送Post请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		public static int Post(string url, byte[] postData, Action<ResponseResult> callback)
		{
			return Manager.Post(url, postData, callback);
		}

		/// <summary>
		/// 发送Post请求。
		/// </summary>
		/// <param name="url"></param>
		/// <param name="postData"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public static int Post(string url, byte[] postData, Action<ResponseResult> callback, object userData)
		{
			return Manager.Post(url, postData, callback, userData);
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
		public static int Post(string url, byte[] postData, Action<ResponseResult> callback, int priority, object userData)
		{
			return Manager.Post(url, postData, callback, priority, userData);
		}

		/// <summary>
		/// 清理Http请求。
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public static bool ClearRequest(int id)
		{
			return Manager.ClearRequest(id);
		}

		/// <summary>
		/// 清理所有Http请求。
		/// </summary>
		public static void ClearAllRequest()
		{
			Manager.ClearAllRequest();
		}
	}
}