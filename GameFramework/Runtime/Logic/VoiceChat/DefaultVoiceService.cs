// ========================================================================
// File: DefaultVoiceService.cs
// 说明：默认空实现，便于编辑器/无 SDK 平台跑流程；
//       本次重构同步 IVoiceService 的“角色与管理”新接口。
// 建议目录：Assets/Scripts/VoiceChat/
// 命名空间：VoiceChat
// ========================================================================
#if !CY_VOICE_GME || UNITY_WEBGL
using System;
using System.Collections.Generic;
using UnityEngine;

namespace VoiceChat
{
    internal sealed class DefaultVoiceService : IVoiceService
    {
        // —— 状态 ——
        public bool IsRoomEntered { get; private set; }
        private string _localOpenId;

        // —— 事件 ——
        public event Action<VoiceEvent> OnEnterRoom;
        public event Action<VoiceEvent> OnExitRoom;
        public event Action<VoiceEvent> OnRoomDisconnected;
        public event Action<VoiceEvent> OnUsersOrVolumesUpdated;

        // —— 角色（客户端态记录）——
        public VoiceRoomRole LocalRole { get; private set; } = VoiceRoomRole.Member;
        private readonly Dictionary<string, VoiceRoomRole> _roles =
            new Dictionary<string, VoiceRoomRole>(StringComparer.Ordinal);

        // —— 本端软禁言/黑名单（仅示意，用于 Demo 运行流畅）——
        private readonly HashSet<string> _softMuted = new HashSet<string>(StringComparer.Ordinal);

        // ================= 生命周期 =================
        public void Init(VoiceInitConfig config)
        {
            _localOpenId = config?.OpenId;
            LocalRole = VoiceRoomRole.Member; // 进房后可由业务提升
            if (!string.IsNullOrEmpty(_localOpenId)) _roles[_localOpenId] = LocalRole;
            Debug.Log("[VoiceChat][Default] Init (noop)");
        }
        public void Uninit() { Debug.Log("[VoiceChat][Default] Uninit (noop)"); }
        public void Poll() { /* noop */ }
        public void PollInUnityUpdate() { /* noop */ }

        // ================= 房间 =================
        public int EnterRoom(VoiceJoinConfig join)
        {
            IsRoomEntered = true;
            OnEnterRoom?.Invoke(new VoiceEvent{ Code = 0, Message = "OK(Default)",
                Ext = new Dictionary<string, object>{{"roomId", join?.RoomId}}});
            Debug.Log($"[VoiceChat][Default] EnterRoom {join?.RoomId}");
            return 0;
        }
        public int ExitRoom()
        {
            IsRoomEntered = false;
            OnExitRoom?.Invoke(new VoiceEvent{ Code = 0, Message = "OK(Default)"});
            Debug.Log("[VoiceChat][Default] ExitRoom");
            return 0;
        }

        // ================= 基础控制（全部无副作用返回成功，便于 UI 流程） =================
        public int EnableMic(bool enable){ Debug.Log($"[VoiceChat][Default] Mic={enable}"); return 0; }
        public int GetMicState(){ return 1; }
        public int EnableSpeaker(bool enable){ Debug.Log($"[VoiceChat][Default] Speaker={enable}"); return 0; }
        public int GetSpeakerState(){ return 1; }
        public int SetMicVolume(int volume){ return 0; }
        public int GetMicVolume(){ return 100; }
        public int SetSpeakerVolume(int volume){ return 0; }
        public int GetSpeakerVolume(){ return 100; }
        public int GetMicLevel(){ return 0; }
        public int GetSpeakerLevel(){ return 0; }

        // ================= 高级（示意实现） =================
        public int SetRangeAudioMode(VoiceRangeAudioMode mode){ return 0; }
        public int UpdateSelfPosition(int[] p, float[] f, float[] r, float[] u){ return 0; }
        public int UpdateOtherPosition(string openId, int[] p){ return 0; }
        public int SetAudioRole(VoiceRole role){ return 0; }
        public int AddAudioBlackList(string openId){ _softMuted.Add(openId ?? string.Empty); return 0; }
        public int RemoveAudioBlackList(string openId){ _softMuted.Remove(openId ?? string.Empty); return 0; }
        public bool IsInAudioBlackList(string openId){ return _softMuted.Contains(openId ?? string.Empty); }
        public int SendCustomData(byte[] data, int repeatCount = 1){ return 0; }
        public int StopSendCustomData(){ return 0; }

        // ================= Management：角色 & 管理操作 =================
        public void SetLocalRole(VoiceRoomRole role)
        {
            LocalRole = role;
            if (!string.IsNullOrEmpty(_localOpenId)) _roles[_localOpenId] = role;
        }
        public VoiceRoomRole GetRoleOf(string openId)
        {
            if (string.IsNullOrEmpty(openId)) return VoiceRoomRole.Member;
            return _roles.TryGetValue(openId, out var r) ? r : VoiceRoomRole.Member;
        }
        public int AssignRole(string openId, VoiceRoomRole role)
        {
            if (string.IsNullOrEmpty(openId)) return 0; // 默认放行，便于 Demo 流
            if (LocalRole != VoiceRoomRole.Owner)
            {
                Debug.LogWarning("[VoiceChat][Default] AssignRole requires Owner; ignored in Default");
                // 仍然本地记录，方便 UI 流程
            }
            _roles[openId] = role;
            return 0;
        }

        public int ForbidUserOperation(string openId, bool forbid)
        {
            // 默认仅记录/打印，不做真实效果
            Debug.Log($"[VoiceChat][Default] ForbidUserOperation to={openId} forbid={forbid}");
            return 0;
        }

        public int MuteUser(string openId, bool mute, bool hard = true)
        {
            if (string.IsNullOrEmpty(openId)) return 0;
            if (mute) _softMuted.Add(openId); else _softMuted.Remove(openId);
            Debug.Log($"[VoiceChat][Default] MuteUser to={openId} mute={mute} hard={hard}");
            return 0;
        }

        public int KickUser(string openId, string reason = null)
        {
            // 默认实现：记录 + 软禁言；返回 -1000 表示仅软踢（与 GME 实现的语义对齐）
            MuteUser(openId, true, hard: true);
            Debug.Log($"[VoiceChat][Default] KickUser(to={openId}, reason={reason}) (soft)");
            return -1000;
        }

        public int AdminSetUserSendEnabled(string openId, bool enable)
        { Debug.Log($"[VoiceChat][Default] AdminSetUserSendEnabled to={openId} enable={enable}"); return 0; }
        public int AdminSetUserRecvEnabled(string openId, bool enable)
        { Debug.Log($"[VoiceChat][Default] AdminSetUserRecvEnabled to={openId} enable={enable}"); return 0; }
        public int AdminSetUserMicEnabled(string openId, bool enable)
        { Debug.Log($"[VoiceChat][Default] AdminSetUserMicEnabled to={openId} enable={enable}"); return 0; }
        public int AdminSetUserSpeakerEnabled(string openId, bool enable)
        { Debug.Log($"[VoiceChat][Default] AdminSetUserSpeakerEnabled to={openId} enable={enable}"); return 0; }
    }
}
#endif
