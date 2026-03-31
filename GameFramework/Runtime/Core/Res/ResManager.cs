// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResManager.cs
// Time:        2021-12-27 20:36:54
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.3
// Description: ResManager 运行时资源加载器，第1版，当前Loader基于协程实现，后续改为任务
// ========================================================================

using System;
using System.Text;
using GameFramework.Base;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameFramework.Core
{
	public class ResManager : FrameworkManagerBase<ResManager>, IResManager
	{
		/// <summary>
		/// 网络不稳定。
		/// </summary>
		public static Action<int> OnNetworkInstability;

		/// <summary>
		/// 资源加载失败回调。
		/// </summary>
		public static Action<int, Action<bool>> OnLoadFailure;

		/// <summary>
		/// 是否重试。
		/// </summary>
		public static bool IsRetry = true;

		/// <summary>
		/// 资源加载器。
		/// </summary>
		private readonly ResLoader m_Loader;
		
		/// <summary>
		/// 预设服务。
		/// </summary>
		private IResService m_Service;

		/// <summary>
		/// 构造函数。
		/// </summary>
		public ResManager()
		{
			m_Loader = new ResLoader();
		}

		/// <summary>
		/// 资源加载器。
		/// </summary>
		public ResLoader Loader
		{
			get { return m_Loader; }
		}

		/// <summary>
		/// 最大加载数量。
		/// </summary>
		public int MaxTaskCount { get; set; }

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		public void SetService(IResService service)
		{
			m_Service = service;
		}

		/// <summary>
		/// 初始化资源模块。
		/// </summary>
		public void Init(string manifestHash = null, Action<bool> callback = null)
		{
			if (m_Loader == null)
			{
				return;
			}
			m_Loader.InitManifest(manifestHash, callback);
		}

		/// <summary>
		/// 获取资源路径。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public string GetResPath(string assetPath)
		{
			if (Loader == null || Loader.Manifest == null)
			{
				throw new FrameworkException("[Res] loader is invalid.");
			}

			string realAssetPath = Loader.Manifest.GetRealAssetPath(assetPath);
			ResBundleInfo bundleInfo = Loader.Manifest.GetBundleInfo(realAssetPath);
			if (bundleInfo != null)
			{
				return ResUtility.GetPersistentDataOrStreamingAssetResPath(bundleInfo.GetPath());
			}

			return null;
		}

		/// <summary>
		/// 是否存在AssetBundle。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public bool HasAssetBundle(string path)
		{
			if (m_Loader == null)
			{
				return false;
			}

			return m_Loader.HasAssetBundle(path);
		}

		/// <summary>
		/// 异步加载AssetBundle。
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		public void LoadAssetBundleAsync(string path, Action<ResBundleRef> callback)
		{
			if (m_Loader == null)
			{
				return;
			}

			m_Loader.LoadAssetBundleAsync(path, callback);
		}

		/// <summary>
		/// 判断资源是否存在。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public bool HasAsset(string assetPath)
		{
			return HasAsset(assetPath, null);
		}

		/// <summary>
		/// 判断资源是否存在。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="optionalMD5"></param>
		/// <returns></returns>
		/// <exception cref="NotImplementedException"></exception>
		public bool HasAsset(string assetPath, string optionalMD5)
		{
			if (m_Loader == null)
			{
				return false;
			}
			return m_Loader.HasAsset(assetPath, optionalMD5);
		}

		/// <summary>
		/// 判断资源是否加载。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public bool HasAssetLoaded(string assetPath)
		{
			if (m_Loader == null)
			{
				return false;
			}

			return m_Loader.HasLoaded(assetPath);
		}

		/// <summary>
		/// 是否可以卸载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public bool CanUnloadAsset(string assetPath)
		{
			if (m_Loader == null)
			{
				return false;
			}

			return m_Loader.CanUnloadAsset(assetPath);
		}

		/// <summary>
		/// 添加资源到不卸载列表中。
		/// </summary>
		/// <param name="assetPath"></param>
		public void AddAssetDontUnload(string assetPath)
		{
			if (m_Loader == null)
			{
				return;
			}

			m_Loader.AddAssetDontUnload(assetPath);
		}

		/// <summary>
		/// 从不卸载列表移除该资源。
		/// </summary>
		/// <param name="assetPath"></param>
		public void RemoveAssetDontUnload(string assetPath)
		{
			if (m_Loader == null)
			{
				return;
			}

			m_Loader.RemoveAssetDontUnload(assetPath);
		}

		/// <summary>
		/// 加载二进制。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public byte[] LoadFile(string path)
		{
			return ResLoader.LoadFile(path);
		}

		/// <summary>
		/// 加载二进制为字符串。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public string LoadFileString(string path)
		{
			byte[] bytes = LoadFile(path);
			if (bytes == null)
			{
				return null;
			}

			return Encoding.UTF8.GetString(bytes);
		}

		/// <summary>
		/// 异步加载文件。
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		public void LoadFileAsync(string path, Action<ResFileRequest> callback)
		{
			ResLoader.LoadFileAsync(path, callback);
		}

		/// <summary>
		/// 异步加载资源
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		public void LoadAssetAsync(string assetPath, Action<ResAssetResult> callback)
		{
			LoadAssetAsync(assetPath, callback, null);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <exception cref="NotImplementedException"></exception>
		public void LoadAssetAsync(string assetPath, Action<ResAssetResult> callback, object userData)
		{
			LoadAssetAsync(assetPath, null, callback, userData);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public void LoadAssetAsync(int assetId, Action<ResAssetResult> callback)
		{
			LoadAssetAsync(assetId, callback, null);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadAssetAsync(int assetId, Action<ResAssetResult> callback, object userData)
		{
			if (m_Service == null)
			{
				GameLog.LogError("Not set IResService instance.");
				callback?.Invoke(null);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			LoadAssetAsync(assetPath, callback, userData);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		public void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback) where T : Object
		{
			LoadAssetAsync(assetPath, typeof(T), callback, null);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <typeparam name="T"></typeparam>
		public void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback, object userData) where T : Object
		{
			LoadAssetAsync(assetPath, typeof(T), callback, userData);
		}

		/// <summary>
		/// 异步泛型加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <typeparam name="T"></typeparam>
		/// <exception cref="NotImplementedException"></exception>
		public void LoadAssetAsync<T>(int assetId, Action<ResAssetResult> callback) where T : Object
		{
			LoadAssetAsync<T>(assetId, callback, null);
		}

		/// <summary>
		/// 异步泛型加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <typeparam name="T"></typeparam>
		public void LoadAssetAsync<T>(int assetId, Action<ResAssetResult> callback, object userData) where T : Object
		{
			if (m_Service == null)
			{
				callback?.Invoke(null);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			LoadAssetAsync<T>(assetPath, callback, userData);			
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		public void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback)
		{
			LoadAssetAsync(assetPath, type, callback, null);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback, object userData)
		{
			if (m_Loader == null)
			{
				callback(null);
				return;
			}
			m_Loader.LoadAssetAsync(assetPath, type, callback, userData);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		public void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback)
		{
			LoadAssetAsync(assetId, type, callback, null);
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback, object userData)
		{
			if (m_Service == null)
			{
				GameLog.LogError("Not set IResService instance.");
				callback?.Invoke(null);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			LoadAssetAsync(assetPath, type, callback, userData);
		}

		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		public void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback)
		{
			LoadSceneAsync(assetPath, callback, null);
		}

		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback, object userData)
		{
			if (m_Loader == null)
			{
				callback(null);
				return;
			}
			m_Loader.LoadSceneAsync(assetPath, callback, userData);
		}

		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public void LoadSceneAsync(int assetId, Action<ResSceneResult> callback)
		{
			LoadSceneAsync(assetId, callback, null);
		}

		/// <summary>
		/// 异步加载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadSceneAsync(int assetId, Action<ResSceneResult> callback, object userData)
		{
			if (m_Service == null)
			{
				GameLog.LogError("Not set IResService instance.");
				callback?.Invoke(null);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			LoadSceneAsync(assetPath, callback, userData);
		}

		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <exception cref="NotImplementedException"></exception>
		public void UnloadScene(string assetPath, Action<bool, object> callback)
		{
			UnloadScene(assetPath, callback, null);
		}

		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void UnloadScene(string assetPath, Action<bool, object> callback, object userData)
		{
			if (m_Loader == null)
			{
				callback(false, userData);
				return;
			}
			m_Loader.UnloadScene(assetPath, callback, userData);
		}

		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		public void UnloadScene(int assetId, Action<bool, object> callback)
		{
			UnloadScene(assetId, callback, null);
		}

		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void UnloadScene(int assetId, Action<bool, object> callback, object userData)
		{
			if (m_Service == null)
			{
				GameLog.LogError("Not set IResService instance.");
				callback(false, userData);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			UnloadScene(assetPath, callback, userData);
		}

		/// <summary>
		/// 卸载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		public void UnloadAsset(string assetPath)
		{
			if (m_Loader == null)
			{
				return;
			}
			m_Loader.UnloadAsset(assetPath);
		}

		public void UnloadAsset(int assetId)
		{
			if (m_Service == null)
			{
				GameLog.LogError("Not set IResService instance.");
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			UnloadAsset(assetPath);
		}

		/// <summary>
		/// 卸载所有未使用资源。
		/// </summary>
		/// <param name="isGCCollect"></param>
		public void UnloadAllUnused(bool isGCCollect)
		{
			if (m_Loader == null)
			{
				return;
			}
			m_Loader.UnloadAllUnused(isGCCollect);
		}

		/// <summary>
		/// 卸载所有资源。
		/// </summary>
		/// <param name="isGCCollect"></param>
		public void UnloadAll(bool isGCCollect)
		{
			AssetBundle.UnloadAllAssetBundles(true); // todo
			if (isGCCollect)
			{
				GC.Collect();
			}
		}

		/// <summary>
		/// 销毁资源。
		/// </summary>
		/// <param name="obj"></param>
		public void DestroyObject(Object obj)
		{
			UnityEngine.Object.Destroy(obj);
		}

		/// <summary>
		/// 立即删除对象。
		/// </summary>
		/// <param name="obj"></param>
		public void DestroyImmediateObject(Object obj)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}

		/// <summary>
		/// 模块心跳。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			if (m_Loader == null)
			{
				return;
			}
			m_Loader.Update(deltaTime, unscaledDeltaTime);
		}

		protected override void OnInit()
		{
		}

		protected override void OnClear()
		{
			if (m_Loader == null)
			{
				return;
			}
			m_Loader.Shutdown();
		}
	}
}