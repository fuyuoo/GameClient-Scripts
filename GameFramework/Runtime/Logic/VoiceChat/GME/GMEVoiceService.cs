// ========================================================================
// File: GMEVoiceService.cs
// 说明：GME 实现，仅此处耦合第三方；未来切库时替换本类即可。
// 生效条件：CY_VOICE_GME && !UNITY_WEBGL
// 依赖官方 C#：ITMGEngine.cs、QAVAuthBuffer.cs、QAVError.cs、QAVNative.cs、TMGEngine.cs、ITMGEngine_Adv.cs、TMGEngine_Adv.cs
// 本次重构：
//   1) 接入房管 ITMGRoomManager 的远端控制能力：禁言（硬/软）、ForbidUserOperation、
//      AdminSetUser*（Send/Recv/Mic/Speaker）。
//   2) 新增“软踢”实现（SDK 无硬踢 API）。
//   3) 新增本地角色维护（Owner/Admin/Member）。
//   4) 保持原有 API 与事件行为不变。
// ========================================================================
#if CY_VOICE_GME && !UNITY_WEBGL
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using GME; // ITMGContext/ITMGAudioCtrl/ITMGRoom/ITMGRoomManager
using System.Reflection;

namespace VoiceChat
{
    internal sealed class GMEVoiceService : IVoiceService
    {
        // —— GME 官方对象 ——
        private ITMGContext _ctx;
        private ITMGAudioCtrl _audio;
        private ITMGRoom _room;

        // —— 轮询驱动（旧设计保留）：避免忘记在 Update 里 Poll ——
        private readonly GMEDriver _driver;

        // —— 角色与 openId 记录（客户端态）——
        private string _localOpenId;
        private readonly Dictionary<string, VoiceRoomRole> _roles =
            new Dictionary<string, VoiceRoomRole>(StringComparer.Ordinal);
        public VoiceRoomRole LocalRole { get; private set; } = VoiceRoomRole.Member;

        public GMEVoiceService()
        {
            _driver = GMEDriver.GetOrCreate();
        }

        #region 事件
        public event Action<VoiceEvent> OnEnterRoom;
        public event Action<VoiceEvent> OnExitRoom;
        public event Action<VoiceEvent> OnRoomDisconnected;
        public event Action<VoiceEvent> OnUsersOrVolumesUpdated;
        #endregion

        public bool IsRoomEntered => _ctx != null && _ctx.IsRoomEntered();

        // ================= 生命周期 =================
        public void Init(VoiceInitConfig cfg)
        {
            _ctx = ITMGContext.GetInstance();

            if (!string.IsNullOrEmpty(cfg.AppVersion)) _ctx.SetAppVersion(cfg.AppVersion);
            if (!string.IsNullOrEmpty(cfg.Region))     _ctx.SetRegion(cfg.Region);
            if (!string.IsNullOrEmpty(cfg.LogDir))     _ctx.SetLogPath(cfg.LogDir);
            if (cfg.LogLevelWrite >= -1 || cfg.LogLevelPrint >= -1)
                _ctx.SetLogLevel(cfg.LogLevelWrite, cfg.LogLevelPrint);

            var ret = _ctx.Init(cfg.SdkAppId, cfg.OpenId);
            Debug.Log($"[VoiceChat][GME] Init ret={ret}");

            _localOpenId = cfg.OpenId;
            LocalRole = VoiceRoomRole.Member;          // 进房后可由业务提升为 Owner/Admin
            _roles[_localOpenId] = LocalRole;

            // 取子模块引用
            _audio = _ctx.GetAudioCtrl();
            _room  = _ctx.GetRoom();

            // ================= 绑定回调 =================
            _ctx.OnEnterRoomCompleteEvent += (code, errInfo) =>
            {
                OnEnterRoom?.Invoke(new VoiceEvent{
                    Code = code,
                    Message = code == 0 ? "OK" : (errInfo ?? "EnterRoomFailed"),
                    Ext = new Dictionary<string, object> { {"roomId", _room?.GetRoomID()} }
                });
            };

            _ctx.OnExitRoomCompleteEvent += () =>
            {
                OnExitRoom?.Invoke(new VoiceEvent{ Code = 0, Message = "OK" });
            };

            _ctx.OnRoomDisconnectEvent += (code, errInfo) =>
            {
                OnRoomDisconnected?.Invoke(new VoiceEvent{ Code = code, Message = errInfo ?? "RoomDisconnected" });
            };

            _ctx.OnEndpointsUpdateInfoEvent += (eventID, count, openIdList) =>
            {
                Debug.Log($"[VoiceChat][GME] EndpointsUpdate id={eventID} count={count} openIds=[{(openIdList==null? "null" : string.Join(",", openIdList))}]");
                var action = MapEndpointAction(eventID);
                OnUsersOrVolumesUpdated?.Invoke(new VoiceEvent{
                    Code = eventID,
                    Message = "EndpointsUpdate",
                    Ext = new Dictionary<string, object> { {"count", count}, {"openIds", openIdList}, {"action", action} }
                });
            };

            _ctx.OnCommonEventCallback += (type, p0, p1) =>
            {
                OnUsersOrVolumesUpdated?.Invoke(new VoiceEvent{
                    Code = p0,
                    Message = "CommonEvent",
                    Ext = new Dictionary<string, object> { {"type", type}, {"param1", p1} }
                });
            };
        }

