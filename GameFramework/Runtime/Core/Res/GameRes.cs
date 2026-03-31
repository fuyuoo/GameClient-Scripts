// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameRes.cs
// Time:        2025-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameRes 资源加载对外包装
// ========================================================================

using System;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
	public static class GameRes
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static IResManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static IResManager Manager
		{
			get { return s_Manager ?? (s_Manager = FrameworkManagerFactory.IsEditorRes || !Application.isPlaying ? ResManagerEditor.Inst : ResManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(IResManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new Exception("[GameRes] Don't set res manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		public static void SetService(IResService service)
		{
			Manager.SetService(service);
		}

		/// <summary>
		/// 加载器。
		/// </summary>
		public static ResLoader Loader
		{
			get { return Manager.Loader; }
		}

		/// <summary>
		/// 最大任务数量。
		/// </summary>
		public static int MaxTaskCount
		{
			get { return Manager.MaxTaskCount; }
			set { Manager.MaxTaskCount = value; }
		}

		/// <summary>
		/// 初始化资源模块。
		/// </summary>
		/// <param name="manifestHash"></param>
		/// <param name="callback"></param>
		public static void Init(string manifestHash = null, Action<bool> callback = null)
		{
			Manager.Init(manifestHash, callback);
		}

		/// <summary>
		/// 获取资源路径，文件实际路径。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static string GetResPath(string assetPath)
		{
			return Manager.GetResPath(assetPath);
		}

		/// <summary>
		/// 是否存在AssetBundle。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public static bool HasAssetBundle(string path)
		{
			return Manager.HasAssetBundle(path);
		}

		/// <summary>
		/// 异步加载AssetBundle.
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		public static void LoadAssetBundleAsync(string path, Action<ResBundleRef> callback)
		{
			Manager.LoadAssetBundleAsync(path, callback);
		}

		/// <summary>
		/// 资源是否存在。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static bool HasAsset(string assetPath)
		{
			return Manager.HasAsset(assetPath);
		}

		/// <summary>
		/// 资源是否已加载。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static bool HasAssetLoaded(string assetPath)
		{
			return Manager.HasAssetLoaded(assetPath);
		}

		/// <summary>
		/// 是否可以卸载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public static bool CanUnloadAsset(string assetPath)
		{
			return Manager.CanUnloadAsset(assetPath);
		}

		/// <summary>
		/// 添加不卸载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		public static void AddAssetDontUnload(string assetPath)
		{
			Manager.AddAssetDontUnload(assetPath);
		}
		
		/// <summary>
		/// 从不卸载列表中移除该资源。
		/// </summary>
		/// <param name="assetPath"></param>
		public static void RemoveAssetDontUnload(string assetPath)
		{
			Manager.RemoveAssetDontUnload(assetPath);
		}
		
		/// <summary>
		/// 加载二进制文件。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public static byte[] LoadFile(string path)
		{
			return Manager.LoadFile(path);
		}

		/// <summary>
		/// 加载二进制到字符格式UTF-8。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public static string LoadFileString(string path)
		{
			return Manager.LoadFileString(path);
		}
		
		/// <summary>
		/// 加载二进制文件。
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		public static void LoadFileAsync(string path, Action<ResFileRequest> callback)
		{
			Manager.LoadFileAsync(path, callback);
		}
		
		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		public static void LoadAssetAsync(string assetPath, Action<ResAssetResult> callback)
		{
			Manager.LoadAssetAsync(assetPath, callback);
		}
		
		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void LoadAssetAsync(string assetPath, Action<ResAssetResult> callback, object userData)
		{
			Manager.LoadAssetAsync(assetPath, callback, userData);
		}
		
		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public static void LoadAssetAsync(int assetId, Action<ResAssetResult> callback)
		{
			Manager.LoadAssetAsync(assetId, callback);
		}
		
		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void LoadAssetAsync(int assetId, Action<ResAssetResult> callback, object userData)
		{
			Manager.LoadAssetAsync(assetId, callback, userData);
		}
		
		/// <summary>
		/// 异步泛型加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		public static void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback) where T : UnityEngine.Object
		{
			Manager.LoadAssetAsync<T>(assetPath, callback, null);
		}
		
		/// <summary>
		/// 异步泛型加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <typeparam name="T"></typeparam>
		public static void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback, object userData) where T : UnityEngine.Object
		{
			Manager.LoadAssetAsync<T>(assetPath, callback, userData);
		}
		
		/// <summary>
		/// 异步泛型加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		public static void LoadAssetAsync<T>(int assetId, Action<ResAssetResult> callback) where T : UnityEngine.Object
		{
			Manager.LoadAssetAsync<T>(assetId, callback, null);
		}
		
		/// <summary>
		/// 异步泛型加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <typeparam name="T"></typeparam>
		public static void LoadAssetAsync<T>(int assetId, Action<ResAssetResult> callback, object userData) where T : UnityEngine.Object
		{
			Manager.LoadAssetAsync<T>(assetId, callback, userData);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		public static void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback)
		{
			Manager.LoadAssetAsync(assetPath, type, callback);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback, object userData)
		{
			Manager.LoadAssetAsync(assetPath, type, callback, userData);
		}
		
		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		public static void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback)
		{
			Manager.LoadAssetAsync(assetId, type, callback);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback, object userData)
		{
			Manager.LoadAssetAsync(assetId, type, callback, userData);
		}

		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		public static void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback)
		{
			Manager.LoadSceneAsync(assetPath, callback);
		}

		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback, object userData)
		{
			Manager.LoadSceneAsync(assetPath, callback, userData);
		}
		
		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public static void LoadSceneAsync(int assetId, Action<ResSceneResult> callback)
		{
			Manager.LoadSceneAsync(assetId, callback);
		}

		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void LoadSceneAsync(int assetId, Action<ResSceneResult> callback, object userData)
		{
			Manager.LoadSceneAsync(assetId, callback, userData);
		}

		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		public static void UnloadScene(string assetPath, Action<bool, object> callback)
		{
			Manager.UnloadScene(assetPath, callback);
		}
		
		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void UnloadScene(string assetPath, Action<bool, object> callback, object userData)
		{
			Manager.UnloadScene(assetPath, callback, userData);
		}
		
		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public static void UnloadScene(int assetId, Action<bool, object> callback)
		{
			Manager.UnloadScene(assetId, callback);
		}
		
		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public static void UnloadScene(int assetId, Action<bool, object> callback, object userData)
		{
			Manager.UnloadScene(assetId, callback, userData);
		}
		
		/// <summary>
		/// 卸载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		public static void UnloadAsset(string assetPath)
		{
			Manager.UnloadAsset(assetPath);
		}
		
		/// <summary>
		/// 卸载资源。
		/// </summary>
		/// <param name="assetId"></param>
		public static void UnloadAsset(int assetId)
		{
			Manager.UnloadAsset(assetId);
		}

		/// <summary>
		/// 卸载所有未使用资源。
		/// </summary>
		/// <param name="isGCCollect"></param>
		public static void UnloadAllUnused(bool isGCCollect)
		{
			Manager.UnloadAllUnused(isGCCollect);
		}

		/// <summary>
		/// 卸载所有资源。
		/// </summary>
		/// <param name="isGCCollect"></param>
		public static void UnloadAll(bool isGCCollect)
		{
			Manager.UnloadAll(isGCCollect);
		}

		/// <summary>
		/// 删除对象。
		/// </summary>
		/// <param name="obj"></param>
		public static void DestroyObject(UnityEngine.Object obj)
		{
			Manager.DestroyObject(obj);
		}
	}
}