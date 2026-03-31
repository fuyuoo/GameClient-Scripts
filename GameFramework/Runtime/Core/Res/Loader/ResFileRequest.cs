// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
//
// Filename:    ResFileRequest.cs
// Time:        2022-04-21 16:34:00
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ResFileRequest 加载File类
// ========================================================================

using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace GameFramework.Core
{
    public class ResFileRequest : CustomYieldInstruction
    {
        private bool m_IsDone;
        private readonly ResLoadType m_LoadType;
        private readonly string m_Path;
        private float m_Progress;

        // 提供加载完成的文件流
        public byte[] bytes;
        
        // 提供加载完成的文本内容
        public string text
        {
            get
            {
                if (bytes != null)
                {
                    return Encoding.UTF8.GetString(bytes);
                }
                return null;
            }
        }
        
        public override bool keepWaiting => !m_IsDone;
        public float progress => m_Progress;
        public bool isDone => m_IsDone;

        // 常量配置
        private const int MaxRetryAttempts = 3;
        private const float RetryDelay = 0.5f;
        private const float NetworkCheckInterval = 0.1f; // 更频繁的网络检查
        private const int TimeOutTime = 2;

        // 静态失败处理队列
        private static readonly Queue<ResFileRequest> s_FailedRequests = new Queue<ResFileRequest>();
        private static bool s_IsHandlingFailure = false;

        public ResFileRequest(string path, ResLoadType loadType)
        {
            m_Path = path;
            m_LoadType = loadType;
            m_IsDone = false;
            m_Progress = 0f;
        }

        public IEnumerator StartLoading()
        {
            int retryCount = 0;
            bool loadSuccess = false;

            while (retryCount < MaxRetryAttempts && !loadSuccess)
            {
                if (m_LoadType == ResLoadType.LoadFromFile)
                {
                    yield return LoadFromFile();
                    loadSuccess = bytes != null;
                }
                else
                {
                    // 改进的网络检查逻辑，计入重试次数
                    float networkWaitTime = 0;
                    while (Application.internetReachability == NetworkReachability.NotReachable)
                    {
                        Debug.LogWarning("No internet connection, waiting for network to be restored...");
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
                    using (UnityWebRequest request = UnityWebRequest.Get(m_Path))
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
                            bytes = request.downloadHandler.data;
                            loadSuccess = true;
                        }
                        else
                        {
                            Debug.LogError($"[Res] Error downloading File (attempt {retryCount + 1}): {request.error}");
                        }
                    }
                }

                if (!loadSuccess)
                {
                    retryCount++;
                    if (retryCount < MaxRetryAttempts)
                    {
                        Debug.LogWarning($"[Res] Retrying loading file... Attempt {retryCount}/{MaxRetryAttempts}");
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

        private IEnumerator LoadFromFile()
        {
            try
            {
                GameLog.LogWarning("LoadFileFromRequest: " + m_Path);

                if (File.Exists(m_Path))
                {
                    bytes = File.ReadAllBytes(m_Path);
                    yield break;
                }
                Debug.LogError($"File does not exist at path: {m_Path}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error reading file: {e.Message}");
            }
        }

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

        private static IEnumerator HandleFailedRequestsCoroutine()
        {
            s_IsHandlingFailure = true;
            
            while (s_FailedRequests.Count > 0)
            {
                ResFileRequest request = null;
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
            
            s_IsHandlingFailure = false;
        }

        private void FinalizeLoading(bool success)
        {
            m_Progress = 1f;
            m_IsDone = true;
            
            if (!success)
            {
                Debug.LogError("[Res] Failed to load file after maximum retry attempts.");
            }
        }
    }
}