// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameMainController.cs
// Tag:         游戏全局管理器。
// Time:        2025-09-15 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameMainController 游戏框架主控制器。
// ========================================================================

using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;

namespace GameFramework.Logic
{
    public class GameMainController : FrameworkEntry
    {
        private static ILog log;
        private static bool s_IsStart = false;
        private static ProcedureBase m_FirstProcedure;
        public static bool IsStart => s_IsStart;

        /// <summary>
        /// 是否是离线登录模式（跳过服务器验证，直接进入主界面）。
        /// </summary>
        [SerializeField] private bool _offlineLogin = false;

        public static bool OfflineLogin;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void OnRuntimeInitialized()
        {
            if (Context.IsLogger)
                GameLog.Registry(new FileLogFactory());

            log = GameLog.GetLogger(typeof(GameMainController));
        }

#if ODIN_INSPECTOR && UNITY_EDITOR
        private void OnDebugLevelChanged()
        {
            GameLog.Level = DebugLevel;
        }

        [Sirenix.OdinInspector.OnValueChanged("OnDebugLevelChanged")]
#endif
        [SerializeField]
        private LogLevelType DebugLevel = LogLevelType.ALL;

        /// <summary>
        /// 初始化流程。
        /// </summary>
        private void InitProcedure()
        {
            List<ProcedureBase> procedures = new List<ProcedureBase>
            {
                new ProcedureLauncher(),
                new ProcedurePreload(),
                new ProcedureCheckCache(),
                new ProcedureInitSDK(),
                new ProcedureResUpdate(),
                new ProcedureAdapter(),
                new ProcedureGamePlay()
            };

            GameProcedure.Init(GameFsm.Manager, procedures.ToArray());
        }

        /// <summary>
        /// 开始游戏。
        /// </summary>
        /// <exception cref="FrameworkException"></exception>
        public void StartGame()
        {
            OnLowMemory = null;
            OnLowMemory += OnDefaultLowMemory;

            try
            {
                InitProcedure();
                GameProcedure.StartProcedure(typeof(ProcedureLauncher));
            }
            catch (FrameworkException ex)
            {
                log.Error("StartGame", ex);
            }
        }

        /// <summary>
        /// 初始化。
        /// </summary>
        protected override void OnInit()
        {
            OfflineLogin = _offlineLogin;
            GameLog.Level = DebugLevel;

            if (DebugLevel < LogLevelType.INFO)
                CYAudioTool.CYSoundComponent.LogLevel = CYAudioTool.ShowLogLevel.All;
            else if (DebugLevel < LogLevelType.OFF)
                CYAudioTool.CYSoundComponent.LogLevel = CYAudioTool.ShowLogLevel.Error;
            else
                CYAudioTool.CYSoundComponent.LogLevel = CYAudioTool.ShowLogLevel.None;

            GameManager.Init();
            DontDestroyOnLoad(this);

#if !UNITY_WEBGL
            var airTest = Resources.Load<GameObject>("Prefab/AirTest");
            if (airTest != null)
                Instantiate(airTest).transform.SetParent(transform, false); ;
#endif

            var cySound = Resources.Load<GameObject>("Prefab/CYSound");
            if (cySound != null)
                Instantiate(cySound).transform.SetParent(transform, false); ;

            if (Application.isMobilePlatform)
            {
                var vibrate = Resources.Load<GameObject>("Prefab/VibrationController");
                if (vibrate != null)
                    Instantiate(vibrate).transform.SetParent(transform, false);
            }

            // add yourself plugins here
        }

        /// <summary>
        /// 启动初始化。
        /// </summary>
        protected override void OnStart()
        {
            StartGame();
            s_IsStart = true;
        }

        /// <summary>
        /// 更新。
        /// </summary>
        protected override void OnUpdate()
        {
            GameManager.Update();
        }

        /// <summary>
        /// 延迟更新。
        /// </summary>
        protected override void OnLateUpdate()
        {
            // GameManager.LateUpdate();
        }

        private void OnDefaultLowMemory()
        {
            log.Warn("Low memory reported...");
            IPoolManager poolManager = FrameworkManagerFactory.Inst.GetManager<PoolManager>();
            if (poolManager != null)
            {
                poolManager.ReleaseAllUnused();
            }

            IResManager resManager = FrameworkManagerFactory.Inst.GetManager<ResManager>();
            if (resManager != null)
            {
                resManager.UnloadAllUnused(true);
            }
        }

        /// <summary>
        /// 销毁。
        /// </summary>
        protected override void OnDestroy()
        {
            s_IsStart = false;
        }

        /// <summary>
        /// 暂停游戏。
        /// </summary>
        /// <param name="pause"></param>
        protected void OnApplicationPause(bool pause)
        {
            GameEvent.DispatchEvent(CE_OnPause.ID, new CE_OnPause() { isPause = pause });
        }

        /// <summary>
        /// 游戏进入后台时执行该方法 pause为true 切换回前台时pause为false
        /// </summary>
        /// <param name="focus"></param>
        protected void OnApplicationFocus(bool focus)
        {
            GameEvent.DispatchEvent(CE_OnPause.ID, new CE_OnPause() { isPause = !focus });
        }

        /// <summary>
        /// 退出应用。
        /// </summary>
        protected void OnApplicationQuit()
        {
            GameEvent.DispatchEvent(CE_GameClientQuit.ID, null);
        }
    }
}