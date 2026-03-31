using Aurora.Framework;
using ProtoBuf;
using System.Collections.Generic;
namespace Aurora.Game
{
	[ProtoContract]
	public partial class GetAnnouncementListReq
	{
		[ProtoMember(1)]
		public string noticeid { get; set; }

	}

	[ProtoContract]
	public partial class NoticeItem
	{
		[ProtoMember(1)]
		public string NoticeId { get; set; }

		[ProtoMember(2)]
		public string Title { get; set; }

		[ProtoMember(3)]
		public string Priority { get; set; }

		[ProtoMember(4)]
		public string Context1 { get; set; }

		[ProtoMember(5)]
		public string Context2 { get; set; }

		[ProtoMember(6)]
		public string Context3 { get; set; }

		[ProtoMember(7)]
		public string CreateTime { get; set; }

		[ProtoMember(8)]
		public string LastTime { get; set; }

		[ProtoMember(9)]
		public int AutoOpen { get; set; }

		[ProtoMember(10)]
		public string BgUrl { get; set; }

	}

	[ProtoContract]
	public partial class GetAnnouncementListReply
	{
		[ProtoMember(1)]
		public int result { get; set; }

		[ProtoMember(2)]
		public int autoOpen { get; set; }

		[ProtoMember(3)]
		public List<NoticeItem> noticelistdata { get; set; }

	}

}
