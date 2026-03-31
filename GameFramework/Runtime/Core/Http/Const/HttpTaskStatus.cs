// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpTaskStatus.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpTaskStatus
// ========================================================================

namespace GameFramework.Core
{
    public enum HttpTaskStatus
    {
        /// <summary>
        /// 准备请求。
        /// </summary>
        Todo = 0,

        /// <summary>
        /// 请求中。
        /// </summary>
        Doing,

        /// <summary>
        /// 请求完成。
        /// </summary>
        Done,

        /// <summary>
        /// 请求错误。
        /// </summary>
        Error
    }

    /// <summary>
    /// Http状态码, 与标准错误一致，需要的直接在这里定义。
    /// </summary>
    public enum HttpStatusCode
    {
        Ok = 200,
        NotFound = 404,
        InternalServerError = 500,
        GatewayTimeout = 504,
    }
}
