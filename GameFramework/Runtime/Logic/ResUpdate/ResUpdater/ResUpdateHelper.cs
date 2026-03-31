// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResUpdateHelper.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: ResUpdateHelper 资源更新辅助器。
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.SDK;
using UnityEngine;

namespace GameFramework.Logic
{
    /// <summary>
    /// 资源更新类型枚举
    /// </summary>
    public enum UpdateResType
    {
        None,
        AssetBundle,
        DB,
        DLL,
        Audio,
    }
    
    /// <summary>
    /// 资源更新辅助类，提供资源更新相关的工具方法
    /// </summary>
    public class ResUpdateHelper
    {
        /// <summary>
        /// 检查MD5的剩余次数（用于重新执行更新流程）
        /// </summary>
        public static int CheckMD5Count = 1;

        //todo 临时存放
        /// <summary>
        /// SDK版本服务器信息列表
        /// </summary>
        public static List<ServerListData> SdkServerInfoList = new List<ServerListData>();
        /// <summary>
        /// 公告信息列表
        /// </summary>
        public static List<AnnounceInfo> announceInfoList = new List<AnnounceInfo>();

        /// <summary>
        /// 资源名称
        /// </summary>
        public static readonly string ResName = "res";
        /// <summary>
        /// 资源文件扩展名
        /// </summary>
        public static readonly string ResExFileName = ".txt";

        /// <summary>
        /// 记录资源版本号的文件名称
        /// </summary>
        public static readonly string resVersionFile = "res_config.json";
        /// <summary>
        /// 记录服务器资源版本号的文件名称
        /// </summary>
        public static readonly string ServerResVersionFile = "server_res_config.json";

        /// <summary>
        /// 本地资源缓存路径
        /// </summary>
        public static readonly string ResCachePath = ResUtility.PersistentDataPath;

        /// <summary>
        /// 用以记录已下载的资源文件列表。
        /// </summary>
        public static readonly string DownloadRecFile = "tmp_hasdownloaded.txt";

        /// <summary>
        /// 当前使用的资源服务器IP地址。
        /// </summary>
        public static string WWWServerPath = "";

        /// <summary>
        /// 服务器资源MD5值
        /// </summary>
        public static string ServerResMd5 = "";

        /// <summary>
        /// 安装包内对应的res_info.txt资源文件信息列表
        /// </summary>
        public static ResInfoConfig StreamResInfo = new ResInfoConfig();
        /// <summary>
        /// 本地缓存路径下对应的res_info.txt资源文件信息列表
        /// </summary>
        public static ResInfoConfig CacheResInfo = new ResInfoConfig();
        /// <summary>
        /// 资源服务器对应的res_info.txt资源文件信息列表
        /// </summary>
        public static ResInfoConfig ServerResInfo = new ResInfoConfig();

        /// <summary>
        /// 缓存资源文件信息映射表，用于快速查找资源文件信息
        /// </summary>
        public static readonly Dictionary<string, ResFileInfo> cacheResFileInfoMap = new Dictionary<string, ResFileInfo>();

        /// <summary>
        /// 最新的res_info.txt资源文件信息列表
        /// </summary>
        private static ResInfoConfig newestResInfo = null;

        /// <summary>
        /// 本地缓存路径下的文件清单列表
        /// </summary>
        public static readonly List<string> CacheFileList = new List<string>();

        /// <summary>
        /// 待下载的资源文件字典列表
        /// </summary>
        public static Dictionary<string, ResFileInfo> DicUpdateRes = null;

        /// <summary>
        /// 待下载的文件列表(已剔除已下载的文件)
        /// </summary>
        public static List<ResFileInfo> ListUpdateRes = null;

        /// <summary>
        /// 需要下载的总大小，单位byte
        /// </summary>
        public static long totalResFileSize = 0;

        /// <summary>
        /// 已下载的文件大小，单位byte
        /// </summary>
        public static long downloadedFileSize = 0; // 已下载大小

        /// <summary>
        /// 资源路径缓存字典，用于缓存已经查找过的资源路径，避免重复查找
        /// </summary>
        public static Dictionary<string, string> PathCached = new Dictionary<string, string>();

