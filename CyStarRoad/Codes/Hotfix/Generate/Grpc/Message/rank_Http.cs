using Aurora.Framework;
using ProtoBuf;
using System.Collections.Generic;
namespace Aurora.Game
{
	public enum RankType
	{
		RankTypeNone = 0,

	//总评分
		FightPoint = 101,

	//装备
		Equip = 102,

	//等级
		Level = 103,

	//职级or驭灵师等级
		MasterPath = 104,

	//幻灵总评分
		Pet = 201,

	//繁荣度(暂无)
		Guild = 301,

	// 公会等级排行
		GuildLevel = 302,

	// 公会捐献度排行
		GuildContribution = 303,

	//战分（双生树积分）
		TTChasingScore = 401,

	//混沌之塔
		HeroTrail = 601,

	//梦魇之城
		SecretTerritory = 605,

	}

	[ProtoContract]
	public partial class RoleRankInfo
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int zwid { get; set; }

		[ProtoMember(3)]
		public string name { get; set; }

		[ProtoMember(4)]
		public int sex { get; set; }

		[ProtoMember(5)]
		public int level { get; set; }

		[ProtoMember(6)]
		public long fightPoint { get; set; }

		[ProtoMember(7)]
		public int rank { get; set; }

		[ProtoMember(8)]
		public int tilte { get; set; }

		[ProtoMember(9)]
		public string guildName { get; set; }

	}

	[ProtoContract]
	public partial class GuildRankInfo
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public int zwid { get; set; }

		[ProtoMember(3)]
		public string guildName { get; set; }

		[ProtoMember(4)]
		public int level { get; set; }

		[ProtoMember(6)]
		public ulong masterGuid { get; set; }

		[ProtoMember(7)]
		public int rank { get; set; }

		[ProtoMember(8)]
		public int memberCount { get; set; }

		[ProtoMember(9)]
		public string guildIcon { get; set; }

		[ProtoMember(10)]
		public string masterName { get; set; }

		[ProtoMember(11)]
		public string notice { get; set; }

	}

	[ProtoContract]
	public partial class PetRankInfo
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

		[ProtoMember(2)]
		public ulong ownerId { get; set; }

		[ProtoMember(3)]
		public string name { get; set; }

		[ProtoMember(4)]
		public int petID { get; set; }

		[ProtoMember(5)]
		public string petName { get; set; }

		[ProtoMember(6)]
		public int rank { get; set; }

	}

	[ProtoContract]
	public partial class RankDataInfo
	{
		[ProtoMember(1)]
		public RoleRankInfo role { get; set; }

		[ProtoMember(2)]
		public GuildRankInfo guild { get; set; }

		[ProtoMember(3)]
		public PetRankInfo pet { get; set; }

		[ProtoMember(10)]
		public long rankValue { get; set; }

		[ProtoMember(11)]
		public long rankValue2 { get; set; }

	}

	[ProtoContract]
	public partial class GetRankListReq
	{
		[ProtoMember(1)]
		public ulong charGuid { get; set; }

	//排行榜大类 0：角色 1：公会 2：队伍 3:单个幻灵
		[ProtoMember(3)]
		public int rankGroup { get; set; }

	//排行榜类型
		[ProtoMember(4)]
		public int rankType { get; set; }

	//三级页签 0：总榜 1：好友
		[ProtoMember(5)]
		public int rankFlag { get; set; }

	//分页 0：全部  （总共100行&每页50行）
		[ProtoMember(6)]
		public int rankPage { get; set; }

	}

	[ProtoContract]
	public partial class GetRankListReply
	{
		[ProtoMember(1)]
		public ulong charGuid { get; set; }

		[ProtoMember(2)]
		public int rankGroup { get; set; }

		[ProtoMember(3)]
		public int rankType { get; set; }

		[ProtoMember(4)]
		public int rankFlag { get; set; }

		[ProtoMember(5)]
		public int rankPage { get; set; }

		[ProtoMember(10)]
		public List<RankDataInfo> data { get; set; }

		[ProtoMember(20)]
		public RankDataInfo selfInfo { get; set; }

	}

	[ProtoContract]
	public partial class GetTwinsTreeRankListReq
	{
		[ProtoMember(1)]
		public ulong charGuid { get; set; }

	//分页 0：全部  （总共100行&每页50行）
		[ProtoMember(2)]
		public int rankPage { get; set; }

	}

	[ProtoContract]
	public partial class TwinsTreeRankInfo
	{
		[ProtoMember(1)]
		public ulong charGuid { get; set; }

		[ProtoMember(2)]
		public int zwid { get; set; }

		[ProtoMember(3)]
		public string name { get; set; }

		[ProtoMember(4)]
		public int sex { get; set; }

		[ProtoMember(5)]
		public string icon { get; set; }

		[ProtoMember(10)]
		public int rank { get; set; }

		[ProtoMember(11)]
		public long rankValue { get; set; }

	}

	[ProtoContract]
	public partial class GetTwinsTreeRankListReply
	{
		[ProtoMember(1)]
		public ulong charGuid { get; set; }

		[ProtoMember(2)]
		public int rankPage { get; set; }

		[ProtoMember(10)]
		public List<TwinsTreeRankInfo> data { get; set; }

		[ProtoMember(20)]
		public TwinsTreeRankInfo selfInfo { get; set; }

	}

	[ProtoContract]
	public partial class GetPetInfoReq
	{
		[ProtoMember(1)]
		public ulong GUID { get; set; }

	}

	[ProtoContract]
	public partial class GetPetInfoReply
	{
		[ProtoMember(1)]
		public ulong GUID { get; set; }

		[ProtoMember(2)]
		public int Ret { get; set; }

		[ProtoMember(3)]
		public ulong OwnerId { get; set; }

		[ProtoMember(10)]
		public PetInfoAttr_PISct PetInfo { get; set; }

	}

}
