using System;
using System.Collections.Generic;
using Game.Core;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using GameFramework.SDK;
using ProtoBuf;
using UnityEngine;

namespace HotFix_Project
{
    public class ClientNetworkManager
    {
        public enum DisconnectReason
        {
            None,
            LoginFailed, //登录失败
            Logout, //主动退出
            BackgroundTooLong, //切后台太久了
            LostConnection, //连接断开，网络中断、信号切换、弱网等
            Kick, //服务器踢人、顶号等
            ServerClose, //关服、维护等
            AuthorFailed, //token过期，校验失败
            ReconnectFailed, //重连失败
            Other, //待确定具体原因
        }

        private float m_HeartBeatInternal = 10.0f;  //心跳间隔10
        private float m_TencentTss = 5.0f; //腾讯安全SDK通信间隔
        private float m_OfflineCheckNum = 3;  //断网检测次数
        private float m_WeakNetCheckInterval = 3.0f;  //弱网检测间隔
        private int m_CurCheckTime = 0;  //当前检测次数
        private long m_HeartBeatCLGUID = -1; //心跳Timer
        private long m_NetworkSmoothGUID = -1; //弱网Timer
        private DateTime m_RecordSendTime; //记录上次发送的时间
        private TimeSpan m_NetTimeConsuming; // 网络耗时
        private DateTime m_LastHeartBeatRecvTime; // 上次收到心跳的时间
        private DisconnectReason m_DisconnectReason = DisconnectReason.None;

        //后台切换
        private DateTime lastPuaseTime;
        private long timerReconnect = 0;

        /// <summary>
        /// 是否已登录lobby成功
        /// </summary>
        private bool IsLoginLobby = false;

        /// <summary>
        /// 断网后尝试重连
        /// </summary>
        private bool TryReconnect = true;

        /// <summary>
        /// 是否重连中
        /// </summary>
        public bool IsReconnecting { get; private set; } = false;
        private bool WaitReconnecting = false;

        /// <summary>
        /// 断网后尝试重连
        /// </summary>
        private int ReconnectTimes = 0;

        /// <summary>
        /// 弱网等待，是否转菊花
        /// </summary>
        private bool ShowWeakNetworkLoading = true;

        /// <summary>
        /// 最大重连次数
        /// </summary>
        private int MaxReconnecTimes = 6;

        /// <summary>
        /// 重连时间间隔
        /// </summary>
        private float ReconnecIntervalTime = 10;

        /// <summary>
        /// 网络是否流畅
        /// </summary>
        public bool IsNetworkSmooth
        {
            get 
            {
                //连接是否还在
                if(!GameNetWorkSystem.Inst.IsSocketConnect)
                {
                    return false;
                }

                //心跳超时
                if(m_CurCheckTime > 1)
                {
                    return false;
                }

                //网络延迟毫秒数
                if(m_NetTimeConsuming.TotalMilliseconds > 800)
                {
                    return false;
                }

                return true;
            }
        }

        /// <summary>
        /// 
        /// </summary>

        private static readonly Lazy<ClientNetworkManager> s_inst = new Lazy<ClientNetworkManager>(() => new ClientNetworkManager());

        public static ClientNetworkManager Inst => s_inst.Value;