        /// <summary>
        /// 这个接口用来重置UpdateHelper，触发条件是--重新走更新流程。进入游戏前会进行检查，是否需要再走一次更新流程。
        /// </summary>
        public static void Reset()
        {
            SdkServerInfoList.Clear();
            announceInfoList.Clear();
            ServerResInfo = null;
            CacheResInfo = null;
            StreamResInfo = null;
            newestResInfo = null;
            CacheFileList.Clear();
            cacheResFileInfoMap.Clear();
            DicUpdateRes = null;
            ListUpdateRes = null;
            totalResFileSize = 0;
            downloadedFileSize = 0;
            PathCached.Clear();
            GC.Collect(); // 大量的内存回收，需要手动调用一次全量GC，更新界面，卡一下无所谓
        }
        
        /// <summary>
        /// 获取资源缓存文件路径。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetFileResCachePath(string fileName)
        {
            return $"{ResUtility.StreamingAssetsPath}res/{fileName}";
        }

        /// <summary>
        /// 获取资源流文件地址。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetFileResStreamURL(string fileName)
        {
            return $"{ResUtility.StreamingAssetsPath}{fileName}";
        }

        /// <summary>
        /// 获取资源更新是否有效的标志
        /// </summary>
        public static bool IsResUpdateValid
        {
            get
            {
                return true;
#if (!UNITY_EDITOR && !UNITY_SERVER) || RES_UPDATE_TEST
                return true;
#endif
                return false;
            }
        }

        /// <summary>
        /// 检查本地网络连接状态（是否可用）
        /// </summary>
        /// <returns>如果网络可用返回true，否则返回false</returns>
        public static bool CheckLocalNetWorkReady()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 设置最新的资源信息列表
        /// </summary>
        /// <param name="tmpResFileInfos">新的资源信息列表</param>
        public static void SetNewestResInfo(ResInfoConfig tmpResFileInfos)
        {
            newestResInfo = tmpResFileInfos;
            cacheResFileInfoMap.Clear();
            GameLog.Info("HotUpdate SetNewestResInfo1111 size:" + tmpResFileInfos.ResInfoList.Count);
            if (newestResInfo != null && tmpResFileInfos.ResInfoList.Count > 0)
            {
                foreach (var resFileInfo in tmpResFileInfos.ResInfoList)
                {
                    cacheResFileInfoMap.Add(resFileInfo.Path, resFileInfo);
                }
            }
            GameLog.Info("HotUpdate SetNewestResInfo2222 size:" + tmpResFileInfos.ResInfoList);
        }

        /// <summary>
        /// 获取当前服务器的纯IP地址
        /// </summary>
        /// <returns>返回不含协议头和端口的IP地址字符串，例如：http://192.168.1.125:82/ -->> 转换成 192.168.1.125</returns>
        public static string GetCurrentNormalIP()
        {
            return WWWServerPath.Substring(7, WWWServerPath.Length - 11);
        }

        public static string GetPlatformStr()
        {
            return ResName;
        }


        /// <summary>
        /// 记录错误信息到日志
        /// </summary>
        /// <param name="desc">错误描述信息</param>
        public static void OnError(string desc)
        {
            GameLog.LogError(desc);
        }

        /// <summary>
        /// 释放更新相关的内存资源
        /// </summary>
        public static void ReleaseMemeory()
        {
            if (null != ListUpdateRes)
            {
                ListUpdateRes.Clear();
                ListUpdateRes = null;
            }

            if (null != DicUpdateRes)
            {
                DicUpdateRes.Clear();
                DicUpdateRes = null;
            }
        }

