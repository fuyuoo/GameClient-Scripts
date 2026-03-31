using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace GameFramework.Core
{
    public sealed class EffectManager : FrameworkManagerBase<EffectManager>, IEffectManager
    {
		//特效的GameObject缓存队列
		private readonly Dictionary<string, List<GameObject>> effectObjDic = new Dictionary<string, List<GameObject>>();
		private readonly HashSet<string> invideAsyncEffectObjHash = new HashSet<string>();
		private readonly ObjectPool<AsyncCreateEffectData> m_AsyncCreateEffectDataObjectPool = new(() => new AsyncCreateEffectData(), null,
			(a) => a.Init(null, null));
		private readonly ObjectPool<AsyncCreateSceneEffectData> m_AsyncSceneEffectDataObjectPool = new(() => new AsyncCreateSceneEffectData(),null,
			(a) => a.Init(null, -1, "", null, null));

		private int m_Timer = 0;
		/// <summary>
		/// 上次清理时间。
		/// </summary>
		private float m_LastCleanTime = 0f;

		public void CreateUIEffectAsync(int assetId, Transform parent, Action<Object> callback)
		{
			AsyncCreateEffectData asyncCreateEffectData = m_AsyncCreateEffectDataObjectPool.Get();
			asyncCreateEffectData.Init(parent, callback);
			GameRes.LoadAssetAsync<GameObject>(assetId, (result) =>
			{
				OnEffectCreateFinished(result.asset, result.assetPath, result.userData);
			}, asyncCreateEffectData);
		}

		/// <summary>
		/// 异步加载特效接口
		/// </summary>
		/// <param name="assetPath">特效名称</param>
		/// <param name="parent">父节点</param>
		/// <param name="callback">回掉函数</param>
		public void CreateUIEffectAsync(string assetPath, Transform parent, Action<UnityEngine.Object> callback)
        {
	        AsyncCreateEffectData asyncCreateEffectData = m_AsyncCreateEffectDataObjectPool.Get();
	        asyncCreateEffectData.Init(parent, callback);
	        GameRes.LoadAssetAsync<GameObject>(assetPath, (result) =>
	        {
		        OnEffectCreateFinished(result.asset, result.assetPath, result.userData);
	        }, asyncCreateEffectData);
        }

		/// <summary>
		/// 异步加载完成的回掉
		/// </summary>
		/// <param name="obj">asset</param>
		/// <param name="assetPath">param</param>
		/// <param name="param">param</param>
		private void OnEffectCreateFinished(UnityEngine.Object obj, string assetPath, System.Object param)
        {
            AsyncCreateEffectData asyncEffectData = param as AsyncCreateEffectData;
            GameObject instGObj = null;
			if (null != asyncEffectData)
			{
				if (null != asyncEffectData.Parent)
				{
					instGObj = GameObject.Instantiate(obj, asyncEffectData.Parent) as GameObject;
					instGObj.transform.localScale = Vector3.one;
					instGObj.transform.localRotation = Quaternion.identity;
					instGObj.transform.localPosition = Vector3.zero;
					asyncEffectData.Callback?.Invoke(instGObj);
				}
				m_AsyncCreateEffectDataObjectPool.Release(asyncEffectData);
			}
			else
			{
				GameLog.LogError("asyncEffectData is null " + assetPath);
			}
            if (!effectObjDic.ContainsKey(assetPath))
                effectObjDic.Add(assetPath, new List<GameObject>() { instGObj });
            else
                effectObjDic[assetPath].Add(instGObj);
        }

		/// <summary>
		/// 清理队列
		/// </summary>
		private void InvideCacheClear()
        {
            if (effectObjDic.Count > 0)
            {
                invideAsyncEffectObjHash.Clear();
                foreach (var item in effectObjDic)
                {
                    if (item.Value.Count <= 0)
                        invideAsyncEffectObjHash.Add(item.Key);
                }
                foreach (var item in invideAsyncEffectObjHash)
                {
                    effectObjDic.Remove(item);
                }
            }
        }

        protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
        {
	        m_LastCleanTime += unscaledDeltaTime;
	        if (m_LastCleanTime >= 1.0f)
	        {
		        m_LastCleanTime = 0f;
		        m_Timer++;
		        if (m_Timer > 10)
		        {
			        m_Timer = 0;
			        InvideCacheClear();
		        }
		        if (effectObjDic.Count > 0)
		        {
			        foreach (var item in effectObjDic)
			        {
				        //int invideCount = item.Value.RemoveAll(a => a == null);
				        //for (int i = 0; i < invideCount; i++)
				        //{
				        //    AssetBundlePoolSystem.Inst.UnLoadAssetByBundleName(GameAssetType.Effect, item.Key);
				        //}
				        for (int i = item.Value.Count - 1; i >= 0; i--)
				        {
					        if (null == item.Value[i])
					        {
						        item.Value.RemoveAt(i);
						        // res todo
						        // AssetBundlePoolSystem.Inst.UnLoadAssetByBundleName(GameAssetType.Effect, item.Key);
					        }
				        }
			        }
		        }
	        }
        }
		
        protected override void OnInit()
        {
        }

        protected override void OnClear()
        {
        }
	}
}
