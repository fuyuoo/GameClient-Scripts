// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UnityVideoResourceLoaderEditor.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: UnityVideoResourceLoaderEditor
// ========================================================================

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

namespace GameFramework.Core
{
    /// <summary>
    /// Unity视频资源加载器
    /// </summary>
    internal class UnityVideoResourceLoaderEditor : IVideoResourceLoader
    {
        #region IVideoResourceLoader Implementation

//#if !UNITY_OPENHARMONY
        /// <summary>
        /// 加载视频资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        /// <param name="_callback">加载回调</param>
        public void LoadResource(string _path, VideoResourceCallback _callback,object userdata)
        {
            if (_callback == null)
            {
                return;
            }

            var assetPath = Path.Combine("Assets",VideoResourceDefine.EditorResourceAssetPath,_path); 
            var clip = UnityEditor.AssetDatabase.LoadAssetAtPath<VideoClip>(assetPath);
            if (clip == null)
            {
                Debug.LogError($"没有找到资源{assetPath}");
                _callback(default, $"没有找到资源{assetPath}",userdata);
                return;
            }

            var resource = new UnityVideoResource(true, clip, assetPath);
            _callback(resource, "",userdata);
        }
//#else
//        public void LoadResource(string _path, string _assetName, VideoResourceCallback _callback, object userdata)
//        {
//            
//        }
//#endif
        

        public void UnloadResource(string _path)
        {
            //不做处理
        }

        public void Update()
        {
        }

        public void OnDispose()
        {
        }

        #endregion
    }
}

#endif
