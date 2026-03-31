// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AVProVideoResource.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: AVProVideoResource
// ========================================================================

//#if !UNITY_OPENHARMONY
#define AVPRO_COMPILABLE
//#endif

#if AVPRO_COMPILABLE
namespace GameFramework.Core
{
    /// <summary>
    /// AVPro视频资源，专门用于AVPro播放器
    /// 只在AVPRO_COMPILABLE宏定义时编译
    /// </summary>
    public class AVProVideoResource : VideoResource
    {
        #region 构造函数
        /// <summary>
        /// AVPro视频资源构造函数
        /// </summary>
        /// <param name="loadSuccess">加载是否成功</param>
        /// <param name="filePath">视频文件路径</param>
        public AVProVideoResource(bool loadSuccess, string filePath) 
            : base(loadSuccess, filePath)
        {
        }
        #endregion
    }
}
#endif 
