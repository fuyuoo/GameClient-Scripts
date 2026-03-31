// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VideoResourceDefine.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: VideoResourceDefine
// ========================================================================

using System.IO;
using GameFramework.Core;
using UnityEngine;

namespace GameFramework.Core
{
    public class VideoResourceDefine
    {
        // /// <summary>
        // /// 视频资源绝对路径
        // /// </summary>
        // public static string EditorResourcePathFull =>Path.Combine(Application.dataPath,"GameResource",GameAssetType.Video.ToString());
        
        /// <summary>
        /// 视频资源相对路径
        /// </summary>
        public static string EditorResourceAssetPath =>Path.Combine("Assets","GameResource", "Video");
    }
}
