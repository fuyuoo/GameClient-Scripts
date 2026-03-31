// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IResManager.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.3
// Description: IResManager  资源管理接口
// ========================================================================

using System;

namespace GameFramework.Core
{
    /// <summary>
    /// 重构中，暂时不可用
    /// </summary>
    public interface IResManager
    {
        /// <summary>
        /// 加载器。
        /// </summary>
        ResLoader Loader
        {
            get;
        }
        
        /// <summary>
        /// 最大任务数量。
        /// </summary>
        int MaxTaskCount
        {
            get;
            set;
        }

        /// <summary>
        /// 设置服务。
        /// </summary>
        /// <param name="service"></param>
        void SetService(IResService service);

        /// <summary>
        /// 初始化资源模块。
        /// </summary>
        /// <param name="manifestHash"></param>
        /// <param name="callback"></param>
        void Init(string manifestHash = null, Action<bool> callback = null);

        /// <summary>
        /// 获取资源路径，文件实际路径。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        string GetResPath(string assetPath);

        /// <summary>
        /// 是否存在AssetBundle。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        bool HasAssetBundle(string path);

        /// <summary>
        /// 异步加载AssetBundle.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="callback"></param>
        void LoadAssetBundleAsync(string path, Action<ResBundleRef> callback);

        /// <summary>
        /// 资源是否存在。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        bool HasAsset(string assetPath);

        /// <summary>
        /// 资源是否已加载。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        bool HasAssetLoaded(string assetPath);

        /// <summary>
        /// 是否可以卸载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        bool CanUnloadAsset(string assetPath);

        /// <summary>
        /// 添加不卸载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        void AddAssetDontUnload(string assetPath);
        
        /// <summary>
        /// 从不卸载列表中移除该资源。
        /// </summary>
        /// <param name="assetPath"></param>
        void RemoveAssetDontUnload(string assetPath);
        
        /// <summary>
        /// 加载二进制文件。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        byte[] LoadFile(string path);

        /// <summary>
        /// 加载二进制到字符格式UTF-8。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        string LoadFileString(string path);
        
        /// <summary>
        /// 加载二进制文件。
        /// </summary>
        /// <param name="path"></param>
        /// <param name="callback"></param>
        void LoadFileAsync(string path, Action<ResFileRequest> callback);

        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        void LoadAssetAsync(string assetPath, Action<ResAssetResult> callback);
        
        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void LoadAssetAsync(string assetPath, Action<ResAssetResult> callback, object userData);
        
        /// <summary>
        /// 根据id异步加载资源。
        /// </summary>
        void LoadAssetAsync(int assetId, Action<ResAssetResult>  callback);
        
        /// <summary>
        /// 根据id异步加载资源。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void LoadAssetAsync(int assetId,  Action<ResAssetResult> callback, object userData);
        
        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        /// <typeparam name="T"></typeparam>
        void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback) where T : UnityEngine.Object;
        
        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        /// <typeparam name="T"></typeparam>
        void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback, object userData) where T : UnityEngine.Object;
        
        /// <summary>
        /// 根据id异步泛型加载资源。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="callback"></param>
        /// <typeparam name="T"></typeparam>
        void LoadAssetAsync<T>(int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object;
        
        /// <summary>
        /// 根据id异步泛型加载资源。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        /// <typeparam name="T"></typeparam>
        void LoadAssetAsync<T>(int assetId, Action<ResAssetResult> callback, object userData) where T : UnityEngine.Object;
        
        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="type"></param>
        /// <param name="callback"></param>
        void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback);
        
        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="type"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback, object userData);

        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="type"></param>
        /// <param name="callback"></param>
        void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback);
        
        /// <summary>
        /// 异步加载资源。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="type"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback, object userData);
        
        /// <summary>
        /// 异步加载场景。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback);

        /// <summary>
        /// 异步加载场景。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback, object userData);

        /// <summary>
        /// 异步加载场景。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="callback"></param>
        void LoadSceneAsync(int assetId, Action<ResSceneResult> callback);
        
        /// <summary>
        /// 异步加载场景。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void LoadSceneAsync(int assetId, Action<ResSceneResult> callback, object userData);

        /// <summary>
        /// 卸载场景。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        void UnloadScene(string assetPath, Action<bool, object> callback);
        
        /// <summary>
        /// 卸载场景。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void UnloadScene(string assetPath, Action<bool, object> callback, object userData);

        /// <summary>
        /// 卸载场景资源
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="callback"></param>
        void UnloadScene(int assetId, Action<bool, object> callback);
        
        /// <summary>
        /// 卸载场景资源。
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="callback"></param>
        /// <param name="userData"></param>
        void UnloadScene(int assetId, Action<bool, object> callback, object userData);
        
        /// <summary>
        /// 卸载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        void UnloadAsset(string assetPath);

        /// <summary>
        /// 卸载资源。
        /// </summary>
        /// <param name="assetId"></param>
        void UnloadAsset(int assetId);

        /// <summary>
        /// 卸载所有未使用资源。
        /// </summary>
        /// <param name="isGCCollect"></param>
        void UnloadAllUnused(bool isGCCollect);

        /// <summary>
        /// 卸载所有资源。
        /// </summary>
        /// <param name="isGCCollect"></param>
        void UnloadAll(bool isGCCollect);

        /// <summary>
        /// 删除对象。
        /// </summary>
        /// <param name="obj"></param>
        void DestroyObject(UnityEngine.Object obj);
    }
}
