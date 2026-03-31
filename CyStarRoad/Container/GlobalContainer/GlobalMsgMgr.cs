using System;
using System.Collections.Generic;
using Game.Core;
using GameFramework.Core;
using ProtoBuf;

namespace HotFix_Project
{
    /// <summary>
    /// todo 从之前的GlobalNetPacketHandler修改而来。
    /// </summary>
    public class GlobalMsgMgr : BaseContainer<GlobalMsgMgr>
    {
        public override void Init()
        {
            //各种消息包监听
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_PlayerResource_Sync, On_LC_PlayerResource_Sync);
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LCLoginUpdateServerTime, On_LCLoginUpdateServerTime);
            GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LCUpdateServerTime, On_LCUpdateServerTime);
        }

        public override void Clear()
        {
        }

        private void On_LC_PlayerResource_Sync(ProtoBuf.IExtensible message)
        {
            LC_PlayerResource_Sync msg = message as LC_PlayerResource_Sync;
            if (GlobalDataMgr.Inst.playerBaseInfo != null && GlobalDataMgr.Inst.playerBaseInfo.MoneyData != null)
            {
                GlobalDataMgr.Inst.playerBaseInfo.MoneyData = msg.MoneyData;
                GlobalDataMgr.Inst.SetClientMoneyData(true);
            }
        }

        /// <summary>
        /// 登陆的时候
        /// </summary>
        /// <param name="message"></param>
        private void On_LCLoginUpdateServerTime(IExtensible message)
        {
            GameLog.Info("监听到消息包：" + message);
            LCLoginUpdateServerTime dataInfo = message as LCLoginUpdateServerTime;
            if (dataInfo == null)
            {
                return;
            }
            ServerTime.SetServerLoginInitTime(dataInfo.TimeZoneSecond, dataInfo.ServerTime, dataInfo.CenturyYearSecond);
        }

        /// <summary>
        /// 普通每一段时间 通知的时间
        /// </summary>
        /// <param name="message"></param>
        private void On_LCUpdateServerTime(IExtensible message)
        {
            GameLog.Info("监听到消息包：" + message);
            LCUpdateServerTime dataInfo = message as LCUpdateServerTime;
            if (dataInfo == null)
            {
                return;
            }

            ServerTime.SetServerUpdateInitTime(dataInfo.ServerTime);
            DateTimeService.Instance.UpdateServerTime(dataInfo.ServerTime);
            ClientNetworkManager.Inst.ResetCurCheckTime();
        }
    }
}