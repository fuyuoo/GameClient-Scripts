using Aurora.Framework;
using ProtoBuf;
using System.Collections.Generic;
namespace Aurora.Game
{
	//Type:Inner
	public enum RelationType
	{
		node = 0,

		friend = 1,

		black = 2,

		enemy = 3,

	}

	//Type:Inner
	public enum FriendBaseEnum
	{
		remark = 0,

		notAddFriend = 1,

		recommendTeam = 2,

	}

	//Type:Inner
	public enum NoticeType
	{
		PARAM_ERROR = 0,

		SUCCESS = 1,

		MINE_FRIEND_MAX = 2,

		TARGET_FRIEND_MAX = 3,

		MINE_BLACK = 4,

		TARGET_BLACK = 5,

		TODAY_APPLY_MAX = 6,

		ALREADY_FRIEND = 7,

		NOT_IN_APPLYLIST = 8,

		TODAY_SEND_MAX = 9,

		TODAY_ALREADY_SEND = 10,

		NOT_FRIEND = 11,

		NO_FRIEND_TO_SENT = 12,

		TODAY_REC_MAX = 13,

		TODAY_ALREADY_REC = 14,

		NOT_IN_GIFT_LIST = 15,

		INPUT_VIOLATION = 16,

	}

	//Type:Inner
	public enum RecommendLabelTypeEnum
	{
		Default = 0,

		Random = 1,

		Search = 2,

	}

	[ProtoContract]
	public partial class AddFriendPlayerInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public int relationType { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class AddFriendResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public int serverId { get; set; }

		[ProtoMember(5)]
		public int relationType { get; set; }

		[ProtoMember(6)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class RecommendFriendInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public bool changeBatch { get; set; }

	}

	[ProtoContract]
	public partial class AddFriendApplyInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public RecommendLabelTypeEnum recommendType { get; set; }

	}