        public void Uninit()
        {
            if (_ctx != null)
            {
                _ctx.Uninit();
                _ctx = null; _audio = null; _room = null;
            }
            Debug.Log("[VoiceChat][GME] Uninit done");
        }

        public void Poll()
        {
            if (_ctx != null) _ctx.Poll();
        }
        public void PollInUnityUpdate() => Poll();

        // ================= 房间 =================
        public int EnterRoom(VoiceJoinConfig join)
        {
            if (_ctx == null) { Debug.LogError("[VoiceChat][GME] Not inited"); return -1; }
            if (join == null || string.IsNullOrEmpty(join.RoomId) || join.AuthBuffer == null)
            { Debug.LogError("[VoiceChat][GME] EnterRoom param invalid"); return -2; }

            var gmeType = MapRoomType(join.RoomType);
            var code = _ctx.EnterRoom(join.RoomId, gmeType, join.AuthBuffer);
            Debug.Log($"[VoiceChat][GME] EnterRoom id={join.RoomId} type={gmeType} ret={code}");
            return code;
        }
        public int ExitRoom()
        {
            if (_ctx == null) return 0;
            var code = _ctx.ExitRoom();
            Debug.Log($"[VoiceChat][GME] ExitRoom ret={code}");
            return code;
        }

        // ================= 基础控制 =================
        public int EnableMic(bool e)          => _audio?.EnableMic(e) ?? 0;
        public int GetMicState()              => _audio?.GetMicState() ?? 0;
        public int EnableSpeaker(bool e)      => _audio?.EnableSpeaker(e) ?? 0;
        public int GetSpeakerState()          => _audio?.GetSpeakerState() ?? 0;
        public int SetMicVolume(int v)        => _audio?.SetMicVolume(v) ?? 0;
        public int GetMicVolume()             => _audio?.GetMicVolume() ?? 0;
        public int SetSpeakerVolume(int v)    => _audio?.SetSpeakerVolume(v) ?? 0;
        public int GetSpeakerVolume()         => _audio?.GetSpeakerVolume() ?? 0;
        public int GetMicLevel()              => _audio?.GetMicLevel() ?? 0;
        public int GetSpeakerLevel()          => _audio?.GetSpeakerLevel() ?? 0;

