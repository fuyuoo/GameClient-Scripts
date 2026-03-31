// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResLoader.cs
// Time:        2022-04-21 16:34:00
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ResLoader  加载器沿用CZ那一版实现，亟待重新实现。
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace GameFramework.Core
{
	public class ResLoader
	{
		// 已加载资源列表
		private readonly Dictionary<string, ResBundleRef> m_BundlesLoaded;

		// 正在加载Bundle队列
		private readonly Dictionary<string, ResRequest> m_BundlesLoading;

		// 加载asset队列
		private readonly Dictionary<string, object> m_AssetsLoading;

		// 待处理的加载请求队列
		private readonly Queue<ResRequest> m_PendingRequests;

		// 设置最大并行加载数量
		private readonly int m_MaxConcurrentLoads = 10;

		// 当前并行加载的数量
		private int m_CurrentConcurrentLoads = 0;

		// 不卸载资源列表
		private readonly HashSet<string> m_AssetDontUnloadSet;

		// 资源集合
		private ResManifest m_Manifest;
		private AssetBundle m_ManifestAssetBundle;

		// 是否正在加载
		private bool m_IsLoading;

		public ResLoader()
        {
            m_BundlesLoaded = new Dictionary<string, ResBundleRef>();
            m_PendingRequests = new Queue<ResRequest>();
            m_BundlesLoading = new Dictionary<string, ResRequest>();
            m_AssetsLoading = new Dictionary<string, object>();
            m_AssetDontUnloadSet = new HashSet<string>();
            // m_OptionalAssetDontLoadSet = new HashSet<string>();
            // m_OptionalAssetMd5Map = new Dictionary<string, string>();

            m_IsLoading = false;
        }

		public ResManifest Manifest
		{
			get { return m_Manifest; }
		}

		public bool IsLoading
		{
			get { return m_IsLoading; }
			set { m_IsLoading = value; }
		}

		public Dictionary<string, ResBundleRef> BundlesLoaded
		{
			get { return m_BundlesLoaded; }
		}

		/// <summary>
		/// 初始化Manifest。
		/// </summary>
		/// <param name="manifestHash"></param>
		/// <param name="callback"></param>
		/// <exception cref="FrameworkException"></exception>
		public void InitManifest(string manifestHash = null, Action<bool> callback = null)
		{
			string manifestPath = ResUtility.GetResManifest(manifestHash);
			if (m_Manifest != null)
			{
				GameLog.Info("[Res] ManifestBundle reload");
				if (m_ManifestAssetBundle != null)
				{
					m_ManifestAssetBundle.Unload(true);
				}

				m_ManifestAssetBundle = null;
				m_Manifest = null;
			}

			LoadAssetBundleAsync(manifestPath, bundleRef =>
			{
				if (bundleRef != null && bundleRef.Bundle != null)
				{
					InitManifestBundle(bundleRef.Bundle);
					callback?.Invoke(true);
				}
				else
				{
					callback?.Invoke(false);
				}
			});
		}

		/// <summary>
		/// 加载AssetBundle。
		/// </summary>
		/// <param name="bundlePath"></param>
		/// <param name="callback"></param>
		public void LoadAssetBundleAsync(string bundlePath, Action<ResBundleRef> callback)
		{
			if (m_BundlesLoaded.TryGetValue(bundlePath, out ResBundleRef bundleRef))
			{
				bundleRef.Retain();
				callback?.Invoke(bundleRef);
				return;
			}
			StartCoroutine(LoadAssetBundleInternalAsync(bundlePath, request =>
			{
				if (request.isDone && request.assetBundle != null)
				{
					ResBundleRef resBundleRef = ResBundleRef.Create(bundlePath, (int)request.LoadType, request.RecordLoadRefCount);
					resBundleRef.Bundle = request.assetBundle;
					resBundleRef.Request = request;
					callback?.Invoke(resBundleRef);
				}
				else
				{
					callback?.Invoke(null);
					GameLog.LogError($"[Res] Load assetBundle error, path: {bundlePath}.");
				}
			}));
		}

		/// <summary>
		/// 异步携程执行AssetBundle加载。
		/// </summary>
		/// <param name="bundlePath"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		private IEnumerator LoadAssetBundleInternalAsync(string bundlePath, Action<ResRequest> callback)
		{
			if (m_BundlesLoading.TryGetValue(bundlePath, out ResRequest request))
			{
				request.RecordLoadRefCount++;
				yield return request;
				callback?.Invoke(request);
			}
			
			ResRequest operation = LoadAssetBundleAsync(bundlePath);
			yield return operation;
			callback?.Invoke(operation);
		}

		/// <summary>
		/// 初始化Manifest数据。
		/// </summary>
		/// <param name="bundle"></param>
		/// <exception cref="FrameworkException"></exception>
		private void InitManifestBundle(AssetBundle bundle)
		{
			m_ManifestAssetBundle = bundle;
			if (m_ManifestAssetBundle == null)
			{
				throw new FrameworkException("Load res manifest bundle failure.");
			}

			m_Manifest = m_ManifestAssetBundle.LoadAsset<ResManifest>("ResManifest");
			if (m_Manifest == null)
			{
				throw new FrameworkException("Load res manifest failure.");
			}

			m_Manifest.Init();
		}

		/// <summary>
		/// 是否存在AssetBundle。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public bool HasAssetBundle(string path)
		{
			if (path == null)
			{
				return false;
			}

			return Manifest.HasBundle(path);
		}

		/// <summary>
		/// 是否存在资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="optionalMD5"></param>
		/// <returns></returns>
		public bool HasAsset(string assetPath, string optionalMD5)
		{
			string realAssetPath = Manifest.GetRealAssetPath(assetPath);
			if (realAssetPath == null)
			{
				return false;
			}

			return Manifest.HasAsset(realAssetPath);
		}

		/// <summary>
		/// 资源是否已加载。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public bool HasLoaded(string assetPath)
		{
			string realAssetPath = Manifest.GetRealAssetPath(assetPath);
			if (realAssetPath == null)
			{
				return false;
			}

			ResBundleInfo bundleInfo = Manifest.GetBundleInfo(realAssetPath);
			if (bundleInfo == null)
			{
				return false;
			}

			if (!m_BundlesLoaded.ContainsKey(bundleInfo.GetPath()))
			{
				return false;
			}

			ResBundleInfo[] depBundleInfos = m_Manifest.GetAllDependencies(bundleInfo.Name);
			if (depBundleInfos != null)
			{
				foreach (ResBundleInfo depBundleInfo in depBundleInfos)
				{
					if (!m_BundlesLoaded.ContainsKey(depBundleInfo.GetPath()))
					{
						return false;
					}
				}
			}

			return true;
		}

		/// <summary>
		/// 加载文件流。
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public static byte[] LoadFile(string path)
		{
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				Debug.LogError("WebGL not support sync load file.");
				return null;
			}

			if (path == null)
			{
				return null;
			}

			byte[] bytes = null;
			if (File.Exists(path))
			{
				bytes = File.ReadAllBytes(path);
			}

			return bytes;
		}

		/// <summary>
		/// 异步加载文件。
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		public static void LoadFileAsync(string path, Action<ResFileRequest> callback)
		{
			StartCoroutine(LoadFileInternalAsync(path, callback));
		}

		/// <summary>
		/// 异步携程加载文件。
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		private static IEnumerator LoadFileInternalAsync(string path, Action<ResFileRequest> callback)
		{
			ResFileRequest operation = LoadFileAsync(path);
			yield return operation;
			callback?.Invoke(operation);
		}

		public void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback, object userData)
		{
			StartCoroutine(LoadAssetInternalAsync(assetPath, null, (result) =>
			{
				if (result is ResSceneResult sceneResult)
				{
					callback?.Invoke(sceneResult);
				}
				else
				{
					GameLog.LogError("[Res] Unexpected result type returned from LoadAssetInternalAsync");
				}
			}, userData));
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
			StartCoroutine(LoadAssetInternalAsync(assetPath, type, (result) =>
			{
				callback?.Invoke(result as ResAssetResult);
			}, userData));
		}

		/// <summary>
		/// 异步加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		private IEnumerator LoadAssetInternalAsync(string assetPath, Type type, Action<IReference> callback, object userData)
		{
			// 获取资源包信息
			string realAssetPath = Manifest.GetRealAssetPath(assetPath, true);
			if (realAssetPath == null)
			{
				GameLog.LogError($"[Res] assetPath {assetPath} is empty.");
				callback?.Invoke(ResAssetResult.Create(assetPath, null, false, "load assetPath is empty", userData));
				yield break;
			}

			ResBundleInfo mainBundleInfo = Manifest.GetBundleInfo(realAssetPath);
			if (mainBundleInfo == null)
			{
				GameLog.LogError($"[Res] realAssetPath={realAssetPath} assetBundle is empty.");
				callback?.Invoke(ResAssetResult.Create(assetPath, null, false, "not found form assetBundle", userData));
				yield break;
			}

			// 获取所有依赖资源
			ResBundleInfo[] depBundleInfos = Manifest.GetAllDependencies(mainBundleInfo.Name);
			// 1. 并行加载依赖资源
            List<ResRequest> dependencyRequests = null;
			foreach (ResBundleInfo depBundleInfo in depBundleInfos)
			{
				if (m_BundlesLoaded.TryGetValue(depBundleInfo.GetPath(), out ResBundleRef depBundleRef))
				{
					depBundleRef.Retain();
				}
				else
				{
					if (dependencyRequests == null)
					{
						dependencyRequests = new List<ResRequest>(depBundleInfos.Length);
					}

					if (m_BundlesLoading.TryGetValue(depBundleInfo.GetPath(), out ResRequest depAbsRequest))
					{
						depAbsRequest.RecordLoadRefCount++;
						dependencyRequests.Add(depAbsRequest);
					}
					else
					{
						ResRequest depRequest = LoadAssetBundleAsync(depBundleInfo.GetPath());
						dependencyRequests.Add(depRequest);
						m_BundlesLoading.Add(depBundleInfo.GetPath(), depRequest);
					}
				}
			}
            

			// 等待所有依赖加载完成
            if (dependencyRequests != null)
            {
                foreach (ResRequest depRequest in dependencyRequests)
                {
                    yield return depRequest;
                    m_BundlesLoading.Remove(depRequest.BundleName);
                }
            }

			// 2. 加载主 AssetBundle（如果还没加载）
            bool isLoadMainBundle = false;
			if (!m_BundlesLoaded.ContainsKey(mainBundleInfo.GetPath()))
			{
				isLoadMainBundle = true;
				if (m_BundlesLoading.TryGetValue(mainBundleInfo.GetPath(), out ResRequest mainAbsRequest))
				{
					mainAbsRequest.RecordLoadRefCount++;
					yield return mainAbsRequest;
				}
				else
				{
					ResRequest mainRequest = LoadAssetBundleAsync(mainBundleInfo.GetPath());
					m_BundlesLoading.Add(mainBundleInfo.GetPath(), mainRequest);
					yield return mainRequest;
					m_BundlesLoading.Remove(mainBundleInfo.GetPath());
				}
			}

			// 3. 加载主资源中的 Asset
			if (m_BundlesLoaded.TryGetValue(mainBundleInfo.GetPath(), out ResBundleRef mainBundleRef))
			{
				if (!isLoadMainBundle)
				{
					mainBundleRef.Retain();
				}

				while (m_AssetsLoading.ContainsKey(realAssetPath))
				{
					yield return null;
				}

				Object asset = mainBundleRef.GetAsset(realAssetPath);
				if (asset != null)
				{
					callback?.Invoke(ResAssetResult.Create(assetPath, asset, true, null, userData));
				}
				else
				{
					m_AssetsLoading.Add(realAssetPath, null);
					if (mainBundleRef.Bundle.isStreamedSceneAssetBundle)
					{
						string sceneName = ResUtility.GetSceneName(realAssetPath);
						AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
						yield return asyncOperation;
						if (asyncOperation.isDone && asyncOperation.allowSceneActivation)
						{
							Scene scene = SceneManager.GetSceneByName(sceneName);
							callback?.Invoke(ResSceneResult.Create(assetPath, scene, true, null, userData));
						}
						else
						{
							GameLog.LogError($"[Res] Failed to load scene: {realAssetPath} from bundle: {mainBundleInfo.GetPath()}");
							callback?.Invoke(ResSceneResult.Create(assetPath, default, false, "load scene failure", userData));
						}
					}
					else
					{
						AssetBundleRequest assetRequest = type == null ? mainBundleRef.Bundle.LoadAssetAsync(realAssetPath) : mainBundleRef.Bundle.LoadAssetAsync(realAssetPath, type);
						yield return assetRequest;
						if (assetRequest.asset != null)
						{
							mainBundleRef.SetAsset(realAssetPath, assetRequest.asset);
							callback?.Invoke(ResAssetResult.Create(assetPath, assetRequest.asset, true, null, userData));
						}
						else
						{
							GameLog.LogError($"[Res] Failed to load asset: {realAssetPath} from bundle: {mainBundleInfo.GetPath()}");
							callback?.Invoke(ResAssetResult.Create(assetPath, null, false, "load asset failure", userData));
						}
					}
					m_AssetsLoading.Remove(realAssetPath);
				}
			}
			else
			{
				GameLog.LogError($"[Res] Failed to load bundle: {mainBundleInfo.GetPath()}");
				callback?.Invoke(ResAssetResult.Create(assetPath, null, false, "load asset failure", userData));
			}
		}

        /// <summary>
        /// 异步加载AssetBundle。
        /// </summary>
        /// <param name="bundlePath"></param>
        /// <param name="loadType"></param>
        /// <returns></returns>
        private ResRequest LoadAssetBundleAsync(string bundlePath, ResLoadType loadType = ResLoadType.Invalid)
        {
            if (loadType == ResLoadType.Invalid)
            {
                loadType = GetLoadType();
            }
            // 创建加载操作 特别留意这里类型，0表示包内资源，非Optional资源与loadType不是一回事
            string realBundlePath = ResUtility.GetPersistentDataOrStreamingAssetResPath(bundlePath);
            ResRequest loadOperation = new ResRequest(realBundlePath, bundlePath, loadType);

            // 如果当前并行加载数量达到最大限制，则将请求放入队列，等待执行
            if (m_CurrentConcurrentLoads >= m_MaxConcurrentLoads)
            {
                m_PendingRequests.Enqueue(loadOperation);
            }
            else
            {
                StartCoroutine(HandleAssetBundleLoading(loadOperation));
            }

            return loadOperation;
        }

		/// <summary>
		/// 处理AssetBundle的加载过程
		/// </summary>
		/// <param name="loadOperation">待加载操作</param>
		/// <returns></returns>
		private IEnumerator HandleAssetBundleLoading(ResRequest loadOperation)
		{
			// 开始加载
			m_CurrentConcurrentLoads++;
			StartCoroutine(loadOperation.StartLoading());

			// 等待加载完成
			yield return loadOperation;

			// 加载完成后，减少并行加载计数
			m_CurrentConcurrentLoads--;

			// 将加载的AssetBundle缓存到m_BundlesLoaded
			if (loadOperation.isDone && loadOperation.assetBundle != null)
			{
				// 获取资源路径
				string assetBundleName = loadOperation.BundleName;
				ResBundleRef bundleRef = ResBundleRef.Create(assetBundleName, (int)loadOperation.LoadType, loadOperation.RecordLoadRefCount);
				bundleRef.Request = loadOperation;
				bundleRef.Bundle = loadOperation.assetBundle;
				// Log.Info(string.Format("ResBundleRef={0} Count={1}", loadOperation.BundleName, loadOperation.RecordLoadRefCount));
				// 缓存加载完的资源
				m_BundlesLoaded[assetBundleName] = bundleRef;
			}

			// 如果有等待的请求，则启动下一个请求
			if (m_PendingRequests.Count > 0)
			{
				ResRequest nextRequest = m_PendingRequests.Dequeue();
				StartCoroutine(HandleAssetBundleLoading(nextRequest));
			}
		}

		/// <summary>
		/// 异步加载文件。
		/// </summary>
		/// <param name="path"></param>
		/// <param name="loadType"></param>
		/// <returns></returns>
		private static ResFileRequest LoadFileAsync(string path, ResLoadType loadType = ResLoadType.Invalid)
		{
			if (loadType == ResLoadType.Invalid)
			{
				loadType = GetLoadType();
			}

			ResFileRequest loadOperation = new ResFileRequest(path, loadType);
			StartCoroutine(loadOperation.StartLoading());
			return loadOperation;
		}

		/// <summary>
		/// 获取默认加载方式。
		/// </summary>
		/// <returns></returns>
		public static ResLoadType GetLoadType()
		{
			return Application.platform == RuntimePlatform.WebGLPlayer ? ResLoadType.LoadFromWeb : ResLoadType.LoadFromFile;
		}

		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void UnloadScene(string assetPath, Action<bool, object> callback, object userData)
		{
			CoroutineComponent.Inst.StartCoroutine(UnloadSceneCo(assetPath, callback, userData));
		}
		
		/// <summary>
		/// 卸载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		private IEnumerator UnloadSceneCo(string assetPath, Action<bool, object> callback, object userData)
		{
			AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(ResUtility.GetSceneName(assetPath));
			if (asyncOperation == null)
			{
				yield break;
			}
			yield return asyncOperation;
			if (asyncOperation.isDone && asyncOperation.allowSceneActivation)
			{
				callback?.Invoke(true, userData);
			}
			else
			{
				callback?.Invoke(false, userData);
			}
		}

		/// <summary>
		/// 卸载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		public void UnloadAsset(string assetPath)
		{
			string realAssetPath = Manifest.GetRealAssetPath(assetPath, true);
			if (realAssetPath == null)
			{
				return;
			}

			if (!CanUnloadAssetByRealAssetPath(realAssetPath))
			{
				return;
			}

			ResBundleInfo mainBundleInfo = Manifest.GetBundleInfo(realAssetPath);
			if (mainBundleInfo == null)
			{
				return;
			}

			ResBundleRef bundleRef;
			if (m_BundlesLoaded.TryGetValue(mainBundleInfo.GetPath(), out bundleRef))
			{
				bundleRef.Release();

				ResBundleInfo[] depBundleInfos = Manifest.GetAllDependencies(mainBundleInfo.Name);
				if (depBundleInfos != null)
				{
					foreach (ResBundleInfo depBundleInfo in depBundleInfos)
					{
						ResBundleRef depBundleRef;
						if (m_BundlesLoaded.TryGetValue(depBundleInfo.GetPath(), out depBundleRef))
						{
							depBundleRef.Release();
							if (CanUnloadBundle(depBundleInfo.GetPath()) && depBundleRef.RefCount <= 0)
							{
								ReferencePool.Release(depBundleRef);
								m_BundlesLoaded.Remove(depBundleInfo.GetPath());
							}
						}
					}
				}

				if (CanUnloadBundle(mainBundleInfo.GetPath()) && bundleRef.RefCount <= 0)
				{
					ReferencePool.Release(bundleRef);
					m_BundlesLoaded.Remove(mainBundleInfo.GetPath());
				}
			}
		}

		/// <summary>
		/// 卸载所有未使用资源。
		/// </summary>
		/// <param name="isGCCollect"></param>
		public void UnloadAllUnused(bool isGCCollect)
		{
			List<ResBundleRef> tempList = new List<ResBundleRef>();
			foreach (KeyValuePair<string, ResBundleRef> pair in m_BundlesLoaded)
			{
				ResBundleRef bundleRef = pair.Value;
				if (CanUnloadBundle(pair.Key) && bundleRef.RefCount <= 0)
				{
					tempList.Add(bundleRef);
				}
			}

			foreach (ResBundleRef bundleRef in tempList)
			{
				ReferencePool.Release(bundleRef);
				m_BundlesLoaded.Remove(bundleRef.Name);
			}

			Resources.UnloadUnusedAssets();
			if (isGCCollect)
			{
				GC.Collect();
				GL.Flush();
			}
		}

		/// <summary>
		/// 卸载所有资源。
		/// </summary>
		/// <param name="isGCCollect"></param>
		public void UnloadAll(bool isGCCollect)
		{
			List<ResBundleRef> tempList = new List<ResBundleRef>();
			foreach (KeyValuePair<string, ResBundleRef> pair in m_BundlesLoaded)
			{
				ResBundleRef bundleRef = pair.Value;
				if (CanUnloadBundle(pair.Key))
				{
					tempList.Add(bundleRef);
				}
			}

			foreach (ResBundleRef bundleRef in tempList)
			{
				ReferencePool.Release(bundleRef);
				m_BundlesLoaded.Remove(bundleRef.Name);
			}

			if (isGCCollect)
			{
				GC.Collect();
			}

			Resources.UnloadUnusedAssets();
		}

		#region 卸载配置相关

		/// <summary>
		/// 将资源添加到不卸载列表。
		/// </summary>
		/// <param name="assetPath"></param>
		public void AddAssetDontUnload(string assetPath)
		{
			string realAssetPath = Manifest.GetRealAssetPath(assetPath, true);
			if (realAssetPath == null)
			{
				return;
			}

			ResBundleInfo bundleInfo = Manifest.GetBundleInfo(realAssetPath);
			if (bundleInfo != null)
			{
				m_AssetDontUnloadSet.Add(bundleInfo.GetPath());
			}
		}

		/// <summary>
		/// 将资源从不卸载列表移除。
		/// </summary>
		/// <param name="assetPath"></param>
		public void RemoveAssetDontUnload(string assetPath)
		{
			string realAssetPath = Manifest.GetRealAssetPath(assetPath, true);
			if (realAssetPath == null)
			{
				return;
			}

			ResBundleInfo bundleInfo = Manifest.GetBundleInfo(realAssetPath);
			if (bundleInfo != null)
			{
				if (m_AssetDontUnloadSet.Contains(bundleInfo.GetPath()))
				{
					m_AssetDontUnloadSet.Remove(bundleInfo.GetPath());
				}
			}
		}

		/// <summary>
		/// 清空不卸载列表。
		/// </summary>
		/// <param name="filter"></param>
		public void ClearAssetDontUnload(Predicate<string> filter = null)
		{
			m_AssetDontUnloadSet.Clear();
		}

		/// <summary>
		/// 是否可以卸载Bundle
		/// </summary>
		/// <param name="bundleName"></param>
		/// <returns></returns>
		private bool CanUnloadBundle(string bundleName)
		{
			if (string.IsNullOrEmpty(bundleName))
			{
				return false;
			}

			return !m_AssetDontUnloadSet.Contains(bundleName);
		}

		/// <summary>
		/// 是否可以卸载资源。
		/// </summary>
		/// <param name="realAssetPath"></param>
		/// <returns></returns>
		private bool CanUnloadAssetByRealAssetPath(string realAssetPath)
		{
			if (realAssetPath == null)
			{
				return false;
			}

			ResBundleInfo bundleInfo = Manifest.GetBundleInfo(realAssetPath);
			if (bundleInfo != null)
			{
				return !m_AssetDontUnloadSet.Contains(bundleInfo.GetPath());
			}

			return true;
		}

		/// <summary>
		/// 是否可以卸载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public bool CanUnloadAsset(string assetPath)
		{
			if (assetPath == null)
			{
				return false;
			}

			string realAssetPath = Manifest.GetRealAssetPath(assetPath, true);
			if (realAssetPath == null)
			{
				return false;
			}

			ResBundleInfo bundleInfo = Manifest.GetBundleInfo(realAssetPath);
			if (bundleInfo != null)
			{
				return !m_AssetDontUnloadSet.Contains(bundleInfo.GetPath());
			}

			return true;
		}

		#endregion

		/// <summary>
		/// 加载器更新。
		/// </summary>
		/// <param name="elapseSeconds"></param>
		/// <param name="realElapseSeconds"></param>
		public void Update(float elapseSeconds, float realElapseSeconds)
		{
		}

		/// <summary>
		/// 执行协程。
		/// </summary>
		/// <param name="routine"></param>
		private static void StartCoroutine(IEnumerator routine)
		{
			CoroutineComponent.Inst.StartCoroutine(routine);
		}

		/// <summary>
		/// 关闭加载器。
		/// </summary>
		public void Shutdown()
		{
			m_IsLoading = false;
		}
	}
}