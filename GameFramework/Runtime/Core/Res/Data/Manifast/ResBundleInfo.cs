// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBundleInfo.cs
// Time:        2021-12-29 14:33:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResBundleInfo
// ========================================================================

using System;
using GameFramework.Base;

namespace GameFramework.Core
{
    [Serializable]
    public class ResBundleInfo
    {
        /// <summary>
        /// BundleId。
        /// </summary>
        public int Id;
        /// <summary>
        /// Bundle名称，不包含后缀, 不卸载校验码。
        /// </summary>
        public string Name;
        /// <summary>
        /// Bundle包含的asset资源列表。
        /// </summary>
        public string[] ContainAssets = Array.Empty<string>();
        /// <summary>
        /// Bundle依赖的Bundle列表。
        /// </summary>
        public DepBundleInfo[] DepInfos = Array.Empty<DepBundleInfo>();
        
        /// <summary>
        /// Bundle长度。
        /// </summary>
        public long Length;
        /// <summary>
        /// BundleMd5。
        /// </summary>
        public string Md5;
        /// <summary>
        /// 资源类型。（0-Bundle资源 1-Normal资源）
        /// </summary>
        public int Type;
        /// <summary>
        /// 资源加载类型。
        /// </summary>
        public ResLoadType LoadType = ResLoadType.Invalid;

        /// <summary>
        /// 获取Bundle路径。
        /// </summary>
        /// <returns></returns>
        public string GetPath()
        {
            return $"{Name}_{Md5}{GDef.BundleSuffix}";
        }
    }
    
    /// <summary>
    /// 依赖Bundles信息。
    /// </summary>
    [Serializable]
    public struct DepBundleInfo
    {
        /// <summary>
        /// 依赖Bundle索引Id
        /// </summary>
        public int DepBundleId;
        /// <summary>
        /// 依赖Bundle包含的assets
        /// </summary>
        public string[] Assets;
    }
}