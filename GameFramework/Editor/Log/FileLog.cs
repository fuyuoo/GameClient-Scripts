// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FileLog.cs
// Tag:         游戏日志控制器
// Time:        2025-08-26 16:00:00
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: FileLog 游戏日志1.0.0 写日志到本地的工具类，本地目录为C:\Users\xxx\AppData\LocalLow\cyou\轻量游戏框架
// ========================================================================

using UnityEngine;
using System.Collections;
using System.IO;
using System;

namespace GameFrameworkEditor
{
    /// <summary>
    /// todo 写日志的工具类, 该文件待优化, 一个存编辑器实现，不通用。
    /// </summary>
    public class FileLog : IDisposable
    {
        private readonly string m_LogFile;

        public FileLog(string filePath)
        {
            Debug.Log("日志输出目录:" + filePath);
            this.m_LogFile = Path.Combine(filePath, DateTime.Now.Year.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Day.ToString() + "_" + DateTime.Now.Hour.ToString() + "-" + DateTime.Now.Minute.ToString() + "-" + DateTime.Now.Second.ToString() + ".log") ;
            Debug.Log("日志输出目录及名称：" + m_LogFile);
            CheckAssetPath(filePath);
            StreamWriter writer = null;
            FileStream fileStream = null;
            try
            {
                System.IO.FileInfo fileInfo = new System.IO.FileInfo(m_LogFile);
                if (!fileInfo.Exists)
                {
                    fileStream = fileInfo.Create();
                    writer = new StreamWriter(fileStream);
                }
                else
                {
                    fileStream = fileInfo.Open(FileMode.Create, FileAccess.Write);
                    writer = new StreamWriter(fileStream);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();

                }
                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream.Dispose();
                }
            }
        }

        public FileLog(string filePath,string fileName)
        {
            Debug.Log("日志输出目录:" + filePath);
            this.m_LogFile = Path.Combine(filePath, fileName + ".log");
            Debug.Log("日志输出目录及名称：" + m_LogFile);
            CheckAssetPath(filePath);
            StreamWriter writer = null;
            FileStream fileStream = null;
            try
            {
                System.IO.FileInfo fileInfo = new System.IO.FileInfo(m_LogFile);
                if (!fileInfo.Exists)
                {
                    fileStream = fileInfo.Create();
                    writer = new StreamWriter(fileStream);
                }
                else
                {
                    fileStream = fileInfo.Open(FileMode.Append, FileAccess.Write);
                    writer = new StreamWriter(fileStream);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();

                }
                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream.Dispose();
                }
            }
        }

        ~FileLog()
        {
            ReleaseUnmanagedResources();
        }

        public void LogError(string msg,params string[] objs)
        {
            StreamWriter writer = null;
            FileStream fileStream = null;
            try
            {
                System.IO.FileInfo fileInfo = new System.IO.FileInfo(m_LogFile);
                if (!fileInfo.Exists)
                {
                    fileStream = fileInfo.Create();
                    writer = new StreamWriter(fileStream);
                }
                else
                {
                    fileStream = fileInfo.Open(FileMode.Append, FileAccess.Write);
                    writer = new StreamWriter(fileStream);
                }

                writer.Write(msg);
                if (objs != null)
                    for (int i = 0; i < objs.Length; i++)
                    {
                        writer.Write("\t");
                        writer.Write(objs[i]);
                    }
                writer.Write("\n");
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();

                }
                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream.Dispose();
                }
            }
        }

        public void Info(string msg, params string[] objs)
        {
            StreamWriter writer = null;
            FileStream fileStream = null;
            try
            {
                System.IO.FileInfo fileInfo = new System.IO.FileInfo(m_LogFile);
                if (!fileInfo.Exists)
                {
                    fileStream = fileInfo.Create();
                    writer = new StreamWriter(fileStream);
                }
                else
                {
                    fileStream = fileInfo.Open(FileMode.Append, FileAccess.Write);
                    writer = new StreamWriter(fileStream);
                }

                writer.Write(msg);
                if (objs != null)
                    for (int i = 0; i < objs.Length; i++)
                    {
                        writer.Write("\t");
                        writer.Write(objs[i]);
                    }
                writer.Write("\n");
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();

                }
                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream.Dispose();
                }
            }
        }

        public void LogWarning(string msg, params string[] objs)
        {
            StreamWriter writer = null;
            FileStream fileStream = null;
            try
            {
                System.IO.FileInfo fileInfo = new System.IO.FileInfo(m_LogFile);
                if (!fileInfo.Exists)
                {
                    fileStream = fileInfo.Create();
                    writer = new StreamWriter(fileStream);
                }
                else
                {
                    fileStream = fileInfo.Open(FileMode.Append, FileAccess.Write);
                    writer = new StreamWriter(fileStream);
                }

                writer.Write(msg);
                if (objs != null)
                    for (int i = 0; i < objs.Length; i++)
                    {
                        writer.Write("\t");
                        writer.Write(objs[i]);
                    }
                writer.Write("\n");
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();

                }
                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream.Dispose();
                }
            }
        }

        public void CheckAssetPath(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        private void ReleaseUnmanagedResources()
        {
            // TODO release unmanaged resources here
        }

        public void Dispose()
        {
            ReleaseUnmanagedResources();
            GC.SuppressFinalize(this);
        }
    }
}