        // ================= 高级能力 =================
        public int SetRangeAudioMode(VoiceRangeAudioMode mode)
        {
            if (_ctx == null) return -1;
            var gmeMode = mode == VoiceRangeAudioMode.Team ? ITMGRangeAudioMode.ITMG_RANGE_AUDIO_MODE_TEAM
                                                            : ITMGRangeAudioMode.ITMG_RANGE_AUDIO_MODE_WORLD;
            return _ctx.SetRangeAudioMode(gmeMode);
        }
        public int UpdateSelfPosition(int[] p, float[] f, float[] r, float[] u)
            => _room?.UpdateSelfPosition(p, f, r, u) ?? 0;
        public int UpdateOtherPosition(string openId, int[] p)
            => _room?.UpdateOtherPosition(openId, p) ?? 0;
        public int SetAudioRole(VoiceRole role)
        {
            if (_ctx == null) return -1;
            var gmeRole = role == VoiceRole.Anchor ? ITMG_AUDIO_MEMBER_ROLE.ITMG_AUDIO_MEMBER_ROLE_ANCHOR
                                                   : ITMG_AUDIO_MEMBER_ROLE.ITMG_AUDIO_MEMBER_ROLE_AUDIENCE;
            return _ctx.SetAudioRole(gmeRole);
        }
        public int AddAudioBlackList(string openId)    => _audio?.AddAudioBlackList(openId) ?? 0;
        public int RemoveAudioBlackList(string openId) => _audio?.RemoveAudioBlackList(openId) ?? 0;
        public bool IsInAudioBlackList(string openId)  => _audio?.IsOpenIdInAudioBlackList(openId) ?? false;
        public int SendCustomData(byte[] data, int repeatCount = 1) => _room?.SendCustomData(data, repeatCount) ?? 0;
        public int StopSendCustomData() => _room?.StopSendCustomData() ?? 0;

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
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (LocalRole != VoiceRoomRole.Owner) return QAVError.ERR_SERVER_NO_PERMISSION;
            _roles[openId] = role;
            return QAVError.OK;
        }

        public int ForbidUserOperation(string openId, bool forbid)
        {
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (!IsOwnerOrAdmin()) return QAVError.ERR_SERVER_NO_PERMISSION;
            var mgr = ITMGRoomManager.GetInstance();
            return mgr != null ? mgr.ForbidUserOperation(forbid, openId) : QAVError.ERR_CONTEXT_NOT_START;
        }

        public int MuteUser(string openId, bool mute, bool hard = true)
        {
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (!IsOwnerOrAdmin()) return QAVError.ERR_SERVER_NO_PERMISSION;
            var mgr = ITMGRoomManager.GetInstance();
            if (mgr == null) return QAVError.ERR_CONTEXT_NOT_START;

            if (hard)
            {
                // 硬禁言：停发 + 禁麦 + 禁止操作
                int r1 = mgr.EnableAudioSend(!mute, openId);
                if (r1 != QAVError.OK && r1 != QAVError.ERR_HAS_IN_THE_STATE) return r1;
                int r2 = mgr.EnableMic(!mute, openId);
                if (r2 != QAVError.OK && r2 != QAVError.ERR_HAS_IN_THE_STATE) return r2;
                int r3 = mgr.ForbidUserOperation(mute, openId);
                return (r3 == QAVError.OK || r3 == QAVError.ERR_HAS_IN_THE_STATE) ? QAVError.OK : r3;
            }
            else
            {
                // 软禁言：本端不再接收；可叠加黑名单
                int r = mgr.EnableAudioRecv(!mute, openId);
                if (r != QAVError.OK && r != QAVError.ERR_HAS_IN_THE_STATE) return r;
                try { if (mute) AddAudioBlackList(openId); else RemoveAudioBlackList(openId); } catch { }
                return QAVError.OK;
            }
        }

        public int KickUser(string openId, string reason = null)
        {
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (LocalRole != VoiceRoomRole.Owner) return QAVError.ERR_SERVER_NO_PERMISSION;

            // 先硬禁言，确保不可发声
            var r = MuteUser(openId, true, hard: true);
            if (r != QAVError.OK) return r;

            // 以自定义数据广播“踢人”指令（对端/业务收到后主动 ExitRoom）
            try
            {
                var payload = $"{{\"type\":\"kick\",\"to\":\"{openId}\",\"reason\":\"{(reason ?? string.Empty)}\"}}";
                var bytes = Encoding.UTF8.GetBytes(payload);
                SendCustomData(bytes, 1);
            }
            catch { }

            return -1000; // 自定义：仅软踢（SDK 不支持硬踢）
        }

