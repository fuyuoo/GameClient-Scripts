// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameLog.cs
// Tag:         游戏日志管理类主控制器
// Time:        2025-08-26 16:00:00
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: GameLog 游戏日志1.0.0 日志主控制器，提供主要方法操作日志
// ========================================================================

using System;
using System.Diagnostics;
using GameFramework.Base;

namespace GameFramework.Core
{

    public class GameLog
    {
        private static DefaultLogFactory m_DefaultFactory = new();
        private static ILogFactory m_Factory;
        private static ILog s_Log = GetLogger(typeof(GameLog));

        public static LogLevelType Level
        {
            get
            {
                var factory = m_Factory as DefaultLogFactory;
                if (factory != null)
                    return factory.Level;
                
                return m_DefaultFactory.Level;
            }
            set
            {
                var factory = m_Factory as DefaultLogFactory;
                if (factory != null)
                    factory.Level = value;
                else
                    m_DefaultFactory.Level = value;
            }
        }

        /// <summary>
        /// 获取日志对象
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static ILog GetLogger(Type type)
        {
            if (m_Factory != null)
                return m_Factory.GetLogger(type);
            return m_DefaultFactory.GetLogger(type);
        }

        /// <summary>
        /// 获取日志对象
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static ILog GetLogger(string name)
        {
            if (m_Factory != null)
                return m_Factory.GetLogger(name);
            return m_DefaultFactory.GetLogger(name);
        }

        /// <summary>
        /// 注册日志工厂
        /// </summary>
        /// <param name="factory"></param>
        /// <exception cref="Exception"></exception>
        public static void Registry(ILogFactory factory)
        {
            if (m_Factory != null && m_Factory != factory)
                throw new Exception("Don't register log factory many times");

            m_Factory = factory;
            s_Log = GetLogger(typeof(GameLog));
        }

        /// <summary>
        /// 废弃方法应删除或替换为新方法实现
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="message"></param>
        [Conditional("_LOG"), Obsolete("使用GameLog.Debug代替")]
        public static void Log<T>(T message)
        {
            Debug(message);
        }

        /// <summary>
        /// 调试日志。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="message"></param>
        [Conditional("_LOG")]
        public static void Debug<T>(T message)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            s_Log.Debug(message);
        }

        [Conditional("_LOG")]
        public static void Debug<T>(object format, T arg0)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1>(object format, T0 arg0, T1 arg1)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2>(object format, T0 arg0, T1 arg1, T2 arg2)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2, T3>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2, T3, T4>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2, T3, T4, T5>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2, T3, T4, T5, T6>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5, T6 arg6)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2, T3, T4, T5, T6, T7>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2, T3, T4, T5, T6, T7, T8>(object format, T0 arg0, T1 arg1, T2 arg2,
            T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8));
        }

        [Conditional("_LOG")]
        public static void Debug<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(object format, T0 arg0, T1 arg1, T2 arg2,
            T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        {
            if (!s_Log.IsDebugEnabled)
                return;
            Debug(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9));
        }

        /// <summary>
        /// 输出信息日志。
        /// </summary>
        /// <param name="message"></param>
        /// <typeparam name="T"></typeparam>
        [Conditional("_LOG")]
        public static void Info<T>(T message)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            s_Log.Info(message);
        }

        [Conditional("_LOG")]
        public static void Info<T>(object format, T arg0)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1>(object format, T0 arg0, T1 arg1)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1, T2>(object format, T0 arg0, T1 arg1, T2 arg2)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1, T2, T3>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1, T2, T3, T4>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1, T2, T3, T4, T5>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4,
            T5 arg5)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5));
        }


        [Conditional("_LOG")]
        public static void Info<T0, T1, T2, T3, T4, T5, T6>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4,
            T5 arg5, T6 arg6)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1, T2, T3, T4, T5, T6, T7>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1, T2, T3, T4, T5, T6, T7, T8>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8));
        }

        [Conditional("_LOG")]
        public static void Info<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(object format, T0 arg0, T1 arg1, T2 arg2,
            T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        {
            if (!s_Log.IsInfoEnabled)
                return;
            Info(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9));
        }

        /// <summary>
        /// 错误信息日志。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="message"></param>
        [Conditional("_LOG")]
        public static void LogError<T>(T message)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            s_Log.Error(message);
        }

        [Conditional("_LOG")]
        public static void LogError<T>(object format, T arg0)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1>(object format, T0 arg0, T1 arg1)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2>(object format, T0 arg0, T1 arg1, T2 arg2)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2, T3>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2, T3, T4>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2, T3, T4, T5>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2, T3, T4, T5, T6>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5, T6 arg6)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2, T3, T4, T5, T6, T7>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2, T3, T4, T5, T6, T7, T8>(object format, T0 arg0, T1 arg1, T2 arg2,
            T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8));
        }

        [Conditional("_LOG")]
        public static void LogError<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(object format, T0 arg0, T1 arg1, T2 arg2,
            T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            LogError(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9));
        }

        /// <summary>
        /// 警告信息日志。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="message"></param>
        [Conditional("_LOG")]
        public static void LogWarning<T>(T message)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            s_Log.Warn(message);
        }

        [Conditional("_LOG")]
        public static void LogWarning<T>(object format, T arg0)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1>(object format, T0 arg0, T1 arg1)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2>(object format, T0 arg0, T1 arg1, T2 arg2)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2, T3>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2, T3, T4>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2, T3, T4, T5>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2, T3, T4, T5, T6>(object format, T0 arg0, T1 arg1, T2 arg2, T3 arg3,
            T4 arg4, T5 arg5, T6 arg6)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2, T3, T4, T5, T6, T7>(object format, T0 arg0, T1 arg1, T2 arg2,
            T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2, T3, T4, T5, T6, T7, T8>(object format, T0 arg0, T1 arg1, T2 arg2,
            T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8));
        }

        [Conditional("_LOG")]
        public static void LogWarning<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(object format, T0 arg0, T1 arg1,
            T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        {
            if (!s_Log.IsWarnEnabled)
                return;
            LogWarning(Utility.Text.Format(format.ToString(), arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9));
        }

        [Conditional("_LOG")]
        public static void LogException(Exception exception)
        {
            if (!s_Log.IsErrorEnabled)
                return;
            if (exception != null)
                s_Log.Error("", exception);
        }
    }
}
