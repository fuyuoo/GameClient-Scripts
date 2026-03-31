// ========================================================================
// File: IVoiceService.cs
// 说明：项目侧统一语音接口与通用数据类型（与第三方 SDK 解耦）。
// 本次重构：
//   1) 新增房间角色枚举 VoiceRoomRole（Owner/Admin/Member）。
//   2) 新增管理接口：角色设置/分配、禁言（软/硬）、禁止用户操作、软踢、
//      以及可选的 AdminSetUser* 四个细粒度接口（远端 Mic/Speaker/Send/Recv 控制）。
//   3) 维持原有接口不变，向后兼容。
// ========================================================================
using System;
using System.Collections.Generic;

namespace VoiceChat
{
    /// <summary>
    /// 房间音质枚举（与具体 SDK 解耦，映射关系在实现层处理）
    /// </summary>
    public enum VoiceRoomType
    {
        Fluency = 1,     // 流畅音质（低时延）
        Standard = 2,    // 标准音质（平衡）
        HighQuality = 3, // 高清音质（高码率）
    }

    /// <summary>
    /// 范围语音模式（3D/队伍/世界），可选能力
    /// </summary>
    public enum VoiceRangeAudioMode
    {
        World = 0, // 世界范围
        Team = 1,  // 队伍范围
    }

    /// <summary>
    /// 语音角色（如主播/观众），可选能力
    /// </summary>
    public enum VoiceRole
    {
        Anchor = 0,
        Audience = 1,
    }

    /// <summary>
    /// 新增：房间内的业务角色（房主/管理员/成员）
    /// 仅用于客户端态权限判定与 UI 显示；真正的房间权限以你们的业务服务为准。
    /// </summary>
    public enum VoiceRoomRole
    {
        Owner  = 0, // 房主
        Admin  = 1, // 管理员
        Member = 2, // 普通成员
    }

    /// <summary>
    /// SDK 初始化配置（项目从服务端拿到 openId 等后传入）
    /// </summary>
    public sealed class VoiceInitConfig
    {
        /// <summary>厂商侧的 AppId（字符串即可，具体 SDK 内部再转类型）</summary>
        public string SdkAppId;
        /// <summary>项目侧的用户唯一标识（建议字符串，避免 long/ulong 差异）</summary>
        public string OpenId;
        /// <summary>日志目录（可选）</summary>
        public string LogDir;
        /// <summary>日志等级（-1 不写日志，0~4 越大越详细；具体映射由实现层处理）</summary>
        public int LogLevelWrite = -1;
        /// <summary>控制台打印等级（可选）</summary>
        public int LogLevelPrint = -1;
        /// <summary>（可选）区域/就近接入控制，比如 "sg"、"in"，由实现层解释</summary>
        public string Region;
        /// <summary>（可选）上报用的 App 版本</summary>
        public string AppVersion;
    }

    /// <summary>
    /// 进房参数
    /// </summary>
    public sealed class VoiceJoinConfig
    {
        /// <summary>房间号</summary>
        public string RoomId;
        /// <summary>房间音质</summary>
        public VoiceRoomType RoomType = VoiceRoomType.Standard;
        /// <summary>鉴权 buffer（通常服务端签发后下发给客户端）</summary>
        public byte[] AuthBuffer;
    }

    /// <summary>
    /// 统一事件数据：简化为（code, msg, ext）结构，便于跨 SDK 一致处理
    /// </summary>
    public sealed class VoiceEvent
    {
        public int Code;                        // 0 表示成功，其它参考实现层约定
        public string Message;                  // 文本信息
        public Dictionary<string, object> Ext;  // 额外数据（例如房间 id、用户列表等）
    }

    /// <summary>
    /// 项目侧统一语音接口（业务层仅依赖此接口）
    /// </summary>
    public interface IVoiceService
    {
        // ================== 生命周期 ==================
        /// <summary>初始化语音 SDK（幂等，可重复调用）</summary>
        void Init(VoiceInitConfig config);
        /// <summary>反初始化，释放所有资源</summary>
        void Uninit();
        /// <summary>驱动轮询：某些 SDK（如 GME）需要在 Update 里调用</summary>
        void Poll();
        /// <summary>便捷方法：在 Unity Update 中调用（对外名字更直观）</summary>
        void PollInUnityUpdate();

        // ================== 房间&权限 ==================
        /// <summary>进入语音房（异步，通过 OnEnterRoom 回调返回结果）</summary>
        int EnterRoom(VoiceJoinConfig join);
        /// <summary>退出语音房（异步，通过 OnExitRoom 回调返回结果）</summary>
        int ExitRoom();
        /// <summary>是否已在房间内</summary>
        bool IsRoomEntered { get; }

