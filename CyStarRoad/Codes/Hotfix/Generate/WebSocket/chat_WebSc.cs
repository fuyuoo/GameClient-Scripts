using Aurora.Framework;
using ProtoBuf;
using System.Collections.Generic;
namespace Aurora.Game
{
	public enum WebSocketMessageIDWebSc
	{
		ChatMessage_ID = 0,

		RequestOfflineMessage_ID = 1,

		OperNoticeProxy = 2,

		ChatSettings = 3,

	}

	public enum DispatchOperNoticeInfoEnumType
	{
		none = 0,

		tips = 1,

		tips_Param = 2,

		tips_guidGetName = 3,

		Friend_start = 1000,

		Friend_AddFriendPlayer = 1001,

		Friend_DelFriendPlayer = 1002,

		Friend_GroupBaseInfo = 1003,

		Friend_InviteJoinGroupList = 1004,

		Friend_UpdateSelfGroupListInfo = 1005,

		Friend_ApplyFriend = 1006,

		Friend_ApproveFriendSingle = 1007,

		Friend_ApproveFriendAll = 1008,

		Friend_RemoveFriendSingle = 1009,

		Friend_RemoveFriendAll = 1010,

		Friend_DeleteFriend = 1011,

		Friend_SendGiftSingle = 1012,

		Friend_SendGiftAll = 1013,

		Friend_RecGiftSingle = 1014,

		Friend_RecGiftAll = 1015,

		Friend_BlackFriend = 1016,

		Friend_end = 2000,

		Questionnaire_AskList = 2001,

	}

	[ProtoContract]
	public partial class ChatPlayerInfo
	{
		[ProtoMember(1)]
		public string name { get; set; }

		[ProtoMember(2)]
		public int level { get; set; }

		[ProtoMember(3)]
		public int iconID { get; set; }

		[ProtoMember(4)]
		public string iconUrl { get; set; }

		[ProtoMember(5)]
		public int iconFrameID { get; set; }

		[ProtoMember(6)]
		public int petID { get; set; }

		[ProtoMember(7)]
		public string guildName { get; set; }

		[ProtoMember(8)]
		public int serverID { get; set; }

	}

	public enum MessageChannelType
	{
		MessageType_Invalid = 0,

		MessageType_World = 1,

		MessageType_Team = 2,

		MessageType_Raid = 3,

		MessageType_Guild = 4,

		MessageType_Near = 5,

		MessageType_Speaker = 6,

		MessageType_PrivateChat = 7,

		MessageType_GroupChat = 8,

		MessageType_Recruit = 9,

		MessageType_System = 10,

		MessageType_Scene = 11,

		MessageType_GongGao = 12,

	}

	public enum MessageSubType
	{
		MessageSubType_Invalid = 0,

		MessageSubType_Broadcast = 1,

		MessageSubType_Private = 2,

		MessageSubType_Team = 3,

		MessageSubType_Guild = 4,

		MessageSubType_Near = 5,

		MessageSubType_Scene = 6,

		MessageSubType_Broadcast_Save = 7,

		MessageSubType_PrivateFriend = 8,

		MessageSubType_AddTop = 9,

		MessageSubType_DelTop = 10,

		MessageSubType_DelConversation = 11,

	}

	public enum TargetChatServer
	{
		TargetServer_Invalid = 0,

		TargetServer_LocalServer = 1,

		TargerServer_ZoneServer = 2,

		TargetServer_GlobalServer = 3,

		TargetServer_Proxy = 10,

	}

	public enum ChatChannelType
	{
		ChatType_Invalid = 0,

		ChatType_Message = 1,

		ChatType_BigEmoji = 2,

		ChatType_RedEnvelope = 3,

		ChatType_Voice = 4,

		ChatType_Gift = 5,

		ChatType_FriendLv = 6,

		ChatType_GuildLogs = 7,

		ChatType_GuildInvite = 8,

		ChatType_GuildJoin = 9,

		ChatType_RedEnvelope_Result = 10,

		ChatType_AskHelp = 11,

	}

	public enum ChatShareItemType
	{
		ShareType_Item = 0,

		ShareType_Pet = 1,

		ShareType_Mount = 2,

		ShareType_TagFriend = 3,

		ShareType_Coordinate = 4,

		ShareType_FormatClientStr = 5,

		ShareType_InviteGuild = 6,

		ShareType_TeamUp = 7,

	}

	public enum ChatSettingsReqType
	{
		settings_get = 0,

		settings_save = 1,

	}

	[ProtoContract]
	public partial class ChatShareItem
	{
		[ProtoMember(1)]
		public ChatShareItemType shareType { get; set; }

		[ProtoMember(2)]
		public ulong guid { get; set; }

		[ProtoMember(3)]
		public byte[] info { get; set; }

	}

	[ProtoContract]
	[WebSocketMsg(typeof(ChatMessage), (int)WebSocketMessageIDWebSc.ChatMessage_ID)]
	public partial class ChatMessage: WebSocketMessage
	{
		[ProtoMember(1)]
		public long timeStamp { get; set; }

		[ProtoMember(2)]
		public ulong msgId { get; set; }

		[ProtoMember(3)]
		public int zoneWorldId { get; set; }

		[ProtoMember(4)]
		public ulong senderGuid { get; set; }

		[ProtoMember(5)]
		public PlayerBaseInfo senderPlayerInfo { get; set; }

		[ProtoMember(6)]
		public MessageChannelType messageType { get; set; }

		[ProtoMember(7)]
		public MessageSubType messageSubType { get; set; }

		[ProtoMember(8)]
		public TargetChatServer targetChatServer { get; set; }

		[ProtoMember(10)]
		public ChatChannelType channelType { get; set; }