        public void Init()
        {
            //心跳监听
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LCHeartBeat, On_HeartBeat);
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_LOGIN_RET, On_LC_LOGIN_RET);
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_PlayerData_Complate, On_LC_PlayerData_Complate); 
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LCReNetReconnect, On_LCReNetReconnect); //重连成功返回
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LCReConnectComplete, On_LCReConnectComplete); //重连完成返回

            //
            // 监听主工程唤醒事件
            GameEvent.AddEventListenerGlobal(CE_OnPause.ID, OnPause);
            GameEvent.AddEventListenerGlobal(CE_SOCKETCONNECTED.ID, OnConnectToLobby);
            GameEvent.AddEventListenerGlobal(CE_CLIENT_DISCONNECTED.ID, OnLobbyDisconnected);

            m_HeartBeatInternal = GameConfigWrapper.GetHeartBeatCheckTimer();
            m_OfflineCheckNum = GameConfigWrapper.GetOffLineCheckNum();
            m_WeakNetCheckInterval = GameConfigWrapper.GetWeakNetCheckInterval();
            ShowWeakNetworkLoading = GameConfigWrapper.GetShowWeakNetworkLoading() == 1;
            MaxReconnecTimes = GameConfigWrapper.GetMaxReconnecTimes();
            ReconnecIntervalTime = GameConfigWrapper.GetReconnecIntervalTime();
            TryReconnect = GameConfigWrapper.GetTryReconnect() == 1;
        }

        public void InitHeartEvent()
        {
            //心跳
            m_LastHeartBeatRecvTime = DateTimeService.Instance.GetServerTimeUTC();
            RemoveHeartEvent();
            m_HeartBeatCLGUID = GameTimer.AddTimeUpdateListenerGlobal(m_HeartBeatInternal, -1, TimeType.unScaledTime, HeartBeat);
        }

        public void RemoveHeartEvent()
        {
            m_CurCheckTime = 0;
            GameTimer.RemoveUpdateListener(m_HeartBeatCLGUID);
        }


        private void On_HeartBeat(IExtensible message)
        {
            var nowTime = DateTimeService.Instance.GetServerTimeUTC();
            m_NetTimeConsuming = nowTime - m_RecordSendTime;
            m_LastHeartBeatRecvTime = nowTime;

            ResetCurCheckTime();
        }
        /**
         * 重置数据信息
         */
        public void ResetCurCheckTime()
        {
            m_CurCheckTime = 0;
        }

        private void HeartBeat(TimeCallbackEvent time)
        {
            CLHeartBeat dataReq = new CLHeartBeat();
            dataReq.TimeSpentLastRequest = (int)m_NetTimeConsuming.TotalMilliseconds;
            m_RecordSendTime = DateTimeService.Instance.GetServerTimeUTC();
            GameNetWorkSystem.Inst.SendPacketToServerEx(dataReq.ID, dataReq);

            //达到检测次数
            if (m_CurCheckTime >= m_OfflineCheckNum)
            {
                GameLog.LogWarning("HeartBeat：" + m_CurCheckTime);
                //转菊花
                //GameEventSystem.Inst.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });
                SetDisconnectReason(DisconnectReason.LostConnection);
                OnLobbyDisconnected(null);

                m_CurCheckTime = 0;
                return;
            }

            m_CurCheckTime++;
        }

        /// <summary>
        /// 开始弱网检测
        /// </summary>
        public void BeginNetworkSmoothCheck()
        {
            EndNetworkSmoothCheck();
            m_NetworkSmoothGUID = GameTimer.AddTimeUpdateListenerGlobal(m_WeakNetCheckInterval, -1, TimeType.unScaledTime, NetworkSmoothCheck);
        }

        /// <summary>
        /// 关闭弱网检测
        /// </summary>
        public void EndNetworkSmoothCheck()
        {
            GameTimer.RemoveUpdateListener(m_NetworkSmoothGUID);
            m_NetworkSmoothGUID = 0;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="time"></param>
        private void NetworkSmoothCheck(TimeCallbackEvent time)
        {
            if (!ShowWeakNetworkLoading) return;

            if(IsNetworkSmooth && !IsReconnecting)
            {
                if (GameUISystem.Inst.TryGetUI(UIID.UI_WaitNetWork) != null)
                {
                    GameUISystem.Inst.RemoveUIImmediate(UIID.UI_WaitNetWork);
                }
            }
            else
            {
                if(GameUISystem.Inst.TryGetUI(UIID.UI_WaitNetWork) == null)
                {
                    //Debug.LogError("NetworkSmoothCheck");
                    GameUISystem.Inst.CreateUIAsync(UIID.UI_WaitNetWork);
                }
            }
        }

        /// <summary>
        /// 连接到Lobby成功，准备登录
        /// </summary>
        /// <param name="evt"></param>
        private void OnConnectToLobby(BaseGameEvent evt)
        {
            IsLoginLobby = false;
            LoginManager.Inst.LoginToLobby(IsReconnecting);
        }

        /// <summary>
        /// 连接断开
        /// </summary>
        /// <param name="evt"></param>
        private void OnLobbyDisconnected(BaseGameEvent evt)
        {
            IsLoginLobby = false;
            RemoveHeartEvent();


            //check can re connect
            switch (m_DisconnectReason)
            {
                case DisconnectReason.LoginFailed:
                case DisconnectReason.BackgroundTooLong:
                case DisconnectReason.Kick:
                case DisconnectReason.ServerClose:
                case DisconnectReason.AuthorFailed:
                case DisconnectReason.ReconnectFailed:
                case DisconnectReason.Other:
                    if(GameUISystem.Inst.TryGetUI(UIID.UI_WaitNetWork))
                    {
                        GameUISystem.Inst.RemoveUIImmediate(UIID.UI_WaitNetWork);
                    }
                    GameLog.Log($"====>> Can not Reconnect, reason:{m_DisconnectReason}");
                    ShowNetworkError(m_DisconnectReason == DisconnectReason.BackgroundTooLong);
                    break;

                case DisconnectReason.Logout:
                    GameLog.Log($"====>> Logout OK, reason:{m_DisconnectReason}");
                    break;

                case DisconnectReason.LostConnection:
                    DoTryReconnect();
                    break;

                default:
                    GameLog.Log($"not implemented, m_DisconnectReason = {m_DisconnectReason}");
                    break;
            }
        }

        public void SetDisconnectReason(DisconnectReason reason)
        {
            m_DisconnectReason = reason;
        }
        public void StopReconnect()
        {
            GameTimer.RemoveUpdateListener(timerReconnect);
        }

        /// <summary>
        /// 尝试重连
        /// </summary>
        private void DoTryReconnect()
        {
            //如果设置为不重连的话，直接回到登录界面
            if (!TryReconnect)
            {
                LoginManager.Inst.Logout();
                SetDisconnectReason(DisconnectReason.ReconnectFailed);
                return;
            }

            if (WaitReconnecting)
            {
                GameLog.Log($"====>> TryReconnect, WaitReconnecting:{WaitReconnecting}, ReconnectTimes:{ReconnectTimes}");
                return;
            }

            //开始重连
            IsReconnecting = true;
            WaitReconnecting = true;
            ReconnectTimes++;
            
            GameTimer.RemoveUpdateListener(timerReconnect);
            timerReconnect = GameTimer.AddTimeUpdateListenerGlobal(ReconnecIntervalTime, 1, TimeType.unScaledTime, (evt) =>
            {
                WaitReconnecting = false;

                GameLog.Log($"====>> TryReconnect, ReconnectTimes:{ReconnectTimes}, net:{Application.internetReachability}, reason:{m_DisconnectReason}");
                if(Application.internetReachability != NetworkReachability.NotReachable)
                {
                    if (ReconnectTimes > MaxReconnecTimes)
                    {
                        GameLog.Log($"====>> Reconnect Failed, LogOutToLoginScene");
                        //超过重连次数
                        SetDisconnectReason(DisconnectReason.ReconnectFailed);
                        SDKManager.Inst.logout();
                        GameUtiles.LogOutToLoginScene(GlobalDataMgr.BackLoginUIFrom.Logout);
                        return;
                    }

                    //var srvInfo = LoginManager.Inst.GetWebLoginInfo();
                    //LoginManager.Inst.Login(srvInfo.ip, srvInfo.port, srvInfo.srvName);
                    LoginManager.Inst.Relogin();
                }
                else
                {
                    ReconnectTimes--;
                }

                timerReconnect = 0;
                evt.StopAndRemove();
            });
        }

        public void OnLogout()
        {
            SetDisconnectReason(ClientNetworkManager.DisconnectReason.Logout);
            EndNetworkSmoothCheck();

            GameTimer.RemoveUpdateListener(timerReconnect);
            timerReconnect = 0;
        }

        /// <summary>
        /// 无法重连的情况
        /// </summary>
        /// <param name="isForceQuit"></param>
        private void ShowNetworkError(bool isForceQuit)
        {
            EndNetworkSmoothCheck();
            ClearNetConnectAndNetCache();
            GameUISystem.Inst.ClearPushPopUI();
            GameEvent.DispatchEvent(CE_StandbyModePanelClose.ID);

            GameLog.Log(" -------------------出弹窗时间=  " + System.DateTime.Now.Ticks / 1000);
            MessageBoxTextType messageBoxTextTypeData = GameUISystem.Inst.GetUIInitData<MessageBoxTextType>(UIID.UI_Disconnect);
            messageBoxTextTypeData.boxType = BoxType.BOX_TYPE_TEXT_ONE_BTN;
            messageBoxTextTypeData.title = GameLocalization.GetText(1000019);
            if (isForceQuit)
                messageBoxTextTypeData.text = GameLocalization.GetText(1000024); //长时间未操作，已断开连接，请重新登陆
            else
                messageBoxTextTypeData.text = GameLocalization.GetText(1000025);//当前您的网络连接不畅，已断开连接，请重新登陆
            messageBoxTextTypeData.m_OnOkClicked = () =>
            {
                //当前在登录场景，直接关闭
                if (SceneController.Inst.SceneLogic.GetType() == typeof(LoginScene))
                {
                    GameUISystem.Inst.RemoveUIImmediate(UIID.UI_Disconnect);
                }
                else
                {
                    //推到登录场景
                    GameUtiles.LogOutToLoginScene(GlobalDataMgr.BackLoginUIFrom.FirstLogin);
                }
            };

            UI_Disconnect_Logic.ShowMessageBox(messageBoxTextTypeData);
        }

        /// <summary>
        /// 清理连接和检测连接的状态信息
        /// </summary>
        public void ClearNetConnectAndNetCache()
        {
            GameLog.Log("login: 清理连接和检测连接的状态信息 clearNetConnectAndNetCache()");
            //GuideManager.Inst.Close();
            try
            {
                GameNetWorkSystem.Inst.DeConnectToGameServer();
            }
            catch (Exception exception)
            {
                GameLog.LogError("exception:" + exception);
            }
            GameNetWorkSystem.Inst.noSendCachePackets.Clear();
            GameNetWorkSystem.Inst.ReSetPacketInfoQueue();
            GameNetWorkSystem.Inst.ReSetCachePacketInfoQueue();
            // if (FightSceneManager.Ins != null)
            // {
            // FightSceneManager.Ins.setRunState(false);
            // }
            GameNetWorkSystem.Inst.GetCacheLastSendPacketInfo().messageID = 0;
            GameNetWorkSystem.Inst.GetCacheLastSendPacketInfo().message = null;
            GameNetWorkSystem.Inst.SetIsDealyShowPacket(false);
        }

        private void On_LC_LOGIN_RET(ProtoBuf.IExtensible message)
        {
            // GameLog.Log("监听到消息包：" + message);
            LC_LOGIN_RET ret = message as LC_LOGIN_RET;
            if (ret != null && ret.Result >= 0)
            {
                IsLoginLobby = true;
                ReconnectTimes = 0;
                m_DisconnectReason = DisconnectReason.LostConnection;

                InitHeartEvent();
                LoginManager.Inst.SetLastWebLoginId(GlobalDataMgr.Inst.curWebServerId);
            }
        }

        #region 收到完整的玩家数据
        private void On_LC_PlayerData_Complate(ProtoBuf.IExtensible message)
        {
            GameLog.Log("监听到消息包 LC_PlayerData_Complate：" + message);
            if (IsReconnecting)
            {
                GameEvent.DispatchEvent(CE_CLIENT_RECONNECTED.ID);
            }
            IsReconnecting = false;
            GameUISystem.Inst.RemoveUIImmediate(UIID.UI_WaitNetWork);

            BeginNetworkSmoothCheck();
        }
        #endregion

        /// <summary>
        /// 断线重连成功返回处理
        /// </summary>
        /// <param name="message"></param>
        private void On_LCReNetReconnect(IExtensible message)
        {
            GameLog.Log("监听到消息包：" + message);
            LCReNetReconnect msg = message as LCReNetReconnect;
            if (msg == null)
            {
                return;
            }

            IsLoginLobby = true;
            ReconnectTimes = 0;
            m_DisconnectReason = DisconnectReason.LostConnection;
            InitHeartEvent();

            // 发送缓存的最后一条消息
            GameNetWorkSystem.SendPacketInfo sendPacketInfo = GameNetWorkSystem.Inst.GetCacheLastSendPacketInfo();
            if (sendPacketInfo != null && sendPacketInfo.message != null)
            {
                GameNetWorkSystem.Inst.SendPacketToServerEx(sendPacketInfo.messageID, sendPacketInfo.message);
            }

            // 一次性发送所有未发送的消息
            while (GameNetWorkSystem.Inst.noSendCachePackets.Count > 0)
            {
                var packet = GameNetWorkSystem.Inst.noSendCachePackets.Dequeue();
                if (packet != null && packet.message != null)
                {
                    GameNetWorkSystem.Inst.SendPacketToServerEx(packet.messageID, packet.message);
                }
            }
        }

        private void On_LCReConnectComplete(ProtoBuf.IExtensible message)
        {
            GameLog.LogError("这个消息并未实现，服务器没有下发这条消息，目前重连成功已收到LC_PlayerData_Complate为准");
            //IsReconnecting = false;
        }

        /// <summary>
        /// 后台切回检测
        /// </summary>
        /// <param name="obj"></param>
        public void OnPause(BaseGameEvent obj)
        {
            var evt = obj as CE_OnPause;
            GameLog.Log($"====>> OnPause:{evt.isPause}");
            if (evt.isPause)
            {
                lastPuaseTime = DateTime.Now;
            }
            else
            {
                if(SceneController.Inst.SceneLogic is LoginScene)
                {
                    GameLog.LogWarning("====>> OnPause Back, In Login Scene, ignore...");
                    return;
                }

                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    GameLog.LogWarning("====>> OnPause Back, NetworkReachability.NotReachable, wait...");
                }

                //连接还在
                if (GameNetWorkSystem.Inst.IsSocketConnect)
                {
                    GameLog.Log("====>> OnPause Back, IsSocketConnect, UpdateServerTime...");
                    CLUpdateServerTime msg = new CLUpdateServerTime();
                    GameNetWorkSystem.Inst.SendPacketToServerEx(msg.ID, msg);
                }
                else
                {
                    //重连中
                    if (IsReconnecting)
                    {
                        GameLog.Log("====>> OnPause Back, IsReconnecting...");
                    }
                    else
                    {
                        //if (lastPuaseTime != null && (DateTime.Now - lastPuaseTime).Minutes >= GameConfigWrapper.GetBackgroudToLoginUI())
                        //{
                        //    GameLog.LogWarning("后台且前台超时强退");
                        //    SetDisconnectReason(DisconnectReason.BackgroundTooLong);
                        //    GameEventSystem.Inst.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED() { args = 2 });
                        //}
                        //else
                        {
                            //尝试重连，重连失败会回到登录界面
                            SetDisconnectReason(DisconnectReason.LostConnection);
                            GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED() { args = 0 });
                        }
                    }
                }
            }
        }
    }
}
