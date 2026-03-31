// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GeneralGameObject.cs
// Time:        2022-08-09 16:52:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: GeneralGameObject
// ========================================================================

using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;

namespace GameFramework.Logic
{
    [RefTypeProperty(50)]
    public class GeneralGameObject : ObjectBase
    {
        private static readonly Vector3 s_UnspawnPos = new Vector3(100000, 0, 0);

        private GameObject m_GameObject;
        private Transform m_Transform;
        private bool m_IsOptimize;

        public GameObject gameObject
        {
            get => m_GameObject;
            protected set => m_GameObject = value;
        }

        public Transform transform
        {
            get => m_Transform;
            protected set => m_Transform = value;
        }

        public bool IsOptimize => m_IsOptimize;

        /// <summary>
        /// 创建通用对象池对象。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="target"></param>
        /// <param name="isOptimize"></param>
        /// <returns></returns>
        public static GeneralGameObject Create(string name, object target, bool isOptimize = false)
        {
            GeneralGameObject obj = ReferencePool.Acquire<GeneralGameObject>();
            obj.Initialize(name, target);
            obj.m_IsOptimize = isOptimize;

            return obj;
        }

        public override void Clear()
        {
            base.Clear();
            m_GameObject = null;
            m_Transform = null;
            m_IsOptimize = false;
        }

        /// <summary>
        /// 资源被Spawn事件。
        /// </summary>
        protected internal override void OnSpawn()
        {
            base.OnSpawn();
            
            // Log.Info($"OnSpawn GameObjectName={Name}");

            gameObject = Target as GameObject;
            if (gameObject != null)
            {
                transform = gameObject.transform;
                if (!IsOptimize)
                {
                    if (!gameObject.activeSelf)
                    {
                        gameObject.SetActive(true);
                    }
                }
                // todo 用法不对，待删除
                if (gameObject.TryGetComponent<IPooled>(out var p)) p.OnSpawn();
            }
            else
            {
                GameLog.LogError("[GeneralGameObject] pool target is invalid");
            }
        }

        /// <summary>
        /// 资源被Unspawn事件。
        /// </summary>
        protected internal override void OnUnspawn()
        {
            base.OnUnspawn();
            
            if (gameObject == null)
            {
                GameLog.LogError($"[GeneralGameObject] The gameObject has been destroyed, {Name}");
                return;
            }
            if (gameObject.TryGetComponent<IPooled>(out var p)) p.OnDespawn();

            if (!IsOptimize)
            {
                if (gameObject.activeSelf)
                {
                    gameObject.SetActive(false);
                }
            }
            else
            {
                transform.position = s_UnspawnPos;
            }
            transform.SetParent(PoolComponent.Inst.CachedTransform, false);
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        /// <param name="isShutdown"></param>
        protected internal override void Release(bool isShutdown)
        {
            if (gameObject)
            {
                if (!isShutdown)
                {
                    UnityEngine.Object.Destroy(gameObject);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(gameObject);
                }
            }
            PoolComponent.Inst.UnloadAsset(Name);
        }
    }
}
