// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResSceneResult.cs
// Time:        2022-04-22 11:22:08
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ResSceneResult 场景加载结果 支持引用池对象需继承接口IReference 需实现Clear接口
// ========================================================================

using GameFramework.Base;
using UnityEngine.SceneManagement;

namespace GameFramework.Core
{
    public class ResSceneResult : IReference
    {
        private static readonly IResManager s_ResManager;

        static ResSceneResult()
        {
            s_ResManager = GameRes.Manager;
        }

        private Scene m_Scene;

        private bool m_IsDone;
        private string m_AssetPath;
        private string m_Error;

        private object m_UserData;
        private bool m_CanClear = false;

        public Scene scene => m_Scene;
        public bool isDone => m_IsDone;
        public string assetPath => m_AssetPath;
        public string error => m_Error;
        public object userData => m_UserData;

        public bool isValid => m_Scene.IsValid();

        /// <summary>
        /// 释放资源。
        /// </summary>
        public void Release()
        {
            if (isValid && s_ResManager != null)
            {
                s_ResManager.UnloadAsset(assetPath);
            }

            if (m_CanClear)
            {
                ReferencePool.Release(this);
            }
        }

        public static ResSceneResult Create(string assetPath, Scene scene, bool isDone, string error,
            object userData = null)
        {
            ResSceneResult assetResult = ReferencePool.Acquire<ResSceneResult>();
            assetResult.m_IsDone = isDone;
            assetResult.m_AssetPath = assetPath;
            assetResult.m_Scene = scene;
            assetResult.m_Error = error;
            assetResult.m_UserData = userData;
            assetResult.m_CanClear = true;

            return assetResult;
        }

        public void Clear()
        {
            m_CanClear = false;
            m_Scene = default;
            m_AssetPath = null;
            m_Error = null;
            m_IsDone = false;
        }
    }
}