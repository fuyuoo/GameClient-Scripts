// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    CheckResInfoState.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: CheckResInfoState 检查资源列表信息
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using GameFramework.SDK;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Logic
{
    /// <summary>
    /// 负责解析和对比资源信息(资源列表:res_info.txt)文件，生成需要更新的资源列表
    /// </summary>
    /// <remarks>
    /// 该类继承自IResUpdateState接口，主要功能包括：
    /// 1. 解析本地和服务器端的res_info.txt文件
    /// 2. 对比资源信息，生成需要更新的资源列表
    /// 3. 计算需要下载的资源总大小
    /// 4. 处理资源回退情况
    /// 5. 过滤已下载资源
    /// </remarks>
    public class CheckResInfoState : IResUpdateState
    {
        private Coroutine m_Coroutine;

        public CheckResInfoState(GameResUpdater context) : base(context)
        {
            emState = UpdateState.CheckResInfo;

            ResUpdateHelper.DicUpdateRes = new Dictionary<string, ResFileInfo>();
            ResUpdateHelper.ListUpdateRes = new List<ResFileInfo>();

            ResUpdateHelper.totalResFileSize = 0;
            ResUpdateHelper.downloadedFileSize = 0;
        }
        /// <summary>
        /// 处理资源信息检查状态逻辑
        /// </summary>
        /// <remarks>
        /// 检查网络环境，启动资源信息解析协程
        /// </remarks>
        public override void Handle()
        {
            if (bWorking) 
                return;
            bWorking = true;
            // 检测网络环境
            if (!CheckNetEnvOK())
                return;
            mResUpdater.mGrc.SetProgressText(GlobalLocalDefine.PARSE_RES_INFO);
            if (m_Coroutine != null)
                mResUpdater.mGrc.StopCoroutine(m_Coroutine);
            m_Coroutine = mResUpdater.mGrc.StartCoroutine(PasrseResInfoFile());        // 对比resinfo，找出待下载资源
        }

        /// <summary>
        /// 解析res_info.txt，获取对应的资源信息 
        /// </summary>
        /// <returns>协程迭代器</returns>
        /// <remarks>
        /// 该方法处理以下流程：
        /// 1. 解析安装包内的资源信息文件
        /// 2. 解析缓存目录下的资源信息文件
        /// 3. 解析服务器下载的资源信息文件
        /// 4. 获取本地已缓存的文件列表
        /// 5. 解析出需要下载的资源列表
        /// </remarks>
        public IEnumerator PasrseResInfoFile()
        {
            GameLog.Info("HotUpdate 【资源下载】：开始解析res_info.txt文件.......");
            string tempServerInfoFile = ResUpdateHelper.ResCachePath + GameResUpdater.ServerResInfoRealPath;
            string localInfoFile = ResUpdateHelper.ResCachePath + GameResUpdater.CurResInfoRealPath;
            string streamInfoFile = ResUpdateHelper.GetFileResStreamURL(GameResUpdater.StreamResInfoRealPath);
            yield return null; // 同一帧内cache下的version和resInfo文件可能还没写入完毕，等一帧在尝试去读取！

            //1,解析安装包内的res_info.txt内容 
            GameLog.Info("HotUpdate 解析安装包内的res_info.txt内容 ");
            using (UnityWebRequest wwwLocalResInfo = UnityWebRequest.Get(streamInfoFile))
            {
                wwwLocalResInfo.timeout = GameUtil.WebRequestTimeOutSecond;
                yield return wwwLocalResInfo.SendWebRequest();
                while (!wwwLocalResInfo.isDone)
                {
                    yield return null;
                }
                if (!string.IsNullOrEmpty(wwwLocalResInfo.error))
                {
                    GameLog.LogError("HotUpdate【资源下载】 加载解析Streaming中的 [" + streamInfoFile + "] 文件异常！！！"); //无法获得安装包版本信息
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListParseFailure);
                    //"安装包存在问题，请重新下载客户端",
                    mResUpdater.ShowMsgBox(PauseState.APKError, "", "There is a problem with the installation package, please redownload the client.", () =>
                    {
                        mResUpdater.QuitGame();
                    });
                    yield break;
                }
                ResUpdateHelper.StreamResInfo = DownLoadUtils.GetResFileInfos(wwwLocalResInfo.downloadHandler.data);
                if (null == ResUpdateHelper.StreamResInfo)
                {
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListParseFailure);
                    //"安装包存在问题，请重新下载客户端",
                    mResUpdater.ShowMsgBox(PauseState.APKError, "", "There is a problem with the installation package, please redownload the client.", () =>
                    {
                        mResUpdater.QuitGame();
                    });
                    yield break;
                }
                ResUpdateHelper.SetNewestResInfo(ResUpdateHelper.StreamResInfo);
            }

            //2,解析cache下的res_info.txt内容
            if (GameResUpdater.CurCacheResVersion > GameResUpdater.CurStreamResVersion && File.Exists(localInfoFile))
            {
                var resInfoBytes = File.ReadAllBytes(localInfoFile);
                ResUpdateHelper.CacheResInfo = DownLoadUtils.GetResFileInfos(resInfoBytes);
                if (ResUpdateHelper.CacheResInfo.GetCount() <= 0)
                {
                    ResUpdateHelper.OnError("【资源下载】 解析cache下的res_info.txt内容出错 [" + localInfoFile + "] 文件内容异常，退出游戏！！！"); //无法获得安装包版本信息
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListParseFailure);
                    //下载的资源对比文件有误,请重启客户端
                    mResUpdater.ShowMsgBox(PauseState.APKError, "", "The downloaded resource comparison file is incorrect, please restart the client.", () =>
                    {
                        mResUpdater.QuitGame();
                    });
                    yield break;
                }
                ResUpdateHelper.SetNewestResInfo(ResUpdateHelper.CacheResInfo);
                yield return null;
            }

            //3，优先尝试获取  服务器下载下来的tmp_server_res_info.txt文件文件 ，如果没有在加载cache下的res_info.txt
            if (File.Exists(tempServerInfoFile))     //如果本地缓存路径存在，则该路径下的res_info.txt是最新的,并且解析成功
            {
                var resInfoBytes = File.ReadAllBytes(tempServerInfoFile);
                ResUpdateHelper.ServerResInfo = DownLoadUtils.GetResFileInfos(resInfoBytes);
                if (ResUpdateHelper.ServerResInfo.GetCount() <= 0)
                {
                    ResUpdateHelper.OnError(string.Format("【资源下载】 下载下来的服务器的 [{0}] 文件异常，退出游戏!!!",tempServerInfoFile ));
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListParseFailure);
                    //下载的资源对比文件有误,请重启客户端
                    mResUpdater.ShowMsgBox(PauseState.APKError, "", "The downloaded resource comparison file is incorrect, please restart the client.", () =>
                    {
                        mResUpdater.QuitGame();
                    });
                    yield break;
                }
                ResUpdateHelper.SetNewestResInfo(ResUpdateHelper.ServerResInfo);
                yield return null;
            }
            
            // 获取已经下载的所有文件，并赋值给 ResUpdateHelper.cacheFileList;
            yield return GetCachePathFileName(ResUpdateHelper.ResCachePath, ResUpdateHelper.ResCachePath.Length);
            // 解析出待下载列表
            yield return ParseDownloadList();
        }

        /// <summary>
        /// 递归获取缓存目录下的所有文件名
        /// </summary>
        /// <param name="path">要扫描的目录路径</param>
        /// <param name="pathStartIndex">路径起始索引，用于截取相对路径</param>
        /// <returns>协程迭代器</returns>
        /// <remarks>
        /// 递归遍历指定目录及其子目录，收集所有文件的相对路径
        /// </remarks>
        private IEnumerator GetCachePathFileName(string path, int pathStartIndex)
        {
            if (!Directory.Exists(path)) 
                yield break;
            DirectoryInfo dirInfo = new DirectoryInfo(path);
            FileInfo[] file = dirInfo.GetFiles();
            DirectoryInfo[] dir = dirInfo.GetDirectories();
            for (int i = 0, len = file.Length; i < len; ++i)
            {
                string fileName = file[i].FullName;
                fileName = fileName.Substring(pathStartIndex);
                fileName = fileName.Replace("\\", "/");
                if (!ResUpdateHelper.CacheFileList.Contains(fileName))
                    ResUpdateHelper.CacheFileList.Add(fileName);
            }
            for (int i = 0, len = dir.Length; i < len; ++i)
            {
                yield return GetCachePathFileName(dir[i].FullName, pathStartIndex);
            }
        }

        /// <summary>
        /// 解析出待下载列表
        /// </summary>
        /// <returns>协程迭代器</returns>
        /// <remarks>
        /// 该方法处理以下流程：
        /// 1. 获取本地最新的资源信息列表
        /// 2. 获取需要更新的文件字典
        /// 3. 处理资源回退情况
        /// 4. 过滤已下载的资源
        /// 5. 根据需要下载的资源总大小决定下一步操作
        /// </remarks>
        public IEnumerator ParseDownloadList()
        {
            // 1,获取本地最新的资源信息列表
            List<ResFileInfo> localResInfo = GetNewestLocalResInfo(ResUpdateHelper.StreamResInfo.ResInfoList, ResUpdateHelper.CacheResInfo.ResInfoList);

            // 2，获取待下载的文件字典    内部会统计出来并赋值给了：ResUpdateHelper.dicUpdateRes
            yield return GetUpdateFileDic(localResInfo, ResUpdateHelper.ServerResInfo.ResInfoList);

            // todo:方便测试,暂时屏蔽
            // 3，如果存在回退的资源，那么删除cache下的，并且从下载列表中剔除
            yield return GetRidOfAndDelRegressionRes(localResInfo);

            // 4，过滤已经下载过的资源,得出待下载列表，并计算出待下载文件的大小
            yield return FilterDownloadedItem();

            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListParseSuccess);

            // 5,打开记录已下载文件的文件
            if (ResUpdateHelper.totalResFileSize > 0)
            {
                GameLog.Info("HotUpdate 总下载大小:" + ResUpdateHelper.totalResFileSize + "=" + ResUpdateHelper.totalResFileSize / 1024 / 1024 + "m");
                SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ResourceUpdateStart);
                SDKManager.Inst.appsflyer_CustomEvent(SDKPlatformHelper.AFDownLoadEvent.af_hotupdate_begin);
                mResUpdater.SetState(UpdateState.DownloadBunles);
            }
            else
            {
                ResUpdateHelper.ReleaseMemeory();
                mResUpdater.SetState(UpdateState.DownloadFinish);
            }
        }

        /// <summary>
        /// 获取本地最新的res信息列表
        /// </summary>
        /// <param name="streamResInfo">安装包内的资源列表res_info.txt</param>
        /// <param name="cacheResInfo">缓存目录下的资源列表res_info.txt</param>
        /// <returns>本地最新的资源信息列表</returns>
        /// <remarks>
        /// 比较安装包和缓存目录的资源信息，返回最新的资源信息列表
        /// </remarks>
        private List<ResFileInfo> GetNewestLocalResInfo(List<ResFileInfo> streamResInfo, List<ResFileInfo> cacheResInfo)
        {
            if (0 == streamResInfo.Count)
            {
                GameLog.Info("HotUpdate 【热更新】 streamResInfo == null, 返回使用 cacheResInfo.");
                return cacheResInfo;
            }
            if (0 == cacheResInfo.Count)
            {
                GameLog.Info("HotUpdate 【热更新】 cacheResInfo == null, 返回使用 streamResInfo.");
                return streamResInfo;
            }

            GameLog.Info("HotUpdate 【热更新】 使用cacheResInfo");
            return cacheResInfo;
        }

        /// <summary>
        /// 获取待下载的文件字典
        /// </summary>
        /// <param name="_localResInfo">本地最新的res_info.txt信息</param>
        /// <param name="_serverResInfo">资源服务器的res_info.txt信息</param>
        private IEnumerator GetUpdateFileDic(List<ResFileInfo> _localResInfo, List<ResFileInfo> _serverResInfo)
        {
            //1,得到本地resInfo文件中从path到一条文件信息的映射
            ResFileInfo fi, lf = null;
            Dictionary<string, ResFileInfo> dicCacheFileInfo = new Dictionary<string, ResFileInfo>();
            for (int i = 0, len = _localResInfo.Count; i < len; ++i)
            {
                fi = _localResInfo[i];
                dicCacheFileInfo.Add(fi.GetRealPath(), fi);
            }

            //2，检查赃资源
            for (int i = 0, len = _serverResInfo.Count; i < len; ++i)
            {
                fi = _serverResInfo[i];

                if (dicCacheFileInfo.TryGetValue(fi.GetRealPath(), out lf))
                {
                    if (fi.Md5 == lf.Md5) {
                        continue; // 和缓存里的资源一样则不下载了
                    }
                    if (!ResUpdateHelper.DicUpdateRes.ContainsKey(fi.GetRealPath())) 
                        ResUpdateHelper.DicUpdateRes.Add(fi.GetRealPath(), fi);
                }
                else //如果本地不存在
                {
                    if (!ResUpdateHelper.DicUpdateRes.ContainsKey(fi.GetRealPath())) 
                        ResUpdateHelper.DicUpdateRes.Add(fi.GetRealPath(), fi);
                }
            }
            yield break;
        }

        /// <summary>
        /// 如果存在回退的资源，那么删除cache下的，并且从下载列表中剔除
        /// </summary>
        /// <param name="_streamResInfo">安装包内的资源信息列表</param>
        /// <returns>协程迭代器</returns>
        /// <remarks>
        /// 该方法处理以下流程：
        /// 1. 遍历安装包内的资源信息列表
        /// 2. 检查每个资源是否在待更新列表中
        /// 3. 如果资源在待更新列表中且MD5和CRC相同，则从待更新列表中移除
        /// 4. 同时删除缓存目录中对应的文件
        /// </remarks>
        private IEnumerator GetRidOfAndDelRegressionRes(List<ResFileInfo> _streamResInfo)
        {
            ResFileInfo fi = null, fl = null;
            for (int i = 0, len = _streamResInfo.Count; i < len; ++i)
            {
                if (0 == ResUpdateHelper.DicUpdateRes.Count)
                    break;
                fi = _streamResInfo[i];
                if (ResUpdateHelper.DicUpdateRes.TryGetValue(fi.GetRealPath(), out fl))
                {
                    if (fi.Md5 == fl.Md5)
                    {
                        ResUpdateHelper.DicUpdateRes.Remove(fl.GetRealPath());
                        GameLog.Info("HotUpdate 【热更.文件回退了】：" + fi.GetRealPath() + ", 本地资源md5:" + fi.Md5 + ", 服务器md5:" + fl.Md5);
                        string filePath = ResUpdateHelper.ResCachePath + fl.GetRealPath();
                        if (File.Exists(filePath))
                            File.Delete(filePath);
                    }
                }
            }
            yield break;
        }

        /// <summary>
        /// 过滤掉已经热更过的资源
        /// </summary>
        private IEnumerator FilterDownloadedItem()
        {
            string downloadFileName = ResUpdateHelper.ResCachePath + ResUpdateHelper.DownloadRecFile;
            List<string> listDownloadFile = new List<string>();
            //1，打开临时备份的热更条目记录文件
            if (File.Exists(downloadFileName))
            {
                string line;
                using (StreamReader sr = new StreamReader(downloadFileName))
                {
                    while (null != (line = sr.ReadLine())) listDownloadFile.Add(line);
                }
            }
            //2，去掉已经热更过的文件
            Dictionary<string, ResFileInfo> dicTempUpdateFile = new Dictionary<string, ResFileInfo>(ResUpdateHelper.DicUpdateRes);
            var e = dicTempUpdateFile.Values.GetEnumerator();
            ResFileInfo fi = null;
            while (e.MoveNext())
            {
                fi = e.Current;
                if (listDownloadFile.Contains(fi.Md5))
                {
                    ResUpdateHelper.DicUpdateRes.Remove(fi.GetRealPath());
                }
                else
                {
                    ResUpdateHelper.totalResFileSize += fi.Length;
                    ResUpdateHelper.ListUpdateRes.Add(fi);
                }
            }
            e.Dispose();
            yield break;
        }
    }
}
