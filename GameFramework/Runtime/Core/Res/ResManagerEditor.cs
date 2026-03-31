// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResManagerEditor.cs
// Time:        2021-12-29 14:13:14
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResManagerEditor 编辑器下资源加载器
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Base;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace GameFramework.Core
{
	public class ResManagerEditor : FrameworkManagerBase<ResManagerEditor>, IResManager
	{
		private static Action<string> m_OnLoadAssetCallback;

		private readonly Dictionary<string, Object> m_AssetsCache;

		private readonly LinkedList<LoadAssetInfo> m_LoadAssetInfos;
		private readonly LinkedList<LoadSceneInfo> m_LoadSceneInfos;
		private readonly LinkedList<UnloadSceneInfo> m_UnloadSceneInfos = null;
		private readonly int m_LoadAssetCountPerFrame = 15;
		
		private IResService m_Service;
		private IResLoaderEditorService m_LoaderEditorService;

		public int MaxTaskCount { get; set; }
		public ResLoader Loader => null;

		public static Action<string> OnLoadAssetCallback
		{
			get => m_OnLoadAssetCallback;
			set => m_OnLoadAssetCallback = value;
		}

		public ResManagerEditor()
		{
			m_AssetsCache = new Dictionary<string, Object>();
			m_LoadAssetInfos = new LinkedList<LoadAssetInfo>();
			m_LoadSceneInfos = new LinkedList<LoadSceneInfo>();
			m_UnloadSceneInfos = new LinkedList<UnloadSceneInfo>();
		}

		/// <summary>
		/// 获取真实资源路径。
		/// </summary>
		/// <param name="assetName"></param>
		/// <returns></returns>
		private static string GetRealAssetPath(string assetName)
		{
			return string.Format("{0}{1}", ResConst.RootDir, assetName);
		}

		public void AddAssetDontUnload(uint id)
		{
			// Editor NOT TO USE
		}

		public void RemoveAssetDontUnload(string assetPath)
		{
			// Editor NOT TO USE
		}

		public void RemoveAssetDontUnload(uint id)
		{
			// Editor NOT TO USE
		}

		/// <summary>
		/// 加载文件
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		public byte[] LoadFile(string path)
		{
			if (path == null)
			{
				throw new FrameworkException("[Res] assetPath is empty.");
			}

			try
			{
				byte[] bytes = null;
				if (File.Exists(path))
				{
					bytes = File.ReadAllBytes(path);
				}

				return bytes;
			}
			catch (Exception e)
			{
				throw new FrameworkException(e.Message);
			}
		}

		/// <summary>
		/// 异步加载文件
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		public void LoadFileAsync(string path, Action<ResFileRequest> callback)
		{
			StartCoroutine(DoLoadFile(path, callback));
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
		/// 异步加载资源
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadAssetAsync(string assetPath, Action<ResAssetResult> callback, object userData)
		{
			LoadAssetAsync(assetPath, null, callback, userData);
		}

		public void LoadAssetAsync(int assetId, Action<ResAssetResult> callback)
		{
			LoadAssetAsync(assetId, callback, null);
		}

		public void LoadAssetAsync(int assetId, Action<ResAssetResult> callback, object userData)
		{
			if (m_Service == null)
			{
				callback?.Invoke(null);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			LoadAssetAsync(assetPath, callback, userData);
		}

		/// <summary>
		/// 异步加载资源
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		public void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback) where T : Object
		{
			LoadAssetAsync<T>(assetPath, callback, null);
		}

		/// <summary>
		/// 异步加载资源
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadAssetAsync<T>(string assetPath, Action<ResAssetResult> callback, object userData) where T : Object
		{
			LoadAssetAsync(assetPath, typeof(T), callback, userData);
		}

		public void LoadAssetAsync<T>(int assetId, Action<ResAssetResult> callback) where T : Object
		{
			LoadAssetAsync<T>(assetId, callback, null);
		}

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
		/// 异步加载资源
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		public void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback)
		{
			LoadAssetAsync(assetPath, type, callback, null);
		}

		/// <summary>
		/// 协程异步加载文件
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		/// <returns></returns>
		private IEnumerator DoLoadFile(string path, Action<ResFileRequest> callback)
		{
			ResFileRequest loadOperation = new ResFileRequest(path, ResLoadType.LoadFromFile);
			StartCoroutine(loadOperation.StartLoading());
			yield return loadOperation;
			callback?.Invoke(loadOperation);
		}

		/// <summary>
		/// 执行协程。
		/// </summary>
		/// <param name="routine"></param>
		private void StartCoroutine(IEnumerator routine)
		{
			CoroutineComponent.Inst.StartCoroutine(routine);
		}

		public string LoadFileString(string path)
		{
			return Encoding.UTF8.GetString(LoadFile(path));
		}

		public bool HasAssetLoaded(string assetPath)
		{
			return true;
		}

		public bool HasAssetLoaded(uint id)
		{
			return true;
		}

		public bool CanUnloadAsset(string assetPath)
		{
			return true;
		}

		public bool CanUnloadAsset(uint id)
		{
			return true;
		}

		public void AddAssetDontUnload(string assetPath)
		{
			// Editor NOT TO USE
		}

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		public void SetService(IResService service)
		{
			m_Service = service;
		}

		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="resLoaderEditorService"></param>
		public void SetResLoaderEditorService(IResLoaderEditorService resLoaderEditorService)
		{
			m_LoaderEditorService = resLoaderEditorService;
		}

		/// <summary>
		/// 初始化
		/// </summary>
		/// <param name="manifestHash"></param>
		/// <param name="callback"></param>
		public void Init(string manifestHash = null, Action<bool> callback = null)
		{
			callback?.Invoke(true);
		}

		/// <summary>
		/// 获取资源路径。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public string GetResPath(string assetPath)
		{
			return $"{Application.dataPath}/{ResConst.RootDirName}/{assetPath}";
		}

		/// <summary>
		/// 判断资源包是否存在。编辑器下直接返回true
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public bool HasAssetBundle(string path)
		{
			return true;
		}

		/// <summary>
		/// 加载资源包。编辑器下直接返回null
		/// </summary>
		/// <param name="path"></param>
		/// <param name="callback"></param>
		public void LoadAssetBundleAsync(string path, Action<ResBundleRef> callback)
		{
			callback?.Invoke(null);
		}

		/// <summary>
		/// 判断资源是否存在。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		public bool HasAsset(string assetPath)
		{
			string realAssetPath = GetRealAssetPath(assetPath);
			Object obj = m_LoaderEditorService.LoadMainAssetAtPath(realAssetPath);
			if (obj == null)
			{
				return false;
			}

			string[] labels = m_LoaderEditorService.GetLabels(obj);
			if (Array.IndexOf(labels, ResConst.IgnoreBuildLabel) >= 0)
			{
				return false;
			}
			return true;
		}

		/// <summary>
		/// 判断资源是否存在。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="optionalMD5"></param>
		/// <returns></returns>
		public bool HasAsset(string assetPath, string optionalMD5)
		{
			return HasAsset(assetPath);
		}

		/// <summary>
		/// 加载资源。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="type"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadAssetAsync(string assetPath, Type type, Action<ResAssetResult> callback, object userData)
		{
			if (string.IsNullOrEmpty(assetPath))
			{
				UnityEngine.Debug.LogError("[Res] Load assetPath is empty.");
				return;
			}

			if (callback == null)
			{
				UnityEngine.Debug.LogError("[Res] Load asset callback is empty.");
				return;
			}

			string realAssetPath = GetRealAssetPath(assetPath);
			if (m_OnLoadAssetCallback != null)
			{
				m_OnLoadAssetCallback.Invoke(realAssetPath);
			}
			if (!Application.isPlaying)
			{
				Object asset = m_LoaderEditorService.LoadAssetAtPath(realAssetPath, type);
				OnLoadAssetFinish(realAssetPath, asset, userData, callback);
				return;
			}
			m_LoadAssetInfos.AddLast(new LoadAssetInfo(realAssetPath, type, DateTime.Now, 0.0001f, callback, userData));
		}

		public void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback)
		{
			LoadAssetAsync(assetId, type, callback, null);
		}

		public void LoadAssetAsync(int assetId, Type type, Action<ResAssetResult> callback, object userData)
		{
			if (m_Service == null)
			{
				callback?.Invoke(null);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			LoadAssetAsync(assetPath, type, callback, userData);
		}

		/// <summary>
		/// 加载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		public void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback)
		{
			LoadSceneAsync(assetPath, callback, null);
		}

		/// <summary>
		/// 加载场景。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="callback"></param>
		/// <param name="userData"></param>
		public void LoadSceneAsync(string assetPath, Action<ResSceneResult> callback, object userData)
		{
			if (string.IsNullOrEmpty(assetPath))
			{
				UnityEngine.Debug.LogError("[Res] Load assetPath is empty.");
				return;
			}

			if (callback == null)
			{
				UnityEngine.Debug.LogError("[Res] Load asset callback is empty.");
				return;
			}

			string realAssetPath = GetRealAssetPath(assetPath);
			if (m_OnLoadAssetCallback != null)
			{
				m_OnLoadAssetCallback.Invoke(realAssetPath);
			}
			LoadSceneParameters parameters = new LoadSceneParameters();
			parameters.loadSceneMode = LoadSceneMode.Additive;
			AsyncOperation asyncOperation = m_LoaderEditorService.LoadSceneAsyncInPlayMode(realAssetPath, parameters);
			m_LoadSceneInfos.AddLast(new LoadSceneInfo(asyncOperation, realAssetPath, DateTime.Now, callback, userData));
		}

		public void LoadSceneAsync(int assetId, Action<ResSceneResult> callback)
		{
			LoadSceneAsync(assetId, callback, null);
		}

		public void LoadSceneAsync(int assetId, Action<ResSceneResult> callback, object userData)
		{
			if (m_Service == null)
			{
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
			if (string.IsNullOrEmpty(assetPath))
			{
				UnityEngine.Debug.LogError("[Res] Load assetPath is empty.");
				return;
			}

			if (callback == null)
			{
				UnityEngine.Debug.LogError("[Res] Load asset callback is empty.");
				return;
			}

			string realAssetPath = GetRealAssetPath(assetPath);
			AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(realAssetPath);
			if (asyncOperation == null)
			{
				return;
			}
			m_UnloadSceneInfos.AddLast(new UnloadSceneInfo(asyncOperation, realAssetPath, callback, userData));
		}

		public void UnloadScene(int assetId, Action<bool, object> callback)
		{
			UnloadScene(assetId, callback, null);
		}

		public void UnloadScene(int assetId, Action<bool, object> callback, object userData)
		{
			if (m_Service == null)
			{
				callback(false, userData);
				return;
			}
			string assetPath = m_Service.GetAssetPath(assetId);
			UnloadScene(assetPath, callback, userData);
		}

		/// <summary>
		/// 卸载资源。编辑器下直接返回
		/// </summary>
		/// <param name="assetPath"></param>
		public void UnloadAsset(string assetPath)
		{
			// Editor NOT TO USE
		}

		public void UnloadAsset(int assetId)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// 卸载资源。编辑器下直接返回
		/// </summary>
		/// <param name="id"></param>
		public void UnloadAsset(uint id)
		{
			// Editor NOT TO USE
		}

		/// <summary>
		/// 卸载所有资源。编辑器下直接返回
		/// </summary>
		/// <param name="isGCCollect"></param>
		public void UnloadAllUnused(bool isGCCollect)
		{
			// Editor NOT TO USE
		}

		/// <summary>
		/// 卸载所有资源。编辑器下直接返回
		/// </summary>
		/// <param name="isGCCollect"></param>
		public void UnloadAll(bool isGCCollect)
		{
			// Editor NOT TO USE
		}

		/// <summary>
		/// 销毁对象。
		/// </summary>
		/// <param name="obj"></param>
		public void DestroyObject(Object obj)
		{
			UnityEngine.Object.Destroy(obj);
		}

		/// <summary>
		/// 更新资源管理器。
		/// </summary>
		/// <exception cref="FrameworkException"></exception>
		public void Update()
		{
			if (m_LoadAssetInfos.Count > 0)
			{
				int count = 0;
				LinkedListNode<LoadAssetInfo> current = m_LoadAssetInfos.First;
				while (current != null && count < m_LoadAssetCountPerFrame)
				{
					LoadAssetInfo loadInfo = current.Value;
					float elapseSeconds = (float)(DateTime.Now - loadInfo.StartTime).TotalSeconds;
					if (elapseSeconds >= loadInfo.DelaySeconds)
					{
						Object asset = GetCachedAsset(loadInfo.AssetPath);
						if (asset == null)
						{
							if (loadInfo.AssetType != null)
							{
								asset = m_LoaderEditorService.LoadAssetAtPath(loadInfo.AssetPath, loadInfo.AssetType);
							}
							else
							{
								asset = m_LoaderEditorService.LoadMainAssetAtPath(loadInfo.AssetPath);
							}

							if (asset != null)
							{
								m_AssetsCache.Add(loadInfo.AssetPath, asset);
							}
						}
						try
						{
							OnLoadAssetFinish(loadInfo.AssetPath, asset, loadInfo.UserData, loadInfo.Callback);
						}
						catch (Exception e)
						{
							Debug.LogError(loadInfo.AssetPath);
							throw new FrameworkException(e.ToString());
						}
						finally
						{
							LinkedListNode<LoadAssetInfo> next = current.Next;
							m_LoadAssetInfos.Remove(loadInfo);
							current = next;
							count++;
						}
					}
					else
					{
						current = current.Next;
					}
				}
			}

			if (m_LoadSceneInfos.Count > 0)
			{
				LinkedListNode<LoadSceneInfo> current = m_LoadSceneInfos.First;
				while (current != null)
				{
					LoadSceneInfo loadSceneInfo = current.Value;
					if (loadSceneInfo.AsyncOperation.isDone)
					{
						try
						{
							if (loadSceneInfo.AsyncOperation.allowSceneActivation)
							{
								if (loadSceneInfo.Callback != null)
								{
									Scene scene = SceneManager.GetSceneByName(ResUtility.GetSceneName(loadSceneInfo.AssetPath));
									loadSceneInfo.Callback?.Invoke(ResSceneResult.Create(loadSceneInfo.AssetPath, scene, true, null, loadSceneInfo.UserData));
								}
							}
							else
							{
								loadSceneInfo.Callback?.Invoke(ResSceneResult.Create(loadSceneInfo.AssetPath, default, false, "load scene failure", loadSceneInfo.UserData));
							}
						}
						catch (Exception e)
						{
							throw new FrameworkException($"Load scene: {loadSceneInfo.AssetPath} failure, Exception: {e}");
						}
						finally
						{
							LinkedListNode<LoadSceneInfo> next = current.Next;
							m_LoadSceneInfos.Remove(loadSceneInfo);
							current = next;
						}
					}
					else
					{
						current = current.Next;
					}
				}
			}

			if (m_UnloadSceneInfos.Count > 0)
			{
				LinkedListNode<UnloadSceneInfo> current = m_UnloadSceneInfos.First;
				while (current != null)
				{
					UnloadSceneInfo unloadSceneInfo = current.Value;
					if (unloadSceneInfo.AsyncOperation.isDone)
					{
						try
						{
							if (unloadSceneInfo.AsyncOperation.allowSceneActivation)
							{
								unloadSceneInfo.Callback?.Invoke(true, unloadSceneInfo.UserData);
							}
							else
							{
								unloadSceneInfo.Callback?.Invoke(false, unloadSceneInfo.UserData);
							}
						}
						catch (Exception e)
						{
							throw new FrameworkException($"Unload scene: {unloadSceneInfo.AssetPath} failure, Exception: {e}");
						}
						finally
						{
							LinkedListNode<UnloadSceneInfo> next = current.Next;
							m_UnloadSceneInfos.Remove(unloadSceneInfo);
							current = next;
						}
					}
					else
					{
						current = current.Next;
					}
				}
			}
		}

		/// <summary>
		/// 资源加载完成。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="asset"></param>
		/// <param name="userData"></param>
		/// <param name="callback"></param>
		private void OnLoadAssetFinish(string assetPath, UnityEngine.Object asset, object userData, Action<ResAssetResult> callback)
		{
			if (asset != null)
			{
				ResAssetResult assetResult = ResAssetResult.Create(assetPath, asset, true, null, userData);
				callback?.Invoke(assetResult);
			}
			else
			{
				string error = $"[Res] Load assetPath: {assetPath} failure.";
				UnityEngine.Debug.LogErrorFormat(error);
				ResAssetResult assetResult = ResAssetResult.Create(assetPath, null, false, error, userData);
				callback.Invoke(assetResult);
			}
		}

		/// <summary>
		/// 管理器更新
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			Update();
		}

		/// <summary>
		/// 获取缓存的Asset对象。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <returns></returns>
		private UnityEngine.Object GetCachedAsset(string assetPath)
		{
			if (string.IsNullOrEmpty(assetPath))
			{
				return null;
			}

			UnityEngine.Object asset = null;
			if (m_AssetsCache.TryGetValue(assetPath, out asset))
			{
				return asset;
			}

			return null;
		}

		/// <summary>
		/// 加载Asset信息。
		/// </summary>
		private struct LoadAssetInfo
		{
			private readonly string m_AssetPath;
			private readonly Type m_AssetType;
			private readonly DateTime m_StartTime;
			private readonly float m_DelaySeconds;
			private readonly Action<ResAssetResult> m_Callback;
			private readonly object m_UserData;

			public LoadAssetInfo(string assetPath, Type assetType, DateTime startTime, float delaySeconds, Action<ResAssetResult> callback, object userData)
			{
				m_AssetPath = assetPath;
				m_AssetType = assetType;
				m_StartTime = startTime;
				m_DelaySeconds = delaySeconds;
				m_Callback = callback;
				m_UserData = userData;
			}

			public string AssetPath
			{
				get { return m_AssetPath; }
			}

			public Type AssetType
			{
				get { return m_AssetType; }
			}

			public DateTime StartTime
			{
				get { return m_StartTime; }
			}

			public float DelaySeconds
			{
				get { return m_DelaySeconds; }
			}

			public Action<ResAssetResult> Callback
			{
				get { return m_Callback; }
			}

			public object UserData
			{
				get { return m_UserData; }
			}
		}

		/// <summary>
		/// 场景加载信息
		/// </summary>
		private struct LoadSceneInfo
		{
			private readonly AsyncOperation m_AsyncOperation;
			private readonly string m_AssetPath;
			private readonly DateTime m_StartTime;
			private readonly Action<ResSceneResult> m_Callback;
			private readonly object m_UserData;

			public LoadSceneInfo(AsyncOperation asyncOperation, string assetPath, DateTime startTime,
					Action<ResSceneResult> callback, object userData)
			{
				m_AsyncOperation = asyncOperation;
				m_AssetPath = assetPath;
				m_StartTime = startTime;
				m_Callback = callback;
				m_UserData = userData;
			}

			public AsyncOperation AsyncOperation
			{
				get { return m_AsyncOperation; }
			}

			public string AssetPath
			{
				get { return m_AssetPath; }
			}

			public DateTime StartTime
			{
				get { return m_StartTime; }
			}

			public Action<ResSceneResult> Callback
			{
				get { return m_Callback; }
			}

			public object UserData
			{
				get { return m_UserData; }
			}
		}

		/// <summary>
		/// 场景卸载信息
		/// </summary>
		private struct UnloadSceneInfo
		{
			private readonly AsyncOperation m_AsyncOperation;
			private readonly string m_AssetPath;
			private readonly Action<bool, object> m_Callback;
			private readonly object m_UserData;

			public UnloadSceneInfo(AsyncOperation asyncOperation, string assetPath, Action<bool, object> callback,
					object userData)
			{
				m_AsyncOperation = asyncOperation;
				m_AssetPath = assetPath;
				m_Callback = callback;
				m_UserData = userData;
			}

			public AsyncOperation AsyncOperation
			{
				get { return m_AsyncOperation; }
			}

			public string AssetPath
			{
				get { return m_AssetPath; }
			}

			public Action<bool, object> Callback
			{
				get { return m_Callback; }
			}

			public object UserData
			{
				get { return m_UserData; }
			}
		}

		protected override void OnInit()
		{
		}

		protected override void OnClear()
		{
			m_OnLoadAssetCallback = null;
		}
	}
}