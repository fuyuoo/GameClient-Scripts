// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBundleRef.cs
// Time:        2022-04-22 11:22:08
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ResBundleRef 支持引用池对象需继承接口IReference 需实现Clear接口
// ========================================================================

using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
#if UNITY_WEBGL && UNITY_CHANNEL_WEICHAT
using WeChatWASM;
#endif
using Object = UnityEngine.Object;

namespace GameFramework.Core
{
    public class ResBundleRef : IReference
    {
        /// <summary>
        /// 资源名称.
        /// </summary>
        private string m_Name;
        /// <summary>
        /// 资源类型。
        /// </summary>
        private int m_Type;
        /// <summary>
        /// 资源Bundle。
        /// </summary>
        private AssetBundle m_Bundle;
        /// <summary>
        /// 请求对象。
        /// </summary>
        private ResRequest m_Request;

        /// <summary>
        /// 资源Asset列表.
        /// </summary>
        private readonly Dictionary<string, UnityEngine.Object> m_CachedAsset;

        /// <summary>
        /// 引用计数。
        /// </summary>
        private int m_RefCount;

        public ResBundleRef()
        {
            m_Type = 0;
            m_Name = null;
            m_Bundle = null;

            m_RefCount = 0;
            m_CachedAsset = new Dictionary<string, Object>();
        }

        public string Name
        {
            get => m_Name;
            private set => m_Name = value;
        }

        public AssetBundle Bundle
        {
            get => m_Bundle;
            set => m_Bundle = value;
        }

        public int Type
        {
            get => m_Type;
            private set => m_Type = value;
        }

        public int RefCount
        {
            get => m_RefCount;
            private set => m_RefCount = value;
        }

        public ResRequest Request
        {
            get => m_Request;
            set => m_Request = value;
        }

        public bool IsDone
        {
            get
            {
                return m_Bundle != null;
            }
        }

        public void Retain()
        {
            ++m_RefCount;
        }

        public void Release()
        {
            if (m_RefCount > 0)
            {
                --m_RefCount;
            }
        }

        /// <summary>
        /// 获取Asset。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        public UnityEngine.Object GetAsset(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) return null;
            UnityEngine.Object asset = null;
            if (m_CachedAsset.TryGetValue(assetPath, out asset))
            {
                return asset;
            }
            return null;
        }

        /// <summary>
        /// 设置Asset。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="asset"></param>
        public void SetAsset(string assetPath, UnityEngine.Object asset)
        {
            m_CachedAsset[assetPath] = asset;
        }

        /// <summary>
        /// 创建对象。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="refCount"></param>
        /// <returns></returns>
        public static ResBundleRef Create(string name, int type, int refCount)
        {
            ResBundleRef bundleRef = ReferencePool.Acquire<ResBundleRef>();
            bundleRef.Name = name;
            bundleRef.Type = type;
            bundleRef.Bundle = null;
            bundleRef.Request = null;
            bundleRef.RefCount = refCount;

            return bundleRef;
        }

        public void Clear()
        {
            m_Type = 0;
            if (m_Bundle != null)
            {
#if UNITY_WEBGL && UNITY_CHANNEL_WEICHAT
                m_Bundle.WXUnload(true);
#else
                m_Bundle.Unload(true);
#endif
            }
            m_Name = null;
            m_Bundle = null;
            m_RefCount = 0;
            m_Request = null;
            m_CachedAsset.Clear();
        }
    }
}