        /// <summary>
        /// 写入本地资源信息，包括版本信息和资源列表
        /// </summary>
        public static void WriteLocalResInfo()
        {
            //需要更新本地缓存中的ResVersion版本信息，下次启动后，这些资源就可以被利用
            string cacheResVerFile = ResCachePath + resVersionFile;
            try
            {
                string serverResVerFile = ResCachePath + ServerResVersionFile;
                if (File.Exists(cacheResVerFile) && File.Exists(serverResVerFile))
                    File.Delete(cacheResVerFile);
                if (File.Exists(serverResVerFile)) 
                    File.Move(serverResVerFile, cacheResVerFile);
            }
            catch (Exception e)
            {
                GameLog.LogError("HotUpdate UpdateHelper error by writeLocalVersionInfo![{0}]" + e.Message);
            }

            // 重新赋值缓存版本号
            //mResUpdater.currCacheVersion = -1;
            if (File.Exists(cacheResVerFile))
            {
                string versionText = "";
                string md5 = "";
                ConfigVersion configVersion = DownLoadUtils.GetConfigVersion(cacheResVerFile, Encoding.Default);
                if (configVersion != null)
                {
                    versionText = configVersion.versionStr;
                    md5 = configVersion.md5Str;
                }
                else
                {
                    //无法获得本地缓存版本信息
                    GameLog.LogError("HotUpdate 【资源下载】解析本地cache中 [" + cacheResVerFile + "]异常！！！");
                }

                /*mResUpdater.currCacheVersion = versionTemp;*/
                GameResUpdater.CacheVer = versionText;
                GameResUpdater.CurResVersion = GameResUpdater.CurCacheResVersion;

                GameLog.Info("HotUpdate 缓存目录version:" + GameResUpdater.CurResVersion + ", md5:" + md5);
            }
            else
                GameResUpdater.CacheVer = GameResUpdater.StreamVer;

            //需要更新本地缓存中的资源ResInfo信息，下次启动后，这些资源就可以被利用
            try
            {
                // string _cacheResInfoFile = ResCachePath + resInfoFile;
                // string _serverResInfoFile = ResCachePath + serverResInfoFile;
                string _loadTmpPath = ResCachePath + DownloadRecFile;
                // if (File.Exists(_cacheResInfoFile) && File.Exists(_serverResInfoFile))
                // {
                //     File.Delete(_cacheResInfoFile);
                // }
                // if (File.Exists(_serverResInfoFile))
                // {
                //     File.Move(_serverResInfoFile, _cacheResInfoFile);
                // }
                if (File.Exists(_loadTmpPath))
                    File.Delete(_loadTmpPath);
            }
            catch (Exception e)
            {
                GameLog.Log("HotUpdate UpdateHelper error by WriteLocalResInfo![{0}]" + e.Message);
            }
        }

        /// <summary>
        /// 删除目录
        /// </summary>
        /// <param name="path">传入需要删除的路径</param>
        public static bool DeleteFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                return false;
            }

            string[] strTemp;
            //先删除该目录下的文件
            strTemp = Directory.GetFiles(path);
            for (int i = 0; i < strTemp.Length; i++)
            {
                File.Delete(strTemp[i]);
            }

            strTemp = Directory.GetDirectories(path);
            for (int i = 0; i < strTemp.Length; i++)
            {
                DeleteFolder(strTemp[i]);
            }

            Directory.Delete(path);

