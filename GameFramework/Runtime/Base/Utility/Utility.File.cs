using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameFramework.Base
{
    public static partial class Utility
    {
        public static class File
        {
            /// <summary>
            /// 获取匹配指定模式的文件。
            /// </summary>
            /// <param name="path">目录路径。</param>
            /// <param name="pattern">文件匹配模式。</param>
            /// <param name="searchOption">搜索选项。</param>
            /// <returns>匹配的文件数组。</returns>
            public static FileInfo[] GetFiles(string path, string pattern, SearchOption searchOption)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(path);
                return directoryInfo.GetFiles(pattern, searchOption);
            }

            /// <summary>
            /// 获取符合多个模式的文件列表。
            /// </summary>
            /// <param name="path">目录路径。</param>
            /// <param name="searchOption">搜索选项。</param>
            /// <param name="wildcards">匹配模式数组。</param>
            /// <returns>匹配的文件数组。</returns>
            public static FileInfo[] GetFiles(string path, SearchOption searchOption, params string[] wildcards)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(path);
                FileInfo[] fileInfos = directoryInfo.GetFiles("*", searchOption);
                List<FileInfo> outFileInfos = new List<FileInfo>();

                foreach (FileInfo fileInfo in fileInfos)
                {
                    foreach (string wildcard in wildcards)
                    {
                        if (fileInfo.Extension.Equals(wildcard))
                        {
                            outFileInfos.Add(fileInfo);
                            break;
                        }
                    }
                }

                return outFileInfos.ToArray();
            }

            /// <summary>
            /// 写文件。
            /// </summary>
            /// <param name="filePath">文件路径。</param>
            /// <param name="buffer">要写入的字节数组。</param>
            /// <param name="overWrite">是否覆盖现有文件。</param>
            /// <returns>是否写入成功。</returns>
            public static bool WriteFile(string filePath, byte[] buffer, bool overWrite = true)
            {
                string directory = System.IO.Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                if (System.IO.File.Exists(filePath))
                {
                    if (overWrite)
                    {
                        System.IO.File.Delete(filePath);
                    }
                    else
                    {
                        return false;
                    }
                }

                System.IO.File.WriteAllBytes(filePath, buffer);
                return true;
            }

            /// <summary>
            /// 读取文件内容。
            /// </summary>
            /// <param name="filePath">文件路径。</param>
            /// <param name="buffer">读取的字节数组。</param>
            /// <param name="offSet">读取的起始位置。</param>
            /// <param name="length">读取的字节数。</param>
            /// <param name="origin">读取的起始位置类型。</param>
            /// <returns>实际读取的字节数。</returns>
            public static int ReadFile(string filePath, out byte[] buffer, int offSet = 0, int length = -1, SeekOrigin origin = SeekOrigin.Begin)
            {
                using var fileStream = System.IO.File.OpenRead(filePath);
                if (fileStream.Length > int.MaxValue)
                {
                    Debug.LogError($"{filePath} Length Over Flow.");
                    buffer = null;
                    return 0;
                }

                length = length < 0 ? (int)fileStream.Length : length;
                buffer = new byte[length];
                fileStream.Seek(offSet, origin);
                return fileStream.Read(buffer, 0, length);
            }
        }
    }
}