        // ================== 基础控制 ==================
        /// <summary>开启/关闭麦克风（== 采集 + 发送）</summary>
        int EnableMic(bool enable);
        /// <summary>获取麦克风开关状态（1 开 / 0 关）</summary>
        int GetMicState();
        /// <summary>开启/关闭扬声器（== 播放 + 接收）</summary>
        int EnableSpeaker(bool enable);
        /// <summary>获取扬声器开关状态（1 开 / 0 关）</summary>
        int GetSpeakerState();
        /// <summary>设置麦克风软件音量（0~200，100 为 0dB）</summary>
        int SetMicVolume(int volume);
        int GetMicVolume();
        /// <summary>设置扬声器软件音量（0~200，100 为 0dB）</summary>
        int SetSpeakerVolume(int volume);
        int GetSpeakerVolume();
        /// <summary>获取实时输入/输出电平（0~100）</summary>
        int GetMicLevel();
        int GetSpeakerLevel();

        // ================== 高级（可选实现） ==================
        /// <summary>设置范围语音模式（3D/队伍/世界）</summary>
        int SetRangeAudioMode(VoiceRangeAudioMode mode);
        /// <summary>更新自身 3D 位姿（单位/坐标系由实现层解释，一般使用 Unity 世界坐标）</summary>
        int UpdateSelfPosition(int[] position, float[] axisForward, float[] axisRight, float[] axisUp);
        /// <summary>更新他人位置（供 3D 听感计算）</summary>
        int UpdateOtherPosition(string openId, int[] position);
        /// <summary>设置语音角色（如主播/观众）</summary>
        int SetAudioRole(VoiceRole role);
        /// <summary>添加/移除接收黑名单（不再听到某人）</summary>
        int AddAudioBlackList(string openId);
        int RemoveAudioBlackList(string openId);
        bool IsInAudioBlackList(string openId);
        /// <summary>发送自定义数据（有些 SDK 支持旁路数据透传）</summary>
        int SendCustomData(byte[] data, int repeatCount = 1);
        int StopSendCustomData();

        // ================== 事件 ==================
        /// <summary>进房结果回调</summary>
        event Action<VoiceEvent> OnEnterRoom;
        /// <summary>退房结果回调</summary>
        event Action<VoiceEvent> OnExitRoom;
        /// <summary>被动断线</summary>
        event Action<VoiceEvent> OnRoomDisconnected;
        /// <summary>房内成员或音量等变化（实现层可用 Ext 携带用户列表/音量字典等）</summary>
        event Action<VoiceEvent> OnUsersOrVolumesUpdated;

        // ================== Management（房主/管理员/成员 & 管理操作） ==================
        /// <summary>本地用户（自己）的房间角色（仅客户端态）</summary>
        VoiceRoomRole LocalRole { get; }
        /// <summary>设置本地用户（自己）的角色（通常进房后由业务指定）</summary>
        void SetLocalRole(VoiceRoomRole role);
        /// <summary>查询某个 openId 的角色（仅客户端态记录/显示用）</summary>
        VoiceRoomRole GetRoleOf(string openId);
        /// <summary>给某个用户分配角色（默认仅 Owner 可调用）</summary>
        /// <returns>0 成功，非 0 参考 SDK 错误码或本地扩展码</returns>
        int AssignRole(string openId, VoiceRoomRole role);
        /// <summary>
        /// 禁言/解禁 指定用户。
        /// mute=true：禁言。hard=true 表示使用房管“硬禁言”（停发+禁麦+禁止操作），
        /// hard=false 表示“软禁言”（仅本端不再接收/可配合黑名单）。
        /// </summary>
        int MuteUser(string openId, bool mute, bool hard = true);
        /// <summary>禁止/允许 指定用户对“麦克风/扬声器”的本地操作（房管级能力）</summary>
        int ForbidUserOperation(string openId, bool forbid);
        /// <summary>
        /// 软踢：SDK 无强制踢人 API，这里实现为“先硬禁言，再广播一条踢人通知”，
        /// 需业务/对端在收到后主动 ExitRoom。
        /// </summary>
        /// <returns>0 表示禁言+通知已发；-1000 表示仅软踢（SDK 不支持硬踢）；其它为错误码。</returns>
        int KickUser(string openId, string reason = null);

        /// <summary>（可选）细粒度远端控制：允许/禁止 指定用户的音频发送</summary>
        int AdminSetUserSendEnabled(string openId, bool enable);
        /// <summary>（可选）细粒度远端控制：允许/禁止 本端接收 指定用户的音频</summary>
        int AdminSetUserRecvEnabled(string openId, bool enable);
        /// <summary>（可选）细粒度远端控制：允许/禁止 指定用户的 Mic（采集）</summary>
        int AdminSetUserMicEnabled(string openId, bool enable);
        /// <summary>（可选）细粒度远端控制：允许/禁止 指定用户的 Speaker（播放）</summary>
        int AdminSetUserSpeakerEnabled(string openId, bool enable);
    }
}