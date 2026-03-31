// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameManager.cs
// Tag:         游戏全局管理器。
// Time:        2025-09-15 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameManager 游戏全局管理器。
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameFramework.Logic
{
	public static class GameManager
	{
        /// <summary>
        /// 管理器工厂列表。
        /// </summary>
        private static readonly List<IManagerFactory> s_Factories = new();

		/// <summary>
        /// 游戏框架所在的场景编号。
        /// </summary>
        internal const int StartSceneId = 0;
        
        /// <summary>
        /// 获取指定类型的管理器工厂。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T GetFactory<T>() where T : class
        {
            return s_Factories.Find(x => x.GetType() == typeof(T)) as T;
        }

        /// <summary>
        /// 获取指定类型的管理器工厂。
        /// </summary>
        /// <param name="factoryType"></param>
        /// <returns></returns>
        public static IManagerFactory GetFactory(Type factoryType)
        {
            return s_Factories.Find(x => x.GetType() == factoryType);
        }

        /// <summary>
        /// 注册工厂管理器。
        /// </summary>
        /// <param name="factory"></param>
        public static void RegisterFactory(IManagerFactory factory)
        {
            if (s_Factories.Contains(factory))
            {
                Debug.LogErrorFormat("[GameManager] {0} Factory type repeat register!", factory.GetType().FullName);
                return;
            }
            s_Factories.Add(factory);
            factory.Init();
        }
        
        /// <summary>
        /// 初始化游戏框架。
        /// </summary>
        public static void Init()
        {
            RegisterFactory(FrameworkManagerFactory.Inst);
        }

        /// <summary>
        /// 游戏工厂更新。
        /// </summary>
        public static void Update()
        {
            if (s_Factories == null || s_Factories.Count <= 0)
            {
                return;
            }
            int i = 0;
            while (i < s_Factories.Count)
            {
                IManagerFactory factory = s_Factories[i];
                factory.Update(Time.deltaTime, Time.unscaledDeltaTime);
                i++;
            }
        }
        
        /// <summary>
        /// 关闭游戏框架。
        /// </summary>
        /// <param name="shutdownType">关闭游戏框架类型。</param>
        public static void Shutdown(ShutdownType shutdownType)
        {
            GameLog.Info("Shutdown Framework ({0})...", shutdownType.ToString());
            foreach (var factory in s_Factories)
            {
                factory.Clear(shutdownType);
            }
            s_Factories.Clear();

            if (shutdownType == ShutdownType.None)
            {
                return;
            }
            if (shutdownType == ShutdownType.Restart)
            {
                SceneManager.LoadScene(StartSceneId);
                return;
            }
            if (shutdownType == ShutdownType.Quit)
            {
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
            }
        }
	}
}