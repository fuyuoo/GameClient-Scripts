// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    LogDefault.cs
// Tag:         游戏日志控制器
// Time:        2025-08-26 16:00:00
// Author:      赵朝凡
// Email:       赵朝凡@cyou-inc.com
// Version:     v1.0.0
// Description: LogDefault 游戏日志1.0.0 默认日志方法管理类
// ========================================================================

using System;
using System.Threading;

namespace GameFramework.Core
{
    internal class LogDefault : ILog
    {
        private readonly string m_Name;
        private readonly DefaultLogFactory m_Factory;

        public LogDefault(string name, DefaultLogFactory factory)
        {
            this.m_Name = name;
            this.m_Factory = factory;
        }

        public string Name
        {
            get { return this.m_Name; }
        }

        protected virtual string Format(object message, string level)
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
#if UNITY_EDITOR
            return string.Format("[{0}] [Thread({1})] {2} - {3}", level, threadId, m_Name, message);
#else
			string timeStr = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
			return string.Format("[{0}] [{1}] [Thread({2})] {3} - {4}", timeStr, level, threadId, m_Name, message);
#endif
        }

        public virtual void Debug(object message)
        {
            if (this.m_Factory.InUnity)
                UnityEngine.Debug.Log(Format(message, "DEBUG"));
#if !NETFX_CORE
            else
                Console.WriteLine(Format(message, "DEBUG"));
#endif
        }

        public virtual void Debug(object message, Exception exception)
        {
            Debug(string.Format("{0} Exception:{1}", message, exception));
        }

        public virtual void DebugFormat(string format, params object[] args)
        {
            Debug(string.Format(format, args));
        }

        public virtual void Info(object message)
        {
            if (this.m_Factory.InUnity)
                UnityEngine.Debug.Log(Format(message, "INFO"));
#if !NETFX_CORE
            else
                Console.WriteLine(Format(message, "INFO"));
#endif
        }

        public virtual void Info(object message, Exception exception)
        {
            Info(string.Format("{0} Exception:{1}", message, exception));
        }

        public virtual void InfoFormat(string format, params object[] args)
        {
            Info(string.Format(format, args));
        }

        public virtual void Warn(object message)
        {
            if (this.m_Factory.InUnity)
                UnityEngine.Debug.LogWarning(Format(message, "WARN"));
#if !NETFX_CORE
            else
                Console.WriteLine(Format(message, "WARN"));
#endif
        }

        public virtual void Warn(object message, Exception exception)
        {
            Warn(string.Format("{0} Exception:{1}", message, exception));
        }

        public virtual void WarnFormat(string format, params object[] args)
        {
            Warn(string.Format(format, args));
        }

        public virtual void Error(object message)
        {
            if (this.m_Factory.InUnity)
                UnityEngine.Debug.LogError(Format(message, "ERROR"));
#if !NETFX_CORE
            else
                Console.WriteLine(Format(message, "ERROR"));
#endif
        }

        public virtual void Error(object message, Exception exception)
        {
            Error(string.Format("{0} Exception:{1}\n{2}", message, exception, exception.StackTrace));
        }

        public virtual void ErrorFormat(string format, params object[] args)
        {
            Error(string.Format(format, args));
        }

        public virtual void Fatal(object message)
        {
            if (this.m_Factory.InUnity)
                UnityEngine.Debug.LogError(Format(message, "FATAL"));
#if !NETFX_CORE
            else
                Console.WriteLine(Format(message, "FATAL"));
#endif
        }

        public virtual void Fatal(object message, Exception exception)
        {
            Fatal(string.Format("{0} Exception:{1}", message, exception));
        }

        public virtual void FatalFormat(string format, params object[] args)
        {
            Fatal(string.Format(format, args));
        }

        protected bool IsEnabled(LogLevelType level)
        {
            return level >= this.m_Factory.Level;
        }

        public virtual bool IsDebugEnabled
        {
            get { return IsEnabled(LogLevelType.DEBUG); }
        }

        public virtual bool IsInfoEnabled
        {
            get { return IsEnabled(LogLevelType.INFO); }
        }

        public virtual bool IsWarnEnabled
        {
            get { return IsEnabled(LogLevelType.WARN); }
        }

        public virtual bool IsErrorEnabled
        {
            get { return IsEnabled(LogLevelType.ERROR); }
        }

        public virtual bool IsFatalEnabled
        {
            get { return IsEnabled(LogLevelType.FATAL); }
        }
    }
}