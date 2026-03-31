// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpAgentServiceBase.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpAgentServiceBase
// ========================================================================

using System;

namespace GameFramework.Core
{
    public abstract class HttpAgentServiceBase : IHttpAgentService
    {
        /// <summary>
        /// 代理服务成功事件。
        /// </summary>
        public abstract event EventHandler<HttpAgentServiceSuccessEventArgs> HttpAgentServiceSuccess;

        /// <summary>
        /// 代理服务失败事件。
        /// </summary>
        public abstract event EventHandler<HttpAgentServiceFailureEventArgs> HttpAgentServiceFailure;

        /// <summary>
        /// 请求数据。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="userData"></param>
        public abstract void Get(string url, object userData);

        /// <summary>
        /// 请求数据。
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="userData"></param>
        public abstract void Post(string url, byte[] postData, object userData);

        /// <summary>
        /// 更新。
        /// </summary>
        /// <param name="elapseSeconds"></param>
        /// <param name="realElapseSeconds"></param>
        public abstract void Update(float elapseSeconds, float realElapseSeconds);

        /// <summary>
        /// 重置服务。
        /// </summary>
        public abstract void Reset();
    }
}
