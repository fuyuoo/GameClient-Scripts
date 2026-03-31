// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkException.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 项目框架的异常类。
// ========================================================================

using System;

namespace GameFramework.Base
{
    public class FrameworkException : Exception
    {
        public FrameworkException()
        {
        }

        public FrameworkException(string message) : base(message)
        {
        }

        public FrameworkException(string message, params object[] args) : base(string.Format(message, args))
        {
        }

        public FrameworkException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
