using System;
using System.Collections;
using com.cyou.plugin.renderadapter;
using Game.Core;
using GameFramework.Core;
using GameFramework.Logic;
using TcpSocket;
using UnityEngine;

namespace HotFix_Project
{
    public class GameInitController
    {
        /// <summary>
        /// 初始化，由游戏框架层反射调用。
        /// </summary>
        public static void Init()
        {
            TcpSocketAdapter.SetHelpers();
            try
            {
                CoroutineComponent.Inst.StartCoroutine(TableManager.CopyTableZip(InitData()));
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to start InitData coroutine: " + e.Message);
            }
        }

        /// <summary>
        /// 初始化数据。
        /// </summary>
        /// <returns></returns>
        public static IEnumerator InitData()
        {
            // 初始化调试
            InitService();
            // todo 初始化系统 待优化
            yield return InitTempSystem();
            // 初始化工厂
            InitFactory();

            // 初始化调试
            InitDebugger();

            // 等待一帧
            yield return null;

            // 本地模式：直接进入主场景
            if (GameMainController.OfflineLogin)
            {
                Debug.Log("[GameInitController] 离线登录模式：跳过登录，直接进入主场景");
                InitLocalModePlayerData();
                SceneController.Inst.ChangeSceneLogic<MainScene>();
            }
            else
            {
                // 进入登录场景
                SceneController.Inst.ChangeSceneLogic<LoginScene>();
            }
        }

        /// <summary>
        /// 本地模式：初始化模拟玩家数据
        /// </summary>
        private static void InitLocalModePlayerData()
        {
            // 创建模拟的玩家基础信息
            var playerInfo = new PBPlayerInfo
            {
                PlatformID = 10001,
                NickName = "LocalPlayer",
                Level = 1,
                AreaID = 1,
                MoneyData = new PBPlayerMoneyInfo
                {
                    Gold = 10000,
                    Diamon = 1000,
                    Power = 100,
                    Refined = 0,
                    Hallows = 0,
                    GuildCoin = 0
                }
            };

            GlobalDataMgr.Inst.playerBaseInfo = playerInfo;
            GlobalDataMgr.Inst.curWebServerId = 1;
            Debug.Log("[GameInitController] 本地模式：玩家数据初始化完成");
        }

        /// <summary>
        /// 初始化调试。
        /// </summary>
        private static void InitDebugger()
        {
            if (Context.IsOpenGM)
            {
                GameUISystem.Inst.CreateUIAsync(UIID.UI_Test);
            }
            if (Context.IsLogger && !Application.isEditor)
            {
            }
        }

        /// <summary>
        /// 初始化服务。
        /// </summary>
        private static void InitService()
        {
            GamePrefs.SetService(new PrefsService());
            GameRes.SetService(new ResService());
            GameLocalization.SetService(new LocalizationService());
            GameAudio.SetService(new AudioService());
        }

        /// <summary>
        /// 初始化临时系统。todo 项目可根据需要自行优化掉这部分。
        /// </summary>
        private static IEnumerator InitTempSystem()
        {
            // 01: todo 网络模块，待优化
            CoreModuleManager.Instance.Startup();

            // 10: 初始化shader
            yield return GameShaderSystem.Inst.InitSystem();
            // 11: UI模块
            yield return GameUISystem.Inst.InitSystem();
            // 12: 网络模块 // 游戏服务器网络模块，用来控制连接/断开 游戏服务器
            GameNetWorkSystem.Inst.InitSystem(new GameObject("Net_Game"));
            yield return null;
            // 13: 数据容器初始化
            GameContainerManager.Init();
            // 14：登录+重连相关， 调转到对应类，备注了优化方式
            ClientNetworkManager.Inst.Init();
            LoginManager.Inst.InitSystem();

            IPlatformAdapter.RegisterLogFunc(RendererEngineLogCallback);
            IPlatformAdapter.Instance.GetCurrentDeviceInfo();
        }

        private static void RendererEngineLogCallback(string logMsg, LogModule.LOG_TYPE logType)
        {
            switch (logType)
            {
                case LogModule.LOG_TYPE.DEGUG_LOG:
                    GameLog.Debug(logMsg);
                    break;
                case LogModule.LOG_TYPE.INFO_LOG:
                    GameLog.Info(logMsg);
                    break;
                case LogModule.LOG_TYPE.WARNING_LOG:
                    GameLog.LogWarning(logMsg);
                    break;
                case LogModule.LOG_TYPE.ERROR_LOG:
                    GameLog.LogError(logMsg);
                    break;
                default:
                    GameLog.Debug(logMsg);
                    break;
            }
        }

        /// <summary>
        /// 初始化工厂。
        /// </summary>
        private static void InitFactory()
        {
            GameManager.RegisterFactory(GameManagerFactory.Inst);
        }

        /// <summary>
        /// 清理。
        /// </summary>
        public static void Clear()
        {
        }
    }
}