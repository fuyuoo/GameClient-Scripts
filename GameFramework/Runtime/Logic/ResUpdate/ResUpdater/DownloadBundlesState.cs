// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadBundlesState.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: DownloadBundlesState 下载资源文件。
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Kernel;
using GameFramework.SDK;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Logic
{
    /// <summary>
    /// 资源更新下载状态类，负责处理资源文件的下载、校验和错误处理
    /// </summary>
    public class DownloadBundlesState : IResUpdateState
    {
        // 下载错误计数
        private int m_DownLoadErrorCount;

        /// <summary>
        /// 记录第一次下载错误的时间
        /// </summary>
        private float m_ErrorTime = 0;

        /// <summary>
        /// 下载错误累计上限, 当超过这个计数时则终止所有下载操作
        /// </summary>
        private int m_MaxDownLoadErrorNum = 5;

        /// <summary>
        /// 下载速度 KB/S
        /// </summary>
        private float KB_S = 0;

        // 下载速度 格式化后的字符串
        private string KBStr = string.Empty;

        /// <summary>
        /// 开始下载更新列表数据时的时间
        /// </summary>
        private float timesSinceDownLoad = 0;

        /// <summary>
        /// 开始下载更新列表数据时的Size大小
        /// </summary>
        private float bytesSinceDownLoad = 0;

        /// <summary>
        /// 已经下载了的总KB
        /// </summary>
        private float AllLoadedBytes = 0;

        // 总共需要下载的尺寸，字节
        private int AllNeedDownload_bytes = 0;

        // 总共需要下载的尺寸，KB
        private float AllNeedDownload_KB = 0;

        // 总共需要下载的尺寸，KB
        private float AllNeedDownload_MB = 0;

        /// <summary>
        /// 字节计算进制数，使用1000而非1024是为了避免显示问题 过千以后直接使用MB
        /// </summary>
        private float kilobit = 1000.0f;

        /// <summary>
        /// 是否暂停检查环境
        /// </summary>
        private bool bCheckPause = false;

        /// <summary>
        /// 是否使用4G网络下载
        /// </summary>
        private bool bUse4GDownload = false;

        /// <summary>
        /// 是否使用WiFi网络下载
        /// </summary>
        private bool bUseWifiDownload = false;

        /// <summary>
        /// 当前文件已下载尺寸
        /// </summary>
        private float downloadSize = 0;

        /// <summary>
        /// 下载失败持续时间
        /// </summary>
        private float fErrorLastTime = 0;

        /// <summary>
        /// 检查时发现的无网络状态持续时间，超过5秒弹窗提示
        /// </summary>
        private float CheckEnvNoNetWorkTime = 0; // 检查时发现的无网络状态持续时间，超过5秒弹窗提示

        /// <summary>
        /// 下载记录文件的写入流
        /// </summary>
        private StreamWriter sw = null;

        /// <summary>
        /// 下载需要列表的协程引用
        /// </summary>
        private Coroutine m_DownloadNeedListCoroutine;

        /// <summary>
        /// 下载状态枚举
        /// </summary>
        enum DownloadState
        {
            /// <summary>
            /// 无状态
            /// </summary>
            emNone,

            /// <summary>
            /// 下载中
            /// </summary>
            emDownloading,

            /// <summary>
            /// 磁盘错误
            /// </summary>
            emDiskError,

            /// <summary>
            /// 一般错误
            /// </summary>
            emError,

            /// <summary>
            /// CRC校验错误
            /// </summary>
            emCrcError
        }

        DownloadState downloadState = DownloadState.emNone;

        /// <summary>
        /// 构造函数，初始化下载状态
        /// </summary>
        /// <param name="context">资源更新器</param>
        public DownloadBundlesState(GameResUpdater context) : base(context)
        {
            ResUpdateHelper.CheckMD5Count++; //每次进入download状态，更新次数都要加1，确保最终能走一次额外的check检查。
            GameLog.Info("【HotUpdate】 进入DownloadBundlesState下载状态：ResUpdateHelper.CheckMD5Count = " +
                        ResUpdateHelper.CheckMD5Count);
            emState = UpdateState.DownloadBunles;
            downloadState = DownloadState.emNone;

            // 下载记录
            string szRec = ResUpdateHelper.ResCachePath + ResUpdateHelper.DownloadRecFile;
            sw = new StreamWriter(szRec, true); //记录性文件的写入
        }

        /// <summary>
        /// 处理下载状态的主要逻辑
        /// </summary>
        public override void Handle()
        {
            if (CheckEnv())
            {
                if (!bWorking)
                {
                    UpdateTips();
                    mResUpdater.mGrc.SetDownInfoText(KB_S, AllLoadedBytes, (float)ResUpdateHelper.totalResFileSize);
                    mResUpdater.mGrc.ShowProgressBar(true);

                    if (null != m_DownloadNeedListCoroutine)
                        mResUpdater.mGrc.StopCoroutine(m_DownloadNeedListCoroutine);
                    
                    m_DownloadNeedListCoroutine = mResUpdater.mGrc.StartCoroutine(StartDownloadNeedList(() =>
                    {
                        ResUpdateHelper.WriteLocalResInfo();
                        ResUpdateHelper.ReleaseMemeory();
                        mResUpdater.SetState(UpdateState.DownloadFinish);
                    }));

                    GameLog.Info("【HotUpdate】 开始下载StartDonwloadNeedList");
                    bWorking = true;
                    timesSinceDownLoad = Time.realtimeSinceStartup;
                    downloadState = DownloadState.emDownloading;
                }
                else
                {
                    float usedTime = Time.realtimeSinceStartup - timesSinceDownLoad;
                    if (usedTime > 1.0f)
                    {
                        UpdateTips();

                        timesSinceDownLoad = Time.realtimeSinceStartup;
                        bytesSinceDownLoad = AllLoadedBytes - bytesSinceDownLoad;
                        KB_S = (bytesSinceDownLoad / usedTime) / kilobit;
                        KB_S = Math.Max(0, KB_S);

                        float fProgress = AllLoadedBytes / ResUpdateHelper.totalResFileSize;
                        mResUpdater.mGrc.SetProgress(fProgress);
                        mResUpdater.mGrc.SetDownInfoText(KB_S, AllLoadedBytes,
                                (float)ResUpdateHelper.totalResFileSize);

                        bytesSinceDownLoad = AllLoadedBytes; // 重置单位时间下载量
                    }
                }
            }
        }

        /// <summary>
        /// 获取格式化的文件大小字符串
        /// </summary>
        /// <param name="totoalSize">文件总大小（字节）</param>
        /// <returns>格式化后的文件大小字符串（KB或MB）</returns>
        string GetFileSize(long totoalSize)
        {
            float MSize = totoalSize * 1.0f / 1024 / 1024;
            if (MSize > 1)
            {
                return MSize.ToString("F2") + "MB";
            }
            else
            {
                float KSize = totoalSize * 1.0f / 1024;
                return KSize.ToString("F2") + "KB";
            }
        }

        /// <summary>
        /// 更新下载提示信息
        /// </summary>
        void UpdateTips()
        {
            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
            {
                mResUpdater.mGrc.SetProgressText(ConfigLocalDefault.Get(GlobalLocalDefine.RES_LOADING));
            }
            else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
            {
                mResUpdater.mGrc.SetProgressText(ConfigLocalDefault.Get(GlobalLocalDefine.RES_LOADING));
            }
        }

        /// <summary>
        /// 重新检查网络状态和磁盘空间
        /// </summary>
        /// <returns>如果网络和磁盘空间都满足要求则返回true，否则返回false</returns>
        public bool RecheckNetState()
        {
            // 检查网路状态
            GameLog.Info("【HotUpdate】 开始：检查网路状态: " + Application.internetReachability);
            if (Application.internetReachability == NetworkReachability.NotReachable)
                return false;
            // 检查磁盘剩余空间是否足够
            GameLog.Info(
                    $"【HotUpdate】 开始：检查磁盘剩余空间是否足够: ResUpdateHelper.totalResFileSize = {ResUpdateHelper.totalResFileSize}, AllLoadedBytes = {AllLoadedBytes}");
            long totalDownloadSize = ResUpdateHelper.totalResFileSize - (long)AllLoadedBytes;
            long needDownloadBytes = totalDownloadSize + totalDownloadSize / 2;
            GameLog.Info($"【HotUpdate】 下载的文件大小需要进行修正，确保手机有足够的存储空间安装文件：needDownloadBytes = {needDownloadBytes}");
            if (!ResUpdateHelper.CheckDiskSizeEnough(needDownloadBytes, out long leftDiskSize)) //磁盘剩余空间要大于包体大小 
                return false;
            return true;
        }

        /// <summary>
        /// 检查下载环境，包括网络状态和磁盘空间
        /// </summary>
        /// <returns>如果环境满足下载要求则返回true，否则返回false</returns>
        public bool CheckEnv()
        {
            if (bCheckPause)
                return false;

            //检测磁盘空间
            long totalDownloadSize = ResUpdateHelper.totalResFileSize - (long)AllLoadedBytes;
            long needtotalDownloadSize = totalDownloadSize + totalDownloadSize / 2;
            if (!ResUpdateHelper.CheckDiskSizeEnough(needtotalDownloadSize, out long leftDiskSize))
            {
                GameLog.LogError("【HotUpdate】 DeviceDiskNotEnough");
                // 设备存储空间不足，请检查后重新启动游戏！
                string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.RES_MEM_NOT_ENOUGH);
                mResUpdater.ShowMsgBox(PauseState.DiskFull, "", msgStr, () => { bCheckPause = false; },
                () =>
                {
                    GameLog.Info("【HotUpdate】 内存不足确认框取消");
                    mResUpdater.QuitGame();
                });
                bCheckPause = true;
                return false;
            }

            //检查wifi环境，假如是4g环境
            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
            {
                CheckEnvNoNetWorkTime = 0;
                if (!bUse4GDownload && !bUseWifiDownload)
                {
                    GameLog.Info("【HotUpdate】 -----------第一次切换到数据");
                    string szSize = GetFileSize(ResUpdateHelper.totalResFileSize);
                    // "检测到资源文件要更新，资源大小约为" + szSize + "，是否进行更新？（当前为移动网络)"
                    string szShow = ConfigLocalDefault.Get(GlobalLocalDefine.RES_DOWNLOAD_INFO_MOBILE, szSize);
                    mResUpdater.ShowMsgBox(PauseState.Only4G, "", szShow, () =>
                    {
                        bCheckPause = false;
                        if (RecheckNetState())
                        {
                            bUse4GDownload = true;
                            bUseWifiDownload = false;
                        }
                        else
                        {
                            bUse4GDownload = false;
                            bUseWifiDownload = false;
                        }

                        GameLog.Info("【HotUpdate】 第一次下载确认框确定");
                    }, () =>
                    {
                        GameLog.Info("【HotUpdate】 第一次下载确认框取消");
                        mResUpdater.QuitGame();
                    });

                    bCheckPause = true;
                    return false;
                }
                
                // 由wifi切换到4g
                if (!bUse4GDownload && bUseWifiDownload)
                {
                    GameLog.Info("【HotUpdate】 -----------由wifi切换到4g");
                    //当前网络已切换为数据连接，是否消耗流量继续下载？
                    string szShow = ConfigLocalDefault.Get(GlobalLocalDefine.NET_SWITCH_MOBILE);
                    mResUpdater.ShowMsgBox(PauseState.Only4G, "", szShow, () =>
                    {
                        bCheckPause = false;
                        bUseWifiDownload = false;
                        bUse4GDownload = true;
                        m_ErrorTime = 0;

                        GameLog.Info("【HotUpdate】 使用4G确认框恢复");
                    }, () =>
                    {
                        GameLog.Info("【HotUpdate】 使用4G确认框取消");
                        mResUpdater.QuitGame();
                    });

                    bCheckPause = true;
                    return false;
                }
            }
            else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork) //wifi环境
            {
                CheckEnvNoNetWorkTime = 0;
                if (!bUse4GDownload && !bUseWifiDownload)
                {
                    GameLog.Info("【HotUpdate】 -----------第一次切换到wifi");
                    float size = ResUpdateHelper.totalResFileSize / 1024L / 1024L;
                    if (size >= 100)
                    {
                        string szSize = GetFileSize(ResUpdateHelper.totalResFileSize);
                        // 检测到资源文件要更新，资源大小约为" + szSize + "，是否进行更新？（当前为WiFi环境)
                        string szShow = ConfigLocalDefault.Get(GlobalLocalDefine.RES_DOWNLOAD_INFO_WIFI, szSize);
                        mResUpdater.ShowMsgBox(PauseState.NoNet, "", szShow, () =>
                        {
                            bCheckPause = false;
                            if (RecheckNetState())
                            {
                                bUse4GDownload = false;
                                bUseWifiDownload = true;
                            }
                            else
                            {
                                bUse4GDownload = false;
                                bUseWifiDownload = false;
                            }

                            GameLog.Info("【HotUpdate】 wifi环境确认框恢复");
                        }, () =>
                        {
                            GameLog.Info("【HotUpdate】 wifi环境确认框取消");
                            mResUpdater.QuitGame();
                        });
                        bCheckPause = true;
                        return false;
                    }
                    else
                        GameLog.Info("【HotUpdate】 ----------- wifi环境下，需要下载的资源大小 小于100MB，跳过弹窗提示，直接下载！");
                }
                else if (bUse4GDownload)
                {
                    GameLog.Info("【HotUpdate】 -----------由4g切换到wifi");
                    m_ErrorTime = 0;
                    bUse4GDownload = false;
                    bUseWifiDownload = true;
                }
            }
            else if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GameLog.Info($"【HotUpdate】 -----------断网了 CheckEnvNoNetWorkTime={CheckEnvNoNetWorkTime}，fErrorLastTime={fErrorLastTime}");
                CheckEnvNoNetWorkTime += Time.realtimeSinceStartup;
                if ((fErrorLastTime != 0 && fErrorLastTime >= 5) || CheckEnvNoNetWorkTime >= 5)
                {
                    // 无网络, 资源下载中断，请检查网络后继续下载
                    string msgTitle = ConfigLocalDefault.Get(GlobalLocalDefine.NO_NETWORK);
                    string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.NO_NETWORK_REACHABLE);
                    mResUpdater.ShowMsgBox(PauseState.NoNet, msgTitle, msgStr, () =>
                    {
                        bCheckPause = false;
                        //bWorking = false;
                        // AllLoadedBytes -= downloadSize;
                        GameLog.Info("【HotUpdate】 断网确认框恢复");
                    },
                    () =>
                    {
                        mResUpdater.QuitGame();
                    });
                    m_ErrorTime = 0;
                    bCheckPause = true;
                }
                return false;
            }
            bCheckPause = false;
            return true;
        }

        /// <summary>
        /// 开始下载需要更新的资源文件列表
        /// </summary>
        /// <param name="call">下载完成后的回调函数</param>
        /// <returns>协程迭代器</returns>
        IEnumerator StartDownloadNeedList(Action call)
        {
            GameLog.Info("【HotUpdate】 开始下载需要更新的文件！");
            bool isLoadError = false;

            try
            {
                while (ResUpdateHelper.ListUpdateRes.Count != 0)
                {
                    //Profiler.BeginSample("StartDonwloadNeedList one file");
                    while (bCheckPause)
                    {
                        GameLog.Info("【HotUpdate】 StartDonwloadNeedList Pause");
                        mResUpdater.mGrc.SetDownInfoText(0, AllLoadedBytes, (float)ResUpdateHelper.totalResFileSize);
                        yield return null;
                    }

                    ResFileInfo targetFileInfo = ResUpdateHelper.ListUpdateRes[0];
                    string downLoadKey = targetFileInfo.GetRealPath();
                    string downLoadPath = ResUpdateUtility.GetCdnFilePath(downLoadKey);
                    // downLoadKey = ResUpdateHelper.GetPlatformStr() + "/" + downLoadKey;
                    // 修正下载链接，确保url唯一性
                    downLoadPath = string.Concat(downLoadPath, "?v=", targetFileInfo.Md5);

                    #region www 下载更新文件过程！

                    //Profiler.BeginSample("start download file:" + downLoadKey);
                    GameLog.Info("【HotUpdate】 StartDownloadNeedList: 开始下载文件:" + downLoadKey + ", 大小:" +
                                 ((float)ResUpdateHelper.ListUpdateRes[0].Length / 1024 / 1024) + "M");
                    GameLog.Info("【HotUpdate】 StartDownloadNeedList: 下载文件链接:" + downLoadPath);
                    using (UnityWebRequest www = UnityWebRequest.Get(downLoadPath))
                    {
                        www.timeout = GameUtil.WebRequestTimeOutSecond;
                        DownloadFileHandler downloadFile = new DownloadFileHandler(downLoadKey);
                        www.downloadHandler = downloadFile;
                        downloadSize = 0;
                        UnityWebRequestAsyncOperation op = www.SendWebRequest();

                        while (!op.isDone)
                        {
                            if (!bCheckPause)
                            {
                                downloadSize = op.webRequest.downloadedBytes - downloadSize;
                                AllLoadedBytes += downloadSize;
                                downloadSize = op.webRequest.downloadedBytes;
                            }

                            yield return null;
                        }

                        if (!string.IsNullOrEmpty(op.webRequest.error))
                        {
                            string tempText = string.Format("www.error:更新文件{0}下载错误 = {1}", downLoadPath, op.webRequest.error);
                            GameLog.LogWarning("【HotUpdate】 " + tempText);
                            // i--; // 暂时先这么处理遇到下载错误的问题，i--后重新下载错误文件。后期需要加上一个下载计数，如果重复下载次数达到一定次数则终端下载流程！
                            isLoadError = UpdateDownLoadErrorCount(downLoadPath);
                            downloadFile.Clean();
                            if (isLoadError)
                            {
                                GameLog.LogError("【HotUpdate】 资源下载尝试5秒失败:");
                                GameLog.LogWarning("【HotUpdate】 " + m_DownLoadErrorCount + " , URL = " + downLoadPath);
                                bCheckPause = true;
                                m_ErrorTime = 0;
                                // 并提示用户网络可能存在问题
                                // 资源下载失败，请检查网络后再重新下载
                                string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.RES_DOWNLOAD_FAIL);
                                mResUpdater.ShowMsgBox(PauseState.FileDownError, "", msgStr, () =>
                                {
                                    m_DownLoadErrorCount = 0;
                                    //bWorking = false;
                                    bCheckPause = false;
                                    isLoadError = false;
                                });
                            }

                            AllLoadedBytes -= downloadSize;
                            continue;
                        }

                        if (op.isDone)
                        {
                            string localWritePath = ResUpdateHelper.ResCachePath + downLoadKey;
                            ResFileInfo downedInfo = ResUpdateHelper.ListUpdateRes[0];

                            // todo:校验下载文件md5值，确保下载无误
                            string fileMd5 = VerifierMd5Utility.GetFileMD5(localWritePath);
                            if (downedInfo.Md5 != fileMd5)
                            {
                                GameLog.LogError($"【HotUpdate】下载文件{downedInfo.Path} md5 = {downedInfo.Md5},与{localWritePath}的md5 = {fileMd5}不一致！downLoadPath = {downLoadPath}");
                                isLoadError = UpdateDownLoadErrorCount(downLoadPath);
                                downloadFile.Clean();
                                if (isLoadError)
                                {
                                    bCheckPause = true;
                                    m_ErrorTime = 0;
                                    // 并提示用户网络可能存在问题
                                    // 资源下载失败，请检查网络后再重新下载
                                    string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.RES_DOWNLOAD_FAIL);
                                    mResUpdater.ShowMsgBox(PauseState.FileDownError, "", msgStr, () =>
                                    {
                                        m_DownLoadErrorCount = 0;
                                        //bWorking = false;
                                        bCheckPause = false;
                                    });
                                }
                                AllLoadedBytes -= downloadSize;
                                continue;
                            }

                            sw.WriteLine(downedInfo.Md5);
                            sw.Flush();

                            // 从待下载列表删除
                            ResUpdateHelper.ListUpdateRes.Remove(downedInfo);

                            GameLog.Info("【HotUpdate】 资源下载完毕：" + downLoadPath);
                            m_DownLoadErrorCount = 0;
                        }
                    }
                    #endregion
                }
            }
            finally
            {
                if (null != sw)
                {
                    sw.Close();
                    sw.Dispose();
                }
            }

            // 下载过程没有错误则，完成下载!
            if (!isLoadError)
            {
                mResUpdater.mGrc.SetProgress(1.0f);
                mResUpdater.mGrc.SetDownInfoText(KB_S, (float)ResUpdateHelper.totalResFileSize,
                        (float)ResUpdateHelper.totalResFileSize);

                GameLog.Info("【HotUpdate】 所有更新资源下载完毕！");
                SDKManager.Inst.appsflyer_CustomEvent(SDKPlatformHelper.AFDownLoadEvent.af_hotupdate_succeed);
                SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ResourceUpdateAllComplete);

                call?.Invoke();
            }
            else
            {
                GameLog.LogError("【HotUpdate】 更新资源下载异常！");
                downloadState = DownloadState.emError;
            }
        }

        /// <summary>
        /// 更新下载错误计数
        /// </summary>
        /// <param name="path">下载路径</param>
        /// <returns>如果错误持续时间超过5秒则返回true，否则返回false</returns>
        private bool UpdateDownLoadErrorCount(string path)
        {
            if (m_ErrorTime == 0)
            {
                m_ErrorTime = Time.realtimeSinceStartup;
                GameLog.LogWarning("【HotUpdate】 第一次出现下载错误:mErrorTime is 0," + m_ErrorTime);
            }

            fErrorLastTime = Time.realtimeSinceStartup - m_ErrorTime;

            m_DownLoadErrorCount++;
            GameLog.LogWarning("【HotUpdate】 当前下载出错，可能弱网络，当前网络下载错误计数：" + m_DownLoadErrorCount + " , URL = " + path +
                               ", fErrorLastTime:" + fErrorLastTime);
            //bWorking = false;

            if (fErrorLastTime >= 5)
            {
                GameLog.LogError("【HotUpdate】 当前下载出错5秒了！！！！！");
                // 停止所有下载操作
                SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ResourceUpdateFailure);
                SDKManager.Inst.appsflyer_CustomEvent(SDKPlatformHelper.AFDownLoadEvent.af_hotupdate_fail);
                return true;
            }
            return false;
        }
    }

    /// <summary>
    /// 下载文件处理器类，负责处理文件的下载和写入操作
    /// 继承自Unity的DownloadHandlerScript，用于自定义下载行为
    /// </summary>
    public class DownloadFileHandler : DownloadHandlerScript
    {
        /// <summary>
        /// 下载文件的保存路径
        /// </summary>
        /// </summary>
        public string szPath;
        
        /// <summary>
        /// 文件写入流
        /// </summary>
        FileStream fs;
        
        /// <summary>
        /// 下载是否完成
        /// </summary>
        public bool IsDone { get; set; }

        /// <summary>
        /// 当前已下载的字节长度
        /// </summary>
        public float NowDownLength = 0;

        /// <summary>
        /// 构造函数，初始化下载文件处理器
        /// </summary>
        /// <param name="szFileName">要下载的文件名</param>
        public DownloadFileHandler(string szFileName) : base(new byte[1024 * 200]) //限制下载的长度
        {
            szPath = ResUpdateHelper.ResCachePath + szFileName;
            // 创建目录
            ResUpdateHelper.CheckLocalPath(szPath);
            if (File.Exists(szPath))
                File.Delete(szPath);

            fs = new FileStream(szPath, FileMode.Append, FileAccess.Write);
        }

        /// <summary>
        /// 析构函数，确保资源被正确释放
        /// </summary>
        ~DownloadFileHandler()
        {
            Clean();
        }

        /// <summary>
        /// 重写基类的接收数据方法，处理下载的数据块
        /// </summary>
        /// <param name="data">下载的数据（包含当前和之前下载的数据）</param>
        /// <param name="dataLength">当前下载的数据长度</param>
        /// <returns>如果数据处理成功返回true，否则返回false</returns>
        protected override bool ReceiveData(byte[] data, int dataLength)
        {
            //Profiler.BeginSample("ReceiveData");
            if (IsDone) 
                return false;

            //GameLog.LogError("HotUpdate is downing:" + dataLength);
            bool bOk = true;
            try
            {
                WriteFile(data, dataLength);
            }
            catch (System.Exception ex)
            {
                bOk = false;
                GameLog.LogError("【HotUpdate】 【资源下载】下载文件写入错误:szPath:" + ex.Message);
                fs.Close();
            }

            NowDownLength += dataLength;

            // Profiler.EndSample();

            return bOk;
        }

        /// <summary>
        /// 重写基类的完成内容方法，在下载完成时调用
        /// </summary>
        protected override void CompleteContent()
        {
            //GameLog.LogError(szPath + " is:" + NowDownLength);
            IsDone = true;
            Clean();
        }

        /// <summary>
        /// 将下载的数据写入文件
        /// </summary>
        /// <param name="dates">要写入的数据</param>
        /// <param name="length">数据长度</param>
        private void WriteFile(byte[] dates, int length)
        {
            long ength = fs.Length;

            //fs.Seek(ength, SeekOrigin.Current);
            fs.Write(dates, 0, length);
            /*fs.Flush();*/

            //GameLog.LogError("HotUpdate now leng:" + fs.Length + ", datas leng:" + dates.Length + ", leng:" + length);
        }

        /// <summary>
        /// 清理资源，关闭文件流
        /// </summary>
        public void Clean()
        {
            if (fs != null)
            {
                fs.Flush();
                fs.Close();
                fs.Dispose();
                fs = null;
            }
        }
    }
}