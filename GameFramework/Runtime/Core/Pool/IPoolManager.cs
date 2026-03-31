// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IPoolManager.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IPoolManager 对象池管理接口类
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Core
{
    public interface IPoolManager
    {
        /// <summary>
        /// 获取对象池数量。
        /// </summary>
        int Count
        {
            get;
        }

        /// <summary>
        /// 检查对象池是否存在。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <returns>是否存在对象池。</returns>
        bool HasPool<T>() where T : ObjectBase;
        
        /// <summary>
        /// 检查对象池是否存在。
        /// </summary>
        /// <param name="name">对象池名称。</param>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <returns>是否存在对象池。</returns>
        bool HasPool<T>(string name) where T : ObjectBase;

        /// <summary>
        /// 检查是否存在对象池。
        /// </summary>
        /// <param name="objectType">对象类型。</param>
        /// <returns>是否存在对象池。</returns>
        bool HasPool(Type objectType);
        
        /// <summary>
        /// 检查是否存在对象池。
        /// </summary>
        /// <param name="objectType">对象类型。</param>
        /// <param name="name">对象池名称。</param>
        /// <returns>是否存在对象池。</returns>
        bool HasPool(Type objectType, string name);

        /// <summary>
        /// 获取对象池。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <returns>要获取的对象池。</returns>
        IPool<T> GetPool<T>() where T : ObjectBase;

        /// <summary>
        /// 获取对象池。
        /// </summary>
        /// <param name="name">对象池名称。</param>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <returns>要获取的对象池。</returns>
        IPool<T> GetPool<T>(string name) where T : ObjectBase;

        /// <summary>
        /// 获取对象池。
        /// </summary>
        /// <param name="objectType">对象类型。</param>
        /// <returns>要获取的对象池。</returns>
        PoolBase GetPool(Type objectType);
        
        /// <summary>
        /// 获取对象池。
        /// </summary>
        /// <param name="objectType">对象类型。</param>
        /// <param name="name">对象池名称。</param>
        /// <returns>要获取的对象池。</returns>
        PoolBase GetPool(Type objectType, string name);

        /// <summary>
        /// 获取所有对象池。
        /// </summary>
        /// <returns>所有对象池。</returns>
        PoolBase[] GetAllPools();

        /// <summary>
        /// 获取所有对象池。
        /// </summary>
        /// <param name="results">所有对象池。</param>
        void GetAllPools(List<PoolBase> results);

        /// <summary>
        /// 获取所有对象池。
        /// </summary>
        /// <param name="sort">是否根据对象池的优先级排序。</param>
        /// <returns>所有对象池。</returns>
        PoolBase[] GetAllPools(bool sort);

        /// <summary>
        /// 获取所有对象池。
        /// </summary>
        /// <param name="sort">是否根据对象池的优先级排序。</param>
        /// <param name="results">所有对象池。</param>
        void GetAllPools(bool sort, List<PoolBase> results);
        
        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="capacity"></param>
        /// <param name="allowMultiSpawn"></param>
        /// <param name="autoReleaseInterval"></param>
        /// <param name="expireTime"></param>
        /// <param name="priority"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IPool<T> CreatePool<T>(int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase;
        
        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="capacity"></param>
        /// <param name="allowMultiSpawn"></param>
        /// <param name="autoReleaseInterval"></param>
        /// <param name="expireTime"></param>
        /// <param name="priority"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IPool<T> CreatePool<T>(string name, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority) where T : ObjectBase;

        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="capacity"></param>
        /// <param name="allowMultiSpawn"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IPool<T> CreatePool<T>(string name, int capacity, bool allowMultiSpawn) where T : ObjectBase;

        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="objectType"></param>
        /// <param name="capacity"></param>
        /// <param name="allowMultiSpawn"></param>
        /// <param name="autoReleaseInterval"></param>
        /// <param name="expireTime"></param>
        /// <param name="priority"></param>
        /// <returns></returns>
        PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority);
        
        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="objectType"></param>
        /// <param name="capacity"></param>
        /// <param name="allowMultiSpawn"></param>
        /// <param name="autoReleaseInterval"></param>
        /// <param name="expireTime"></param>
        /// <param name="priority"></param>
        /// <returns></returns>
        PoolBase CreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn, float autoReleaseInterval, float expireTime, int priority);
        
        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="objectType"></param>
        /// <param name="capacity"></param>
        /// <param name="allowMultiSpawn"></param>
        /// <returns></returns>
        PoolBase CreatePool(Type objectType, int capacity, bool allowMultiSpawn);
        
        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="objectType"></param>
        /// <param name="capacity"></param>
        /// <param name="allowMultiSpawn"></param>
        /// <returns></returns>
        PoolBase CreatePool(string name, Type objectType, int capacity, bool allowMultiSpawn);
        
        /// <summary>
        /// 删除对象池。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        bool DeletePool<T>() where T : ObjectBase;
        
        /// <summary>
        /// 删除对象池。
        /// </summary>
        /// <param name="name"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        bool DeletePool<T>(string name) where T : ObjectBase;

        /// <summary>
        /// 删除对象池。
        /// </summary>
        /// <param name="objectType"></param>
        /// <returns></returns>
        bool DeletePool(Type objectType);
        
        /// <summary>
        /// 删除对象池。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="objectType"></param>
        /// <returns></returns>
        bool DeletePool(Type objectType, string name);

        /// <summary>
        /// 删除对象池。
        /// </summary>
        /// <param name="pool"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        bool DeletePool<T>(IPool<T> pool) where T : ObjectBase;

        /// <summary>
        ///  删除对象池。
        /// </summary>
        /// <param name="pool"></param>
        /// <returns></returns>
        bool DeletePool(PoolBase pool);

        /// <summary>
        /// 释放对象池中可释放的对象。
        /// </summary>
        void Release();

        /// <summary>
        /// 释放对象池中所有未使用的对象。
        /// </summary>
        void ReleaseAllUnused();
    }
}
