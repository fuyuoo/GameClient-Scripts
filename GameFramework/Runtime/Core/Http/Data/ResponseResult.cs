// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResponseResult.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description:  Http响应结果组件，
// ========================================================================

using System.Text;

namespace GameFramework.Core
{
    public struct ResponseResult
    {
        /// <summary>
        /// 响应是否成功。
        /// </summary>
        public bool IsSuccess;

        /// <summary>
        /// 请求Id。
        /// </summary>
        public long Id;

        /// <summary>
        /// 请求响应码。
        /// </summary>
        public long Code;

        /// <summary>
        /// 响应内容Bytes格式。
        /// </summary>
        public byte[] Bytes;

        /// <summary>
        /// 响应内容String格式。
        /// </summary>
        public string Text;

        /// <summary>
        /// 响应错误信息。
        /// </summary>
        public string Error;
    }
}
