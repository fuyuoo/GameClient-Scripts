// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameDebugSystem.cs
// Tag:         游戏日志控制器
// Time:        2025-08-26 16:00:00
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: GameDebugSystem 游戏日志1.0.0 日志控制器，提供主要方法操作日志
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace GameFramework.Core
{
    internal class FifoBuffer<T> : ICollection<T>, ICollection
    {
        private int m_Head = 0;
        private int m_Tail = 0;
        private int m_Size = 0;
        private readonly bool m_AllowOverflow = false;

        private readonly T[] m_Buffer;
        private bool m_CacheDirty = true;
        private List<T> m_Cache = new List<T>();

        public FifoBuffer() : this(4)
        {
        }

        public FifoBuffer(int capacity, bool allow_overflow = false)
        {
            m_Buffer = new T[capacity];
            m_AllowOverflow = allow_overflow;
        }

        public int Capacity => m_Buffer.Length;

        public int Size => m_Size;

        public bool AllowOverflow => m_AllowOverflow;

        public List<T> ToList()
        {
            if (m_CacheDirty)
            {
                m_Cache.Clear();

                foreach (var item in this)
                {
                    m_Cache.Add(item);
                }
            }

            m_CacheDirty = false;
            return m_Cache;
        }

        public bool Contains(T item)
        {
            var comparer = EqualityComparer<T>.Default;

            int index = m_Head;
            for (var i = 0; i < m_Size; i++, index = (index + 1) % Capacity)
            {
                if (comparer.Equals(item, m_Buffer[index]))
                    return true;
            }

            return false;
        }

        public void CopyTo(T[] array, int array_index)
        {
            var index = m_Head;
            for (var i = 0; i < m_Size; i++, index = (index + 1) % Capacity)
            {
                array[array_index + i] = m_Buffer[index];
            }
        }

        public T Pop()
        {
            if (0 == m_Size)
                throw new InvalidOperationException("FIFOBuffer is empty");

            m_CacheDirty = true;
            var item = m_Buffer[m_Head];
            m_Head = (m_Head + 1) % Capacity;
            --m_Size;

            return item;
        }

        public bool Remove(T item)
        {
            m_CacheDirty = true;

            var index = m_Head;
            var found = false;
            var found_index = -1;

            var comparer = EqualityComparer<T>.Default;

            for (var i = 0; i < m_Size; i++, index = (index + 1) % Capacity)
            {
                if (comparer.Equals(item, m_Buffer[index]))
                {
                    found = true;
                    found_index = index;
                    break;
                }
            }

            if (found)
            {
                if (m_Head == found_index)
                {
                    m_Head = (m_Head + 1) % Capacity;
                }
                else
                {
                    var move_index = found_index;
                    var next_index = found_index;
                    var last_index = (m_Tail - 1 + Capacity) % Capacity;

                    for (; move_index != last_index; move_index = next_index)
                    {
                        next_index = (move_index + 1) % Capacity;
                        m_Buffer[move_index] = m_Buffer[next_index];
                    }

                    m_Tail = (m_Tail - 1 + Capacity) % Capacity;
                }

                --m_Size;

                return true;
            }

            return false;
        }

        public void CopyTo(Array array, int array_index)
        {
            CopyTo((T[])array, array_index);
        }

        int ICollection.Count => m_Size;

        public bool IsSynchronized => false;

        public object SyncRoot => this;

        int ICollection<T>.Count => m_Size;

        public bool IsReadOnly => false;

        public void Add(T item)
        {
            if (m_Tail == m_Head && 0 != m_Size)
            {
                if (AllowOverflow)
                    AddToBuffer(item, true);
                else
                {
                    throw new InvalidOperationException("The FIFO Buffer is full");
                }
            }
            else
            {
                AddToBuffer(item, false);
            }
        }

        protected void AddToBuffer(T to_add, bool overflow)
        {
            m_CacheDirty = true;

            if (overflow)
                m_Head = (m_Head + 1) % Capacity;
            else
                ++m_Size;

            m_Buffer[m_Tail] = to_add;
            m_Tail = (m_Tail + 1) % Capacity;
        }

        public void Clear()
        {
            m_CacheDirty = true;
            for (var i = 0; i < Capacity; i++)
            {
                m_Buffer[i] = default;
            }

            m_Head = 0;
            m_Tail = 0;
            m_Size = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            var index = m_Head;
            for (var i = 0; i < m_Size; i++, index = (index + 1) % Capacity)
                yield return m_Buffer[index];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    /// <summary>
    /// 提供游戏的日志功能，包括控制台和文件日志。
    /// </summary>
    public class GameDebugger
    {
        private const string kTimeFormat = "{0}({1, -12}) : ";

        /// <summary>
        ///     表示不同日志步骤的枚举。
        /// </summary>
        public enum LogStep
        {
            Init,
            Update,
            Destroy
        }

        private static StreamReader s_Reader = null;
        
        private static StreamWriter s_Writer = null;
        public static StreamWriter Writer 
        {
            get => s_Writer;
            set => s_Writer = value;
        }
        
        private static FileInfo s_FileInfo = null;
        public static FileInfo FileInfo
        {
            get => s_FileInfo;
            set => s_FileInfo = value;
        }
        
        private static bool s_IsOpenFileLog = false;
        private static bool s_IsOpenConsoleLog = true;

        public static string fileName = string.Format($"{DateTime.Now:yyyy_MM_dd_HH_mm-ss}_Log.txt");
        public static string filePath = Application.temporaryCachePath + Path.AltDirectorySeparatorChar +  fileName;

        private static float s_StartTime = 0f;
        private static List<string> s_PushList = new List<string>();
        public static List<string> PushList
        {
            get => s_PushList;
            set => s_PushList = value;
        }

        private static float s_PushTime = 0.5f;
        private static float s_StartPushTime = -1f;
        private static bool s_IsInit = false;

        /// <summary>
        /// 错误日志的计数器。
        /// </summary>
        private static int s_ErrorCount = 0;
        /// <summary>
        /// 错误日志的缓存。
        /// </summary>
        private static readonly FifoBuffer<string> s_ErrorBuffer = new FifoBuffer<string>(10, true);
        private static readonly int s_MaxLogLength = 10000;

        /// <summary>
        ///  指示GameDebugger是否已初始化。
        /// </summary>
        public static bool IsInit => s_IsInit;
        public static List<string> ErrorLog => s_ErrorBuffer.ToList();
        public static int ErrorCount => s_ErrorCount;

        /// <summary>
        /// 初始化GameDebugger。
        /// </summary>
        /// <param name="isFileLog">是否开启文件日志。</param>
        /// <param name="initMsg">初始化消息。</param>
        /// <param name="isConsoleLog">是否开启控制台日志。</param>
        /// <param name="logPushTime">推送日志到文件的时间间隔。</param>
        public static void Init(bool isFileLog, string initMsg, bool isConsoleLog = true, float logPushTime = 0.5f)
        {
            if (s_IsInit)
            {
                return;
            }
           
            s_IsInit = true;
            s_FileInfo = new FileInfo(filePath);
            ClearAndReCreateLogFile(initMsg);
            
            if (isFileLog)
            {
                LogWriter.InitAsync();
            }
            
            s_IsOpenFileLog = isFileLog;
            s_IsOpenConsoleLog = isConsoleLog;
            s_PushTime = logPushTime;
            
            Application.logMessageReceived += OnLogCallback;
            Application.quitting += OnQuitingCallback;
        }

        /// <summary>
        /// 清除日志文件。
        /// </summary>
        public static void ClearLog()
        {
            ClearAndReCreateLogFile();
            s_FileInfo = new FileInfo(filePath);
            ClearAndReCreateLogFile();
        }

        /// <summary>
        /// 更新GameDebugger，如果需要，推送日志到文件。
        /// </summary>
        public static void Update()
        {
            if (s_StartPushTime < 0f)
            {
                s_StartPushTime = Time.realtimeSinceStartup;
            }
            if (Time.realtimeSinceStartup - s_StartPushTime >= s_PushTime)
            {
                OnWrite();
                s_StartPushTime = Time.realtimeSinceStartup;
            }
        }

        /// <summary>
        ///     设置日志推送到文件的时间间隔。
        /// </summary>
        /// <param name="time">推送日志到文件的时间间隔。</param>
        public static void SetPushTime(float time)
        {
            s_StartPushTime = time;
        }

        /// <summary>
        /// 刷新所有日志缓冲区到文件。
        /// </summary>
        public static void FlushAllLogBuffer()
        {
            OnWrite();
        }

        /// <summary>
        /// 将消息记录到控制台。
        /// </summary>
        /// <param name="str">要记录的消息。</param>
        public static void Log(object str)
        {
            if (s_IsOpenConsoleLog)
            {
                Debug.Log(str);
            }
        }

        /// <summary>
        /// 将消息记录到控制台，并带有上下文对象。
        /// </summary>
        /// <param name="str">要记录的消息。</param>
        /// <param name="obj">上下文对象。</param>
        public static void Log(object str, UnityEngine.Object obj)
        {
            if (s_IsOpenConsoleLog)
            {
                Debug.Log(str, obj);
            }
        }

        /// <summary>
        ///     将错误消息记录到控制台。
        /// </summary>
        /// <param name="str">要记录的错误消息。</param>
        public static void LogError(object str)
        {
            if (s_IsOpenConsoleLog)
            {
                Debug.LogError(str);
            }
        }

        /// <summary>
        ///     将错误消息记录到控制台，并带有上下文对象。
        /// </summary>
        /// <param name="str">要记录的错误消息。</param>
        /// <param name="obj">上下文对象。</param>
        public static void LogError(object str, UnityEngine.Object obj)
        {
            if (s_IsOpenConsoleLog)
            {
                Debug.LogError(str, obj);
            }
        }

        /// <summary>
        /// 将警告消息记录到控制台。
        /// </summary>
        /// <param name="str">要记录的警告消息。</param>
        public static void LogWarning(object str)
        {
            if (s_IsOpenConsoleLog)
            {
                Debug.LogWarning(str);
            }
        }

        /// <summary>
        /// 将警告消息记录到控制台，并带有上下文对象。
        /// </summary>
        /// <param name="str">要记录的警告消息。</param>
        /// <param name="obj">上下文对象。</param>
        public static void LogWarning(object str, UnityEngine.Object obj)
        {
            if (s_IsOpenConsoleLog)
            {
                Debug.LogWarning(str, obj);
            }
        }

        /// <summary>
        /// 将消息记录到文件。
        /// </summary>
        /// <param name="str">要记录的消息。</param>
        public static void LogToFile(string str)
        {
            if (s_IsOpenFileLog)
            {
                s_PushList.Add(str);
                if (s_StartPushTime < 0f)
                {
                    OnWrite();
                }
            }
        }

        /// <summary>
        /// 如果对象为null或零，则记录断言消息。
        /// </summary>
        /// <param name="obj">要检查的对象。</param>
        public static void LogAssert(object obj)
        {
            if (obj == null)
            {
                Debug.LogError("Object is null");
                return;
            }

            if (obj.GetType().IsValueType)
            {
                if (obj.Equals(0))
                {
                    Debug.LogError(obj);
                    return;
                }
            }
            else if (obj.Equals(null))
            {
                Debug.LogError(obj);
            }
        }

        /// <summary>
        ///  开始记录特定步骤和名称的时间日志。
        /// </summary>
        /// <param name="step">日志步骤。</param>
        /// <param name="name">日志名称。</param>
        public static void StartTimeLog(GameDebugger.LogStep step, string name)
        {
            if (s_IsOpenFileLog)
            {
                s_StartTime = Time.realtimeSinceStartup;
                var nowSinceStart = Time.realtimeSinceStartup;
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format(kTimeFormat, DateTime.Now, nowSinceStart));
                sb.Append(string.Format("Start {0}", step));
                sb.Append(string.Format(" <<{0, -24}>>|", name));
                sb.Append(string.Format(" Start Time: {0, -14}|", nowSinceStart));

                LogToFile(sb.ToString());
            }
        }

        /// <summary>
        ///     结束记录特定步骤和名称的时间日志。
        /// </summary>
        /// <param name="step">日志步骤。</param>
        /// <param name="name">日志名称。</param>
        public static void EndTimeLog(GameDebugger.LogStep step, string name)
        {
            if (s_IsOpenFileLog)
            {
                var nowSinceStart = Time.realtimeSinceStartup;
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format(kTimeFormat, DateTime.Now, nowSinceStart));
                sb.Append(string.Format("End   {0} <<{1, -24}|>>", step, name));
                sb.Append(string.Format(" End Time: {0, -14}|", nowSinceStart));
                sb.Append(" SpendTime = ");
                sb.Append(nowSinceStart - s_StartTime);

                LogToFile(sb.ToString());
            }
        }

        /// <summary>
        /// 清除并重新创建带有初始消息的日志文件。
        /// </summary>
        /// <param name="initMsg">初始化消息。</param>
        private static void ClearAndReCreateLogFile(string initMsg = "")
        {
            if (s_FileInfo != null && s_FileInfo.Exists)
            {
                s_FileInfo.Delete();
            }

            s_FileInfo = new FileInfo(filePath);
            if (s_FileInfo != null)
            {
                s_Writer = s_FileInfo.CreateText();
                s_Writer.WriteLine(DateTime.Now.ToString(CultureInfo.InvariantCulture) + " : " + initMsg);
                s_Writer.Flush();
            }
            else
            {
                Debug.LogError("[Log] m_fileInfo is null in ClearAndReCreateLogFile");
            }
        }

        /// <summary>
        /// 将日志缓冲区写入文件。
        /// </summary>
        private static void OnWrite()
        {
            LogWriter.WriteLog();
        }

        /// <summary>
        ///     读取日志文件并返回其内容作为字符串列表。
        /// </summary>
        /// <returns>日志条目的列表。</returns>
        public static List<string> ReadLogFile()
        {
            if (s_FileInfo == null)
            {
                Debug.LogError("m_fileInfo is null in ReadLogFile");
                return null;
            }
            try
            {
                s_Reader = s_FileInfo.OpenText();
            }
            catch (Exception exp)
            {
                Debug.LogError(exp.Message);
                return null;
            }

            string item = string.Empty;
            List<string> list = new List<string>();
            while ((item = GameDebugger.s_Reader.ReadLine()) != null)
            {
                list.Add(item);
            }

            s_Reader.Dispose();
            s_Reader.Close();
            return list;
        }

        /// <summary>
        /// 处理日志消息的回调。
        /// </summary>
        /// <param name="logString">日志消息。</param>
        /// <param name="stackTrace">日志消息的堆栈跟踪。</param>
        /// <param name="type">日志消息的类型。</param>
        private static void OnLogCallback(string logString, string stackTrace, LogType type)
        {
            //日志限制长度10000，多余截掉
            logString = logString.Trim();
            if (!string.IsNullOrEmpty(logString) && logString.Length >= s_MaxLogLength)
            {
                logString = logString.Remove(s_MaxLogLength, logString.Length - s_MaxLogLength);
            }

            if (type == LogType.Error || type == LogType.Exception)
            {
                ++s_ErrorCount;

                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format(kTimeFormat, DateTime.Now, Time.realtimeSinceStartup));
                sb.Append(string.Format("{0} : ", type));
                sb.Append(logString);

                sb.Append(Environment.NewLine);
                sb.Append(stackTrace);

                s_ErrorBuffer.Add(sb.ToString());
                LogToFile(sb.ToString());
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.Clear();
                sb.Append(string.Format(kTimeFormat, DateTime.Now, Time.realtimeSinceStartup));
                sb.Append(logString);
                
                LogToFile(sb.ToString());
            }
        }

        /// <summary>
        /// 退出游戏时调用的回调函数。
        /// </summary>
        private static void OnQuitingCallback()
        {
            if (Writer != null)
            {
                Writer.Dispose();
                Writer = null;
            }
            FileInfo = null;
            _ = LogWriter.CloseLog();
        }
    }
}