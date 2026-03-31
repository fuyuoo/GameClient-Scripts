using Aurora.Framework;
using ProtoBuf;
using System.Collections.Generic;
namespace Aurora.Game
{
	//Type:Inner
	public enum ETeamJobTitle
	{
		eInvalid = 0,

		eLeader = 1,

		eSubLeader = 2,

		eMmeber = 3,

	}

	//Type:Inner
	public enum ENUM_TEAMCENTER_OP
	{
		None=0,

		Suc=1,

		saveTCTeamMemberToRedis_Suc = 10,

		saveTCTeamMemberToRedis_Redis_Faild = 11,

		saveTCTeamInfoToRedis_JsonMarshal_Error = 21,

		saveTCTeamInfoToRedis_Redis_Error = 22,

		saveTCTeamInfoToRedis_saveTCTeamMember_Error = 23,

		loadTCTeamInfoFromRedis_Suc = 30,

		loadTCTeamInfoFromRedis_TeamIdInvalid = 31,

		loadTCTeamInfoFromRedis_RedisError = 32,

		loadTCTeamInfoFromRedis_JsonUnmarshal_Error = 33,

		deleteTCTeamInfoFromRedis_Suc = 40,

		deleteTCTeamInfoFromRedis_Redis_Error = 41,

		deleteTCTeamInfoFromRedis_DeleteTeamMemberInfo_Error = 42,

		getPlayerTeamIdFromRedis_Suc = 50,

		getPlayerTeamIdFromRedis_Redis_Error = 51,

		TCAskTeamInfoByTeamIdRp_Suc = 100,

		TCAskTeamInfoByTeamIdRp_OverTime = 101,

		TCAskTeamInfoByTeamIdRp_AcqLockFaild = 102,

		TCAskTeamInfoByPlayerGuidRp_Suc = 200,

		TCAskTeamInfoByPlayerGuidRp_OverTime = 201,

		TCAskTeamInfoByPlayerGuidRp_AcqLockFaild_Player = 202,

		TCAskTeamInfoByPlayerGuidRp_AcqLockFaild_Team = 203,

		CreateTeam_Suc = 300,

		CreateTeam_GetNewTeamId_Faild = 301,

		CreateTeam_SaveTeamInfo_JsonMarshal_Error = 302,

		CreateTeam_SaveTeamInfo_Redis_Error = 303,

		CreateTeam_SavePlayerTeamId_Redis_Error = 304,

		CreateTeam_CheckPlayerTeamId_PlayerHasTeam = 305,

		CreateTeam_CheckPlayerTeamId_GenTeamLockKey_Faild = 306,

		CreateTeam_CheckPlayerTeamId_LockKey_AcquireLock_Faild = 307,

		JoinTeam_Suc = 400,

		JoinTeam_CheckPlayerTeamId_Error = 401,

		JoinTeam_CheckPlayerTeamId_PlayerHasTeam = 402,

		JoinTeam_CheckPlayerTeamId_newTeamMemListEmpty = 403,

		JoinTeam_CheckTeam_GetTeamInfoFaild = 404,

		JoinTeam_CheckTeam_PlayerExistence = 405,

		JoinTeam_CheckTeam_TeamTypeInvalid = 406,

		JoinTeam_CheckTeam_TeamFull = 407,

		JoinTeam_CheckTeam_OpPlayerInvalid = 408,

		JoinTeam_CheckTeam_TeamIdInvalid = 409,

		JoinTeam_CheckTeam_Team_Lock_Faild = 410,

		LeaveTeam_Suc = 500,

		LeaveTeam_Team_Lock_Faild = 501,

		AppointedJobTitle_Suc = 600,

		AppointedJobTitle_OpPlayer_Error = 601,

		AppointedJobTitle_OpPlayer_TeamIdInvalid = 602,

		AppointedJobTitle_LeaderPlayer_Error = 603,

		AppointedJobTitle_LeaderPlayer_TeamIdInvalid = 604,

		AppointedJobTitle_TeamIdInvalid = 605,

		AppointedJobTitle_TeamLeader_Nil = 606,

		AppointedJobTitle_TeamLeaderGuid_Dif = 607,

		AppointedJobTitle_OpPlayer_NoTeam = 608,

		AppointedJobTitle_InvalidJobTitle = 609,

		AppointedJobTitle_Team_Lock_Faild = 610,

		AppointedJobTitle_OpPlayer_Lock_Faild = 611,

		AppointedJobTitle_LeaderPlayer_Lock_Faild = 612,

		TCAskTeamInfoListByTeamIdList_Suc = 700,

		TCAskTeamInfoListByTeamIdList_Load_Error = 701,