		[ProtoMember(11)]
		public ulong paramId1 { get; set; }

		[ProtoMember(12)]
		public long paramId2 { get; set; }

		[ProtoMember(13)]
		public string message { get; set; }

		[ProtoMember(14)]
		public List<ChatShareItem> itemList { get; set; }

		[ProtoMember(15)]
		public int headFrameId { get; set; }

		[ProtoMember(16)]
		public string headIconId { get; set; }

		[ProtoMember(17)]
		public ulong pointTo { get; set; }

		[ProtoMember(18)]
		public byte[] MessageChannelData { get; set; }

		public override WebSocketMessageIDWebSc GetMessageID() => WebSocketMessageIDWebSc.ChatMessage_ID;
	}

	[ProtoContract]
	[WebSocketMsg(typeof(RequestOfflineMessage), (int)WebSocketMessageIDWebSc.RequestOfflineMessage_ID)]
	public partial class RequestOfflineMessage: WebSocketMessage
	{
		[ProtoMember(1)]
		public MessageChannelType messageType { get; set; }

		[ProtoMember(2)]
		public MessageSubType messageSubType { get; set; }

		[ProtoMember(3)]
		public TargetChatServer targetChatServer { get; set; }

		[ProtoMember(4)]
		public ulong paramId1 { get; set; }

		public override WebSocketMessageIDWebSc GetMessageID() => WebSocketMessageIDWebSc.RequestOfflineMessage_ID;
	}

	[ProtoContract]
	[WebSocketMsg(typeof(DispatchOperNoticeInfo), (int)WebSocketMessageIDWebSc.OperNoticeProxy)]
	public partial class DispatchOperNoticeInfo: WebSocketMessage
	{
		[ProtoMember(1)]
		public ulong TargetGuid { get; set; }

		[ProtoMember(2)]
		public int OperType { get; set; }

		[ProtoMember(10)]
		public string OperParamStr { get; set; }

		public override WebSocketMessageIDWebSc GetMessageID() => WebSocketMessageIDWebSc.OperNoticeProxy;
	}

	[ProtoContract]
	[WebSocketMsg(typeof(ResponseOfflineMessagePrivateFriend), (int)WebSocketMessageIDWebSc.RequestOfflineMessage_ID)]
	public partial class ResponseOfflineMessagePrivateFriend: WebSocketMessage
	{
		[ProtoMember(1)]
		public List<PlayerBaseInfo> senderPlayerInfo { get; set; }

		[ProtoMember(2)]
		public List<ChatMessage> chatMessageList { get; set; }

		public override WebSocketMessageIDWebSc GetMessageID() => WebSocketMessageIDWebSc.RequestOfflineMessage_ID;
	}

	[ProtoContract]
	[WebSocketMsg(typeof(ResponseOfflineMessage), (int)WebSocketMessageIDWebSc.RequestOfflineMessage_ID)]
	public partial class ResponseOfflineMessage: WebSocketMessage
	{
		[ProtoMember(1)]
		public MessageChannelType messageType { get; set; }

		[ProtoMember(2)]
		public MessageSubType messageSubType { get; set; }

		[ProtoMember(3)]
		public List<ChatMessage> chatMessageList { get; set; }

		[ProtoMember(4)]
		public List<PlayerBaseInfo> senderPlayerInfo { get; set; }

		[ProtoMember(5)]
		public List<ulong> TopGuids { get; set; }

		public override WebSocketMessageIDWebSc GetMessageID() => WebSocketMessageIDWebSc.RequestOfflineMessage_ID;
	}

	[ProtoContract]
	public partial class ChatSettingInfo
	{
// 成为好友时打招呼设置
		[ProtoMember(1)]
		public FriendGreetingSetting friendGreeting { get; set; }

// 私聊自动回复设置
		[ProtoMember(2)]
		public AutoReplySetting autoReply { get; set; }

// 公会欢迎词
		[ProtoMember(3)]
		public GuildWelcomeSetting guildWelcome { get; set; }

	}

	[ProtoContract]
	public partial class FriendGreetingSetting
	{
		[ProtoMember(1)]
		public bool enabled { get; set; }

		[ProtoMember(2)]
		public string message { get; set; }

	}

	[ProtoContract]
	public partial class AutoReplySetting
	{
		[ProtoMember(1)]
		public bool enabled { get; set; }

		[ProtoMember(2)]
		public string message { get; set; }

	}

	[ProtoContract]
	public partial class GuildWelcomeSetting
	{
		[ProtoMember(1)]
		public string message { get; set; }

	}

	[ProtoContract]
	[WebSocketMsg(typeof(RequestSaveChatSetting), (int)WebSocketMessageIDWebSc.ChatSettings)]
	public partial class RequestSaveChatSetting: WebSocketMessage
	{
		[ProtoMember(1)]
		public ChatSettingsReqType reqType { get; set; }

		[ProtoMember(2)]
		public ChatSettingInfo settingInfo { get; set; }

		public override WebSocketMessageIDWebSc GetMessageID() => WebSocketMessageIDWebSc.ChatSettings;
	}

	[ProtoContract]
	[WebSocketMsg(typeof(ResponseGetChatSetting), (int)WebSocketMessageIDWebSc.ChatSettings)]
	public partial class ResponseGetChatSetting: WebSocketMessage
	{
		[ProtoMember(1)]
		public ChatSettingsReqType reqType { get; set; }

		[ProtoMember(2)]
		public int result { get; set; }

		[ProtoMember(3)]
		public ChatSettingInfo settingInfo { get; set; }

		public override WebSocketMessageIDWebSc GetMessageID() => WebSocketMessageIDWebSc.ChatSettings;
	}

}
