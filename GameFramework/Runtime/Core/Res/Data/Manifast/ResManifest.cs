// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResManifest.cs
// Time:        2021-12-29 14:33:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResManifest
// ========================================================================

using System.Collections.Generic;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
    /// <summary>
    /// 资源Bundle包依赖关系。
    /// </summary>
    public class ResManifest : ScriptableObject
    {
        /// <summary>
        /// 资源根目录。
        /// </summary>
        public string[] Dirs = new string[0];
        /// <summary>
        /// 所有Asset资源。
        /// </summary>
        public ResAssetInfo[] Assets = new ResAssetInfo[0];
        /// <summary>
        /// 所有Bundle资源。
        /// </summary>
        public ResBundleInfo[] Bundles = new ResBundleInfo[0];
        /// <summary>
        /// 资源Asset到Bundle的映射。
        /// </summary>
        private readonly Dictionary<string, ResBundleInfo> m_AssetToBundles;
        /// <summary>
        /// 资源Asset到Bundle的映射。
        /// </summary>
        private readonly Dictionary<string, ResBundleInfo> m_BundlesDict;
        /// <summary>
        /// Bundle和Bundle直接映射。
        /// </summary>
        private readonly Dictionary<string, ResBundleInfo[]> m_BundleToDependences;
        /// <summary>
        /// Asset名称和路径的映射。
        /// </summary>
        private readonly Dictionary<string, string> m_AssetName2AssetPath;
        
        /// <summary>
        /// 构造函数。
        /// </summary>
        public ResManifest()
        {
            m_AssetToBundles = new Dictionary<string, ResBundleInfo>();
            m_BundlesDict = new Dictionary<string, ResBundleInfo>();
            m_BundleToDependences = new Dictionary<string, ResBundleInfo[]>();
            m_AssetName2AssetPath = new Dictionary<string, string>();
        }

        /// <summary>
        /// 清理。
        /// </summary>
        private void Clear()
        {
            m_AssetToBundles.Clear();
            m_BundlesDict.Clear();
            m_BundleToDependences.Clear();
            m_AssetName2AssetPath.Clear();
        }

        /// <summary>
        /// 初始化资源配置表。
        /// </summary>
        public void Init()
        {
            Clear();
            foreach (ResBundleInfo bundle in Bundles) 
            {
                ResBundleInfo[] deps = new ResBundleInfo[bundle.DepInfos.Length];
                for (int i = 0; i < deps.Length; i++) 
                {
                    deps[i] = Bundles[bundle.DepInfos[i].DepBundleId];
                }
                m_BundleToDependences[bundle.Name] = deps;
                m_BundlesDict.TryAdd(bundle.Name, bundle);
            }

            foreach (ResAssetInfo asset in Assets) 
            {
                string assetPath = Utility.Text.Format("{0}/{1}", Dirs[asset.Dir], asset.Name);
                m_AssetToBundles[assetPath] = Bundles[asset.Bundle];

                string assetName = assetPath.Substring(assetPath.IndexOf('/', 7) + 1);
                if (m_AssetName2AssetPath.ContainsKey(assetName))
                {
                    Debug.LogErrorFormat("Asset name: {0} is invalid.", assetName);
                }
                m_AssetName2AssetPath[assetName] = assetPath;
            }
        }

        /// <summary>
        /// 获取BundleName。
        /// </summary>
        /// <param name="realAssetPath"></param>
        /// <returns></returns>
        public ResBundleInfo GetBundleInfo(string realAssetPath)
        {
            ResBundleInfo bundleInfo;
            if (!m_AssetToBundles.TryGetValue(realAssetPath, out bundleInfo)) 
            {
                Debug.LogErrorFormat("Res assetPath: {0} not find the assetBundle where it is located .", realAssetPath);
            }
            return bundleInfo;
        }

        /// <summary>
        /// 是否包含指定Asset。
        /// </summary>
        /// <param name="realAssetPath"></param>
        /// <returns></returns>
        public bool HasAsset(string realAssetPath)
        {
            return m_AssetToBundles.ContainsKey(realAssetPath);
        }

        /// <summary>
        /// 获取Bundle信息通过Bundle名称。
        /// </summary>
        /// <param name="bundleName"></param>
        /// <returns></returns>
        public ResBundleInfo GetBundleInfoByName(string bundleName)
        {
            ResBundleInfo bundleInfo = null;
            if (!m_BundlesDict.TryGetValue(bundleName, out bundleInfo)) 
            {
                Debug.LogErrorFormat("Res bundleKey: {0} not find the assetBundle where it is located .", bundleName);
            }
            return bundleInfo;
        }

        /// <summary>
        /// 是否包含Bundle。
        /// </summary>
        /// <param name="bundleName"></param>
        /// <returns></returns>
        public bool HasBundle(string bundleName)
        {
            return m_BundlesDict.ContainsKey(bundleName);
        }

        /// <summary>
        /// 获取Bundle所有依赖Bundles。
        /// </summary>
        /// <param name="bundleName"></param>
        /// <returns></returns>
        public ResBundleInfo[] GetAllDependencies(string bundleName)
        {
            ResBundleInfo[] deps;
            if (m_BundleToDependences.TryGetValue(bundleName, out deps)) 
            {
                return deps;
            }
            return null;
        }
        
        /// <summary>
        /// 获取Asset路径。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="isLog"></param>
        /// <returns></returns>
        public string GetRealAssetPath(string assetPath, bool isLog = false)
        {
            if (assetPath == null)
            {
                if (isLog)
                {
                    GameLog.LogError("Res assetPath is empty.");
                }
                return null;
            }
            assetPath = Utility.Path.GetStandardPath(assetPath);
            string realAssetPath;
            if (m_AssetName2AssetPath.TryGetValue(assetPath, out realAssetPath))
            {
                return realAssetPath;
            }
            if (isLog)
            {
                GameLog.LogError(string.Format("ResManifest not found assetPath: {0}.", assetPath));
            }
            return null;
        }
    }
}