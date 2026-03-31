// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AudioToolResLoader.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: AudioToolResLoader 音频模块
// ========================================================================

using System;
using System.IO;
using CYAudioTool;
using UnityEngine;

namespace GameFramework.Core
{
	public class AudioToolResLoader : IAudioResourceLoader
    {
        private const int DefaultPriority = 0;
        public void LoadAsset(string assetName, LoadAssetCallbacks loadAssetCallbacks)
        {
            LoadAsset(assetName, null, DefaultPriority, loadAssetCallbacks, null);
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="assetName">资源名</param>
        /// <param name="assetType">资源类型</param>
        /// <param name="loadAssetCallbacks">加载回调</param>
        public void LoadAsset(string assetName, Type assetType, LoadAssetCallbacks loadAssetCallbacks)
        {
            LoadAsset(assetName, assetType, DefaultPriority, loadAssetCallbacks, null);
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="assetName">资源名</param>
        /// <param name="priority">加载优先级</param>
        /// <param name="loadAssetCallbacks">加载回调</param>
        public void LoadAsset(string assetName, int priority, LoadAssetCallbacks loadAssetCallbacks)
        {
            LoadAsset(assetName, null, priority, loadAssetCallbacks, null);
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="assetName">资源名</param>
        /// <param name="loadAssetCallbacks">加载回调</param>
        /// <param name="userData">用户数据</param>
        public void LoadAsset(string assetName, LoadAssetCallbacks loadAssetCallbacks, object userData)
        {
            LoadAsset(assetName, null, DefaultPriority, loadAssetCallbacks, userData);
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="assetName">资源名</param>
        /// <param name="assetType">资源类型</param>
        /// <param name="priority">加载优先级</param>
        /// <param name="loadAssetCallbacks">加载回调</param>
        public void LoadAsset(string assetName, Type assetType, int priority, LoadAssetCallbacks loadAssetCallbacks)
        {
            LoadAsset(assetName, assetType, priority, loadAssetCallbacks, null);
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="assetName">资源名</param>
        /// <param name="assetType">资源类型</param>
        /// <param name="loadAssetCallbacks">加载回调</param>
        /// <param name="userData">用户数据</param>
        public void LoadAsset(string assetName, Type assetType, LoadAssetCallbacks loadAssetCallbacks, object userData)
        {
            LoadAsset(assetName, assetType, DefaultPriority, loadAssetCallbacks, userData);
        }

        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="assetName">资源名</param>
        /// <param name="priority">加载优先级</param>
        /// <param name="loadAssetCallbacks">加载回调</param>
        /// <param name="userData">用户数据</param>
        public void LoadAsset(string assetName, int priority, LoadAssetCallbacks loadAssetCallbacks, object userData)
        {
            LoadAsset(assetName, null, priority, loadAssetCallbacks, userData);
        }
        
        /// <summary>
        /// 加载资源
        /// </summary>
        /// <param name="assetName">资源名</param>
        /// <param name="assetType">资源类型</param>
        /// <param name="priority">加载优先级</param>
        /// <param name="loadAssetCallbacks">加载回调</param>
        /// <param name="userData">用户数据</param>
        public void LoadAsset(string assetName, Type assetType, int priority, LoadAssetCallbacks loadAssetCallbacks, object userData)
        {
            // res todo 临时处理路径
            assetName = assetName.Replace(ResConst.RootDir, "");
            
            if (loadAssetCallbacks == null)
            {
                GameLog.LogError("Load asset callbacks is null.");
                return;
            }
            if (string.IsNullOrEmpty(assetName))
            {
                if (loadAssetCallbacks.LoadAssetFailureCallback != null)
                {
                    loadAssetCallbacks.LoadAssetFailureCallback(assetName, LoadResourceStatus.NotExist, "Asset name is invalid.", userData);
                }
                return;
            }
            // 加载资源
            var loadAssetInfo = new LoadAssetInfo (loadAssetCallbacks, userData);
            GameRes.LoadAssetAsync<AudioClip>(assetName, (result) =>
            {
                if (!result.isDone)
                {
                    GameLog.LogError("AudioClip 没有找到，路径：" + assetName);
                    return;
                }
                OnDynamicLoadFinished(result.audioClip, assetName, assetName, loadAssetInfo);
            });
        }

        //TODO...Check
        private string GetClipABPath(string originalPath)
        {
            string normalizedPath = originalPath.Replace('\\', '/');
            // 查找第一个"Sound/"出现的位置（不区分大小写）
            int soundIndex = normalizedPath.IndexOf("Sound/", StringComparison.Ordinal);
            if (soundIndex == -1)
            {
                // 若未找到Sound目录，返回空或根据需求处理
                return string.Empty;
            }
            // 截取Sound/之后的部分（+6跳过"Sound/"）
            string subPath = normalizedPath.Substring(soundIndex + 6);
            // 移除文件扩展名，转换为全小写，并添加sound/前缀
            return Path.ChangeExtension(subPath, null).ToLower().Replace("\\", "/");
        }

        //截取clip名字
        private string GetClipName(string path)
        {
            var lastSlash = path.LastIndexOf('/');
            var firstDot = path.IndexOf('.');
            return path.Substring(lastSlash + 1, firstDot - lastSlash - 1);
        }

        //加载完成
        private void OnDynamicLoadFinished(UnityEngine.Object obj, string abPath, string assetName, System.Object param)
        {
            var loadAssetInfo = param as LoadAssetInfo;
            if (obj != null)
            {
                if (loadAssetInfo.LoadAssetCallbacks.LoadAssetSuccessCallback != null)
                {
                    loadAssetInfo.LoadAssetCallbacks.LoadAssetSuccessCallback(assetName, obj, 0, loadAssetInfo.UserData);
                }
            }
            else
            {            
                if (loadAssetInfo.LoadAssetCallbacks.LoadAssetFailureCallback != null)
                {
                    loadAssetInfo.LoadAssetCallbacks.LoadAssetFailureCallback(assetName, LoadResourceStatus.AssetError, "Can not load this asset from asset bundle.", loadAssetInfo.UserData);
                }           
            }
        }
        
        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param name="asset">要卸载的资源对象</param>
        public void UnloadAsset(object asset)
        {
            if (asset == null)
                return;
            AudioClip audioClip = asset as AudioClip;
            if (audioClip != null)
            {
                Resources.UnloadAsset(audioClip);
            }
        }

        private class LoadAssetInfo
        {
            private readonly LoadAssetCallbacks m_LoadAssetCallbacks;
            private readonly object m_UserData;

            public LoadAssetInfo(LoadAssetCallbacks loadAssetCallbacks, object userData)
            {
                m_LoadAssetCallbacks = loadAssetCallbacks;
                m_UserData = userData;
            }

            public LoadAssetCallbacks LoadAssetCallbacks
            {
                get { return m_LoadAssetCallbacks; }
            }

            public object UserData
            {
                get { return m_UserData; }
            }
        }
    }
}