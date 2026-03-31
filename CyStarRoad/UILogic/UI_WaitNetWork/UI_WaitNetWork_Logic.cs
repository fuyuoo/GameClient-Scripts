using UnityEngine;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using System;
using GameFramework.Core;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
    public partial class UI_WaitNetWork_Logic : GameFramework.Logic.BaseUILogic
    {
		#region ===== 字段，属性 定义 ==================================
        private int m_waitTime = 10; // 10秒后如果本UI还存在，则提示网络断开，让玩家重新启动游戏或者重新连接！
        private long m_waitTimeListenerGUID = -1L;
        #endregion

        #region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。
        public void Awake(BaseUI ui)
        {
            base.InitUILogic(ui);
            ui.PlayUIInAnim();
            m_waitTime = TableGameConfig.GetWaitTime();
			BackImg_0_img.color = new Color(0f, 0f, 0f, 0.5f);
            GameTimer.RemoveUpdateListener(m_waitTimeListenerGUID);
            m_waitTimeListenerGUID = GameTimer.AddTimeUpdateListenerDepend(m_waitTime, 1, TimeType.scaledTime, gameObject, (e) =>
            {
                GameUISystem.Inst.RemoveUIPlayOutAnim(UIID.UI_WaitNetWork);
                //UI_NoticeTipsUP_Logic.Inst.PopTips(GameLocalization.GetText(1000311));
                e.StopAndRemove();
            });

        }
        public void Start()
        {
            // TODO.....
        }
        public override void OnAsyncCompleted(string abName, object param)
        {
            if (param is not UI_ReConnect_Data data)
            {

                return;
            }
            if (!data.reConnect)
            {
                load_0_go.SetActive(false);
                text_1_go.SetActive(false);
            }

        }
        public void OnDestroy()
        {
            GameTimer.RemoveUpdateListener(m_waitTimeListenerGUID);
            base.ClearUILogic();//手动释放一下绑定。
        }
        #endregion

        #region ===== 公有方法 ================================================       
        /// <summary>
        /// 刷新菊花时间
        /// </summary>
        public void RefreshTimer()
        {
            GameTimer.RemoveUpdateListener(m_waitTimeListenerGUID);
            m_waitTimeListenerGUID = GameTimer.AddTimeUpdateListenerDepend(m_waitTime, 1, TimeType.scaledTime, gameObject, (e) =>
            {
                GameUISystem.Inst.RemoveUIPlayOutAnim(UIID.UI_WaitNetWork);
                //UI_NoticeTipsUP_Logic.Inst.PopTips(GameLocalization.GetText(1000311));

                //清理消息缓存
                GameNetWorkSystem.Inst.noSendCachePackets.Clear();
                GameNetWorkSystem.Inst.GetCacheLastSendPacketInfo().messageID = 0;
                GameNetWorkSystem.Inst.GetCacheLastSendPacketInfo().message = null;
                try
                {
                    GameLog.Log($"====>> UI_WaitNetWork_Logic, RefreshTimer, DeConnectToGameServer");
                    ClientNetworkManager.Inst.SetDisconnectReason(ClientNetworkManager.DisconnectReason.LostConnection);
                    if (GameNetWorkSystem.Inst.IsSocketConnect)
                    {
                        GameNetWorkSystem.Inst.DeConnectToGameServer();
                    }
                    else
                    {
                        GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });
                    }

                }
                catch (Exception ex)
                {
                    GameLog.LogError("e:" + ex);
                }
                e.StopAndRemove();
            });
        }
        #endregion

        #region ===== 私有方法 ================================================
        // TODO.....
        #endregion

    }
}
