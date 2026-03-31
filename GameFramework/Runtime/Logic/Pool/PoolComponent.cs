// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PoolComponent.cs
// Time:        2022-08-09 16:52:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: PoolComponent
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameFramework.Logic
{
    /// <summary>
    /// 注意核心模块实现模块组件，则核心模块管理器通过该组件。
    /// </summary>
    public class PoolComponent : MonoSingleton<PoolComponent>
    {
        private Transform m_CachedTransform;
        private IResManager m_ResMgr;
        private IPoolManager m_PoolMgr;

        // 缓存资源和引用计数
        private readonly Dictionary<string, UnityEngine.Object> m_AssetCache = new();
        private readonly Dictionary<string, int> m_RefCountCache = new();
        private readonly Dictionary<string, List<Action<object>>> m_LoadingQueue = new();
        private readonly Dictionary<string, int> m_UnloadCache = new();

        public Transform CachedTransform => m_CachedTransform;
        private IResManager ResMgr => m_ResMgr ??= GameRes.Manager;

        public IPoolManager Manager
        {
            get { return m_PoolMgr ?? (m_PoolMgr = FrameworkManagerFactory.Inst.GetManager<PoolManager>()); }
        }

        public int Count => Manager.Count;

        protected override void OnInit()
        {
            base.OnInit();
            m_CachedTransform = transform;
            m_PoolMgr = FrameworkManagerFactory.Inst.GetManager<PoolManager>();
        }

        /// <summary>
        /// 异步从对象池中获取一个对象。
        /// </summary>
        /// <param name="pool">目标对象池。</param>
        /// <param name="assetPath">资源路径。</param>
        /// <param name="callback">资源加载完成回调。</param>
        /// <param name="createInstance">实例化方法</param>
        /// <param name="isOptimize">是否优化管理。</param>
        public void SpawnAsync<T>(IPool<T> pool, string assetPath, Action<object> callback, Func<string, GameObject, bool, T> createInstance, bool isOptimize = false) where T : ObjectBase
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                GameLog.LogError("[PoolComponent] spawn assetPath is invalid.");
                return;
            }
            if (pool == null)
            {
                GameLog.LogError("[PoolComponent] spawn target pool is invalid.");
                return;
            }
            if (callback == null)
            {
                GameLog.LogError("[PoolComponent] spawn callback is invalid.");
                return;
            }

            // 从对象池获取
            T instance = pool.Spawn(assetPath);
            if (instance != null)
            {
                callback.Invoke(instance);
                return;
            }
            
            if (m_AssetCache.TryGetValue(assetPath, out Object asset))
            {
                IncrementRefCount(assetPath);
                GameObject instGameObject = GameObject.Instantiate(asset, CachedTransform) as GameObject;
                if (instGameObject == null)
                {
                    GameLog.LogError($"[PoolComponent] Failed to instantiate GameObject from asset: {assetPath}");
                    return;
                }
                instance = createInstance(assetPath, instGameObject, isOptimize); 
                pool.Register(instance, true);
                callback.Invoke(instance);
                return;
            }
            
            // 如果资源正在加载，加入等待队列
            if (m_LoadingQueue.TryGetValue(assetPath, out var callbacks))
            {
                callbacks.Add(callback);
                return;
            }

            // 初始化加载队列
            m_LoadingQueue[assetPath] = new List<Action<object>> { callback };

            // 开始异步加载
            ResMgr.LoadAssetAsync(assetPath, (result) =>
            {
                try
                {
                    if (result.asset == null)
                    {
                        GameLog.LogError($"[PoolComponent] Failed to load asset: {assetPath}");
                        m_LoadingQueue.Remove(assetPath);
                        return;
                    }

                    // 缓存资源
                    m_AssetCache[assetPath] = result.asset;
                    if (m_UnloadCache.TryGetValue(assetPath, out var unloadCount))
                    {
                        for (int i = 0; i < unloadCount; i++)
                        {
                            UnloadAssetRefCount(assetPath);
                        }
                        m_UnloadCache.Remove(assetPath);
                    }
                    
                    // 调用所有等待的回调
                    if (m_LoadingQueue.TryGetValue(assetPath, out var loadCallbacks))
                    {
                        foreach (var cb in loadCallbacks)
                        {
                            if (result.asset != null)
                            {
                                IncrementRefCount(assetPath);
                                GameObject instGameObject = GameObject.Instantiate(result.gameObject, CachedTransform) as GameObject;
                                instance = createInstance(assetPath, instGameObject, isOptimize);
                                pool.Register(instance, true);
                                cb.Invoke(instance);
                            }
                            else
                            {
                                GameLog.LogError($"[PoolComponent] assetObj is null, assetPath: {assetPath}, RefCount: {loadCallbacks.Count}");
                            }
                        }
                        m_LoadingQueue.Remove(assetPath);
                    }
                }
                catch (Exception e)
                {
                    throw new FrameworkException($"[PoolComponent] AssetPath:{assetPath}, assetObj:{result.asset} Error:{e.Message}, StackTrace={e.StackTrace}");
                }
            }, null);
        }

        /// <summary>
        /// 卸载资源引用计数。
        /// </summary>
        /// <param name="assetPath"></param>
        private void UnloadAssetRefCount(string assetPath)
        {
            if (m_RefCountCache.TryGetValue(assetPath, out int refCount))
            {
                // 减少引用计数
                m_RefCountCache[assetPath] = refCount - 1;
                // 当引用计数为 0 时，卸载资源
                if (m_RefCountCache[assetPath] <= 0)
                {
                    m_RefCountCache.Remove(assetPath);

                    if (m_AssetCache.TryGetValue(assetPath, out var asset))
                    {
                        m_AssetCache.Remove(assetPath);

                        if (ResMgr != null)
                        {
                            ResMgr.UnloadAsset(assetPath);
                        }
                        else
                        {
                            GameLog.LogError("[PoolComponent] ResManager is invalid.");
                        }
                    }
                    else
                    {
                        GameLog.LogWarning($"[PoolComponent] Asset {assetPath} not found in cache.");
                    }
                }
            }
            else
            {
                GameLog.LogError($"[PoolComponent] UnloadAsset failed: Asset {assetPath} reference count not found.");
            }
        }

        /// <summary>
        /// 卸载资源，并管理引用计数。
        /// </summary>
        /// <param name="assetPath">资源路径。</param>
        public void UnloadAsset(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                GameLog.LogError("[PoolComponent] UnloadAsset failed: assetPath is null or empty.");
                return;
            }

            if (!m_AssetCache.ContainsKey(assetPath))
            {
                if (m_UnloadCache.TryGetValue(assetPath, out var unloadCount))
                {
                    m_UnloadCache[assetPath] = unloadCount + 1;
                }
                else
                {
                    m_UnloadCache[assetPath] = 1;
                }
            }
            else
            {
                UnloadAssetRefCount(assetPath);
            }
        }

        /// <summary>
        /// 增加引用计数。
        /// </summary>
        /// <param name="assetPath">资源路径。</param>
        private void IncrementRefCount(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return;
            }
            if (!m_RefCountCache.TryAdd(assetPath, 1))
            {
                m_RefCountCache[assetPath]++;
            }
        }
        
        public bool HasPool<T>() where T : ObjectBase
        {
            return m_PoolMgr.HasPool<T>();
        }

        public bool HasPool<T>(string _name) where T : ObjectBase
        {
            return m_PoolMgr.HasPool<T>(_name);
        }

        public bool HasPool(Type objectType)
        {
            return m_PoolMgr.HasPool(objectType);
        }

        public bool HasPool(Type objectType, string _name)
        {
            return m_PoolMgr.HasPool(objectType, _name);
        }

        public IPool<T> GetPool<T>() where T : ObjectBase
        {
            return m_PoolMgr.GetPool<T>();
        }

        public IPool<T> GetPool<T>(string _name) where T : ObjectBase
        {
            return m_PoolMgr.GetPool<T>(_name);
        }

        public PoolBase GetPool(Type objectType)
        {
            return m_PoolMgr.GetPool(objectType);
        }

        public PoolBase GetPool(Type objectType, string _name)
        {
            return m_PoolMgr.GetPool(objectType, _name);
        }

        public PoolBase[] GetAllPools()
        {
            return m_PoolMgr.GetAllPools();
        }

        public void GetAllPools(List<PoolBase> results)
        {
            m_PoolMgr.GetAllPools(results);
        }

        public PoolBase[] GetAllPools(bool sort)
        {
            return m_PoolMgr.GetAllPools(sort);
        }

        public void GetAllPools(bool sort, List<PoolBase> results)
        {
            m_PoolMgr.GetAllPools(sort, results);
        }

        public IPool<T> CreatePool<T>(int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase
        {
            return m_PoolMgr.CreatePool<T>(capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
        }

        public IPool<T> CreatePool<T>(string _name, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase
        {
            return m_PoolMgr.CreatePool<T>(_name, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
        }

        public IPool<T> CreatePool<T>(string _name, int capacity, bool allowMultiSpawn) where T : ObjectBase
        {
            return m_PoolMgr.CreatePool<T>(_name, capacity, allowMultiSpawn);
        }

        public PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority)
        {
            return m_PoolMgr.CreatePool(objectType, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
        }

        public PoolBase CreatePool(string _name, Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority)
        {
            return m_PoolMgr.CreatePool(_name, objectType, capacity, allowMultiSpawn, autoReleaseInterval, expireTime, priority);
        }

        public PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn)
        {
            return m_PoolMgr.CreatePool(objectType, capacity, allowMultiSpawn);
        }

        public PoolBase CreatePool(string _name, Type objectType, int capacity, bool allowMultiSpawn)
        {
            return m_PoolMgr.CreatePool(_name, objectType, capacity, allowMultiSpawn);
        }

        public bool DeletePool<T>() where T : ObjectBase
        {
            return m_PoolMgr.DeletePool<T>();
        }

        public bool DeletePool<T>(string _name) where T : ObjectBase
        {
            return m_PoolMgr.DeletePool<T>(_name);
        }

        public bool DeletePool(Type objectType)
        {
            return m_PoolMgr.DeletePool(objectType);
        }

        public bool DeletePool(Type objectType, string _name)
        {
            return m_PoolMgr.DeletePool(objectType, _name);
        }

        public bool DeletePool<T>(IPool<T> pool) where T : ObjectBase
        {
            return m_PoolMgr.DeletePool(pool);
        }

        public bool DeletePool(PoolBase pool)
        {
            return m_PoolMgr.DeletePool(pool);
        }

        public void Release()
        {
            m_PoolMgr.Release();
        }

        public void ReleaseAllUnused()
        {
            m_PoolMgr.ReleaseAllUnused();
        }
    }
}
