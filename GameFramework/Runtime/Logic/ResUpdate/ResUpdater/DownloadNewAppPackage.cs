// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadNewAppPackage.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: DownloadNewAppPackage 下载新的app包。
// ========================================================================

using System;
using System.Collections;
using System.IO;
using System.Text;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Logic
{
    /// <summary>
    /// 负责下载和安装新版本应用包的状态类
    /// </summary>
    /// <remarks>
    /// 该类处理以下功能：
    /// - 下载新版本的APK文件
    /// - 监控下载进度
    /// - 处理网络状态变化
    /// - 检查磁盘空间
    /// - 安装下载完成的APK
    /// </remarks>
    public sealed class DownloadNewAppPackage : IResUpdateState
    {
        /// <summary>
        /// 下载文件夹名称
        /// </summary>
        public static readonly string DownloadFolderName = "DownloadApp";
        
        /// <summary>
        /// 下载文件夹完整路径
        /// </summary>
        public static readonly string DownloadFolder = Path.Combine(Application.persistentDataPath, DownloadFolderName);

        /// <summary>
        /// 当前网络连接类型
        /// </summary>
        private NetworkReachability NetReachability;
        
        /// <summary>
        /// 网络类型描述
        /// </summary>
        private string netWorkType = string.Empty; // 初始化为空字符串避免空指针

        /// <summary>
        /// 当前执行的协程引用
        /// </summary>
        private Coroutine m_Coroutine;
        
        /// <summary>
        /// 初始化下载新应用包状态
        /// </summary>
        /// <param name="context">资源更新器</param>
        public DownloadNewAppPackage(GameResUpdater context) : base(context)
        {
            emState = UpdateState.DownloadNewAppPackage;
        }

        /// <summary>
        /// 更新网络状态信息
        /// </summary>
        /// <remarks>
        /// 检测当前网络连接类型并更新相关状态变量
        /// </remarks>
        private void UpdateNetState()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                netWorkType = "Unavailable";//"不可用";
                NetReachability = NetworkReachability.NotReachable;
            }
            else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
            {
                netWorkType = "Mobile network";//""移动网络";
                NetReachability = NetworkReachability.ReachableViaCarrierDataNetwork;
            }
            else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
            {
                netWorkType = "WIFI";
                NetReachability = NetworkReachability.ReachableViaLocalAreaNetwork;
            }
            //艺人行程下载中…
                mResUpdater.mGrc.SetProgressText($"Loop Knight Continent is loading...");
        }

        /// <summary>
        /// 处理下载新应用包的状态逻辑
        /// </summary>
        /// <remarks>
        /// 根据平台类型启动相应的下载流程
        /// </remarks>
        public override void Handle()
        {
            if (bWorking) return;
            bWorking = true;

            if (Application.platform == RuntimePlatform.Android || Application.isEditor)
            {
                if (string.IsNullOrEmpty(GameResUpdater.AppDownloadURL))
                {
                    GameLog.LogError("HotUpdate AppDownloadURL 为空，无法下载更新包");
                    bWorking = false;
                    return;
                }
                
                GameLog.Info("HotUpdate 当前服务器的app下载地址：" + GameResUpdater.AppDownloadURL);
                //GameResUpdater.AppDownloadURL = "https://www.login166.com/game/NewApp_DF23SA.apk";// 使用测试地址；
                //GameLog.Info("HotUpdate 修改后服务器的app下载地址：" + GameResUpdater.AppDownloadURL);
                if (m_Coroutine != null) { mResUpdater.mGrc.StopCoroutine(m_Coroutine); m_Coroutine = null; } // 清除之前可能创建的coroutine
                m_Coroutine = mResUpdater.mGrc.StartCoroutine(StartDownloadNewApk(GameResUpdater.AppDownloadURL));
            }
        }

        /// <summary>
        /// 开始下载新版本APK的协程
        /// </summary>
        /// <param name="downloadURL">APK下载地址</param>
        /// <returns>协程迭代器</returns>
        /// <remarks>
        /// 该方法处理以下流程：
        /// 1. 验证下载URL有效性
        /// 2. 检查本地是否已存在APK文件
        /// 3. 检查网络状态和磁盘空间
        /// 4. 下载APK文件并显示进度
        /// 5. 验证下载文件的完整性
        /// 6. 安装APK文件
        /// </remarks>
        private IEnumerator StartDownloadNewApk(string downloadURL)
        {
            if (!GameUtil.IsURL(downloadURL))
            {
                bool isConfirm = false;
                GameLog.Info(downloadURL);
                //更新包下载地址配置异常，请运维同学检查GM后台配置！
                mResUpdater.ShowMsgBox(PauseState.NoNet, "", "The configuration of the update package download address is abnormal. Please ask the operation and maintenance personnel to check the GM background configuration!",
                  doConfirm: () => { mResUpdater.QuitGame(); });
                while (!isConfirm) yield return null;
            }
            string fileName = Path.GetFileNameWithoutExtension(downloadURL);
            // 检查磁盘剩余空间是否足够：
            string[] spliteList = Path.GetFileNameWithoutExtension(downloadURL).Split('_');
            long.TryParse(spliteList[1], out long needDownloadAppMB);

            Directory.CreateDirectory(DownloadFolder);
            string TempFilePath = Path.Combine(Application.persistentDataPath, $"{DownloadFolderName}/{fileName}.temp");
            string ApkCompleteFilePath = Path.Combine(Application.persistentDataPath, $"{DownloadFolderName}/{fileName}.apk");
            //删除所有非当前版本的temp文件
            var tempFileList = Directory.GetFiles(DownloadFolder, "*.temp");
            for (int i = 0; i < tempFileList.Length; i++) if (tempFileList[i] != TempFilePath) File.Delete(tempFileList[i]);

            GameLog.Info("HotUpdate 开始判断本地apk是否存在" + ApkCompleteFilePath);
            if (File.Exists(ApkCompleteFilePath))
            {
                yield return LoopInstallApk(ApkCompleteFilePath);// 循环弹窗提示，安装apk，直到成功安装为止
                yield break;// 一定要退出。
            }
            else
            {
                GameLog.Info("HotUpdate 本地apk不存在");
                float KB_S = 0.0f;
                UnityWebRequest request = null;
                NetworkReachability originalNet = Application.internetReachability;
                float RetryTimeMax = 5;
                float RetryTime = RetryTimeMax;//5秒内反复尝试，耗尽时间后弹窗提示！
                
                /// <summary>
                /// 接收下载数据的回调方法
                /// </summary>
                /// <param name="a">已下载的字节数</param>
                /// <param name="b">总字节数</param>
                void OnReceveData(ulong a, ulong b)
                {
                    RetryTime = RetryTimeMax;
                    mResUpdater.mGrc.SetProgress((float)((float)a / (float)b));
                    mResUpdater.mGrc.SetDownInfoText(KB_S, a, b);// 更新子进度条的进度；
                    if (Application.internetReachability != NetReachability) UpdateNetState();// 更新网络状态文本
                }
                int MaxWaitTimeF = 90;
                int waitTimeF = MaxWaitTimeF;
            setep0_Retry:
                // retry的时候，需要重新初始化这些字段。
                KB_S = 0.0f;
                request?.Dispose();
                request = null;
                waitTimeF = MaxWaitTimeF;
                UpdateNetState();
            step1_CheckNetWork:
                // 检查网路状态
                GameLog.Info("HotUpdate 开始：检查网路状态");
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    waitTimeF--;
                    GameLog.Info(waitTimeF);
                    if (waitTimeF > 0)
                    {
                        yield return null;
                        goto step1_CheckNetWork;
                    }
                    bool isConfirm = false;
                    //当前网络不可用，请检查是否连接了可用的WiFi或者移动网络! [2]
                    mResUpdater.ShowMsgBox(PauseState.NoNet, "", "The current network is not available, please check if you are connected to a valid WiFi or mobile network! [2]",
                      doConfirm: () => { isConfirm = true; },
                      doCancel: () => { mResUpdater.QuitGame(); });
                    while (!isConfirm) yield return null;
                    goto setep0_Retry;
                }
                waitTimeF = MaxWaitTimeF;
                // 确保可以使用移动流量下载！
                GameLog.Info("HotUpdate 是否可以使用移动流量下载: " + CheckServerState.IsUseMobileNet);
                if (!CheckServerState.IsUseMobileNet && Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
                {
                    bool isConfirm = false;
                    //当前网络为 '移动网络'，是否继续下载？
                    mResUpdater.ShowMsgBox(PauseState.NoNet, "", "The current network is 'mobile network', do you want to continue downloading?",
                      doConfirm: () => { isConfirm = true; CheckServerState.IsUseMobileNet = true; },
                      doCancel: () => { mResUpdater.QuitGame(); });
                    while (!isConfirm) yield return null;
                    goto setep0_Retry;
                }
                // 检查磁盘剩余空间是否足够：
                GameLog.Info("HotUpdate 开始：检查磁盘剩余空间是否足够：");
                long needDownloadBytes = needDownloadAppMB * 1024 * 1024;
                if (!ResUpdateHelper.CheckDiskSizeEnough(needDownloadBytes + needDownloadBytes / 2, out long leftDiskSize)) //磁盘剩余空间要大于包体大小 
                {
                    bool isConfirm = false;
                    var needSize = GameUtil.FormatSize((ulong)leftDiskSize);
                    GameLog.Info($"apk文件下载前，检查磁盘空间，容量不够，还需要至少{needSize})");
                    //磁盘空间不足,请清理空间后重试.(还需要至少{needSize})
                    mResUpdater.ShowMsgBox(PauseState.DiskWriteError, "", $"Insufficient disk space, please clean up some space and try again. (at least {needSize} more space is required)",
                        doConfirm: () => { isConfirm = true; },
                        doCancel: () => { mResUpdater.QuitGame(); });
                    while (!isConfirm) yield return null;
                    goto setep0_Retry;
                }
                GameLog.Info($" 开始下载最新的APK文件 : {downloadURL} 到本地：{TempFilePath}");

                mResUpdater.mGrc.ShowProgressBar(true, true);
                UpdateNetState();//刷新网络状态。

                using (request = new UnityWebRequest(downloadURL, UnityWebRequest.kHttpVerbGET))
                {
                    HTTPDownloadHandler downloadHandler = null;
                    downloadHandler = new HTTPDownloadHandler(request, TempFilePath, ApkCompleteFilePath, OnReceveData);
                    request.downloadHandler = downloadHandler;
                    request.timeout = GameUtil.WebRequestTimeOutSecond;
                    //GameMainController.Inst.OnApplicationQuitList += Dispose; //  必须添加这个回调，否则编辑器下，关闭调试后，后台还在下载。
                    GameLog.Info("HotUpdate DownNewAPK request send开始");
                    yield return request.SendWebRequest();
                    while (!request.isDone)
                    {
                        yield return null;
                    }
                    // GameMainController.Inst.OnApplicationQuitList -= Dispose;
                    GameLog.Info("HotUpdate DownNewAPK request send结束");
                    downloadHandler.CloseFileStream();// 确保文件句柄被正确释放掉。
                    if (!string.IsNullOrEmpty(request.error))
                    {
                        GameLog.LogError($"apk更新包下载时遇到网络问题 : [responseCode={request.responseCode}]  {request.error}");
                        if (request.error.Contains("Unable to write data")) //Unable to write data （文件写入失败，可能是磁盘满了）206错误码还被用于Unable to read data
                        {
                            bool isConfirm = false;
                            GameLog.Info($"apk文件下载时，写入失败！[{request.responseCode}]  {request.error}");
                            //更新包下载异常，请检查磁盘空间是否足够
                            mResUpdater.ShowMsgBox(PauseState.DiskWriteError, "", "Update package download exception, please check if there is enough disk space.",
                                doConfirm: () => { isConfirm = true; },
                                doCancel: () => { mResUpdater.QuitGame(); });
                            while (!isConfirm) yield return null;
                            RetryTime = RetryTimeMax;
                            goto setep0_Retry;
                        }
                        else
                        {
                            if (RetryTime > 0)
                            {
                                RetryTime -= Time.unscaledDeltaTime;
                                GameLog.Info($"尝试重新下载, 剩余时间：{RetryTime}");
                                goto setep0_Retry;
                            }
                            bool isConfirm = false;
                            //更新包下载失败，请检查网络后继续！
                            mResUpdater.ShowMsgBox(PauseState.NoNet, "", "Update package download failed, please check the network and continue!",
                              doConfirm: () => { isConfirm = true; },
                              doCancel: () => { mResUpdater.QuitGame(); });
                            while (!isConfirm) yield return null;
                            //yield return waitTime; // 改成Ping操作？
                            RetryTime = RetryTimeMax;
                            goto setep0_Retry;
                        }
                    }
                    else
                    {
                        GameLog.Info("HotUpdate  下载完毕：" + downloadURL);
                        mResUpdater.mGrc.SetProgress(1);
                        mResUpdater.mGrc.ShowProgressBar(false);
                        UpdateNetState();// 刷新一次网络状态
                        //城市环境建设中（不消耗流量），请稍后…
                        mResUpdater.mGrc.SetProgressText($"Dragon Knight Continent is ready, would you like to upgrade and rebuild?");
                        yield return null;//先等待一帧，确保文件句柄都释放干净，另外更新下UI提示文本内容
                        // 校验apk包是否合法，CRC32是否正确。必须在刚下载完的时候进行校验，后续会回写渠道包，影响位置未知，可能会校验失败！
                        GameLog.Info("HotUpdate 对下载下来的apk进行crc32校验！");
                        string nameCrc32 = spliteList[2];
                        string apkCrc32 = string.Empty;
                        if (!File.Exists(ApkCompleteFilePath))
                        {
                            GameLog.LogError("HotUpdate 下载完毕后apk异常，无法找到，重新走下载流程！");
                            mResUpdater.SetState(UpdateState.CheckServerState);//文件异常，或者丢失，重新走更新流程。
                            goto setp_break;
                        }
                        using (var sb = new StreamReader(ApkCompleteFilePath, Encoding.ASCII))
                        {
                            char[] charList = new char[2048];
                            var readLen = sb.Read(charList, 0, charList.Length);
                            GameLog.Info(readLen);
                            byte[] bytes = Encoding.ASCII.GetBytes(charList);
                            apkCrc32 = GameUtil.GetCRC32(bytes);
                        }
                        GameLog.Info($"Crc32校验结果：nameCrc32 = {nameCrc32}, apkCrc32 = {apkCrc32}");
                        if (apkCrc32 != nameCrc32)
                        {
                            File.Delete(ApkCompleteFilePath);
                            //APK包校验失败，请重启游戏！
                            mResUpdater.ShowMsgBox(PauseState.APKError, "", "APK package verification failed, please restart the game!", () => { mResUpdater.QuitGame(); }, () => { mResUpdater.QuitGame(); });
                            goto setp_break;
                        }
                        GameLog.Info("HotUpdate 开始回写渠道号！并执行安装操作！");
                        yield return LoopInstallApk(ApkCompleteFilePath);// 循环弹窗提示，安装apk，直到成功安装为止
                    }
                setp_break:
                    yield break;
                }
            }
        }

        /// <summary>
        /// 循环弹窗提示，安装APK，直到成功安装为止
        /// </summary>
        /// <param name="ApkCompleteFilePath">APK文件完整路径</param>
        /// <returns>协程迭代器</returns>
        /// <remarks>
        /// 该方法处理以下流程：
        /// 1. 验证APK文件存在
        /// 2. 显示安装确认对话框
        /// 3. 处理用户响应（安装或取消）
        /// 4. 处理安装错误情况
        /// </remarks>
        private IEnumerator LoopInstallApk(string ApkCompleteFilePath)
        {
            if (string.IsNullOrEmpty(ApkCompleteFilePath))
            {
                GameLog.LogError("HotUpdate APK文件路径为空");
                bWorking = false;
                yield break;
            }
            
            if (!File.Exists(ApkCompleteFilePath))
            {
                GameLog.LogError($"APK文件不存在: {ApkCompleteFilePath}");
                bWorking = false;
                yield break;
            }
            mResUpdater.mGrc.SetProgressText("");// 清空提示文本内容
            bool isMsgBoxOver = false;
            bool hasInstallError = false;
        Step0_Install:
            isMsgBoxOver = false;// step会循环执行，这里必须重置。
            hasInstallError = false;
            GameLog.Info("HotUpdate ApkCompleteFilePath = " + ApkCompleteFilePath);
            GameLog.Info("HotUpdate File.Exists(ApkCompleteFilePath) == " + File.Exists(ApkCompleteFilePath));
            // 判断channelID是否正确, 强制写入当前包的ChannelID
            var channelID = 8100001;//SDKPlatformHelper.GetLoginChannel();
            GameLog.Info("HotUpdate 当前包的渠道号channelID = " + channelID);
            // GameLog.Info("HotUpdate 当前下载下来的apk的渠道包是：" + SDKPlatformHelper.ReadChannel(ApkCompleteFilePath));
            GameLog.Info("HotUpdate 开始调用 SDKPlatformHelper.UpdateChannelInfo() 写入渠道号！");
            // SDKPlatformHelper.UpdateChannelInfo(ApkCompleteFilePath, channelID);
            yield return null;// 第一次写入后 等1帧
            // SDKPlatformHelper.UpdateChannelInfo(ApkCompleteFilePath, channelID);
            yield return null;// 第二次写入后 等1帧
            // var apkchannelID = SDKPlatformHelper.ReadChannel(ApkCompleteFilePath);
            // GameLog.Info("HotUpdate 写入操作结束，目标apk现在的渠道号是：" + apkchannelID);
            // if (apkchannelID != channelID)
            // {
            //     Debug.LogError($"channelID写入失败：当前包chennelID={channelID},下载的apk中的channelID={apkchannelID}");
            //     //File.Delete(ApkCompleteFilePath);
            //     ////if (coroutine != null) { mResUpdater.mGrc.StopCoroutine(coroutine); coroutine = null; } // 清除之前可能创建的coroutine
            //     //mResUpdater.SetState(UpdateState.CheckServerState);//重新走更新流程。冲走更新流程会有状态同步问题，暂时先弹窗并退出游戏！
            //     ////GameResUpdateControler.Inst.ShowMsgBox(PauseState.APKError, false, "更新包校验失败，请重启客户端！", "确定",
            //     ////    doConfirm: () => { mResUpdater.SetState(UpdateState.CheckServerState); }, null);//apk已经下载完毕，直接安装，不需要弹窗提示了
            //     //yield break;
            // }

            // SDKPlatformHelper.PostStepEvent("Login", (int)SDKPlatformHelper.APM_LOGIN_STEP.APKChannelIDResetSuccess, 0, 0, SDKPlatformHelper.APM_LOGIN_STEP.APKChannelIDResetSuccess.ToString(), SDKPlatformHelper.APM_LOGIN_STEP.APKChannelIDResetSuccess.ToString(), false, false);
            GameLog.Info("HotUpdate 弹窗：更新包已下载完毕，是否安装：  花语市准备完毕，是否升级改建");
            // InstallApk安装无论成功失败都是返回0，这里直接按照安装失败处理("继续弹窗，让玩家确认是否安装apk");
            //花语市准备完毕，是否升级改建！
            mResUpdater.ShowMsgBox(PauseState.HasNewBigVer, "", "Dragon Knight Continent is ready, would you like to upgrade and rebuild?",
             doConfirm: () =>
             {
                 GameLog.Info("HotUpdate 用户确认安装本地强更包！");
                 // var ret = SDKPlatformHelper.InstallApk(ApkCompleteFilePath);
                 // GameLog.Info("HotUpdate apk安装返回结果：" + ret);
                 // if (ret != 0)
                 //     hasInstallError = true;
                 // else
                 //     SDKPlatformHelper.PostStepEvent("Login", (int)SDKPlatformHelper.APM_LOGIN_STEP.LaunchAPKInstallerSuccess, 0, 0, SDKPlatformHelper.APM_LOGIN_STEP.LaunchAPKInstallerSuccess.ToString(), SDKPlatformHelper.APM_LOGIN_STEP.LaunchAPKInstallerSuccess.ToString(), false, false);
                 isMsgBoxOver = true;
             },
            doCancel: () =>
            {
                GameLog.Info("HotUpdate 用户取消安装本地强更包,退出游戏！");
                isMsgBoxOver = true;
                mResUpdater.QuitGame();
            });
            while (!isMsgBoxOver) yield return null; // 等待MsgBox交互完毕（确认，或者取消）
            if (hasInstallError)
            {
                GameLog.Info("HotUpdate apk安装异常，删除掉apk，重新走下载流程！");
                File.Delete(ApkCompleteFilePath);// 先删除apk文件文件
                mResUpdater.SetState(UpdateState.CheckServerState);//重新走更新流程。冲走更新流程会有状态同步问题，暂时先弹窗并退出游戏！
                yield break;
            }
            goto Step0_Install; // 如果安装成功就不会走到这里，而是重启app了，能走到这里就证明app没有安装成功，直接返回step0，重新走安装流程。
        }

    }
}
