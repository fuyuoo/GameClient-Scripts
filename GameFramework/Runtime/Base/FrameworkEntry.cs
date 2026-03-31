// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkEntry.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: FrameworkEntry 游戏框架层入口
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Base
{
    [DefaultExecutionOrder(-1)]
    public abstract class FrameworkEntry : MonoSingleton<FrameworkEntry>
    {
        [SerializeField]
        private int m_FrameRate = 30;
        [SerializeField]
        private float m_GameSpeed = 1f;
        [SerializeField]
        private bool m_EditorResMode = true;
        [SerializeField]
        private bool m_EditorCodeMode = true;
        [SerializeField]
        private bool m_NeverSleep = true;

        private Transform m_CacheTransform;
        private Action m_OnLowMemory;

        public int FrameRate
        {
            get
            {
                return m_FrameRate;
            }
            set
            {
                Application.targetFrameRate = m_FrameRate = value;
            }
        }

        public float GameSpeed
        {
            get => m_GameSpeed;
            set => m_GameSpeed = value;
        }

        public bool EditorResMode
        {
            get => m_EditorResMode;
            set => m_EditorResMode = value;
        }

        public bool EditorCodeMode
        {
            get => m_EditorCodeMode;
            set => m_EditorCodeMode = value;
        }

        public bool NeverSleep
        {
            get
            {
                return m_NeverSleep;
            }
            set
            {
                m_NeverSleep = value;
                Screen.sleepTimeout = value ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
            }
        }
        
        public Action OnLowMemory
        {
            get => m_OnLowMemory;
            set => m_OnLowMemory = value;
        }

        /// <summary>
        /// 框架入口。
        /// </summary>
        private void Awake()
        {
            if (m_CacheTransform == null)
            {
                m_CacheTransform = transform;
            }
            FrameworkManagerFactory.IsEditorRes = EditorResMode && Application.isEditor;
            FrameworkManagerFactory.IsEditorCode = EditorCodeMode && Application.isEditor;

            Debug.LogFormat("<color=#00FF00FF>[FrameworkUnity] Version： {0}</color>", FrameworkManagerFactory.Version);
            Debug.LogFormat("<color=#00FF00FF>[FrameworkUnity] Res Mode: {0}</color>", FrameworkManagerFactory.IsEditorRes ? "EditorResMode" : "AssetBundleResMode");
            Debug.LogFormat("<color=#00FF00FF>[FrameworkUnity] Code Mode: {0}</color>", FrameworkManagerFactory.IsEditorCode ? "EditorCodeMode" : "AssetBundleCodeMode");

            Application.lowMemory += OnApplicationLowMemory;
            OnInit();
        }

        /// <summary>
        /// 引擎初始化。
        /// </summary>
        private void Start()
        {
            OnStart();
        }

        /// <summary>
        /// 引擎更新。
        /// </summary>
        private void Update()
        {
            OnUpdate();
        }

        /// <summary>
        /// 引擎延迟更新。
        /// </summary>
        private void LateUpdate()
        {
            OnLateUpdate();
        }
        
        /// <summary>
        /// 子类实现初始化。
        /// </summary>
        protected abstract void OnInit();
        
        /// <summary>
        /// 子类实现启动。
        /// </summary>
        protected abstract void OnStart();
        
        /// <summary>
        /// 子类实现更新。
        /// </summary>
        protected abstract void OnUpdate();
        
        /// <summary>
        /// 子类实现延迟更新。
        /// </summary>
        protected abstract void OnLateUpdate();
        
        /// <summary>
        /// 引擎内存不足。
        /// </summary>
        private void OnApplicationLowMemory()
        {
            OnLowMemory?.Invoke();
        }
    }
}