        public int AdminSetUserSendEnabled(string openId, bool enable)
        {
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (!IsOwnerOrAdmin()) return QAVError.ERR_SERVER_NO_PERMISSION;
            var mgr = ITMGRoomManager.GetInstance();
            return mgr != null ? mgr.EnableAudioSend(enable, openId) : QAVError.ERR_CONTEXT_NOT_START;
        }
        public int AdminSetUserRecvEnabled(string openId, bool enable)
        {
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (!IsOwnerOrAdmin()) return QAVError.ERR_SERVER_NO_PERMISSION;
            var mgr = ITMGRoomManager.GetInstance();
            return mgr != null ? mgr.EnableAudioRecv(enable, openId) : QAVError.ERR_CONTEXT_NOT_START;
        }
        public int AdminSetUserMicEnabled(string openId, bool enable)
        {
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (!IsOwnerOrAdmin()) return QAVError.ERR_SERVER_NO_PERMISSION;
            var mgr = ITMGRoomManager.GetInstance();
            return mgr != null ? mgr.EnableMic(enable, openId) : QAVError.ERR_CONTEXT_NOT_START;
        }
        public int AdminSetUserSpeakerEnabled(string openId, bool enable)
        {
            if (string.IsNullOrEmpty(openId)) return QAVError.ERR_INVALID_ARGUMENT;
            if (!IsOwnerOrAdmin()) return QAVError.ERR_SERVER_NO_PERMISSION;
            var mgr = ITMGRoomManager.GetInstance();
            return mgr != null ? mgr.EnableSpeaker(enable, openId) : QAVError.ERR_CONTEXT_NOT_START;
        }

        // ================= 辅助 =================
        private static ITMGRoomType MapRoomType(VoiceRoomType t)
        {
            switch (t)
            {
                case VoiceRoomType.Fluency:     return ITMGRoomType.ITMG_ROOM_TYPE_FLUENCY;
                case VoiceRoomType.HighQuality: return ITMGRoomType.ITMG_ROOM_TYPE_HIGHQUALITY;
                default:                        return ITMGRoomType.ITMG_ROOM_TYPE_STANDARD;
            }
        }
        private bool IsOwnerOrAdmin() => LocalRole == VoiceRoomRole.Owner || LocalRole == VoiceRoomRole.Admin;

        // —— 事件ID → 语义action 映射（优先用 GME 常量名；拿不到就用保底数值）——
        private static readonly Dictionary<int, string> _evtMap = BuildEvtMap();
        private static Dictionary<int, string> BuildEvtMap()
        {
            var map = new Dictionary<int, string>();
            try
            {
                var t = typeof(ITMGContext);
                map[TryGetConst(t, "EVENT_ID_ENDPOINT_ENTER",      1)] = "enter";
                map[TryGetConst(t, "EVENT_ID_ENDPOINT_EXIT",       2)] = "exit";
                map[TryGetConst(t, "ITMG_EVENT_ID_USER_HAS_AUDIO", 5)] = "has_audio";
                map[TryGetConst(t, "ITMG_EVENT_ID_USER_NO_AUDIO",  6)] = "no_audio";
                map[TryGetConst(t, "ITMG_EVENT_ID_USER_UPDATE", 9)] = "snapshot";
            }
            catch { }
            return map;
        }
        private static int TryGetConst(Type t, string name, int fallback)
        {
            var f = t.GetField(name, BindingFlags.Public | BindingFlags.Static);
            if (f != null && f.IsLiteral)
            {
                try { return Convert.ToInt32(f.GetValue(null)); } catch { }
            }
            return fallback;
        }
        private static string MapEndpointAction(int eventID)
        {
            return _evtMap.TryGetValue(eventID, out var a) ? a : null;
        }
    }
}
#endif
