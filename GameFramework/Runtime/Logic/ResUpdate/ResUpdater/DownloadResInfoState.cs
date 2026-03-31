// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadResInfoState.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: DownloadResInfoState 下载资源列表信息文件。
// ========================================================================

using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameFramework.Core;
using GameFramework.SDK;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Logic
{
    /// <summary>
    /// 资源信息（资源列表:res_info.txt）下载状态类，负责从服务器下载资源信息文件（资源列表）
    /// </summary>
    /// <remarks>
    /// 该类主要功能包括：
    /// - 从服务器下载资源信息文件(res_info.txt)（资源列表）
    /// - 保存资源信息文件到本地缓存
    /// - 处理下载过程中的网络错误
    /// - 完成下载后切换到检查资源信息状态
    /// </remarks>
    public class DownloadResInfoState : IResUpdateState
    {
        /// <summary>
        /// 服务器资源信息文件URL。
        /// </summary>
        private string m_ServerResInfoURL;
        
        /// <summary>
        /// 本地资源信息文件路径。
        /// </summary>
        private readonly string m_ServerResInfoCachePath = ResUpdateHelper.ResCachePath + GameResUpdater.ServerResInfoRealPath;
        
        /// <summary>
        /// 当前执行的协程引用
        /// </summary>
        private Coroutine m_Coroutine;
        
        /// <summary>
        /// 初始化资源信息下载状态
        /// </summary>
        /// <param name="context">资源更新器上下文</param>
        public DownloadResInfoState(GameResUpdater context) : base(context)
        {
            emState = UpdateState.DownloadResInfo;
        }

        /// <summary>
        /// 处理资源信息下载状态逻辑
        /// </summary>
        /// <remarks>
        /// 检查网络环境，启动资源信息文件下载协程
        /// </remarks>
        public override void Handle()
        {
            if (bWorking) 
                return;
            bWorking = true;
            // 检测网络环境
            if (!CheckNetEnvOK()) 
                return;
            // 开始下载资源列表
            mResUpdater.mGrc.SetProgressText(ConfigLocalDefault.Get(GlobalLocalDefine.RES_INFO_LIST));
            if (m_Coroutine != null)
                mResUpdater.mGrc.StopCoroutine(m_Coroutine);
            m_Coroutine = mResUpdater.mGrc.StartCoroutine(DownloadResInfoFile());
        }

        /// <summary>
        /// 下载资源信息文件的协程
        /// </summary>
        /// <returns>协程迭代器</returns>
        /// <remarks>
        /// 该方法处理以下流程：
        /// 1. 构建资源信息文件的完整URL
        /// 2. 发起网络请求下载文件
        /// 3. 处理下载过程中的错误
        /// 4. 将下载的文件保存到本地
        /// 5. 完成后切换到检查资源信息状态
        /// </remarks>
        IEnumerator DownloadResInfoFile()
        {
            // res_info地址，例如：https://cdn/res_info.txt?v=1.0.11.1
            m_ServerResInfoURL = ResUpdateUtility.GetCdnFilePath($"{GameResUpdater.ServerResInfoRealPath}?v={GameResUpdater.ServerVer}");
            GameLog.Info("【HotUpdate】 连接资源服务器" + m_ServerResInfoURL + "开始下载res_info.txt！");
            using (UnityWebRequest request = UnityWebRequest.Get(m_ServerResInfoURL))
            {
                request.timeout = GameUtil.WebRequestTimeOutSecond;
                yield return request.SendWebRequest();
                while (!request.isDone)
                {
                    yield return null;
                }
                if (request.isNetworkError || request.isHttpError || !string.IsNullOrEmpty(request.error))
                {
                    GameLog.LogError("【HotUpdate】 连接Web资源服务器" + m_ServerResInfoURL + "出错 : " + request.error);
                    // 连接资源服务器失败
                    string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.RES_CONNECT_FAIL);
                    mResUpdater.ShowMsgBox(PauseState.CannotConnect, "", msgStr, () =>
                    {
                        bWorking = false;
                    });
                }
                else
                {
                    GameLog.Info("【HotUpdate】 cdn服务器res_info文件下载完毕,准备读取！");
                    ResUpdateHelper.CheckLocalPath(m_ServerResInfoCachePath);
                    FileStream file = null;
                    try
                    {
                        if (File.Exists(m_ServerResInfoCachePath))
                        {
                            File.Delete(m_ServerResInfoCachePath);
                        }
                        file = new FileStream(m_ServerResInfoCachePath, FileMode.Create);
                        file.Write(request.downloadHandler.data, 0, request.downloadHandler.data.Length);
                    }
                    finally
                    {
                        if (file != null)
                        {
                            file.Close();
                            file.Dispose();
                        }
                    }
                    mResUpdater.SetState(UpdateState.CheckResInfo);
                    SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListUpdateSuccess);
                }
            }
        }
    }
}
