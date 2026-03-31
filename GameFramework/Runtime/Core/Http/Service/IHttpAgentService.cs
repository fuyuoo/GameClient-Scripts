// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IHttpAgentService.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IHttpAgentService
// ========================================================================

using System;

namespace GameFramework.Core
{
    public interface IHttpAgentService
    {
        /// <summary>
        /// 代理服务成功实现。
        /// </summary>
        event EventHandler<HttpAgentServiceSuccessEventArgs> HttpAgentServiceSuccess;

        /// <summary>
        /// 代理服务失败实现。
        /// </summary>
        event EventHandler<HttpAgentServiceFailureEventArgs> HttpAgentServiceFailure;

        /// <summary>
        /// 发起请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="userData"></param>
        void Get(string url, object userData);

        /// <summary>
        /// 发起请求。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="userData"></param>
        void Post(string url, byte[] postData, object userData);

        /// <summary>
        /// 代理更新服务。
        /// </summary>
        /// <param name="elapseSeconds"></param>
        /// <param name="realElapseSeconds"></param>
        void Update(float elapseSeconds, float realElapseSeconds);

        /// <summary>
        /// 重置服务。
        /// </summary>
        void Reset();
    }
}