            return true;
        }

        /// <summary>
        /// 返回当前磁盘的剩余空间大小是否足够
        /// </summary>
        /// <param name="fileInfoSize">传入的待下载文件大小，单位byte</param>
        /// <param name="leftDiskSize"></param>
        /// <returns>监测当前的磁盘空间是否够用</returns>
        public static bool CheckDiskSizeEnough(long fileInfoSize, out long leftDiskSize)
        {
            long sdkSize = PlatformMgr.Inst.GetSDCardFreeSize() * 1024 * 1024;
            GameLog.Info($"手机SD卡剩余容量：{sdkSize} , 需要下载文件大小：{fileInfoSize}");
            leftDiskSize = Math.Abs(sdkSize - fileInfoSize);
            return sdkSize >= fileInfoSize;
        }

        /// <summary>
        /// 检查目录存在与否，不然创建目录
        /// </summary>
        /// <param name="targetPath">目标目录</param>
        public static void CheckLocalPath(string targetPath)
        {
            targetPath = targetPath.Replace('\\', '/');
            int lastPathPos = targetPath.LastIndexOf('/');
            targetPath = targetPath.Substring(0, lastPathPos);
            GameLog.Info(targetPath);
            if (Directory.Exists(targetPath))
            {
                return;
            }
            int cnt = GetPartCount(targetPath, '/');
            string[] subPath = new string[cnt];
            for (int i = 0; i < cnt; ++i)
                subPath[i] = GetPartString(targetPath, i, '/');

            string curCheckPath = "";
            int subContentSize = subPath.Length;
            for (int i = 0; i < subContentSize; i++)
            {
                curCheckPath += subPath[i] + '/';
                if (!Directory.Exists(curCheckPath))
                {
                    Directory.CreateDirectory(curCheckPath);
                }
            }
        }

        /// <summary>
        /// 获取字符串被分隔符隔开后的片段个数, 比如："111|222|333"的数量为3。
        /// </summary>
        /// <param name="str">要分析的字符串</param>
        /// <param name="separator">分隔符</param>
        /// <param name="startIndex">起始索引</param>
        /// <param name="endIndex">结束索引，-1表示到字符串末尾</param>
        /// <returns>分割后的片段数量</returns>
        public static int GetPartCount(string str, char separator = '|', int startIndex = 0, int endIndex = -1)
        {
            if (startIndex < 0) startIndex = 0;
            int lastIndex = str.Length - 1;
            endIndex = endIndex >= 0 ? Mathf.Min(endIndex, lastIndex) : lastIndex;
            int count = 0;
            for (int i = startIndex; i < endIndex; ++i)
            {
                if (str[i] == separator)
                {
                    ++count;
                }
            }
            return count + 1;
        }

        /// <summary>
        /// 获取字符串中指定索引位置的片段
        /// </summary>
        /// <param name="str">源字符串</param>
        /// <param name="index">片段索引</param>
        /// <param name="separator">分隔符</param>
        /// <param name="defaultValue">默认值，当找不到指定片段时返回</param>
        /// <param name="startIndex">起始索引</param>
        /// <param name="endIndex">结束索引，-1表示到字符串末尾</param>
        /// <returns>返回指定索引的字符串片段，如果未找到则返回默认值</returns>
        public static string GetPartString(string str, int index, char separator = '|', string defaultValue = "",
            int startIndex = 0, int endIndex = -1)
        {
            int partStartIndex, partEndIndex;
            if (GetPartRange(str, separator, index, out partStartIndex, out partEndIndex, startIndex, endIndex))
            {
                return str.Substring(partStartIndex, partEndIndex - partStartIndex + 1);
            }

            return defaultValue;
        }

        /// <summary>
        /// 获取字符串中指定片段的起始和结束位置
        /// </summary>
        /// <param name="str">源字符串</param>
        /// <param name="separator">分隔符</param>
        /// <param name="index">片段索引</param>
        /// <param name="partStartIndex">片段起始位置（输出参数）</param>
        /// <param name="partEndIndex">片段结束位置（输出参数）</param>
        /// <param name="startIndex">查找的起始位置</param>
        /// <param name="endIndex">查找的结束位置，-1表示到字符串末尾</param>
        /// <returns>如果找到指定片段返回true，否则返回false</returns>
        public static bool GetPartRange(string str, char separator, int index, out int partStartIndex,
            out int partEndIndex, int startIndex = 0, int endIndex = -1)
        {
            if (startIndex < 0) startIndex = 0;
            int lastIndex = str.Length - 1;
            endIndex = endIndex >= 0 ? Mathf.Min(endIndex, lastIndex) : lastIndex;
            int currentStartIndex = startIndex;
            int count = 0;
            for (int i = startIndex; i <= endIndex; ++i)
            {
                if (str[i] == separator)
                {
                    if (count++ == index)
                    {
                        partStartIndex = currentStartIndex;
                        partEndIndex = i - 1;
                        return true;
                    }
                    else
                    {
                        currentStartIndex = i + 1;
                    }
                }
            }

            if (count == index)
            {
                partStartIndex = currentStartIndex;
                partEndIndex = endIndex;
                return true;
            }

            partStartIndex = 0;
            partEndIndex = 0;
            return false;
        }

        /// <summary>
        /// 获取资源文件的路径,如果更新目录中没有则默认使用包内资源
        /// </summary>
        /// <param name="resName">资源名称</param>
        /// <param name="resType">资源类型</param>
        /// <returns>返回资源的实际加载路径</returns>
        public static string GetCacheOrStreamingPath(string resName, UpdateResType resType = UpdateResType.None)
        {
            if (ResUpdateHelper.PathCached.ContainsKey(resName))
                return ResUpdateHelper.PathCached[resName];
            string realPath = "";
            string resNameNew = resName;
            Debug.Log("HotUpdate GetCacheOrStreamingPath  resNameNew is:" + resNameNew);
            if (cacheResFileInfoMap.Count > 0)
            {
                Debug.Log("HotUpdate GetCacheOrStreamingPath  执行");
                ResFileInfo resFileInfo = null;
                cacheResFileInfoMap.TryGetValue(resName, out resFileInfo);
                if (resFileInfo != null)
                {
                    resNameNew = $"{resFileInfo.Path}_{resFileInfo.Md5}.{GDef.BundleSuffix}";
                    Debug.Log("HotUpdate GetCacheOrStreamingPath 执行 resNameNew is:" + resNameNew);
                }
            }

            if (IsResUpdateValid)
            {
                realPath = ResUpdateHelper.ResCachePath + ResUpdateHelper.GetPlatformStr() + "/" + resNameNew;
                Debug.Log("HotUpdate GetCacheOrStreamingPath  realPath 642 is:" + realPath);
                if (System.IO.File.Exists(realPath))
                {
                    if (resType == UpdateResType.DLL)
                    {
                        if (Application.platform == RuntimePlatform.Android ||
                            Application.platform == RuntimePlatform.IPhonePlayer)
                            realPath = "file://" + realPath;
                    }

                    ResUpdateHelper.PathCached.Add(resName, realPath);
                    GameLog.Log("get resource from cache assets:type is " + resType.ToString() + ", " + realPath +
                                ", platform:" + Application.platform.ToString());
                    return realPath;
                }
            }
#if UNITY_OPENHARMONY
            realPath = Application.streamingAssetsPath + "/"  + GetPlatformStr() + "/" + resNameNew;
#elif UNITY_WEBGL
    #if TTMINIGAME
            realPath = "http://10.12.28.201:2587/Source/StreamingAssets" + "/" + GetPlatformStr() + "/" + resNameNew;
    #else
            realPath = Application.streamingAssetsPath + "/" + GetPlatformStr() + "/" + resNameNew;
    #endif
#else
            realPath = Application.streamingAssetsPath + "/" + GetPlatformStr() + "/" + resNameNew;
#endif
            Debug.Log("HotUpdate GetCacheOrStreamingPath  realPath 656 is:" + realPath);
            if (resType == UpdateResType.DLL && Application.platform == RuntimePlatform.IPhonePlayer)
            {
                realPath = "file://" + realPath;
                Debug.Log("HotUpdate GetCacheOrStreamingPath  finalrealPath 660 is:" + realPath);
            }

            GameLog.Log("HotUpdate get resource from streaming assets:type is :" + resName + ",,,," +
                        resType.ToString() + ", " + realPath + ", platform:" + Application.platform.ToString());
            ResUpdateHelper.PathCached.Add(resName, realPath);
            return realPath;
        }

        /// <summary>
        ///   版本号规则:0.x.y.1 x:大版本号 y:小版本号
        ///   从版本信息获取大版本号
        /// </summary>
        public static int GetBigVersion(string szText)
        {
            if (string.IsNullOrEmpty(szText))
                return -1;

            string sz = GetPartString(szText, 1, '.');
            if (string.IsNullOrEmpty(sz))
                return -1;

            return int.Parse(sz);
        }

        /// <summary>
        ///   版本号规则:1.x.y.1 x:大版本号 y:小版本号
        ///   从版本信息获取小版本号
        /// </summary>
        public static int GetResVersion(string szText)
        {
            if (string.IsNullOrEmpty(szText))
                return -1;

            string sz = GetPartString(szText, 3, '.');
            if (string.IsNullOrEmpty(sz))
                return -1;

            return int.Parse(sz);
        }
    }
}