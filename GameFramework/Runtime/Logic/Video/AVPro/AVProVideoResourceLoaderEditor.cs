// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AVProVideoResourceLoaderEditor.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: AVProVideoResourceLoaderEditor
// ========================================================================

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Core
{
    /// <summary>
    /// AVPro视频资源加载器类，专门用于加载和处理AVPro视频资源
    /// </summary>
    public class AVProVideoResourceLoaderEditor : IVideoResourceLoader
    {
        #region Constructor Method

        public AVProVideoResourceLoaderEditor()
        {
        }

        #endregion
        
        #region Public Methods

        /// <summary>
        /// 加载视频资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        /// <param name="_callback">加载回调</param>
        public void LoadResource(string _path, VideoResourceCallback _callback,object userdata)
        {
            if (_callback == null) return;
            if (string.IsNullOrEmpty(_path))
            {
                Debug.LogError($"资源查找失败{_path}");
                _callback(default, $"资源查找失败{_path}",userdata);
                return;
            }

            var assetName = Path.GetFileName(_path);
            var parentDirectoryPath = Path.GetDirectoryName(_path);
            var parentFullPath = Path.Combine(VideoResourceDefine.EditorResourceAssetPath, parentDirectoryPath);
            string[] guids = AssetDatabase.FindAssets(assetName,new []{parentFullPath});
            if (guids == null || guids.Length == 0)
            {
                Debug.LogError($"资源查找失败{_path}");
                _callback(default, $"资源查找失败{_path}",userdata);
                return;
            }

            var guid = guids[0];
            
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError($"资源查找失败{_path}");
                _callback(default, $"资源查找失败{_path}",userdata);
                return;
            }

            var localFilePath = Path.Combine(Application.dataPath,path.Substring("Assets/".Length));
            var videoResource = new AVProVideoResource(true, localFilePath);

            _callback(videoResource, "",userdata);
        }

        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param name="_path">资源路径</param>
        public void UnloadResource(string _path)
        {
            //不需要额外处理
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
