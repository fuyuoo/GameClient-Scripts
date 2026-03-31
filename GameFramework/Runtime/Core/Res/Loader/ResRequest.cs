// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
//
// Filename:    ResAbsRequest.cs
// Time:        2022-04-21 16:34:00
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ResAbsRequest 加载assetBundle类 兼容的微信小游戏加载机制
// ========================================================================

using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.IO;
using System.Collections.Generic;

namespace GameFramework.Core
{
    public class ResRequest : CustomYieldInstruction
    {
        private AssetBundle m_AssetBundle;
        private bool m_IsDone;
        private readonly ResLoadType m_LoadType;
        private readonly string m_Path;
        private readonly string m_BundleName;
        private float m_Progress;
        private int m_RecordLoadRefCount = 0;

        public AssetBundle assetBundle => m_AssetBundle;
        public override bool keepWaiting => !m_IsDone;
        public string BundleName => m_BundleName;
        public float progress => m_Progress;
        public bool isDone => m_IsDone;
        public ResLoadType LoadType => m_LoadType;

        public int RecordLoadRefCount
        {
            get => m_RecordLoadRefCount;
            set => m_RecordLoadRefCount = value;
        }

        // 常量配置
        private const int MaxRetryAttempts = 3;
        private const float RetryDelay = 0.5f;
        private const float NetworkCheckInterval = 0.1f; // 更频繁的网络检查
        private const int TimeOutTime = 2;

        // 静态失败处理队列
        private static readonly Queue<ResRequest> s_FailedRequests = new Queue<ResRequest>();
        private static bool s_IsHandlingFailure = false;

        public ResRequest(string path, string bundleName, ResLoadType loadType)
        {
            m_Path = path;
            m_BundleName = bundleName;
            m_LoadType = loadType;
            m_IsDone = false;
            m_Progress = 0f;
            m_RecordLoadRefCount = 1;
        }

        /// <summary>
        /// 协程开始，进行网络加载
        /// </summary>
        /// <returns></returns>
        public IEnumerator StartLoading()
        {
            int retryCount = 0;
            bool loadSuccess = false;

            while (retryCount < MaxRetryAttempts && !loadSuccess)
            {
                if (m_LoadType == ResLoadType.LoadFromFile)
                {
                    yield return LoadFromFile();
                    loadSuccess = m_AssetBundle != null;
                }
                else
                {
                    // 改进的网络检查逻辑，计入重试次数
                    float networkWaitTime = 0;
                    while (Application.internetReachability == NetworkReachability.NotReachable)
                    {
                        Debug.LogWarning("[Res] No internet connection, waiting for network to be restored...");
                        yield return new WaitForSeconds(NetworkCheckInterval);
                        networkWaitTime += NetworkCheckInterval;

                        // 网络等待时间超过重试间隔，计入重试次数
                        if (networkWaitTime >= RetryDelay)
                        {
                            retryCount++;
                            networkWaitTime = 0;
                            Debug.LogWarning($"[Res] Network retry count: {retryCount}/{MaxRetryAttempts}");

                            if (retryCount >= MaxRetryAttempts)
                            {
                                yield return HandleFinalFailure();
                                yield break;
                            }
                        }
                    }

                    // 执行网络请求
                    using (UnityWebRequest request = CreateWebRequest())
                    {
                        request.timeout = TimeOutTime;
                        UnityWebRequestAsyncOperation operation = request.SendWebRequest();

                        while (!operation.isDone)
                        {
                            m_Progress = operation.progress;
                            yield return null;
                        }

                        if (request.result == UnityWebRequest.Result.Success)
                        {
                            m_AssetBundle = DownloadHandlerAssetBundle.GetContent(request);
                            loadSuccess = true;
                        }
                        else
                        {
                            Debug.LogError($"[Res] Error downloading AssetBundle (attempt {retryCount + 1}): {request.error}");
                        }
                    }
                }

                if (!loadSuccess)
                {
                    retryCount++;
                    if (retryCount < MaxRetryAttempts)
                    {
                        Debug.LogWarning($"[Res] Retrying loading AssetBundle... Attempt {retryCount}/{MaxRetryAttempts}");
                        yield return new WaitForSeconds(RetryDelay);
                    }
                    else
                    {
                        yield return HandleFinalFailure();
                    }
                }
            }

            FinalizeLoading(loadSuccess);
        }

        private UnityWebRequest CreateWebRequest()
        {
            return UnityWebRequestAssetBundle.GetAssetBundle(m_Path);
        }

        /// <summary>
        /// 异步加载AB资源
        /// </summary>
        /// <returns></returns>
        private IEnumerator LoadFromFile()
        {
            var request = Context.IsEncrypted 
                    ? AssetBundle.LoadFromFileAsync(m_Path, 0, ResConst.BundleStreamOffset) : AssetBundle.LoadFromFileAsync(m_Path);
            while (!request.isDone)
            {
                m_Progress = request.progress;
                yield return null;
            }

            m_AssetBundle = request.assetBundle;
            if (m_AssetBundle == null)
            {
                Debug.LogError($"[Res] Failed to load AssetBundle from file: {m_Path}");
            }
        }

        /// <summary>
        /// 协程处理失败的网络下载请求
        /// </summary>
        /// <returns></returns>
        private IEnumerator HandleFinalFailure()
        {
            if (ResManager.IsRetry)
            {
                lock (s_FailedRequests)
                {
                    s_FailedRequests.Enqueue(this);
                }

                if (!s_IsHandlingFailure)
                {
                    CoroutineComponent.Inst.StartCoroutine(HandleFailedRequestsCoroutine());
                }

                while (!m_IsDone)
                {
                    yield return null;
                }
            }
            else
            {
                m_IsDone = true;
            }
        }

        /// <summary>
        /// 协程处理失败的网络下载请求
        /// </summary>
        /// <returns></returns>
        private static IEnumerator HandleFailedRequestsCoroutine()
        {
            s_IsHandlingFailure = true;

            lock (s_FailedRequests)
            {
                while (s_FailedRequests.Count > 0)
                {
                    ResRequest request = null;
                    lock (s_FailedRequests)
                    {
                        if (s_FailedRequests.Count > 0)
                        {
                            request = s_FailedRequests.Dequeue();
                        }
                    }

                    if (request == null) continue;

                    bool isWaiting = true;
                    bool userChoice = false;

                    ResManager.OnLoadFailure?.Invoke(1, (result) =>
                    {
                        isWaiting = false;
                        userChoice = result;
                    });

                    while (isWaiting)
                    {
                        yield return null;
                    }

                    if (userChoice)
                    {
                        CoroutineComponent.Inst.StartCoroutine(request.StartLoading());
                    }
                    else
                    {
                        request.m_IsDone = true;
                        ResManager.OnLoadFailure?.Invoke(2, null);
                    }

                    yield return null; // 避免阻塞主线程
                }
            }

            s_IsHandlingFailure = false;
        }

        /// <summary>
        /// 最终下载完成
        /// </summary>
        /// <param name="success"></param>
        private void FinalizeLoading(bool success)
        {
            m_Progress = 1f;
            m_IsDone = true;

            if (!success)
            {
                Debug.LogError("[Res] Failed to load AssetBundle after maximum retry attempts.");
            }
        }
    }
}