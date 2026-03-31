// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DefaultLogFactory.cs
// Tag:         游戏日志控制器
// Time:        2025-08-26 16:00:00
// Author:      赵朝凡
// Email:       赵朝凡@cyou-inc.com
// Version:     v1.0.0
// Description: DefaultLogFactory 游戏日志1.0.0 默认日志工厂方法管理类
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Core
{
    public class DefaultLogFactory : ILogFactory
    {
        private readonly Dictionary<string, ILog> m_Repositories = new Dictionary<string, ILog>();
        private bool m_InUnity = true;
        private LogLevelType m_Level = LogLevelType.ALL;

        public DefaultLogFactory() { }

        public LogLevelType Level
        {
            get { return this.m_Level; }
            set { this.m_Level = value; }
        }

        public bool InUnity
        {
            get { return this.m_InUnity; }
            set { this.m_InUnity = value; }
        }

        public ILog GetLogger<T>()
        {
            return GetLogger(typeof(T));
        }

        public ILog GetLogger(Type type)
        {
            ILog log;
            if (m_Repositories.TryGetValue(type.FullName, out log))
                return log;

            log = Create(type.Name);
            m_Repositories[type.FullName] = log;
            return log;
        }

        public ILog GetLogger(string name)
        {
            ILog log;
            if (m_Repositories.TryGetValue(name, out log))
                return log;

            log = Create(name);
            m_Repositories[name] = log;
            return log;
        }

        protected virtual ILog Create(string name)
        {
            return new LogDefault(name, this);
        }
    }
}
