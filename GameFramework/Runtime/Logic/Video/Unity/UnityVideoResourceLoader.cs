// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UnityVideoResourceLoader.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: UnityVideoResourceLoader
// ========================================================================

//#if !UNITY_OPENHARMONY
#define UNITY_VIDEO_COMPILABLE  
//#endif

#if UNITY_VIDEO_COMPILABLE
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace GameFramework.Core
{
    /// <summary>
    /// Unity视频资源加载器
    /// 只在UNITY_VIDEO_COMPILABLE宏定义时编译
    /// </summary>
    public class UnityVideoResourceLoader : IVideoResourceLoader
    {
        #region Public Methods

        /// <summary>
        /// 加载视频资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        /// <param name="_callback">加载回调</param>
        /// <param name="userdata">加载回调</param>
        public void LoadResource(string _path, VideoResourceCallback _callback, object userdata)
        {
            if (_callback == null)
            {
                return;
            }
            
            if (string.IsNullOrEmpty(_path))
            {
                _callback?.Invoke(default, "Resource path is invalid", userdata);
                return;
            }
            
            // res todo
            // // 使用AssetBundle系统加载Unity VideoClip
            GameRes.LoadAssetAsync<VideoClip>(_path, (result) =>
            {
                if (result.videoClip != null)
                {
                    var resource = new UnityVideoResource(true, result.videoClip, _path);
                    _callback.Invoke(resource, "", userdata);
                    Debug.Log($"[UnityVideoResourceLoader] Unity视频资源加载成功: {_path}");
                }
                else
                {
                    string errorMsg = $"无法加载Unity VideoClip: {_path}";
                    _callback.Invoke(default, errorMsg, userdata);
                    Debug.LogError($"[UnityVideoResourceLoader] {errorMsg}");
                }
            });
        }
        
        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        public void UnloadResource(string _path)
        {
            // res todo
            //AssetBundlePoolSystem.Inst.UnLoadAssetByBundleName(GameAssetType.Video, _path);
            Debug.Log($"[UnityVideoResourceLoader] 卸载Unity视频资源: {_path}");
        }

        /// <summary>
        /// 清理临时文件
        /// </summary>
        public void CleanupTempFiles()
        {
            // Unity VideoClip不产生临时文件，无需清理
            Debug.Log("[UnityVideoResourceLoader] Unity播放器无需清理临时文件");
        }

        /// <summary>
        /// 每帧更新
        /// </summary>
        public void Update()
        {
            // Unity VideoClip加载通过AssetBundle系统异步处理，无需额外更新逻辑
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void OnDispose()
        {
            // 清理操作
            Debug.Log("[UnityVideoResourceLoader] Unity视频资源加载器已释放");
        }

        #endregion
    }
}
#endif
