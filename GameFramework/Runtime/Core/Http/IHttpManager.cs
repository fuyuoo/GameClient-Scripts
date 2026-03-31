// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IHttpManager.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IHttpManager
// ========================================================================

using System;

namespace GameFramework.Core
{
    public interface IHttpManager
    {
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

        int WaitingTaskCount
        {
            get;
        }

        float Timeout
        {
            get;
            set;
        }

        /// <summary>
        /// 发送get请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        int Get(string url, Action<ResponseResult> callback);

        /// <summary>
        /// 发送get请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        /// <returns></returns>
        int Get(string url, Action<ResponseResult> callback, object userData);

        /// <summary>
        /// 发送get请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="callback"></param>
        /// <param name="priority"></param>
        /// <param name="userData"></param>
        /// <returns></returns>
        int Get(string url, Action<ResponseResult> callback, int priority, object userData);

        /// <summary>
        /// 发送Post请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        int Post(string url, string postData, Action<ResponseResult> callback);
        
        /// <summary>
        /// 发送Post请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        /// <returns></returns>
        int Post(string url, string postData, Action<ResponseResult> callback, object userData);
        
        /// <summary>
        /// 发送Post请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="callback"></param>
        /// <param name="priority"></param>
        /// <param name="userData"></param>
        /// <returns></returns>
        int Post(string url, string postData, Action<ResponseResult> callback, int priority, object userData);

        /// <summary>
        /// 发送Post请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        int Post(string url, byte[] postData, Action<ResponseResult> callback);

        /// <summary>
        /// 发送Post请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        /// <returns></returns>
        int Post(string url, byte[] postData, Action<ResponseResult> callback, object userData);
        
        /// <summary>
        /// 发送Post请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="callback"></param>
        /// <param name="priority"></param>
        /// <param name="userData"></param>
        /// <returns></returns>
        int Post(string url, byte[] postData, Action<ResponseResult> callback, int priority, object userData);

        /// <summary>
        /// 清理Http请求。
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool ClearRequest(int id);

        /// <summary>
        /// 清理所有Http请求。
        /// </summary>
        void ClearAllRequest();
    }
}
