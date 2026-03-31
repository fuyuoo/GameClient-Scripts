using Aurora.Framework;
using ProtoBuf;
using System.Collections.Generic;
namespace Aurora.Game
{
	//Type:Inner
	public enum ENUM_PlayerInfo
	{
		None = 0,

		PlayerBaseInfoPis = 1,

		BaseAttrPis = 2,

		BagAttrPis = 4,

		CharBaseAttrPis = 8,

		PetPis = 16,

		TeamPis = 32,

		CharGuildAttrPis = 64,

		BloodVesselPis = 128,

	}

	//Type:Inner
	public enum ENUM_OperType
	{
		Login = 0,

		LogOut = 1,

		ChangeName = 2,

		GiveName = 3,

		GMTest = 4,

		Common = 5,

	}

	//Type:Inner
	[ProtoContract]
	public partial class PlayerBaseInfo
	{
		[ProtoMember(1)]
		public long FightPoint { get; set; }

		[ProtoMember(2)]
		public int HenshinPetId { get; set; }

		[ProtoMember(3)]
		public int Level { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public int SceneId { get; set; }

		[ProtoMember(6)]
		public int Sex { get; set; }

		[ProtoMember(7)]
		public int UnitType { get; set; }

		[ProtoMember(8)]
		public ulong ForbiddenLoginEndTime { get; set; }

		[ProtoMember(9)]
		public ulong Guid { get; set; }

		[ProtoMember(10)]
		public uint ServerNum { get; set; }

		[ProtoMember(11)]
		public uint ZoneWorldID { get; set; }

		[ProtoMember(12)]
		public PetInfoAttr_PISct HenshinPet { get; set; }

		[ProtoMember(13)]
		public int PetID { get; set; }

		[ProtoMember(14)]
		public int SelfTeamIndexId { get; set; }

		[ProtoMember(15)]
		public ulong TeamId { get; set; }

		[ProtoMember(16)]
		public int TeamJobTitle { get; set; }

		[ProtoMember(17)]
		public int TeamMemCount { get; set; }

		[ProtoMember(18)]
		public int TeamPlayerCount { get; set; }

		[ProtoMember(19)]
		public int TeamType { get; set; }

		[ProtoMember(20)]
		public ulong GuildGuid { get; set; }

		[ProtoMember(21)]
		public string GuildName { get; set; }

		[ProtoMember(22)]
		public int HeadIcon { get; set; }

		[ProtoMember(23)]
		public int HeadFrame { get; set; }

		[ProtoMember(24)]
		public bool IsOnline { get; set; }

		[ProtoMember(25)]
		public long LastLoginTime { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class ItemAttr_PISct
	{
		[ProtoMember(1)]
		public ulong GUID { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class BaseAttr_PISct
	{
		[ProtoMember(1)]
		public int CharModelID { get; set; }

		[ProtoMember(2)]
		public int Level { get; set; }

		[ProtoMember(3)]
		public string Name { get; set; }

		[ProtoMember(4)]
		public int SceneId { get; set; }

		[ProtoMember(5)]
		public int Sex { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class BagAttr_PISct
	{
		[ProtoMember(1)]
		public List<bool> BankLockState { get; set; }

		[ProtoMember(2)]
		public Dictionary<long, ItemAttr_PISct> EquipItemAttrs { get; set; }
	}

	//Type:Inner
	[ProtoContract]
	public partial class AccountGuid_PISct
	{
		[ProtoMember(1)]
		public ulong Guid { get; set; }

		[ProtoMember(2)]
		public int ZoneWorldId { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class CharBaseAttr_PISct
	{
		[ProtoMember(1)]
		public FaceMakeInfo_PISct CharFaceMake { get; set; }

		[ProtoMember(2)]
		public ulong CreateTime { get; set; }

		[ProtoMember(3)]
		public ulong ForbiddenLoginEndTime { get; set; }

		[ProtoMember(4)]
		public ulong Guid { get; set; }

		[ProtoMember(5)]
		public uint ServerNum { get; set; }

		[ProtoMember(6)]
		public uint ZoneWorldID { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class Pet_PISct
	{
		[ProtoMember(1)]
		public PetFightInfo_PISct CombatPet { get; set; }

		[ProtoMember(2)]
		public PetInfoAttr_PISct HenshinPet { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class PetInfoAttr_PISct
	{
		[ProtoMember(1)]
		public Dictionary<long, int> BasicAttrList { get; set; }
		[ProtoMember(2)]
		public int CombatModelID { get; set; }

		[ProtoMember(3)]
		public int EvolveLevel { get; set; }

		[ProtoMember(4)]
		public int FightPoint { get; set; }

		[ProtoMember(5)]
		public Dictionary<long, PetFlairInfo_PISct> Flair { get; set; }
		[ProtoMember(6)]
		public int GeniusCount { get; set; }

		[ProtoMember(7)]
		public List<PetGeniusInfo_PISct> GeniusList { get; set; }

		[ProtoMember(8)]
		public ulong GUID { get; set; }

		[ProtoMember(9)]
		public float GWTHRate { get; set; }

		[ProtoMember(10)]
		public int IsFightPet { get; set; }

		[ProtoMember(11)]
		public bool IsLocked { get; set; }

		[ProtoMember(12)]
		public int Level { get; set; }

		[ProtoMember(13)]
		public long LevelEXP { get; set; }

		[ProtoMember(14)]
		public string Name { get; set; }

		[ProtoMember(15)]
		public int PetID { get; set; }

		[ProtoMember(16)]
		public int Quality { get; set; }

		[ProtoMember(17)]
		public List<PetSkillBookInfo_PISct> SkillBookList { get; set; }

		[ProtoMember(18)]
		public int StarLevel { get; set; }

		[ProtoMember(19)]
		public int XDValueAGI { get; set; }

		[ProtoMember(20)]
		public int XDValueCON { get; set; }

		[ProtoMember(21)]
		public int XDValueINT { get; set; }

		[ProtoMember(22)]
		public int XDValueSTR { get; set; }

		[ProtoMember(23)]
		public int XianDan { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class PetSkillBookInfo_PISct
	{
		[ProtoMember(1)]
		public int Level { get; set; }

		[ProtoMember(2)]
		public int SkillBookID { get; set; }

		[ProtoMember(3)]
		public int Slot { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class PetFightInfo_PISct
	{
		[ProtoMember(1)]
		public PetInfoAttr_PISct PetInfo { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class PetFlairInfo_PISct
	{
		[ProtoMember(1)]
		public int AllAddValue { get; set; }

		[ProtoMember(2)]
		public int BaseValue { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class PetGeniusInfo_PISct
	{
		[ProtoMember(1)]
		public float Amend { get; set; }

		[ProtoMember(2)]
		public int ID { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class FaceMakeInfo_PISct
	{
		[ProtoMember(1)]
		public Dictionary<long, DyeData_PISct> FmDic { get; set; }
	}

	//Type:Inner
	[ProtoContract]
	public partial class Team_PISct
	{
		[ProtoMember(1)]
		public int SelfTeamIndexId { get; set; }

		[ProtoMember(2)]
		public int TeamFollowState { get; set; }

		[ProtoMember(3)]
		public ulong TeamId { get; set; }

		[ProtoMember(4)]
		public int TeamJobTitle { get; set; }

		[ProtoMember(5)]
		public int TeamMemCount { get; set; }

		[ProtoMember(6)]
		public int TeamPlayerCount { get; set; }

		[ProtoMember(7)]
		public int TeamTarget { get; set; }

		[ProtoMember(8)]
		public int TeamType { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class CharGuildAttr_PISct
	{
		[ProtoMember(1)]
		public ulong GuildGuid { get; set; }

		[ProtoMember(2)]
		public uint GuildLevel { get; set; }

		[ProtoMember(3)]
		public string GuildName { get; set; }

		[ProtoMember(4)]
		public int GuildPostId { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class BloodVessel_PISct
	{
		[ProtoMember(1)]
		public int BigNode { get; set; }

		[ProtoMember(2)]
		public List<double> FightPoint { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class DyeData_PISct
	{
		[ProtoMember(1)]
		public Dictionary<long, int> FaceData { get; set; }
	}

	//Type:Inner
	[ProtoContract]
	public partial class PlayerInfo
	{
		[ProtoMember(1)]
		public PlayerBaseInfo PlayerBaseInfo_PI { get; set; }

		[ProtoMember(2)]
		public BaseAttr_PISct BaseAttr_PI { get; set; }

		[ProtoMember(3)]
		public BagAttr_PISct BagAttr_PI { get; set; }

		[ProtoMember(4)]
		public CharBaseAttr_PISct CharBaseAttr_PI { get; set; }

		[ProtoMember(5)]
		public Pet_PISct Pet_PI { get; set; }

		[ProtoMember(6)]
		public Team_PISct Team_PI { get; set; }

		[ProtoMember(7)]
		public CharGuildAttr_PISct CharGuildAttr_PI { get; set; }

		[ProtoMember(8)]
		public BloodVessel_PISct BloodVessel_PI { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_GetPlayerInfoReply
	[ProtoContract]
	public partial class GetPlayerInfoRequest
	{
		[ProtoMember(1)]
		public AccountGuid_PISct AccountGuid { get; set; }

		[ProtoMember(2)]
		public ulong ePlayerInfo { get; set; }

	}

	//Type:Inner
	//Target:W2S
	[ProtoContract]
	public partial class GetPlayerInfoReply
	{
		[ProtoMember(1)]
		public PlayerInfo PlayerInfo { get; set; }

		[ProtoMember(2)]
		public ulong ePlayerInfo { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class PlayerInfoAskUnit
	{
		[ProtoMember(1)]
		public AccountGuid_PISct AccountGuid { get; set; }

		[ProtoMember(2)]
		public ulong ePlayerInfo { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_GetPlayerInfoListReply
	[ProtoContract]
	public partial class GetPlayerInfoListRequest
	{
		[ProtoMember(1)]
		public List<PlayerInfoAskUnit> playerInfoAskUnitList { get; set; }

	}

	//Type:Inner
	//Target:W2S
	[ProtoContract]
	public partial class GetPlayerInfoListReply
	{
		[ProtoMember(1)]
		public List<PlayerInfo> PlayerInfoList { get; set; }

		[ProtoMember(2)]
		public List<ulong> ePlayerInfoList { get; set; }

	}

}