	[ProtoContract]
	public partial class AddFriendApplyResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

	}

	[ProtoContract]
	public partial class AddFriendApplyResult2
	{
		[ProtoMember(1)]
		public int test01 { get; set; }

		[ProtoMember(2)]
		public ulong test02 { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

	}

	[ProtoContract]
	public partial class RemoveFriendApplyInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

	}

	[ProtoContract]
	public partial class RemoveFriendApplyResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

	}

	[ProtoContract]
	public partial class GetFriendApplyListInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

	}

	[ProtoContract]
	public partial class FriendApplyInfo
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public int level { get; set; }

		[ProtoMember(5)]
		public string name { get; set; }

		[ProtoMember(6)]
		public int headIcon { get; set; }

		[ProtoMember(7)]
		public int headFrame { get; set; }

		[ProtoMember(8)]
		public int sex { get; set; }

		[ProtoMember(9)]
		public bool isOnline { get; set; }

		[ProtoMember(10)]
		public long lastLoginTime { get; set; }

		[ProtoMember(11)]
		public RecommendLabelTypeEnum recommendType { get; set; }

	}

	[ProtoContract]
	public partial class GetFriendApplyListResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public List<FriendApplyInfo> applyList { get; set; }

	}

	[ProtoContract]
	public partial class ApproveFriendApplyInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

	}

	[ProtoContract]
	public partial class ApproveFriendApplyResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public int num { get; set; }

	}

	[ProtoContract]
	public partial class UpdateFriendRemarkResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public string remark { get; set; }

	}

	[ProtoContract]
	public partial class SearchFriendResult{
		[ProtoMember(1)]
		public List<FriendPlayerBase> friendList { get; set; }

	}

	[ProtoContract]
	public partial class DelFriendPlayerInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public int relationType { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class DelFriendResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public int serverId { get; set; }

		[ProtoMember(5)]
		public int relationType { get; set; }

		[ProtoMember(6)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendPlayerInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public int relationType { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public int serverId { get; set; }

		[ProtoMember(5)]
		public int relationType { get; set; }

		[ProtoMember(6)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class GetFriendPlayerListInfo
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public int relationType { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class UpdateFriendRemarkInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public string remark { get; set; }

	}

	[ProtoContract]
	public partial class SearchFriendInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public string param { get; set; }

		[ProtoMember(3)]
		public int type { get; set; }

	}

	[ProtoContract]
	public partial class SendSingleGiftInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int type { get; set; }

		[ProtoMember(4)]
		public int giftItemId { get; set; }

		[ProtoMember(5)]
		public int giftCount { get; set; }

		[ProtoMember(6)]
		public string msg { get; set; }

		[ProtoMember(7)]
		public int friendPoint { get; set; }

	}

	[ProtoContract]
	public partial class SendSingleGiftInfoResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public int sendCount { get; set; }

		[ProtoMember(5)]
		public List<ulong> sendAllGuid { get; set; }

		[ProtoMember(6)]
		public List<CommonLongKeyValue> giftStatusList { get; set; }

		[ProtoMember(7)]
		public int friendPoint { get; set; }

		[ProtoMember(8)]
		public int friendPointLevel { get; set; }

		[ProtoMember(9)]
		public bool IsLevelUp { get; set; }

	}

	[ProtoContract]
	public partial class SendAllGiftInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

	}

	[ProtoContract]
	public partial class SendAllGiftInfoResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int sendCount { get; set; }

		[ProtoMember(4)]
		public List<ulong> sendAllGuid { get; set; }

		[ProtoMember(5)]
		public List<CommonLongKeyValue> giftStatusList { get; set; }

	}

	[ProtoContract]
	public partial class RecSingleGiftInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int type { get; set; }

		[ProtoMember(4)]
		public int giftItemId { get; set; }

		[ProtoMember(5)]
		public int giftCount { get; set; }

		[ProtoMember(6)]
		public long time { get; set; }

		[ProtoMember(7)]
		public string msg { get; set; }

	}

	[ProtoContract]
	public partial class RecSingleGiftInfoResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public int recCount { get; set; }

		[ProtoMember(5)]
		public List<ulong> recAllGuid { get; set; }

		[ProtoMember(6)]
		public List<CommonLongKeyValue> giftStatusList { get; set; }

	}

	[ProtoContract]
	public partial class RecAllGiftInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

	}

	[ProtoContract]
	public partial class RecAllGiftInfoResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int recCount { get; set; }

		[ProtoMember(4)]
		public int curRecCount { get; set; }

		[ProtoMember(5)]
		public List<ulong> recAllGuid { get; set; }

		[ProtoMember(6)]
		public List<CommonLongKeyValue> giftStatusList { get; set; }

	}

	[ProtoContract]
	public partial class GetGiftInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int type { get; set; }

	}

	[ProtoContract]
	public partial class GetGiftListResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int sendCount { get; set; }

		[ProtoMember(4)]
		public List<ulong> sendAllGuid { get; set; }

		[ProtoMember(5)]
		public int recCount { get; set; }

		[ProtoMember(6)]
		public List<ulong> recAllGuid { get; set; }

		[ProtoMember(7)]
		public List<ulong> giftGuidList { get; set; }

		[ProtoMember(8)]
		public List<CommonLongKeyValue> giftStatusList { get; set; }

		[ProtoMember(9)]
		public List<GiftInfo> giftList { get; set; }

	}

	[ProtoContract]
	public partial class GiftInfo
	{
		[ProtoMember(1)]
		public int giftId { get; set; }

		[ProtoMember(2)]
		public int giftNum { get; set; }

		[ProtoMember(3)]
		public string msg { get; set; }

		[ProtoMember(4)]
		public long time { get; set; }

	}

	[ProtoContract]
	public partial class CommonLongKeyValue
	{
		[ProtoMember(1)]
		public ulong key { get; set; }

		[ProtoMember(2)]
		public long value { get; set; }

	}

	[ProtoContract]
	public partial class FriendPlayerBase
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public int friendPoint { get; set; }

		[ProtoMember(4)]
		public int level { get; set; }

		[ProtoMember(5)]
		public string name { get; set; }

		[ProtoMember(6)]
		public int headIcon { get; set; }

		[ProtoMember(7)]
		public int headFrame { get; set; }

		[ProtoMember(8)]
		public int sex { get; set; }

		[ProtoMember(9)]
		public bool isOnline { get; set; }

		[ProtoMember(10)]
		public long lastLoginTime { get; set; }

		[ProtoMember(11)]
		public string remark { get; set; }

		[ProtoMember(12)]
		public int friendPointLevel { get; set; }

		[ProtoMember(13)]
		public int curFriendPointMax { get; set; }

		[ProtoMember(14)]
		public int curWeekFriendPoint { get; set; }

		[ProtoMember(15)]
		public long lastFriendPointTime { get; set; }

		[ProtoMember(16)]
		public RecommendLabelTypeEnum recommendType { get; set; }

	}

	[ProtoContract]
	public partial class FriendAttentionBase
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

	}

	[ProtoContract]
	public partial class FriendGroupPlayer
	{
		[ProtoMember(1)]
		public int groupId { get; set; }

		[ProtoMember(2)]
		public string groupName { get; set; }

		[ProtoMember(3)]
		public List<ulong> groupPlayerGuid { get; set; }

	}

	[ProtoContract]
	public partial class FriendGroupRelation
	{
		[ProtoMember(1)]
		public int relationType { get; set; }

		[ProtoMember(2)]
		public List<ulong> playerGuid { get; set; }

	}

	[ProtoContract]
	public partial class RecommendFriendResult
	{
		[ProtoMember(1)]
		public List<FriendPlayerBase> friendList { get; set; }

		[ProtoMember(2)]
		public bool changeBatch { get; set; }

	}

	[ProtoContract]
	public partial class GetFriendPlayerListInfoResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong guid { get; set; }

		[ProtoMember(3)]
		public List<FriendPlayerBase> friendList { get; set; }

		[ProtoMember(4)]
		public List<FriendAttentionBase> selfAttentionList { get; set; }

		[ProtoMember(5)]
		public List<FriendAttentionBase> otherAttentionList { get; set; }

		[ProtoMember(6)]
		public List<FriendGroupPlayer> friendGroupList { get; set; }

		[ProtoMember(7)]
		public List<FriendGroupRelation> friendRelationList { get; set; }

		[ProtoMember(8)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class CreateFriendGroupInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public string groupName { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class CreateFriendGroupResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int groupId { get; set; }

		[ProtoMember(4)]
		public string groupName { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendGroupInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int groupId { get; set; }

		[ProtoMember(3)]
		public string groupName { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendGroupResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int groupId { get; set; }

		[ProtoMember(4)]
		public string groupName { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class DelFriendGroupInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int groupId { get; set; }

		[ProtoMember(3)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class DelFriendGroupResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int groupId { get; set; }

		[ProtoMember(4)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class AddPlayerFriendGroupInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int groupId { get; set; }

		[ProtoMember(3)]
		public List<ulong> playerListGuid { get; set; }

		[ProtoMember(4)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class AddPlayerFriendGroupResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int groupId { get; set; }

		[ProtoMember(4)]
		public List<ulong> playerListGuid { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendRemarksInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public string remarks { get; set; }

		[ProtoMember(4)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendRemarksResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public string remarks { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetSelfAttentionInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int type { get; set; }

		[ProtoMember(4)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class SetSelfAttentionResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public ulong targetGuid { get; set; }

		[ProtoMember(4)]
		public int type { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class GroupBaseInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public ulong groupId { get; set; }

		[ProtoMember(4)]
		public string groupName { get; set; }

		[ProtoMember(5)]
		public string groupNotice { get; set; }

		[ProtoMember(6)]
		public int groupType { get; set; }

		[ProtoMember(7)]
		public int type { get; set; }

		[ProtoMember(8)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class CreateGroupResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public ulong groupId { get; set; }

		[ProtoMember(5)]
		public string groupName { get; set; }

		[ProtoMember(6)]
		public string groupNotice { get; set; }

		[ProtoMember(7)]
		public int groupType { get; set; }

		[ProtoMember(8)]
		public int type { get; set; }

		[ProtoMember(9)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class RedisGroupBaseInfo
	{
		[ProtoMember(1)]
		public int serverId { get; set; }

		[ProtoMember(2)]
		public ulong groupId { get; set; }

		[ProtoMember(3)]
		public string groupName { get; set; }

		[ProtoMember(4)]
		public string groupNotice { get; set; }

		[ProtoMember(5)]
		public int groupType { get; set; }

	}

	[ProtoContract]
	public partial class RedisFriendItemKey
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public int friendPoint { get; set; }

		[ProtoMember(4)]
		public string remarks { get; set; }

	}

	[ProtoContract]
	public partial class ApplyGroupListInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public ulong groupId { get; set; }

		[ProtoMember(4)]
		public ulong targetGuid { get; set; }

		[ProtoMember(5)]
		public string targetServerId { get; set; }

		[ProtoMember(6)]
		public int type { get; set; }

		[ProtoMember(7)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class ApplyGroupListResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public ulong groupId { get; set; }

		[ProtoMember(5)]
		public ulong targetGuid { get; set; }

		[ProtoMember(6)]
		public string targetServerId { get; set; }

		[ProtoMember(7)]
		public int type { get; set; }

		[ProtoMember(8)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class DelGroupPlayerInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public ulong groupId { get; set; }

		[ProtoMember(4)]
		public ulong targetGuid { get; set; }

		[ProtoMember(5)]
		public string targetServerId { get; set; }

		[ProtoMember(6)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class DelGroupPlayerResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public ulong groupId { get; set; }

		[ProtoMember(5)]
		public ulong targetGuid { get; set; }

		[ProtoMember(6)]
		public string targetServerId { get; set; }

		[ProtoMember(7)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class PlayerInviteJoinGroupInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public ulong groupId { get; set; }

		[ProtoMember(4)]
		public int res { get; set; }

		[ProtoMember(5)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class PlayerInviteJoinGroupResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public ulong myGuid { get; set; }

		[ProtoMember(3)]
		public int serverId { get; set; }

		[ProtoMember(4)]
		public ulong groupId { get; set; }

		[ProtoMember(5)]
		public int res { get; set; }

		[ProtoMember(6)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class GetGroupListInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int serverId { get; set; }

		[ProtoMember(3)]
		public int type { get; set; }

		[ProtoMember(4)]
		public int operationType { get; set; }

		[ProtoMember(5)]
		public ulong groupId { get; set; }

	}

	[ProtoContract]
	public partial class ClientGroupPlayerInfo
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int type { get; set; }

	}

	[ProtoContract]
	public partial class ClientGroupBase
	{
		[ProtoMember(1)]
		public RedisGroupBaseInfo groupBase { get; set; }

		[ProtoMember(2)]
		public List<ClientGroupPlayerInfo> groupPlayers { get; set; }

	}

	[ProtoContract]
	public partial class GetGroupListResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public int operationType { get; set; }

		[ProtoMember(3)]
		public List<ClientGroupBase> groupList { get; set; }

	}

	[ProtoContract]
	public partial class GetGroupPlayerListByGroupIdInfo
	{
		[ProtoMember(1)]
		public ulong groupId { get; set; }

		[ProtoMember(2)]
		public int operationType { get; set; }

	}

	[ProtoContract]
	public partial class GetGroupPlayerListByGroupIdResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public List<ulong> playerList { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendBaseInfo
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int operationType { get; set; }

		[ProtoMember(3)]
		public List<int> setInfo { get; set; }

	}

	[ProtoContract]
	public partial class SetFriendBaseInfoResult
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public int operationType { get; set; }

		[ProtoMember(3)]
		public List<int> setInfo { get; set; }

	}

	[ProtoContract]
	public partial class GetMyGroupInviteJoinGroupList
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int operationType { get; set; }

		[ProtoMember(3)]
		public int result { get; set; }

		[ProtoMember(4)]
		public int serverId { get; set; }

	}

	[ProtoContract]
	public partial class GetMyGroupInviteJoinGroupListResult
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public int operationType { get; set; }

		[ProtoMember(3)]
		public int result { get; set; }

		[ProtoMember(4)]
		public List<ulong> groupList { get; set; }

	}

	[ProtoContract]
	public partial class ChatFriendLevelInfo
	{
		[ProtoMember(1)]
		public ulong myGuid { get; set; }

		[ProtoMember(2)]
		public ulong targetGuid { get; set; }

		[ProtoMember(3)]
		public int type { get; set; }

		[ProtoMember(4)]
		public int giftItemId { get; set; }

		[ProtoMember(5)]
		public int giftCount { get; set; }

		[ProtoMember(6)]
		public string msg { get; set; }

		[ProtoMember(7)]
		public int friendPoint { get; set; }

	}

}
