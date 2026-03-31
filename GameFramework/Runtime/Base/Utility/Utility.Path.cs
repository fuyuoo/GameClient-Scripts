// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Utitity.Path.cs
// Time:        2021-06-23 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 辅助路径相关辅助工具类。
// ========================================================================

using System.IO;

namespace GameFramework.Base
{
    public static partial class Utility
    {
        public static class Path
        {
            /// <summary>
            /// 获取规范的路径
            /// </summary>
            /// <param name="path">要规范的路径</param>
            /// <returns>规范的路径</returns>
            public static string GetStandardPath(string path)
            {
                if (path == null)
                {
                    return null;
                }
                return path.Replace('\\', '/');
            }

            /// <summary>
            /// 获取连接后的路径
            /// </summary>
            /// <param name="paths">路径片段</param>
            /// <returns>连接后的路径</returns>
            public static string GetCombinePath(params string[] paths)
            {
                if (paths == null || paths.Length < 1)
                {
                    return null;
                }
                string combinePath = paths[0];
                for (int i = 1; i < paths.Length; i++)
                {
                    combinePath = System.IO.Path.Combine(combinePath, paths[i]);
                }
                return GetStandardPath(combinePath);
            }

            /// <summary>
            /// 获取远程格式的路径（带有file:// 或 http:// 前缀）
            /// </summary>
            /// <param name="path">原始路径</param>
            /// <returns>远程格式路径</returns>
            public static string GetRemotePath(string path)
            {
                string regularPath = GetStandardPath(path);
                if (regularPath == null)
                {
                    return null;
                }
                return regularPath.Contains("://") ? regularPath : ("file:///" + regularPath).Replace("file:////", "file:///");
            }

            /// <summary>
            /// 获取SpriteAtlas路径。
            /// </summary>
            /// <param name="fileName"></param>
            /// <returns></returns>
            public static string GetSpriteAtlasAssetPath(string fileName)
            {
                int lastFlag = fileName.LastIndexOf('&');
                if (lastFlag < 0)
                {
                    return Text.Format("{0}.spriteatlasv2", fileName);
                }

                return Text.Format("{0}/{1}.spriteatlasv2", fileName.Substring(0, lastFlag).Replace('&', '/'), fileName);
            }

            /// <summary>
            /// 移除空文件夹
            /// </summary>
            /// <param name="directoryName">要处理的文件夹名称</param>
            /// <returns>是否移除空文件夹成功</returns>
            public static bool RemoveEmptyDirectory(string directoryName)
            {
                if (string.IsNullOrEmpty(directoryName))
                {
                    throw new FrameworkException("Directory name is invalid.");
                }

                try
                {
                    if (!Directory.Exists(directoryName))
                    {
                        return false;
                    }

                    // 不使用 SearchOption.AllDirectories，以便于在可能产生异常的环境下删除尽可能多的目录
                    string[] subDirectoryNames = Directory.GetDirectories(directoryName, "*");
                    int subDirectoryCount = subDirectoryNames.Length;
                    foreach (string subDirectoryName in subDirectoryNames)
                    {
                        if (RemoveEmptyDirectory(subDirectoryName))
                        {
                            subDirectoryCount--;
                        }
                    }

                    if (subDirectoryCount > 0)
                    {
                        return false;
                    }

                    if (Directory.GetFiles(directoryName, "*").Length > 0)
                    {
                        return false;
                    }

                    Directory.Delete(directoryName);

                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}