		TCAskTeamInfoListByTeamIdList_OverTime = 702,

		TCAskTeamInfoListByTeamIdList_AcqLockFaild = 703,

		RobotJoinTeam_Suc = 800,

		RobotJoinTeam_CheckTeam_GetTeamInfoFaild = 801,

		RobotJoinTeam_CheckTeam_TeamTypeInvalid = 802,

		RobotJoinTeam_CheckTeam_TeamFull = 803,

		RobotJoinTeam_CheckTeam_OpPlayerInvalid = 804,

		RobotJoinTeam_CheckTeam_TeamIdInvalid = 805,

		RobotJoinTeam_CheckTeam_Team_Lock_Faild = 806,

		RobotJoinTeam_CheckPlayerTeamId_newTeamMemListEmpty = 807,

		RobotLeaveTeam_Suc = 900,

		RobotLeaveTeam_Team_Lock_Faild = 901,

		RobotLeaveTeam_TeamID_Invalid = 902,

	}

	//Type:Inner
	[ProtoContract]
	public partial class TCTeamMember
	{
		[ProtoMember(1)]
		public ulong TeamId { get; set; }

		[ProtoMember(2)]
		public ulong PlayerGuid { get; set; }

		[ProtoMember(3)]
		public int PlayerIndex { get; set; }

		[ProtoMember(4)]
		public int PlayerTitle { get; set; }

		[ProtoMember(5)]
		public int PlayerType { get; set; }

		[ProtoMember(6)]
		public int ZoneWorldID { get; set; }

	}

	//Type:Inner
	[ProtoContract]
	public partial class TCTeamInfo
	{
		[ProtoMember(1)]
		public ulong TeamId { get; set; }

		[ProtoMember(2)]
		public int TeamType { get; set; }

		[ProtoMember(3)]
		public int LeaderIndex { get; set; }

		[ProtoMember(4)]
		public Dictionary<long, TCTeamMember> TCTeamMemberDic { get; set; }
	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCAskTeamInfoByTeamIdRequest
	{
		[ProtoMember(1)]
		public ulong teamId { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCAskTeamInfoByPlayerGuidRequest
	{
		[ProtoMember(1)]
		public ulong playerGuid { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCCreateTeamRequest
	{
		[ProtoMember(1)]
		public TCTeamInfo TCTeamInfoEle { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCPlayerJoinTeamRequest
	{
		[ProtoMember(1)]
		public ulong TeamId { get; set; }

		[ProtoMember(2)]
		public int TeamMaxCount { get; set; }

		[ProtoMember(3)]
		public int TeamType { get; set; }

		[ProtoMember(4)]
		public ulong opPlayerGuid { get; set; }

		[ProtoMember(5)]
		public List<TCTeamMember> TCTeamMemberList { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCPlayerLeaveTeamRequest
	{
		[ProtoMember(1)]
		public ulong TeamId { get; set; }

		[ProtoMember(2)]
		public int TeamMaxCount { get; set; }

		[ProtoMember(3)]
		public List<TCTeamMember> TCTeamMemberList { get; set; }

		[ProtoMember(4)]
		public ulong newLeaderGuid { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCRobotJoinTeamRequest
	{
		[ProtoMember(1)]
		public ulong TeamId { get; set; }

		[ProtoMember(2)]
		public int TeamMaxCount { get; set; }

		[ProtoMember(3)]
		public int TeamType { get; set; }

		[ProtoMember(4)]
		public ulong opPlayerGuid { get; set; }

		[ProtoMember(5)]
		public List<TCTeamMember> TCTeamMemberList { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCRobotLeaveTeamRequest
	{
		[ProtoMember(1)]
		public ulong TeamId { get; set; }

		[ProtoMember(2)]
		public int TeamMaxCount { get; set; }

		[ProtoMember(3)]
		public List<TCTeamMember> TCTeamMemberList { get; set; }

		[ProtoMember(4)]
		public ulong newLeaderGuid { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoReply
	[ProtoContract]
	public partial class TCTeamAppointedJobTitleRequest
	{
		[ProtoMember(1)]
		public ulong TeamId { get; set; }

		[ProtoMember(2)]
		public ulong curLeaderGuid { get; set; }

		[ProtoMember(3)]
		public ulong opPlayerGuid { get; set; }

		[ProtoMember(4)]
		public int opPlayerJobTitle { get; set; }

	}

	//Type:Inner
	//Target:S2W
	//Response W2S_TCTeamInfoListReply
	[ProtoContract]
	public partial class TCAskTeamInfoListByTeamIdListRequest
	{
		[ProtoMember(1)]
		public List<ulong> TeamIdList { get; set; }

	}

}
