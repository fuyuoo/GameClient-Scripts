using Aurora.Framework;
using ProtoBuf;
using System.Collections.Generic;
namespace Aurora.Game
{
	[ProtoContract]
	public partial class RequestOfflineChatGroupReq
	{
		[ProtoMember(1)]
		public int zoneWorldId { get; set; }

		[ProtoMember(2)]
		public ulong guid { get; set; }

		[ProtoMember(3)]
		public int messagetype { get; set; }

		[ProtoMember(4)]
		public int messagesubtype { get; set; }

	}

	[ProtoContract]
	public partial class RequestOfflineChatGroupReply
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public List<ulong> groupid { get; set; }

	}

	[ProtoContract]
	public partial class OfflineOperNoticeReq
	{
		[ProtoMember(1)]
		public ulong guid { get; set; }

	}

	[ProtoContract]
	public partial class OfflineOperNoticeReply
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public List<DispatchOperNoticeInfo> notices { get; set; }

	}

}
