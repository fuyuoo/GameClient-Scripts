/**************************************************
 **这个文件是跟随proto协议一起自动生成的，不可手动修改！
 **************************************************/
using ProtoBuf;
namespace Game.Core
{
	// 协议消息的属性
	public class MessageInfoAttribute : System.Attribute
	{
		public string commentsString = "";
		public MessageInfoAttribute(string str)
		{
			this.commentsString = str;
		}
	}
	#region ====================PublicMessage 消息ID ====================
	#endregion


	#region ====================CLProtocol 消息ID ====================
	///<summary>
	///好友申请 &#64;ID=20206
	[MessageInfo("好友申请 &#64;ID=20206")]
	public sealed partial class CLAddFriendApplyReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLAddFriendApplyReq; } }
	}
	///<summary>
	///好友拉黑 &#64;ID=20210
	[MessageInfo("好友拉黑 &#64;ID=20210")]
	public sealed partial class CLAddFriendPlayerReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLAddFriendPlayerReq; } }
	}
	///<summary>
	///添加好友 &#64;ID=3000
	[MessageInfo("添加好友 &#64;ID=3000")]
	public sealed partial class CLAddOneFriendReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLAddOneFriendReq; } }
	}
	///<summary>
	///同意好友 &#64;ID=3001
	[MessageInfo("同意好友 &#64;ID=3001")]
	public sealed partial class CLAgreeFriendReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLAgreeFriendReq; } }
	}
	///<summary>
	///同步  每次打开界面在同步一下 &#64;ID=3002
	[MessageInfo("同步  每次打开界面在同步一下 &#64;ID=3002")]
	public sealed partial class CLAllFriendInvitationReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLAllFriendInvitationReq; } }
	}
	///<summary>
	///请求好友礼物 &#64;ID=3003
	[MessageInfo("请求好友礼物 &#64;ID=3003")]
	public sealed partial class CLAllGiftReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLAllGiftReq; } }
	}
	///<summary>
	/// 请求一键领取食堂餐食 空字段 &#64;ID=22603
	[MessageInfo(" 请求一键领取食堂餐食 空字段 &#64;ID=22603")]
	public sealed partial class CLAllPowerRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLAllPowerRewardReq; } }
	}
	///<summary>
	///同意好友申请 &#64;ID=20207
	[MessageInfo("同意好友申请 &#64;ID=20207")]
	public sealed partial class CLApproveFriendApplyReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLApproveFriendApplyReq; } }
	}
	///<summary>
	///竞技场获取数据 &#64;ID=22700
	[MessageInfo("竞技场获取数据 &#64;ID=22700")]
	public sealed partial class CLArenaGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLArenaGetData; } }
	}
	///<summary>
	///竞技场请求挑战对手 &#64;ID=22701
	[MessageInfo("竞技场请求挑战对手 &#64;ID=22701")]
	public sealed partial class CLArenaReqChallenge : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLArenaReqChallenge; } }
	}
	///<summary>
	///BI &#64;ID=3004
	[MessageInfo("BI &#64;ID=3004")]
	public sealed partial class CLBILog : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLBILog; } }
	}
	///<summary>
	///购买首冲礼包 &#64;ID=23301
	[MessageInfo("购买首冲礼包 &#64;ID=23301")]
	public sealed partial class CLBuyFirstChargeGift : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLBuyFirstChargeGift; } }
	}
	///<summary>
	///修改玩家性别 &#64;ID=20013
	[MessageInfo("修改玩家性别 &#64;ID=20013")]
	public sealed partial class CLChangeGenderReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLChangeGenderReq; } }
	}
	///<summary>
	///玩家修改名字 &#64;ID=20015
	[MessageInfo("玩家修改名字 &#64;ID=20015")]
	public sealed partial class CLChangeNameReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLChangeNameReq; } }
	}
	///<summary>
	///修改个性签名 &#64;ID=20012
	[MessageInfo("修改个性签名 &#64;ID=20012")]
	public sealed partial class CLChangeSignReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLChangeSignReq; } }
	}
	///<summary>
	///客户端领取广告奖励 &#64;ID=3005
	[MessageInfo("客户端领取广告奖励 &#64;ID=3005")]
	public sealed partial class CLClientAdReceive : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLClientAdReceive; } }
	}
	///<summary>
	///客户端触发新手引导组 &#64;ID=21901
	[MessageInfo("客户端触发新手引导组 &#64;ID=21901")]
	public sealed partial class CLClientTriggerGuideReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLClientTriggerGuideReq; } }
	}
	///<summary>
	/// 请求领取每日签到累签奖励 &#64;ID=20604
	[MessageInfo(" 请求领取每日签到累签奖励 &#64;ID=20604")]
	public sealed partial class CLDailySignInGetAccruedAward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDailySignInGetAccruedAward; } }
	}
	///<summary>
	/// 请求领取每日签到奖励 &#64;ID=20603
	[MessageInfo(" 请求领取每日签到奖励 &#64;ID=20603")]
	public sealed partial class CLDailySignInGetAward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDailySignInGetAward; } }
	}
	///<summary>
	/// 请求每日签到信息 &#64;ID=20602
	[MessageInfo(" 请求每日签到信息 &#64;ID=20602")]
	public sealed partial class CLDailySignInGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDailySignInGetData; } }
	}
	///<summary>
	///一键删除邮件 &#64;ID=20405
	[MessageInfo("一键删除邮件 &#64;ID=20405")]
	public sealed partial class CLDelAllReadMailReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDelAllReadMailReq; } }
	}
	///<summary>
	///删除一个好友 &#64;ID=20211
	[MessageInfo("删除一个好友 &#64;ID=20211")]
	public sealed partial class CLDelFriendPlayerReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDelFriendPlayerReq; } }
	}
	///<summary>
	///玩家删除邮件 &#64;ID=20404
	[MessageInfo("玩家删除邮件 &#64;ID=20404")]
	public sealed partial class CLDelMailReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDelMailReq; } }
	}
	///<summary>
	///删除一个好友 &#64;ID=3006
	[MessageInfo("删除一个好友 &#64;ID=3006")]
	public sealed partial class CLDelOneFriendReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDelOneFriendReq; } }
	}
	///<summary>
	/// 删除账号 &#64;ID=20018
	[MessageInfo(" 删除账号 &#64;ID=20018")]
	public sealed partial class CLDeleteAccount : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDeleteAccount; } }
	}
	///<summary>
	///物品分解 &#64;ID=20301
	[MessageInfo("物品分解 &#64;ID=20301")]
	public sealed partial class CLDivideItemReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLDivideItemReq; } }
	}
	///<summary>
	///分享 &#64;ID=3007
	[MessageInfo("分享 &#64;ID=3007")]
	public sealed partial class CLEnterInvitationCodeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLEnterInvitationCodeReq; } }
	}
	///<summary>
	///完成阶段宝箱 &#64;ID=21200
	[MessageInfo("完成阶段宝箱 &#64;ID=21200")]
	public sealed partial class CLFinishCommonExpBoxData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLFinishCommonExpBoxData; } }
	}
	///<summary>
	///======================首冲礼包========================================= &#64;ID=23300
	[MessageInfo("======================首冲礼包========================================= &#64;ID=23300")]
	public sealed partial class CLFirstChargeGetReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLFirstChargeGetReward; } }
	}
	///<summary>
	///领取对应玩家所有任务奖励 &#64;ID=3008
	[MessageInfo("领取对应玩家所有任务奖励 &#64;ID=3008")]
	public sealed partial class CLFriendGrowthQuestReceiveAllRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLFriendGrowthQuestReceiveAllRewardReq; } }
	}
	///<summary>
	///领取对应玩家任务奖励 &#64;ID=3009
	[MessageInfo("领取对应玩家任务奖励 &#64;ID=3009")]
	public sealed partial class CLFriendGrowthQuestReceiveRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLFriendGrowthQuestReceiveRewardReq; } }
	}
	///<summary>
	///打开对应玩家任务 &#64;ID=3010
	[MessageInfo("打开对应玩家任务 &#64;ID=3010")]
	public sealed partial class CLFriendGrowthQuestRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLFriendGrowthQuestRewardReq; } }
	}
	///<summary>
	///领取拉新奖励 &#64;ID=3011
	[MessageInfo("领取拉新奖励 &#64;ID=3011")]
	public sealed partial class CLFriendRasinRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLFriendRasinRewardReq; } }
	}
	///<summary>
	///同步功能解锁 &#64;ID=3012
	[MessageInfo("同步功能解锁 &#64;ID=3012")]
	public sealed partial class CLFuntionUnLockReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLFuntionUnLockReq; } }
	}
	///<summary>
	///请求千抽奖励 &#64;ID=21501
	[MessageInfo("请求千抽奖励 &#64;ID=21501")]
	public sealed partial class CLGachaBonusGetAward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGachaBonusGetAward; } }
	}
	///<summary>
	///请求千抽信息 &#64;ID=21500
	[MessageInfo("请求千抽信息 &#64;ID=21500")]
	public sealed partial class CLGachaBonusGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGachaBonusGetData; } }
	}
	///<summary>
	/// 轮盘抽奖 &#64;ID=20605
	[MessageInfo(" 轮盘抽奖 &#64;ID=20605")]
	public sealed partial class CLGachaWheelReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGachaWheelReward; } }
	}
	///<summary>
	/// 领取活动奖励 &#64;ID=21100
	[MessageInfo(" 领取活动奖励 &#64;ID=21100")]
	public sealed partial class CLGetActivityReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetActivityReward; } }
	}
	///<summary>
	///获取好友申请列表 &#64;ID=20209
	[MessageInfo("获取好友申请列表 &#64;ID=20209")]
	public sealed partial class CLGetFriendApplyListReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetFriendApplyListReq; } }
	}
	///<summary>
	///获取好友列表 &#64;ID=20212
	[MessageInfo("获取好友列表 &#64;ID=20212")]
	public sealed partial class CLGetFriendPlayerListReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetFriendPlayerListReq; } }
	}
	///<summary>
	/// 领取功能预告对应奖励 &#64;ID=21800
	[MessageInfo(" 领取功能预告对应奖励 &#64;ID=21800")]
	public sealed partial class CLGetFuncPrevReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetFuncPrevReward; } }
	}
	///<summary>
	/// 公会活跃度激励获取信息 &#64;ID=22022
	[MessageInfo(" 公会活跃度激励获取信息 &#64;ID=22022")]
	public sealed partial class CLGetGuildActiveInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetGuildActiveInfo; } }
	}
	///<summary>
	/// 获取公会详情 &#64;ID=22033
	[MessageInfo(" 获取公会详情 &#64;ID=22033")]
	public sealed partial class CLGetGuildDetail : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetGuildDetail; } }
	}
	///<summary>
	/// 公会日志获取 &#64;ID=22025
	[MessageInfo(" 公会日志获取 &#64;ID=22025")]
	public sealed partial class CLGetGuildLogs : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetGuildLogs; } }
	}
	///<summary>
	/// 点击领取后发送领取额外奖励请求  &#64;ID=22802
	[MessageInfo(" 点击领取后发送领取额外奖励请求  &#64;ID=22802")]
	public sealed partial class CLGetHookExtraRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetHookExtraRewardReq; } }
	}
	///<summary>
	/// 点击领取发送领取奖励请求 &#64;ID=22801
	[MessageInfo(" 点击领取发送领取奖励请求 &#64;ID=22801")]
	public sealed partial class CLGetHookRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetHookRewardReq; } }
	}
	///<summary>
	/// 领取问卷奖励 &#64;ID=21700
	[MessageInfo(" 领取问卷奖励 &#64;ID=21700")]
	public sealed partial class CLGetQuestionReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetQuestionReward; } }
	}
	///<summary>
	/// 请求七日活动数据 &#64;ID=21101
	[MessageInfo(" 请求七日活动数据 &#64;ID=21101")]
	public sealed partial class CLGetSevenDayActivityData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGetSevenDayActivityData; } }
	}
	///<summary>
	///======================商城购买礼包========================================= &#64;ID=23400
	[MessageInfo("======================商城购买礼包========================================= &#64;ID=23400")]
	public sealed partial class CLGiftBuy : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGiftBuy; } }
	}
	///<summary>
	///gm 指令 &#64;ID=20014
	[MessageInfo("gm 指令 &#64;ID=20014")]
	public sealed partial class CLGmReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGmReq; } }
	}
	///<summary>
	///请求购买等级基金 &#64;ID=20901
	[MessageInfo("请求购买等级基金 &#64;ID=20901")]
	public sealed partial class CLGradedFundBuyFund : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGradedFundBuyFund; } }
	}
	///<summary>
	///请求领取普通等级基金  &#64;ID=20902
	[MessageInfo("请求领取普通等级基金  &#64;ID=20902")]
	public sealed partial class CLGradedFundGetComWeal : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGradedFundGetComWeal; } }
	}
	///<summary>
	///请求充值返利数据 &#64;ID=20900
	[MessageInfo("请求充值返利数据 &#64;ID=20900")]
	public sealed partial class CLGradedFundGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGradedFundGetData; } }
	}
	///<summary>
	///请求领取超级等级基金 &#64;ID=20903
	[MessageInfo("请求领取超级等级基金 &#64;ID=20903")]
	public sealed partial class CLGradedFundGetSuperWeal : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGradedFundGetSuperWeal; } }
	}
	///<summary>
	///强制引导组完成(非正常情况调用) &#64;ID=3013
	[MessageInfo("强制引导组完成(非正常情况调用) &#64;ID=3013")]
	public sealed partial class CLGuideGroupFinishReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuideGroupFinishReq; } }
	}
	///<summary>
	///引导步骤完成 &#64;ID=21900
	[MessageInfo("引导步骤完成 &#64;ID=21900")]
	public sealed partial class CLGuideStepFinishReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuideStepFinishReq; } }
	}
	///<summary>
	/// 公会活跃度激励领取奖励 &#64;ID=22023
	[MessageInfo(" 公会活跃度激励领取奖励 &#64;ID=22023")]
	public sealed partial class CLGuildActiveReceive : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildActiveReceive; } }
	}
	///<summary>
	///公会申请 &#64;ID=22003
	[MessageInfo("公会申请 &#64;ID=22003")]
	public sealed partial class CLGuildApply : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildApply; } }
	}
	///<summary>
	///公会申请列表操作 &#64;ID=22007
	[MessageInfo("公会申请列表操作 &#64;ID=22007")]
	public sealed partial class CLGuildApplyMgr : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildApplyMgr; } }
	}
	///<summary>
	///公会申请列表 &#64;ID=22005
	[MessageInfo("公会申请列表 &#64;ID=22005")]
	public sealed partial class CLGuildApplyMgrList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildApplyMgrList; } }
	}
	///<summary>
	///公会砍价礼包砍价 &#64;ID=22020
	[MessageInfo("公会砍价礼包砍价 &#64;ID=22020")]
	public sealed partial class CLGuildBargaining : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBargaining; } }
	}
	///<summary>
	///公会砍价礼包购买 &#64;ID=22021
	[MessageInfo("公会砍价礼包购买 &#64;ID=22021")]
	public sealed partial class CLGuildBargainingBuy : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBargainingBuy; } }
	}
	///<summary>
	///公会砍价礼包查询 &#64;ID=22019
	[MessageInfo("公会砍价礼包查询 &#64;ID=22019")]
	public sealed partial class CLGuildBargainingInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBargainingInfo; } }
	}
	///<summary>
	///公会 BOSS 挑战 &#64;ID=3014
	[MessageInfo("公会 BOSS 挑战 &#64;ID=3014")]
	public sealed partial class CLGuildBossAtkBegin : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBossAtkBegin; } }
	}
	///<summary>
	///公会 BOSS 次数购买 &#64;ID=3015
	[MessageInfo("公会 BOSS 次数购买 &#64;ID=3015")]
	public sealed partial class CLGuildBossBuyCount : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBossBuyCount; } }
	}
	///<summary>
	///公会 BOSS 进入 &#64;ID=3016
	[MessageInfo("公会 BOSS 进入 &#64;ID=3016")]
	public sealed partial class CLGuildBossEnter : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBossEnter; } }
	}
	///<summary>
	///公会 BOSS 总排行 &#64;ID=3017
	[MessageInfo("公会 BOSS 总排行 &#64;ID=3017")]
	public sealed partial class CLGuildBossRank : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBossRank; } }
	}
	///<summary>
	///公会 BOSS 扫荡 &#64;ID=3018
	[MessageInfo("公会 BOSS 扫荡 &#64;ID=3018")]
	public sealed partial class CLGuildBossSweep : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildBossSweep; } }
	}
	///<summary>
	///创建公会 &#64;ID=22000
	[MessageInfo("创建公会 &#64;ID=22000")]
	public sealed partial class CLGuildCreate : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildCreate; } }
	}
	///<summary>
	///解散公会 &#64;ID=22010
	[MessageInfo("解散公会 &#64;ID=22010")]
	public sealed partial class CLGuildDismiss : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildDismiss; } }
	}
	///<summary>
	///公会捐献 &#64;ID=22011
	[MessageInfo("公会捐献 &#64;ID=22011")]
	public sealed partial class CLGuildDonate : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildDonate; } }
	}
	///<summary>
	///修改公会信息 &#64;ID=22004
	[MessageInfo("修改公会信息 &#64;ID=22004")]
	public sealed partial class CLGuildEdit : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildEdit; } }
	}
	///<summary>
	///一键加入 &#64;ID=22002
	[MessageInfo("一键加入 &#64;ID=22002")]
	public sealed partial class CLGuildFastJoin : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildFastJoin; } }
	}
	///<summary>
	///公会大厅 &#64;ID=22001
	[MessageInfo("公会大厅 &#64;ID=22001")]
	public sealed partial class CLGuildHall : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildHall; } }
	}
	///<summary>
	///弹劾会长 &#64;ID=3019
	[MessageInfo("弹劾会长 &#64;ID=3019")]
	public sealed partial class CLGuildImpeach : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildImpeach; } }
	}
	///<summary>
	/// 发起公会邀请 &#64;ID=22026
	[MessageInfo(" 发起公会邀请 &#64;ID=22026")]
	public sealed partial class CLGuildInvite : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildInvite; } }
	}
	///<summary>
	///公会邀请加入 &#64;ID=3020
	[MessageInfo("公会邀请加入 &#64;ID=3020")]
	public sealed partial class CLGuildInviteJoin : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildInviteJoin; } }
	}
	///<summary>
	/// 获取公会邀请玩家列表 &#64;ID=22027
	[MessageInfo(" 获取公会邀请玩家列表 &#64;ID=22027")]
	public sealed partial class CLGuildInviteList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildInviteList; } }
	}
	///<summary>
	/// 公会邀请回复 &#64;ID=22028
	[MessageInfo(" 公会邀请回复 &#64;ID=22028")]
	public sealed partial class CLGuildInviteReply : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildInviteReply; } }
	}
	///<summary>
	///公会互助物品请求 &#64;ID=22035
	[MessageInfo("公会互助物品请求 &#64;ID=22035")]
	public sealed partial class CLGuildItemHelp : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildItemHelp; } }
	}
	///<summary>
	///公会互助物品列表查询 &#64;ID=22034
	[MessageInfo("公会互助物品列表查询 &#64;ID=22034")]
	public sealed partial class CLGuildItemHelpList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildItemHelpList; } }
	}
	///<summary>
	///公会日志 &#64;ID=3021
	[MessageInfo("公会日志 &#64;ID=3021")]
	public sealed partial class CLGuildLog : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildLog; } }
	}
	///<summary>
	/// 公会邮件 &#64;ID=22039
	[MessageInfo(" 公会邮件 &#64;ID=22039")]
	public sealed partial class CLGuildMail : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMail; } }
	}
	///<summary>
	///主按钮请求 &#64;ID=3022
	[MessageInfo("主按钮请求 &#64;ID=3022")]
	public sealed partial class CLGuildMain : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMain; } }
	}
	///<summary>
	///公会互助给成员助力 &#64;ID=22037
	[MessageInfo("公会互助给成员助力 &#64;ID=22037")]
	public sealed partial class CLGuildMemberHelp : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMemberHelp; } }
	}
	///<summary>
	///公会互助成员列表查询 &#64;ID=22036
	[MessageInfo("公会互助成员列表查询 &#64;ID=22036")]
	public sealed partial class CLGuildMemberHelpList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMemberHelpList; } }
	}
	///<summary>
	///公会成员管理 &#64;ID=22008
	[MessageInfo("公会成员管理 &#64;ID=22008")]
	public sealed partial class CLGuildMemberMgr : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMemberMgr; } }
	}
	///<summary>
	///公会成员管理 &#64;ID=22006
	[MessageInfo("公会成员管理 &#64;ID=22006")]
	public sealed partial class CLGuildMemberMgrList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMemberMgrList; } }
	}
	///<summary>
	/// 获取公会内成员排行 &#64;ID=22031
	[MessageInfo(" 获取公会内成员排行 &#64;ID=22031")]
	public sealed partial class CLGuildMemberRankGet : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMemberRankGet; } }
	}
	///<summary>
	/// 公会排行榜大厅 &#64;ID=22032
	[MessageInfo(" 公会排行榜大厅 &#64;ID=22032")]
	public sealed partial class CLGuildMemberRankHome : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMemberRankHome; } }
	}
	///<summary>
	/// 公会合并请求操作 &#64;ID=22018
	[MessageInfo(" 公会合并请求操作 &#64;ID=22018")]
	public sealed partial class CLGuildMerge : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMerge; } }
	}
	///<summary>
	/// 公会合并请求 &#64;ID=22017
	[MessageInfo(" 公会合并请求 &#64;ID=22017")]
	public sealed partial class CLGuildMergeApply : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMergeApply; } }
	}
	///<summary>
	/// 公会合并请求列表 &#64;ID=22016
	[MessageInfo(" 公会合并请求列表 &#64;ID=22016")]
	public sealed partial class CLGuildMergeList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildMergeList; } }
	}
	///<summary>
	///退出公会 &#64;ID=22009
	[MessageInfo("退出公会 &#64;ID=22009")]
	public sealed partial class CLGuildQuit : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildQuit; } }
	}
	///<summary>
	///公会排行榜 &#64;ID=3023
	[MessageInfo("公会排行榜 &#64;ID=3023")]
	public sealed partial class CLGuildRank : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildRank; } }
	}
	///<summary>
	/// 获取公会排行榜 &#64;ID=22030
	[MessageInfo(" 获取公会排行榜 &#64;ID=22030")]
	public sealed partial class CLGuildRankGet : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildRankGet; } }
	}
	///<summary>
	///公会搜索 &#64;ID=22038
	[MessageInfo("公会搜索 &#64;ID=22038")]
	public sealed partial class CLGuildSearch : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildSearch; } }
	}
	///<summary>
	///发送私聊邀请 &#64;ID=3024
	[MessageInfo("发送私聊邀请 &#64;ID=3024")]
	public sealed partial class CLGuildSendPlayerInvite : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildSendPlayerInvite; } }
	}
	///<summary>
	///发送世界邀请 &#64;ID=3025
	[MessageInfo("发送世界邀请 &#64;ID=3025")]
	public sealed partial class CLGuildSendWorldInvite : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildSendWorldInvite; } }
	}
	///<summary>
	///公会商店 &#64;ID=22012
	[MessageInfo("公会商店 &#64;ID=22012")]
	public sealed partial class CLGuildShop : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildShop; } }
	}
	///<summary>
	///公会商店购买 &#64;ID=22013
	[MessageInfo("公会商店购买 &#64;ID=22013")]
	public sealed partial class CLGuildShopBuy : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildShopBuy; } }
	}
	///<summary>
	///公会科技 &#64;ID=3026
	[MessageInfo("公会科技 &#64;ID=3026")]
	public sealed partial class CLGuildTech : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildTech; } }
	}
	///<summary>
	///公会科技强化 &#64;ID=3027
	[MessageInfo("公会科技强化 &#64;ID=3027")]
	public sealed partial class CLGuildTechLevelup : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildTechLevelup; } }
	}
	///<summary>
	///公会科技重置 &#64;ID=3028
	[MessageInfo("公会科技重置 &#64;ID=3028")]
	public sealed partial class CLGuildTechReset : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildTechReset; } }
	}
	///<summary>
	///公会 TOP 请求 &#64;ID=3029
	[MessageInfo("公会 TOP 请求 &#64;ID=3029")]
	public sealed partial class CLGuildTopList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLGuildTopList; } }
	}
	///<summary>
	/// 请求头像框信息 &#64;ID=20504
	[MessageInfo(" 请求头像框信息 &#64;ID=20504")]
	public sealed partial class CLHeadFrame : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLHeadFrame; } }
	}
	///<summary>
	/// 请求头像信息 &#64;ID=20502
	[MessageInfo(" 请求头像信息 &#64;ID=20502")]
	public sealed partial class CLHeadIconReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLHeadIconReq; } }
	}
	///<summary>
	///客户端到服务器的 heartbeat    消息 的 id 必须是固定的 1002 &#64;ID=1002
	[MessageInfo("客户端到服务器的 heartbeat    消息 的 id 必须是固定的 1002 &#64;ID=1002")]
	public sealed partial class CLHeartBeat : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLHeartBeat; } }
	}
	///<summary>
	/// 请求当前信息 &#64;ID=22500
	[MessageInfo(" 请求当前信息 &#64;ID=22500")]
	public sealed partial class CLHeavenlyDaoInfoReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLHeavenlyDaoInfoReq; } }
	}
	///<summary>
	/// 请求晋升 &#64;ID=22501
	[MessageInfo(" 请求晋升 &#64;ID=22501")]
	public sealed partial class CLHeavenlyDaoPromoteReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLHeavenlyDaoPromoteReq; } }
	}
	///<summary>
	///领取邀请奖励 &#64;ID=22402
	[MessageInfo("领取邀请奖励 &#64;ID=22402")]
	public sealed partial class CLInviteTaskGetReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLInviteTaskGetReward; } }
	}
	///<summary>
	///邀请任务列表 &#64;ID=22400
	[MessageInfo("邀请任务列表 &#64;ID=22400")]
	public sealed partial class CLInviteTaskList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLInviteTaskList; } }
	}
	///<summary>
	///邀请分享 &#64;ID=22401
	[MessageInfo("邀请分享 &#64;ID=22401")]
	public sealed partial class CLInviteTaskShare : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLInviteTaskShare; } }
	}
	///<summary>
	/// 退出游戏 &#64;ID=1001
	[MessageInfo(" 退出游戏 &#64;ID=1001")]
	public sealed partial class CLLogout : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLLogout; } }
	}
	///<summary>
	///请求邮件信息 &#64;ID=20400
	[MessageInfo("请求邮件信息 &#64;ID=20400")]
	public sealed partial class CLMailAllListReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMailAllListReq; } }
	}
	///<summary>
	///请求提交任务 （领取任务奖励） &#64;ID=21000
	[MessageInfo("请求提交任务 （领取任务奖励） &#64;ID=21000")]
	public sealed partial class CLMissionSubmit : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMissionSubmit; } }
	}
	///<summary>
	///请求提交任务 （领取任务奖励） &#64;ID=21001
	[MessageInfo("请求提交任务 （领取任务奖励） &#64;ID=21001")]
	public sealed partial class CLMissionSubmitById : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMissionSubmitById; } }
	}
	///<summary>
	///请求购买月卡数据 &#64;ID=20801
	[MessageInfo("请求购买月卡数据 &#64;ID=20801")]
	public sealed partial class CLMonthlyCardBuyCard : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMonthlyCardBuyCard; } }
	}
	///<summary>
	///请求月卡数据 &#64;ID=20800
	[MessageInfo("请求月卡数据 &#64;ID=20800")]
	public sealed partial class CLMonthlyCardGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMonthlyCardGetData; } }
	}
	///<summary>
	///请求月卡2.0数据 &#64;ID=21401
	[MessageInfo("请求月卡2.0数据 &#64;ID=21401")]
	public sealed partial class CLMonthlyCardNewGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMonthlyCardNewGetData; } }
	}
	///<summary>
	///请求月卡2.0额外奖励 &#64;ID=21402
	[MessageInfo("请求月卡2.0额外奖励 &#64;ID=21402")]
	public sealed partial class CLMonthlyCardNewGetExtraReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMonthlyCardNewGetExtraReward; } }
	}
	///<summary>
	/// 我的红包 &#64;ID=23001
	[MessageInfo(" 我的红包 &#64;ID=23001")]
	public sealed partial class CLMyRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLMyRedEnvelopeReq; } }
	}
	///<summary>
	///新手客户端触发的新手信息 &#64;ID=3030
	[MessageInfo("新手客户端触发的新手信息 &#64;ID=3030")]
	public sealed partial class CLNewGuideClientStartReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLNewGuideClientStartReq; } }
	}
	///<summary>
	///新手的下一步操作信息 &#64;ID=3031
	[MessageInfo("新手的下一步操作信息 &#64;ID=3031")]
	public sealed partial class CLNewGuideStepInfoReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLNewGuideStepInfoReq; } }
	}
	///<summary>
	/// 请求领取指定体力包 &#64;ID=22604
	[MessageInfo(" 请求领取指定体力包 &#64;ID=22604")]
	public sealed partial class CLOnePowerRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLOnePowerRewardReq; } }
	}
	///<summary>
	/// 请求打开挂机奖励页面 &#64;ID=22800
	[MessageInfo(" 请求打开挂机奖励页面 &#64;ID=22800")]
	public sealed partial class CLOpenHookReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLOpenHookReq; } }
	}
	///<summary>
	/// 请求打开体力界面 &#64;ID=22600
	[MessageInfo(" 请求打开体力界面 &#64;ID=22600")]
	public sealed partial class CLOpenPowerBuyingReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLOpenPowerBuyingReq; } }
	}
	///<summary>
	/// 打开红包 &#64;ID=23002
	[MessageInfo(" 打开红包 &#64;ID=23002")]
	public sealed partial class CLOpenRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLOpenRedEnvelopeReq; } }
	}
	///<summary>
	/// 付款预请求 &#64;ID=20017
	[MessageInfo(" 付款预请求 &#64;ID=20017")]
	public sealed partial class CLPaymentPreRequestReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLPaymentPreRequestReq; } }
	}
	///<summary>
	///请求其他玩家信息 &#64;ID=20019
	[MessageInfo("请求其他玩家信息 &#64;ID=20019")]
	public sealed partial class CLPlayerOtherInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLPlayerOtherInfo; } }
	}
	///<summary>
	///请求玩家简略信息 &#64;ID=20026
	[MessageInfo("请求玩家简略信息 &#64;ID=20026")]
	public sealed partial class CLPlayerSimpleInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLPlayerSimpleInfo; } }
	}
	///<summary>
	/// 请求购买体力 &#64;ID=22601
	[MessageInfo(" 请求购买体力 &#64;ID=22601")]
	public sealed partial class CLPowerBuyingReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLPowerBuyingReq; } }
	}
	///<summary>
	/// 请求打开食堂餐食界面 空字段 &#64;ID=22602
	[MessageInfo(" 请求打开食堂餐食界面 空字段 &#64;ID=22602")]
	public sealed partial class CLPowerRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLPowerRewardReq; } }
	}
	///<summary>
	/// 聊天去掉私聊红点 &#64;ID=3032
	[MessageInfo(" 聊天去掉私聊红点 &#64;ID=3032")]
	public sealed partial class CLPrivateRed : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLPrivateRed; } }
	}
	///<summary>
	///问卷奖励邮件 &#64;ID=3033
	[MessageInfo("问卷奖励邮件 &#64;ID=3033")]
	public sealed partial class CLQuestAwardToMailReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLQuestAwardToMailReq; } }
	}
	///<summary>
	/// 问卷去掉红点 &#64;ID=3034
	[MessageInfo(" 问卷去掉红点 &#64;ID=3034")]
	public sealed partial class CLQuestRed : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLQuestRed; } }
	}
	///<summary>
	///打开问卷页面 &#64;ID=3035
	[MessageInfo("打开问卷页面 &#64;ID=3035")]
	public sealed partial class CLQuestReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLQuestReq; } }
	}
	///<summary>
	/// 排行榜首页 &#64;ID=23203
	[MessageInfo(" 排行榜首页 &#64;ID=23203")]
	public sealed partial class CLRankHome : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRankHome; } }
	}
	///<summary>
	/// 排行榜点赞 &#64;ID=23201
	[MessageInfo(" 排行榜点赞 &#64;ID=23201")]
	public sealed partial class CLRankLike : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRankLike; } }
	}
	///<summary>
	/// 排行榜列表 &#64;ID=23200
	[MessageInfo(" 排行榜列表 &#64;ID=23200")]
	public sealed partial class CLRankList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRankList; } }
	}
	///<summary>
	///玩家读取一封邮件的 &#64;ID=20401
	[MessageInfo("玩家读取一封邮件的 &#64;ID=20401")]
	public sealed partial class CLReadMailReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReadMailReq; } }
	}
	///<summary>
	///玩家领取所有邮件 &#64;ID=20403
	[MessageInfo("玩家领取所有邮件 &#64;ID=20403")]
	public sealed partial class CLReceiveAllMailReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReceiveAllMailReq; } }
	}
	///<summary>
	///玩家领取东西 &#64;ID=20402
	[MessageInfo("玩家领取东西 &#64;ID=20402")]
	public sealed partial class CLReceiveMailReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReceiveMailReq; } }
	}
	///<summary>
	///一键领取 &#64;ID=20204
	[MessageInfo("一键领取 &#64;ID=20204")]
	public sealed partial class CLReciveAllGiftReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReciveAllGiftReq; } }
	}
	///<summary>
	/// 领取排行进度奖励 &#64;ID=23202
	[MessageInfo(" 领取排行进度奖励 &#64;ID=23202")]
	public sealed partial class CLReciveRankProgressGift : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReciveRankProgressGift; } }
	}
	///<summary>
	///领取单个礼物 &#64;ID=20203
	[MessageInfo("领取单个礼物 &#64;ID=20203")]
	public sealed partial class CLReciveSingleGiftReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReciveSingleGiftReq; } }
	}
	///<summary>
	///请求推荐好友 &#64;ID=3036
	[MessageInfo("请求推荐好友 &#64;ID=3036")]
	public sealed partial class CLRecommendFriendReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRecommendFriendReq; } }
	}
	///<summary>
	///请求推荐好友 &#64;ID=20205
	[MessageInfo("请求推荐好友 &#64;ID=20205")]
	public sealed partial class CLRecommendNewFriendReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRecommendNewFriendReq; } }
	}
	///<summary>
	/// 红包列表 &#64;ID=23000
	[MessageInfo(" 红包列表 &#64;ID=23000")]
	public sealed partial class CLRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRedEnvelopeReq; } }
	}
	///<summary>
	/// 领取礼包码对应道具奖励 &#64;ID=21300
	[MessageInfo(" 领取礼包码对应道具奖励 &#64;ID=21300")]
	public sealed partial class CLRedeemCodeRewardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRedeemCodeRewardReq; } }
	}
	///<summary>
	///拒绝好友 &#64;ID=3037
	[MessageInfo("拒绝好友 &#64;ID=3037")]
	public sealed partial class CLRefuseFriendReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRefuseFriendReq; } }
	}
	///<summary>
	///拒绝好友申请 &#64;ID=20208
	[MessageInfo("拒绝好友申请 &#64;ID=20208")]
	public sealed partial class CLRemoveFriendApplyReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLRemoveFriendApplyReq; } }
	}
	///<summary>
	///替换头像框 &#64;ID=20501
	[MessageInfo("替换头像框 &#64;ID=20501")]
	public sealed partial class CLReplaceHeadFrame : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReplaceHeadFrame; } }
	}
	///<summary>
	///替换头像 &#64;ID=20500
	[MessageInfo("替换头像 &#64;ID=20500")]
	public sealed partial class CLReplaceHeadIconReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLReplaceHeadIconReq; } }
	}
	///<summary>
	///好友搜索 &#64;ID=20214
	[MessageInfo("好友搜索 &#64;ID=20214")]
	public sealed partial class CLSearchFriendByParamReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSearchFriendByParamReq; } }
	}
	///<summary>
	///一键赠送 &#64;ID=20202
	[MessageInfo("一键赠送 &#64;ID=20202")]
	public sealed partial class CLSendAllGiftReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSendAllGiftReq; } }
	}
	///<summary>
	/// 聊天 &#64;ID=3038
	[MessageInfo(" 聊天 &#64;ID=3038")]
	public sealed partial class CLSendChatInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSendChatInfo; } }
	}
	///<summary>
	/// 发送跑马灯 &#64;ID=23100
	[MessageInfo(" 发送跑马灯 &#64;ID=23100")]
	public sealed partial class CLSendRaceLampReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSendRaceLampReq; } }
	}
	///<summary>
	/// 发送红包 &#64;ID=23003
	[MessageInfo(" 发送红包 &#64;ID=23003")]
	public sealed partial class CLSendRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSendRedEnvelopeReq; } }
	}
	///<summary>
	///赠送礼物 &#64;ID=20201
	[MessageInfo("赠送礼物 &#64;ID=20201")]
	public sealed partial class CLSendSingleGiftReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSendSingleGiftReq; } }
	}
	///<summary>
	///自动领取七日签到奖励信息 &#64;ID=3039
	[MessageInfo("自动领取七日签到奖励信息 &#64;ID=3039")]
	public sealed partial class CLSevenDaySignInRewardRequest : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSevenDaySignInRewardRequest; } }
	}
	///<summary>
	/// 请求领取七日签到奖励 &#64;ID=20601
	[MessageInfo(" 请求领取七日签到奖励 &#64;ID=20601")]
	public sealed partial class CLSevenSignInGetAward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSevenSignInGetAward; } }
	}
	///<summary>
	/// 请求七日签到信息 &#64;ID=20600
	[MessageInfo(" 请求七日签到信息 &#64;ID=20600")]
	public sealed partial class CLSevenSignInGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSevenSignInGetData; } }
	}
	///<summary>
	///分享 &#64;ID=3040
	[MessageInfo("分享 &#64;ID=3040")]
	public sealed partial class CLSharePosterReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSharePosterReq; } }
	}
	///<summary>
	///请求签到消息 &#64;ID=3041
	[MessageInfo("请求签到消息 &#64;ID=3041")]
	public sealed partial class CLSignInInfoRequest : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSignInInfoRequest; } }
	}
	///<summary>
	///领取签到奖励信息 &#64;ID=3042
	[MessageInfo("领取签到奖励信息 &#64;ID=3042")]
	public sealed partial class CLSignInRewardRequest : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSignInRewardRequest; } }
	}
	///<summary>
	///一键领取签到奖励信息 &#64;ID=3043
	[MessageInfo("一键领取签到奖励信息 &#64;ID=3043")]
	public sealed partial class CLSignMonthRewardRequest : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSignMonthRewardRequest; } }
	}
	///<summary>
	///请求好友信息 (会同步好友列表，好友申请列表和黑名单) &#64;ID=20200
	[MessageInfo("请求好友信息 (会同步好友列表，好友申请列表和黑名单) &#64;ID=20200")]
	public sealed partial class CLSyncAllFriendsReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSyncAllFriendsReq; } }
	}
	///<summary>
	///向服务端同步设置数据 &#64;ID=20506
	[MessageInfo("向服务端同步设置数据 &#64;ID=20506")]
	public sealed partial class CLSyncSettingReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLSyncSettingReq; } }
	}
	///<summary>
	///======================限时商城购买礼包========================================= &#64;ID=21600
	[MessageInfo("======================限时商城购买礼包========================================= &#64;ID=21600")]
	public sealed partial class CLTimeGiftBuy : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLTimeGiftBuy; } }
	}
	///<summary>
	/// 举报信息 &#64;ID=22900
	[MessageInfo(" 举报信息 &#64;ID=22900")]
	public sealed partial class CLTipOffReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLTipOffReq; } }
	}
	///<summary>
	///请求领取充值返利奖励 &#64;ID=20701
	[MessageInfo("请求领取充值返利奖励 &#64;ID=20701")]
	public sealed partial class CLTopupRebateGetAward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLTopupRebateGetAward; } }
	}
	///<summary>
	///请求充值返利数据 &#64;ID=20700
	[MessageInfo("请求充值返利数据 &#64;ID=20700")]
	public sealed partial class CLTopupRebateGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLTopupRebateGetData; } }
	}
	///<summary>
	///首页 &#64;ID=22300
	[MessageInfo("首页 &#64;ID=22300")]
	public sealed partial class CLTotalRechargeGetReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLTotalRechargeGetReward; } }
	}
	///<summary>
	///手动解锁头像框，前提是已拥有。 &#64;ID=20505
	[MessageInfo("手动解锁头像框，前提是已拥有。 &#64;ID=20505")]
	public sealed partial class CLUnlockHeadFrame : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLUnlockHeadFrame; } }
	}
	///<summary>
	///手动解锁头像，前提是已拥有。 &#64;ID=20503
	[MessageInfo("手动解锁头像，前提是已拥有。 &#64;ID=20503")]
	public sealed partial class CLUnlockHeadIcon : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLUnlockHeadIcon; } }
	}
	///<summary>
	///添加备注 &#64;ID=20213
	[MessageInfo("添加备注 &#64;ID=20213")]
	public sealed partial class CLUpdateFriendRemarkReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLUpdateFriendRemarkReq; } }
	}
	///<summary>
	///请求服务器的时间 &#64;ID=20016
	[MessageInfo("请求服务器的时间 &#64;ID=20016")]
	public sealed partial class CLUpdateServerTime : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLUpdateServerTime; } }
	}
	///<summary>
	///物品使用 &#64;ID=20300
	[MessageInfo("物品使用 &#64;ID=20300")]
	public sealed partial class CLUseItemReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLUseItemReq; } }
	}
	///<summary>
	///周卡领取 &#64;ID=23401
	[MessageInfo("周卡领取 &#64;ID=23401")]
	public sealed partial class CLWeekCardReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLWeekCardReq; } }
	}
	///<summary>
	/// 聊天拉取 &#64;ID=3044
	[MessageInfo(" 聊天拉取 &#64;ID=3044")]
	public sealed partial class CLWorldMsgGet : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLWorldMsgGet; } }
	}
	///<summary>
	///如需修改请联系中台同步修改编译网关 &#64;ID=1000
	[MessageInfo("如需修改请联系中台同步修改编译网关 &#64;ID=1000")]
	public sealed partial class CL_LOGIN_REQ : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CL_LOGIN_REQ; } }
	}
	///<summary>
	///玩家注销登出 &#64;ID=3045
	[MessageInfo("玩家注销登出 &#64;ID=3045")]
	public sealed partial class CL_PlayerData_LoginOut : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CL_PlayerData_LoginOut; } }
	}
	///<summary>
	///玩家数据请求 &#64;ID=20000
	[MessageInfo("玩家数据请求 &#64;ID=20000")]
	public sealed partial class CL_PlayerData_REQ : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CL_PlayerData_REQ; } }
	}
	///<summary>
	///首页 &#64;ID=22100
	[MessageInfo("首页 &#64;ID=22100")]
	public sealed partial class CL_TowerMain : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CL_TowerMain; } }
	}
	///<summary>
	///爬塔开始 &#64;ID=22101
	[MessageInfo("爬塔开始 &#64;ID=22101")]
	public sealed partial class CL_TowerStart : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CL_TowerStart; } }
	}
	///<summary>
	///操作黑名单 &#64;ID=3046
	[MessageInfo("操作黑名单 &#64;ID=3046")]
	public sealed partial class CLblacklistOperationReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.CLblacklistOperationReq; } }
	}
	#endregion
	#region ==================== LCProtocol 消息ID ====================
	///<summary>
	///AF 埋点相关数据 &#64;ID=4000
	[MessageInfo("AF 埋点相关数据 &#64;ID=4000")]
	public sealed partial class LCAFData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCAFData; } }
	}
	///<summary>
	///好友申请返回 &#64;ID=20206
	[MessageInfo("好友申请返回 &#64;ID=20206")]
	public sealed partial class LCAddFriendApplyResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCAddFriendApplyResult; } }
	}
	///<summary>
	///好友拉黑 &#64;ID=20210
	[MessageInfo("好友拉黑 &#64;ID=20210")]
	public sealed partial class LCAddFriendResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCAddFriendResult; } }
	}
	///<summary>
	///同步全部物品信息 &#64;ID=4001
	[MessageInfo("同步全部物品信息 &#64;ID=4001")]
	public sealed partial class LCAllItemList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCAllItemList; } }
	}
	///<summary>
	/// 服务器响应领取体力包结果 &#64;ID=22603
	[MessageInfo(" 服务器响应领取体力包结果 &#64;ID=22603")]
	public sealed partial class LCAllPowerRewardRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCAllPowerRewardRes; } }
	}
	///<summary>
	/// 点击好友申请返回 &#64;ID=4002
	[MessageInfo(" 点击好友申请返回 &#64;ID=4002")]
	public sealed partial class LCApplyFriendRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCApplyFriendRes; } }
	}
	///<summary>
	///同意好友申请返回 &#64;ID=20207
	[MessageInfo("同意好友申请返回 &#64;ID=20207")]
	public sealed partial class LCApproveFriendApplyResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCApproveFriendApplyResult; } }
	}
	///<summary>
	///竞技场请求挑战对手 &#64;ID=22701
	[MessageInfo("竞技场请求挑战对手 &#64;ID=22701")]
	public sealed partial class LCArenaChallengeResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCArenaChallengeResult; } }
	}
	///<summary>
	///竞技场获取数据 &#64;ID=22700
	[MessageInfo("竞技场获取数据 &#64;ID=22700")]
	public sealed partial class LCArenaGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCArenaGetData; } }
	}
	///<summary>
	///属性升级 回包 &#64;ID=20010
	[MessageInfo("属性升级 回包 &#64;ID=20010")]
	public sealed partial class LCAttributeLevelUp : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCAttributeLevelUp; } }
	}
	///<summary>
	/// 黑名单列表 &#64;ID=4003
	[MessageInfo(" 黑名单列表 &#64;ID=4003")]
	public sealed partial class LCBlackPlayerRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCBlackPlayerRes; } }
	}
	///<summary>
	/// 广播协会消息 &#64;ID=4004
	[MessageInfo(" 广播协会消息 &#64;ID=4004")]
	public sealed partial class LCBroadcastGuideChatInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCBroadcastGuideChatInfo; } }
	}
	///<summary>
	/// 私聊通知消息 &#64;ID=4005
	[MessageInfo(" 私聊通知消息 &#64;ID=4005")]
	public sealed partial class LCBroadcastPrivateChatInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCBroadcastPrivateChatInfo; } }
	}
	///<summary>
	/// 广播跑马灯 &#64;ID=23101
	[MessageInfo(" 广播跑马灯 &#64;ID=23101")]
	public sealed partial class LCBroadcastRaceLamp : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCBroadcastRaceLamp; } }
	}
	///<summary>
	/// 广播系统消息 &#64;ID=23100
	[MessageInfo(" 广播系统消息 &#64;ID=23100")]
	public sealed partial class LCBroadcastSystemChatInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCBroadcastSystemChatInfo; } }
	}
	///<summary>
	///购买首冲礼包 &#64;ID=23301
	[MessageInfo("购买首冲礼包 &#64;ID=23301")]
	public sealed partial class LCBuyFirstChargeGiftRet : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCBuyFirstChargeGiftRet; } }
	}
	///<summary>
	///兑换码 &#64;ID=4006
	[MessageInfo("兑换码 &#64;ID=4006")]
	public sealed partial class LCCDKeyUse : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCCDKeyUse; } }
	}
	///<summary>
	///申请销号返回 &#64;ID=4007
	[MessageInfo("申请销号返回 &#64;ID=4007")]
	public sealed partial class LCCancellationRst : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCCancellationRst; } }
	}
	///<summary>
	///修改玩家性别返回 &#64;ID=20013
	[MessageInfo("修改玩家性别返回 &#64;ID=20013")]
	public sealed partial class LCChangeGenderRst : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCChangeGenderRst; } }
	}
	///<summary>
	///改名 &#64;ID=20015
	[MessageInfo("改名 &#64;ID=20015")]
	public sealed partial class LCChangeNameRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCChangeNameRes; } }
	}
	///<summary>
	///修改个性签名返回 &#64;ID=20012
	[MessageInfo("修改个性签名返回 &#64;ID=20012")]
	public sealed partial class LCChangeSignRst : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCChangeSignRst; } }
	}
	///<summary>
	///广告客户端上报数据 &#64;ID=4008
	[MessageInfo("广告客户端上报数据 &#64;ID=4008")]
	public sealed partial class LCClientAdData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCClientAdData; } }
	}
	///<summary>
	///======================奖励通用展示开始========================================== &#64;ID=20904
	[MessageInfo("======================奖励通用展示开始========================================== &#64;ID=20904")]
	public sealed partial class LCCommonAwardDisplay : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCCommonAwardDisplay; } }
	}
	///<summary>
	///阶段宝箱相关数据 &#64;ID=21201
	[MessageInfo("阶段宝箱相关数据 &#64;ID=21201")]
	public sealed partial class LCCommonExpBoxData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCCommonExpBoxData; } }
	}
	///<summary>
	/// 请求领取每日签到累签奖励 &#64;ID=20604
	[MessageInfo(" 请求领取每日签到累签奖励 &#64;ID=20604")]
	public sealed partial class LCDailySignInGetAccruedAwardRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDailySignInGetAccruedAwardRe; } }
	}
	///<summary>
	/// 请求领取每日签到奖励 &#64;ID=20603
	[MessageInfo(" 请求领取每日签到奖励 &#64;ID=20603")]
	public sealed partial class LCDailySignInGetAwardRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDailySignInGetAwardRe; } }
	}
	///<summary>
	/// 请求每日签到信息 &#64;ID=20602
	[MessageInfo(" 请求每日签到信息 &#64;ID=20602")]
	public sealed partial class LCDailySignInGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDailySignInGetDataRe; } }
	}
	///<summary>
	///一键删除返回 &#64;ID=20405
	[MessageInfo("一键删除返回 &#64;ID=20405")]
	public sealed partial class LCDelAllReadMailRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDelAllReadMailRes; } }
	}
	///<summary>
	///删除好友 &#64;ID=20211
	[MessageInfo("删除好友 &#64;ID=20211")]
	public sealed partial class LCDelFriendResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDelFriendResult; } }
	}
	///<summary>
	///删除一封邮件返回 &#64;ID=20404
	[MessageInfo("删除一封邮件返回 &#64;ID=20404")]
	public sealed partial class LCDelMailRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDelMailRes; } }
	}
	///<summary>
	/// 删除账号 &#64;ID=20018
	[MessageInfo(" 删除账号 &#64;ID=20018")]
	public sealed partial class LCDeleteAccount : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDeleteAccount; } }
	}
	///<summary>
	///物品分解 &#64;ID=20301
	[MessageInfo("物品分解 &#64;ID=20301")]
	public sealed partial class LCDivideItemRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDivideItemRes; } }
	}
	///<summary>
	///掉落道具同步展示 &#64;ID=20300
	[MessageInfo("掉落道具同步展示 &#64;ID=20300")]
	public sealed partial class LCDropItemListRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCDropItemListRes; } }
	}
	///<summary>
	///完成阶段宝箱 &#64;ID=21200
	[MessageInfo("完成阶段宝箱 &#64;ID=21200")]
	public sealed partial class LCFinishCommonExpBoxData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFinishCommonExpBoxData; } }
	}
	///<summary>
	///首冲礼包数据同步消息 &#64;ID=23302
	[MessageInfo("首冲礼包数据同步消息 &#64;ID=23302")]
	public sealed partial class LCFirstChargeGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFirstChargeGetDataRe; } }
	}
	///<summary>
	///打开界面同步 &#64;ID=4009
	[MessageInfo("打开界面同步 &#64;ID=4009")]
	public sealed partial class LCFriendInvitationMainRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFriendInvitationMainRes; } }
	}
	///<summary>
	/// 友好度变更 &#64;ID=20216
	[MessageInfo(" 友好度变更 &#64;ID=20216")]
	public sealed partial class LCFriendPointChange : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFriendPointChange; } }
	}
	///<summary>
	///	登录领取列表下发 &#64;ID=21802
	[MessageInfo("	登录领取列表下发 &#64;ID=21802")]
	public sealed partial class LCFuncPrevPushAll : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFuncPrevPushAll; } }
	}
	///<summary>
	/// 领取解锁奖励结果 &#64;ID=21800
	[MessageInfo(" 领取解锁奖励结果 &#64;ID=21800")]
	public sealed partial class LCFuncPrevReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFuncPrevReward; } }
	}
	///<summary>
	///	登录开放列表下发 &#64;ID=21801
	[MessageInfo("	登录开放列表下发 &#64;ID=21801")]
	public sealed partial class LCFunctionOpenPushAll : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFunctionOpenPushAll; } }
	}
	///<summary>
	///	功能开放同步前端 &#64;ID=21803
	[MessageInfo("	功能开放同步前端 &#64;ID=21803")]
	public sealed partial class LCFunctionOpenSync : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCFunctionOpenSync; } }
	}
	///<summary>
	/// 返回领取千抽奖励 &#64;ID=21501
	[MessageInfo(" 返回领取千抽奖励 &#64;ID=21501")]
	public sealed partial class LCGachaBonusGetAwardRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGachaBonusGetAwardRe; } }
	}
	///<summary>
	/// 返回千抽信息 &#64;ID=21500
	[MessageInfo(" 返回千抽信息 &#64;ID=21500")]
	public sealed partial class LCGachaBonusGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGachaBonusGetDataRe; } }
	}
	///<summary>
	/// 轮盘抽奖 &#64;ID=20605
	[MessageInfo(" 轮盘抽奖 &#64;ID=20605")]
	public sealed partial class LCGachaWheelReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGachaWheelReward; } }
	}
	///<summary>
	///领取活动奖励 &#64;ID=21100
	[MessageInfo("领取活动奖励 &#64;ID=21100")]
	public sealed partial class LCGetActivityReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetActivityReward; } }
	}
	///<summary>
	///好友申请列表返回 &#64;ID=20209
	[MessageInfo("好友申请列表返回 &#64;ID=20209")]
	public sealed partial class LCGetFriendApplyListResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetFriendApplyListResult; } }
	}
	///<summary>
	///好友列表返回 &#64;ID=20212
	[MessageInfo("好友列表返回 &#64;ID=20212")]
	public sealed partial class LCGetFriendPlayerListInfoResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetFriendPlayerListInfoResult; } }
	}
	///<summary>
	///领取首冲礼包奖励成功失败返回 &#64;ID=23300
	[MessageInfo("领取首冲礼包奖励成功失败返回 &#64;ID=23300")]
	public sealed partial class LCGetFristChargeRewardRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetFristChargeRewardRe; } }
	}
	///<summary>
	/// 公会活跃度激励获取信息 &#64;ID=22022
	[MessageInfo(" 公会活跃度激励获取信息 &#64;ID=22022")]
	public sealed partial class LCGetGuildActiveInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetGuildActiveInfo; } }
	}
	///<summary>
	/// 获取公会详情 &#64;ID=22033
	[MessageInfo(" 获取公会详情 &#64;ID=22033")]
	public sealed partial class LCGetGuildDetail : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetGuildDetail; } }
	}
	///<summary>
	/// 公会日志获取 &#64;ID=22025
	[MessageInfo(" 公会日志获取 &#64;ID=22025")]
	public sealed partial class LCGetGuildLogs : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetGuildLogs; } }
	}
	///<summary>
	/// 领取问卷奖励 &#64;ID=21700
	[MessageInfo(" 领取问卷奖励 &#64;ID=21700")]
	public sealed partial class LCGetQuestionReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetQuestionReward; } }
	}
	///<summary>
	///开放中的七日活动数据 &#64;ID=21101
	[MessageInfo("开放中的七日活动数据 &#64;ID=21101")]
	public sealed partial class LCGetSevenDayActivityData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGetSevenDayActivityData; } }
	}
	///<summary>
	///======================商城购买礼包========================================= &#64;ID=23400
	[MessageInfo("======================商城购买礼包========================================= &#64;ID=23400")]
	public sealed partial class LCGiftBuyRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGiftBuyRes; } }
	}
	///<summary>
	///响应购买等级基金 &#64;ID=20901
	[MessageInfo("响应购买等级基金 &#64;ID=20901")]
	public sealed partial class LCGradedFundBuyFundRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGradedFundBuyFundRe; } }
	}
	///<summary>
	///响应领取普通等级基金  &#64;ID=20902
	[MessageInfo("响应领取普通等级基金  &#64;ID=20902")]
	public sealed partial class LCGradedFundGetComWealRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGradedFundGetComWealRe; } }
	}
	///<summary>
	///响应请求等级基金数据 &#64;ID=20900
	[MessageInfo("响应请求等级基金数据 &#64;ID=20900")]
	public sealed partial class LCGradedFundGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGradedFundGetDataRe; } }
	}
	///<summary>
	///响应领取超级等级基金 &#64;ID=20903
	[MessageInfo("响应领取超级等级基金 &#64;ID=20903")]
	public sealed partial class LCGradedFundGetSuperWealRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGradedFundGetSuperWealRe; } }
	}
	///<summary>
	/// 跨天通知 &#64;ID=4010
	[MessageInfo(" 跨天通知 &#64;ID=4010")]
	public sealed partial class LCGuild : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuild; } }
	}
	///<summary>
	/// 公会活跃度激励领取奖励 &#64;ID=22023
	[MessageInfo(" 公会活跃度激励领取奖励 &#64;ID=22023")]
	public sealed partial class LCGuildActiveReceive : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildActiveReceive; } }
	}
	///<summary>
	///公会申请 &#64;ID=22003
	[MessageInfo("公会申请 &#64;ID=22003")]
	public sealed partial class LCGuildApply : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildApply; } }
	}
	///<summary>
	///公会申请列表操作 &#64;ID=22007
	[MessageInfo("公会申请列表操作 &#64;ID=22007")]
	public sealed partial class LCGuildApplyMgr : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildApplyMgr; } }
	}
	///<summary>
	///公会申请列表 &#64;ID=22005
	[MessageInfo("公会申请列表 &#64;ID=22005")]
	public sealed partial class LCGuildApplyMgrList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildApplyMgrList; } }
	}
	///<summary>
	///公会砍价礼包砍价 &#64;ID=22020
	[MessageInfo("公会砍价礼包砍价 &#64;ID=22020")]
	public sealed partial class LCGuildBargaining : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBargaining; } }
	}
	///<summary>
	///公会砍价礼包购买 &#64;ID=22021
	[MessageInfo("公会砍价礼包购买 &#64;ID=22021")]
	public sealed partial class LCGuildBargainingBuy : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBargainingBuy; } }
	}
	///<summary>
	///公会砍价礼包查询 &#64;ID=22019
	[MessageInfo("公会砍价礼包查询 &#64;ID=22019")]
	public sealed partial class LCGuildBargainingInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBargainingInfo; } }
	}
	///<summary>
	///公会 BOSS 挑战开始 &#64;ID=4011
	[MessageInfo("公会 BOSS 挑战开始 &#64;ID=4011")]
	public sealed partial class LCGuildBossAtkBegin : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBossAtkBegin; } }
	}
	///<summary>
	///公会 BOSS 次数购买 &#64;ID=4012
	[MessageInfo("公会 BOSS 次数购买 &#64;ID=4012")]
	public sealed partial class LCGuildBossBuyCount : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBossBuyCount; } }
	}
	///<summary>
	///公会 BOSS 进入 &#64;ID=4013
	[MessageInfo("公会 BOSS 进入 &#64;ID=4013")]
	public sealed partial class LCGuildBossEnter : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBossEnter; } }
	}
	///<summary>
	///公会 BOSS 总排行 &#64;ID=4014
	[MessageInfo("公会 BOSS 总排行 &#64;ID=4014")]
	public sealed partial class LCGuildBossRank : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBossRank; } }
	}
	///<summary>
	///公会 BOSS 扫荡 &#64;ID=4015
	[MessageInfo("公会 BOSS 扫荡 &#64;ID=4015")]
	public sealed partial class LCGuildBossSweep : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildBossSweep; } }
	}
	///<summary>
	/// 创建公会 &#64;ID=22000
	[MessageInfo(" 创建公会 &#64;ID=22000")]
	public sealed partial class LCGuildCreate : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildCreate; } }
	}
	///<summary>
	///解散公会 &#64;ID=22010
	[MessageInfo("解散公会 &#64;ID=22010")]
	public sealed partial class LCGuildDismiss : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildDismiss; } }
	}
	///<summary>
	///公会捐献 &#64;ID=22011
	[MessageInfo("公会捐献 &#64;ID=22011")]
	public sealed partial class LCGuildDonate : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildDonate; } }
	}
	///<summary>
	///修改公会信息 &#64;ID=22004
	[MessageInfo("修改公会信息 &#64;ID=22004")]
	public sealed partial class LCGuildEdit : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildEdit; } }
	}
	///<summary>
	/// 加入公会回复 &#64;ID=22002
	[MessageInfo(" 加入公会回复 &#64;ID=22002")]
	public sealed partial class LCGuildFastJoin : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildFastJoin; } }
	}
	///<summary>
	///公会大厅 &#64;ID=22001
	[MessageInfo("公会大厅 &#64;ID=22001")]
	public sealed partial class LCGuildHall : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildHall; } }
	}
	///<summary>
	///弹劾会长 &#64;ID=4016
	[MessageInfo("弹劾会长 &#64;ID=4016")]
	public sealed partial class LCGuildImpeach : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildImpeach; } }
	}
	///<summary>
	/// 公会邀请回复 &#64;ID=22026
	[MessageInfo(" 公会邀请回复 &#64;ID=22026")]
	public sealed partial class LCGuildInvite : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildInvite; } }
	}
	///<summary>
	///公会邀请加入 &#64;ID=4017
	[MessageInfo("公会邀请加入 &#64;ID=4017")]
	public sealed partial class LCGuildInviteJoin : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildInviteJoin; } }
	}
	///<summary>
	/// 获取公会邀请玩家列表 &#64;ID=22027
	[MessageInfo(" 获取公会邀请玩家列表 &#64;ID=22027")]
	public sealed partial class LCGuildInviteList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildInviteList; } }
	}
	///<summary>
	/// 被邀请的玩家接收的邀请弹窗 &#64;ID=22029
	[MessageInfo(" 被邀请的玩家接收的邀请弹窗 &#64;ID=22029")]
	public sealed partial class LCGuildInviteReceive : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildInviteReceive; } }
	}
	///<summary>
	/// 公会邀请回复 &#64;ID=22028
	[MessageInfo(" 公会邀请回复 &#64;ID=22028")]
	public sealed partial class LCGuildInviteReply : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildInviteReply; } }
	}
	///<summary>
	///公会互助物品请求 &#64;ID=22035
	[MessageInfo("公会互助物品请求 &#64;ID=22035")]
	public sealed partial class LCGuildItemHelp : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildItemHelp; } }
	}
	///<summary>
	///公会互助物品列表查询 &#64;ID=22034
	[MessageInfo("公会互助物品列表查询 &#64;ID=22034")]
	public sealed partial class LCGuildItemHelpList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildItemHelpList; } }
	}
	///<summary>
	///公会日志 &#64;ID=4018
	[MessageInfo("公会日志 &#64;ID=4018")]
	public sealed partial class LCGuildLog : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildLog; } }
	}
	///<summary>
	/// 公会邮件 &#64;ID=22039
	[MessageInfo(" 公会邮件 &#64;ID=22039")]
	public sealed partial class LCGuildMail : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMail; } }
	}
	///<summary>
	///公会大厅主界面（已在公会中） &#64;ID=4019
	[MessageInfo("公会大厅主界面（已在公会中） &#64;ID=4019")]
	public sealed partial class LCGuildMain : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMain; } }
	}
	///<summary>
	///公会互助给成员助力 &#64;ID=22037
	[MessageInfo("公会互助给成员助力 &#64;ID=22037")]
	public sealed partial class LCGuildMemberHelp : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMemberHelp; } }
	}
	///<summary>
	///公会互助成员列表查询 &#64;ID=22036
	[MessageInfo("公会互助成员列表查询 &#64;ID=22036")]
	public sealed partial class LCGuildMemberHelpList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMemberHelpList; } }
	}
	///<summary>
	///公会成员管理 &#64;ID=22008
	[MessageInfo("公会成员管理 &#64;ID=22008")]
	public sealed partial class LCGuildMemberMgr : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMemberMgr; } }
	}
	///<summary>
	///公会成员管理 &#64;ID=22006
	[MessageInfo("公会成员管理 &#64;ID=22006")]
	public sealed partial class LCGuildMemberMgrList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMemberMgrList; } }
	}
	///<summary>
	/// 获取公会内成员排行 &#64;ID=22031
	[MessageInfo(" 获取公会内成员排行 &#64;ID=22031")]
	public sealed partial class LCGuildMemberRankGet : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMemberRankGet; } }
	}
	///<summary>
	/// 公会成员榜大厅 &#64;ID=22032
	[MessageInfo(" 公会成员榜大厅 &#64;ID=22032")]
	public sealed partial class LCGuildMemberRankHome : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMemberRankHome; } }
	}
	///<summary>
	/// 公会合并请求操作 &#64;ID=22018
	[MessageInfo(" 公会合并请求操作 &#64;ID=22018")]
	public sealed partial class LCGuildMerge : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMerge; } }
	}
	///<summary>
	/// 公会合并请求 &#64;ID=22017
	[MessageInfo(" 公会合并请求 &#64;ID=22017")]
	public sealed partial class LCGuildMergeApply : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMergeApply; } }
	}
	///<summary>
	/// 公会合并请求列表 &#64;ID=22016
	[MessageInfo(" 公会合并请求列表 &#64;ID=22016")]
	public sealed partial class LCGuildMergeList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildMergeList; } }
	}
	///<summary>
	///退出公会 &#64;ID=22009
	[MessageInfo("退出公会 &#64;ID=22009")]
	public sealed partial class LCGuildQuit : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildQuit; } }
	}
	///<summary>
	///公会排行榜 &#64;ID=4020
	[MessageInfo("公会排行榜 &#64;ID=4020")]
	public sealed partial class LCGuildRank : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildRank; } }
	}
	///<summary>
	/// 获取公会排行榜 &#64;ID=22030
	[MessageInfo(" 获取公会排行榜 &#64;ID=22030")]
	public sealed partial class LCGuildRankGet : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildRankGet; } }
	}
	///<summary>
	///公会推荐列表界面（不在公会时） &#64;ID=22014
	[MessageInfo("公会推荐列表界面（不在公会时） &#64;ID=22014")]
	public sealed partial class LCGuildRecommendList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildRecommendList; } }
	}
	///<summary>
	///公会搜索 &#64;ID=22038
	[MessageInfo("公会搜索 &#64;ID=22038")]
	public sealed partial class LCGuildSearch : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildSearch; } }
	}
	///<summary>
	///发送私聊邀请 &#64;ID=4021
	[MessageInfo("发送私聊邀请 &#64;ID=4021")]
	public sealed partial class LCGuildSendPlayerInvite : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildSendPlayerInvite; } }
	}
	///<summary>
	///发送世界邀请 &#64;ID=4022
	[MessageInfo("发送世界邀请 &#64;ID=4022")]
	public sealed partial class LCGuildSendWorldInvite : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildSendWorldInvite; } }
	}
	///<summary>
	///公会商店 &#64;ID=22012
	[MessageInfo("公会商店 &#64;ID=22012")]
	public sealed partial class LCGuildShop : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildShop; } }
	}
	///<summary>
	///公会商店购买 &#64;ID=22013
	[MessageInfo("公会商店购买 &#64;ID=22013")]
	public sealed partial class LCGuildShopBuy : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildShopBuy; } }
	}
	///<summary>
	///公会科技 &#64;ID=4023
	[MessageInfo("公会科技 &#64;ID=4023")]
	public sealed partial class LCGuildTech : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildTech; } }
	}
	///<summary>
	///公会科技强化 &#64;ID=4024
	[MessageInfo("公会科技强化 &#64;ID=4024")]
	public sealed partial class LCGuildTechLevelup : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildTechLevelup; } }
	}
	///<summary>
	///公会科技重置 &#64;ID=4025
	[MessageInfo("公会科技重置 &#64;ID=4025")]
	public sealed partial class LCGuildTechReset : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildTechReset; } }
	}
	///<summary>
	///公会 TOP 请求 &#64;ID=4026
	[MessageInfo("公会 TOP 请求 &#64;ID=4026")]
	public sealed partial class LCGuildTopList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCGuildTopList; } }
	}
	///<summary>
	///服务器到客户端的 heartbeat &#64;ID=1002
	[MessageInfo("服务器到客户端的 heartbeat &#64;ID=1002")]
	public sealed partial class LCHeartBeat : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCHeartBeat; } }
	}
	///<summary>
	/// 请求当前信息 &#64;ID=22500
	[MessageInfo(" 请求当前信息 &#64;ID=22500")]
	public sealed partial class LCHeavenlyDaoInfoRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCHeavenlyDaoInfoRes; } }
	}
	///<summary>
	/// 晋升结果 &#64;ID=22501
	[MessageInfo(" 晋升结果 &#64;ID=22501")]
	public sealed partial class LCHeavenlyDaoPromoteRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCHeavenlyDaoPromoteRes; } }
	}
	///<summary>
	///初始化新手的步骤信息 &#64;ID=4027
	[MessageInfo("初始化新手的步骤信息 &#64;ID=4027")]
	public sealed partial class LCInitNewGuideStepInfoRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCInitNewGuideStepInfoRes; } }
	}
	///<summary>
	///领取邀请奖励 &#64;ID=22402
	[MessageInfo("领取邀请奖励 &#64;ID=22402")]
	public sealed partial class LCInviteTaskGetReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCInviteTaskGetReward; } }
	}
	///<summary>
	///邀请任务列表 &#64;ID=22400
	[MessageInfo("邀请任务列表 &#64;ID=22400")]
	public sealed partial class LCInviteTaskList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCInviteTaskList; } }
	}
	///<summary>
	///邀请分享 &#64;ID=22401
	[MessageInfo("邀请分享 &#64;ID=22401")]
	public sealed partial class LCInviteTaskShare : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCInviteTaskShare; } }
	}
	///<summary>
	/// 踢玩家下线 &#64;ID=1003
	[MessageInfo(" 踢玩家下线 &#64;ID=1003")]
	public sealed partial class LCKick : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCKick; } }
	}
	///<summary>
	/// 登录世界 和协会 &#64;ID=4028
	[MessageInfo(" 登录世界 和协会 &#64;ID=4028")]
	public sealed partial class LCLoginGetAllChatInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCLoginGetAllChatInfo; } }
	}
	///<summary>
	/// 登录私聊 &#64;ID=4029
	[MessageInfo(" 登录私聊 &#64;ID=4029")]
	public sealed partial class LCLoginGetAllPrivateChatInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCLoginGetAllPrivateChatInfo; } }
	}
	///<summary>
	///服务器登陆返回的时间 &#64;ID=4030
	[MessageInfo("服务器登陆返回的时间 &#64;ID=4030")]
	public sealed partial class LCLoginUpdateServerTime : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCLoginUpdateServerTime; } }
	}
	///<summary>
	/// 退出游戏 &#64;ID=1001
	[MessageInfo(" 退出游戏 &#64;ID=1001")]
	public sealed partial class LCLogout : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCLogout; } }
	}
	///<summary>
	///返回所有的邮件 &#64;ID=20400
	[MessageInfo("返回所有的邮件 &#64;ID=20400")]
	public sealed partial class LCMailListRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMailListRes; } }
	}
	///<summary>
	///问卷奖励邮件返回 &#64;ID=4031
	[MessageInfo("问卷奖励邮件返回 &#64;ID=4031")]
	public sealed partial class LCMailQuestionAwardRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMailQuestionAwardRes; } }
	}
	///<summary>
	///响应请求任务数据 &#64;ID=21002
	[MessageInfo("响应请求任务数据 &#64;ID=21002")]
	public sealed partial class LCMissionGetData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMissionGetData; } }
	}
	///<summary>
	///响应提交任务 （领取任务奖励） &#64;ID=21000
	[MessageInfo("响应提交任务 （领取任务奖励） &#64;ID=21000")]
	public sealed partial class LCMissionSubmit : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMissionSubmit; } }
	}
	///<summary>
	/// 响应请求购买月卡 &#64;ID=20801
	[MessageInfo(" 响应请求购买月卡 &#64;ID=20801")]
	public sealed partial class LCMonthlyCardBuyCardRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMonthlyCardBuyCardRe; } }
	}
	///<summary>
	/// 响应请求月卡数据 &#64;ID=20800
	[MessageInfo(" 响应请求月卡数据 &#64;ID=20800")]
	public sealed partial class LCMonthlyCardGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMonthlyCardGetDataRe; } }
	}
	///<summary>
	/// 响应请求月卡2.0数据 &#64;ID=21401
	[MessageInfo(" 响应请求月卡2.0数据 &#64;ID=21401")]
	public sealed partial class LCMonthlyCardNewGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMonthlyCardNewGetDataRe; } }
	}
	///<summary>
	/// 响应请求月卡2.0额外奖励 &#64;ID=21402
	[MessageInfo(" 响应请求月卡2.0额外奖励 &#64;ID=21402")]
	public sealed partial class LCMonthlyCardNewGetExtraReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMonthlyCardNewGetExtraReward; } }
	}
	///<summary>
	/// 我的红包 &#64;ID=23001
	[MessageInfo(" 我的红包 &#64;ID=23001")]
	public sealed partial class LCMyRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCMyRedEnvelopeReq; } }
	}
	///<summary>
	///同步新手的步骤信息 &#64;ID=4032
	[MessageInfo("同步新手的步骤信息 &#64;ID=4032")]
	public sealed partial class LCNewGuideStepInfoRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCNewGuideStepInfoRes; } }
	}
	///<summary>
	///醒目提示 &#64;ID=20023
	[MessageInfo("醒目提示 &#64;ID=20023")]
	public sealed partial class LCNotice : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCNotice; } }
	}
	///<summary>
	///服务器提醒客户端跨天 &#64;ID=20021
	[MessageInfo("服务器提醒客户端跨天 &#64;ID=20021")]
	public sealed partial class LCNotifyCrossDay : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCNotifyCrossDay; } }
	}
	///<summary>
	/// 服务器响应领取指定体力包 &#64;ID=22604
	[MessageInfo(" 服务器响应领取指定体力包 &#64;ID=22604")]
	public sealed partial class LCOnePowerRewardRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCOnePowerRewardRes; } }
	}
	///<summary>
	///挂机面板回包 &#64;ID=22800
	[MessageInfo("挂机面板回包 &#64;ID=22800")]
	public sealed partial class LCOpenHook : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCOpenHook; } }
	}
	///<summary>
	/// 响应打开体力界面 返回可购买次数 &#64;ID=22600
	[MessageInfo(" 响应打开体力界面 返回可购买次数 &#64;ID=22600")]
	public sealed partial class LCOpenPowerBuyingRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCOpenPowerBuyingRes; } }
	}
	///<summary>
	/// 打开红包 &#64;ID=23002
	[MessageInfo(" 打开红包 &#64;ID=23002")]
	public sealed partial class LCOpenRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCOpenRedEnvelopeReq; } }
	}
	///<summary>
	/// 响应付款预请求 &#64;ID=20017
	[MessageInfo(" 响应付款预请求 &#64;ID=20017")]
	public sealed partial class LCPaymentPreRequestRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCPaymentPreRequestRe; } }
	}
	///<summary>
	/// 非SDK正式充值情况下，充值逻辑功能返回消息 &#64;ID=20024
	[MessageInfo(" 非SDK正式充值情况下，充值逻辑功能返回消息 &#64;ID=20024")]
	public sealed partial class LCPaymentRequestTestRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCPaymentRequestTestRe; } }
	}
	///<summary>
	/// 玩家公会资源变化 &#64;ID=22024
	[MessageInfo(" 玩家公会资源变化 &#64;ID=22024")]
	public sealed partial class LCPlayerGuildResourceChange : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCPlayerGuildResourceChange; } }
	}
	///<summary>
	///请求其他玩家信息 &#64;ID=20019
	[MessageInfo("请求其他玩家信息 &#64;ID=20019")]
	public sealed partial class LCPlayerOtherInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCPlayerOtherInfo; } }
	}
	///<summary>
	///请求玩家简略信息 &#64;ID=20026
	[MessageInfo("请求玩家简略信息 &#64;ID=20026")]
	public sealed partial class LCPlayerSimpleInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCPlayerSimpleInfo; } }
	}
	///<summary>
	/// 响应体力购买  买完后剩余次数 &#64;ID=22601
	[MessageInfo(" 响应体力购买  买完后剩余次数 &#64;ID=22601")]
	public sealed partial class LCPowerBuyingRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCPowerBuyingRes; } }
	}
	///<summary>
	///======================活动开始========================================= &#64;ID=21102
	[MessageInfo("======================活动开始========================================= &#64;ID=21102")]
	public sealed partial class LCPushActivityInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCPushActivityInfo; } }
	}
	///<summary>
	/// 排行榜首页 &#64;ID=23203
	[MessageInfo(" 排行榜首页 &#64;ID=23203")]
	public sealed partial class LCRankHome : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRankHome; } }
	}
	///<summary>
	/// 排行榜点赞 &#64;ID=23201
	[MessageInfo(" 排行榜点赞 &#64;ID=23201")]
	public sealed partial class LCRankLike : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRankLike; } }
	}
	///<summary>
	/// 排行榜列表 &#64;ID=23200
	[MessageInfo(" 排行榜列表 &#64;ID=23200")]
	public sealed partial class LCRankList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRankList; } }
	}
	///<summary>
	///排行榜操作 &#64;ID=4033
	[MessageInfo("排行榜操作 &#64;ID=4033")]
	public sealed partial class LCRankListRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRankListRes; } }
	}
	///<summary>
	///排行榜排行奖励操作 &#64;ID=4034
	[MessageInfo("排行榜排行奖励操作 &#64;ID=4034")]
	public sealed partial class LCRankRewardRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRankRewardRes; } }
	}
	///<summary>
	///断线重连成功结束标识 &#64;ID=4035
	[MessageInfo("断线重连成功结束标识 &#64;ID=4035")]
	public sealed partial class LCReConnectComplete : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReConnectComplete; } }
	}
	///<summary>
	///重连成功后通知客户端重连成功 补充消息包用的 &#64;ID=4036
	[MessageInfo("重连成功后通知客户端重连成功 补充消息包用的 &#64;ID=4036")]
	public sealed partial class LCReNetReconnect : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReNetReconnect; } }
	}
	///<summary>
	///读取邮件返回 &#64;ID=20401
	[MessageInfo("读取邮件返回 &#64;ID=20401")]
	public sealed partial class LCReadMailRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReadMailRes; } }
	}
	///<summary>
	///玩家领取所有邮件 &#64;ID=20403
	[MessageInfo("玩家领取所有邮件 &#64;ID=20403")]
	public sealed partial class LCReceiveAllMailRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReceiveAllMailRes; } }
	}
	///<summary>
	/// 领取挂机奖励 (额外奖励也用这个) &#64;ID=22801
	[MessageInfo(" 领取挂机奖励 (额外奖励也用这个) &#64;ID=22801")]
	public sealed partial class LCReceiveHook : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReceiveHook; } }
	}
	///<summary>
	///领取扫荡奖励 &#64;ID=4037
	[MessageInfo("领取扫荡奖励 &#64;ID=4037")]
	public sealed partial class LCReceiveHookSweep : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReceiveHookSweep; } }
	}
	///<summary>
	///领取奖励返回 &#64;ID=20402
	[MessageInfo("领取奖励返回 &#64;ID=20402")]
	public sealed partial class LCReceiveMailRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReceiveMailRes; } }
	}
	///<summary>
	/// 领取排行进度奖励 &#64;ID=23202
	[MessageInfo(" 领取排行进度奖励 &#64;ID=23202")]
	public sealed partial class LCReciveRankProgressGift : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReciveRankProgressGift; } }
	}
	///<summary>
	///同步推荐好友 &#64;ID=20205
	[MessageInfo("同步推荐好友 &#64;ID=20205")]
	public sealed partial class LCRecommendNewFriendResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRecommendNewFriendResult; } }
	}
	///<summary>
	/// 红包列表 &#64;ID=23000
	[MessageInfo(" 红包列表 &#64;ID=23000")]
	public sealed partial class LCRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRedEnvelopeReq; } }
	}
	///<summary>
	/// 返回使用礼包码结果 &#64;ID=21300
	[MessageInfo(" 返回使用礼包码结果 &#64;ID=21300")]
	public sealed partial class LCRedeemCodeRewardRst : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRedeemCodeRewardRst; } }
	}
	///<summary>
	///拒绝好友申请返回 &#64;ID=20208
	[MessageInfo("拒绝好友申请返回 &#64;ID=20208")]
	public sealed partial class LCRemoveFriendApplyResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCRemoveFriendApplyResult; } }
	}
	///<summary>
	///替换头像框 &#64;ID=20501
	[MessageInfo("替换头像框 &#64;ID=20501")]
	public sealed partial class LCReplaceHeadFrame : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReplaceHeadFrame; } }
	}
	///<summary>
	///替换头像数据 &#64;ID=20500
	[MessageInfo("替换头像数据 &#64;ID=20500")]
	public sealed partial class LCReplaceHeadIcon : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCReplaceHeadIcon; } }
	}
	///<summary>
	///场景里面里面掉落 &#64;ID=4038
	[MessageInfo("场景里面里面掉落 &#64;ID=4038")]
	public sealed partial class LCSceneDropItemListRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSceneDropItemListRes; } }
	}
	///<summary>
	///好友搜索 &#64;ID=20214
	[MessageInfo("好友搜索 &#64;ID=20214")]
	public sealed partial class LCSearchFriendResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSearchFriendResult; } }
	}
	///<summary>
	/// 发送红包 &#64;ID=23003
	[MessageInfo(" 发送红包 &#64;ID=23003")]
	public sealed partial class LCSendRedEnvelopeReq : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSendRedEnvelopeReq; } }
	}
	///<summary>
	/// 在线 5 点消息通知 &#64;ID=4039
	[MessageInfo(" 在线 5 点消息通知 &#64;ID=4039")]
	public sealed partial class LCServerTimeDailyFiveRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCServerTimeDailyFiveRes; } }
	}
	///<summary>
	/// 返回领取七日签到奖励 &#64;ID=20601
	[MessageInfo(" 返回领取七日签到奖励 &#64;ID=20601")]
	public sealed partial class LCSevenSignInGetAwardRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSevenSignInGetAwardRe; } }
	}
	///<summary>
	/// 返回七日签到信息 &#64;ID=20600
	[MessageInfo(" 返回七日签到信息 &#64;ID=20600")]
	public sealed partial class LCSevenSignInGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSevenSignInGetDataRe; } }
	}
	///<summary>
	///登陆推送商城礼包数据 &#64;ID=23402
	[MessageInfo("登陆推送商城礼包数据 &#64;ID=23402")]
	public sealed partial class LCShopGiftList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCShopGiftList; } }
	}
	///<summary>
	///领取礼物展示恭喜获得 &#64;ID=20215
	[MessageInfo("领取礼物展示恭喜获得 &#64;ID=20215")]
	public sealed partial class LCShowRecGift : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCShowRecGift; } }
	}
	///<summary>
	/// 签到奖励信息确认 &#64;ID=4040
	[MessageInfo(" 签到奖励信息确认 &#64;ID=4040")]
	public sealed partial class LCSignInGetRewardResponse : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSignInGetRewardResponse; } }
	}
	///<summary>
	///签到信息返回 &#64;ID=4041
	[MessageInfo("签到信息返回 &#64;ID=4041")]
	public sealed partial class LCSignInInfoResponse : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSignInInfoResponse; } }
	}
	///<summary>
	/// 月签到一键领取签到奖励信息 &#64;ID=4042
	[MessageInfo(" 月签到一键领取签到奖励信息 &#64;ID=4042")]
	public sealed partial class LCSignMonthGetRewardResponse : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSignMonthGetRewardResponse; } }
	}
	///<summary>
	/// 七日签到领取奖励 &#64;ID=4043
	[MessageInfo(" 七日签到领取奖励 &#64;ID=4043")]
	public sealed partial class LCSignSevenRewardResponse : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSignSevenRewardResponse; } }
	}
	///<summary>
	///同步单个物品信息 &#64;ID=4044
	[MessageInfo("同步单个物品信息 &#64;ID=4044")]
	public sealed partial class LCSingleItem : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSingleItem; } }
	}
	///<summary>
	/// 同意 增加好友返回 &#64;ID=4045
	[MessageInfo(" 同意 增加好友返回 &#64;ID=4045")]
	public sealed partial class LCSyncAddFriendRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncAddFriendRes; } }
	}
	///<summary>
	///登录同步 &#64;ID=4046
	[MessageInfo("登录同步 &#64;ID=4046")]
	public sealed partial class LCSyncAllFriendInvitationRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncAllFriendInvitationRes; } }
	}
	///<summary>
	///同步所有好友信息 &#64;ID=20200
	[MessageInfo("同步所有好友信息 &#64;ID=20200")]
	public sealed partial class LCSyncAllFriendsRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncAllFriendsRes; } }
	}
	///<summary>
	///背包物品同步 &#64;ID=20022
	[MessageInfo("背包物品同步 &#64;ID=20022")]
	public sealed partial class LCSyncBagItemListRst : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncBagItemListRst; } }
	}
	///<summary>
	///充值标记同步 &#64;ID=4047
	[MessageInfo("充值标记同步 &#64;ID=4047")]
	public sealed partial class LCSyncChargeRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncChargeRes; } }
	}
	///<summary>
	/// 同步消息 &#64;ID=20025
	[MessageInfo(" 同步消息 &#64;ID=20025")]
	public sealed partial class LCSyncChatInfo : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncChatInfo; } }
	}
	///<summary>
	///同步好友创建时间 &#64;ID=4048
	[MessageInfo("同步好友创建时间 &#64;ID=4048")]
	public sealed partial class LCSyncCreateFriendTime : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncCreateFriendTime; } }
	}
	///<summary>
	/// 删除好友返回 &#64;ID=4049
	[MessageInfo(" 删除好友返回 &#64;ID=4049")]
	public sealed partial class LCSyncDelOneFriendRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncDelOneFriendRes; } }
	}
	///<summary>
	///邀请码状态 &#64;ID=4050
	[MessageInfo("邀请码状态 &#64;ID=4050")]
	public sealed partial class LCSyncEnterInvitationCodeRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncEnterInvitationCodeRes; } }
	}
	///<summary>
	///社交分裂任务列表 &#64;ID=4051
	[MessageInfo("社交分裂任务列表 &#64;ID=4051")]
	public sealed partial class LCSyncFriendGrowthQuestRewardRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncFriendGrowthQuestRewardRes; } }
	}
	///<summary>
	///同步社交分裂任务 &#64;ID=4052
	[MessageInfo("同步社交分裂任务 &#64;ID=4052")]
	public sealed partial class LCSyncFriendGrowthReceiveRewardRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncFriendGrowthReceiveRewardRes; } }
	}
	///<summary>
	///同步单条奖励领取 &#64;ID=4053
	[MessageInfo("同步单条奖励领取 &#64;ID=4053")]
	public sealed partial class LCSyncFriendInvitationRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncFriendInvitationRes; } }
	}
	///<summary>
	///同步礼物信息 &#64;ID=4054
	[MessageInfo("同步礼物信息 &#64;ID=4054")]
	public sealed partial class LCSyncGiftInfoRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncGiftInfoRes; } }
	}
	///<summary>
	///同步头像框列表 &#64;ID=20504
	[MessageInfo("同步头像框列表 &#64;ID=20504")]
	public sealed partial class LCSyncHeadFrameList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncHeadFrameList; } }
	}
	///<summary>
	///同步头像列表 &#64;ID=20502
	[MessageInfo("同步头像列表 &#64;ID=20502")]
	public sealed partial class LCSyncHeadIconList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncHeadIconList; } }
	}
	///<summary>
	///新手引导信息同步 &#64;ID=21900
	[MessageInfo("新手引导信息同步 &#64;ID=21900")]
	public sealed partial class LCSyncNewGuideInfoRsp : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncNewGuideInfoRsp; } }
	}
	///<summary>
	/// 服务端响应可领取的体力包列表 &#64;ID=22602
	[MessageInfo(" 服务端响应可领取的体力包列表 &#64;ID=22602")]
	public sealed partial class LCSyncPowerRewardList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncPowerRewardList; } }
	}
	///<summary>
	///同步生效的问卷列表 &#64;ID=4055
	[MessageInfo("同步生效的问卷列表 &#64;ID=4055")]
	public sealed partial class LCSyncQuestList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncQuestList; } }
	}
	///<summary>
	///同步收礼信息 &#64;ID=20203
	[MessageInfo("同步收礼信息 &#64;ID=20203")]
	public sealed partial class LCSyncRecGiftInfoRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncRecGiftInfoRes; } }
	}
	///<summary>
	///同步推荐好友 &#64;ID=4056
	[MessageInfo("同步推荐好友 &#64;ID=4056")]
	public sealed partial class LCSyncRecommendFriendRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncRecommendFriendRes; } }
	}
	///<summary>
	///红点 &#64;ID=4057
	[MessageInfo("红点 &#64;ID=4057")]
	public sealed partial class LCSyncRedDotData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncRedDotData; } }
	}
	///<summary>
	/// 拒绝好友返回 &#64;ID=4058
	[MessageInfo(" 拒绝好友返回 &#64;ID=4058")]
	public sealed partial class LCSyncRefuseFriendRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncRefuseFriendRes; } }
	}
	///<summary>
	///申请列表 增加好友 &#64;ID=4059
	[MessageInfo("申请列表 增加好友 &#64;ID=4059")]
	public sealed partial class LCSyncRequestAddOneFriendRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncRequestAddOneFriendRes; } }
	}
	///<summary>
	/// 登录推送已领取过奖励的问卷 &#64;ID=21701
	[MessageInfo(" 登录推送已领取过奖励的问卷 &#64;ID=21701")]
	public sealed partial class LCSyncRewardQuestion : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncRewardQuestion; } }
	}
	///<summary>
	///同步已发出申请的好友 &#64;ID=4060
	[MessageInfo("同步已发出申请的好友 &#64;ID=4060")]
	public sealed partial class LCSyncSendApplyFriend : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncSendApplyFriend; } }
	}
	///<summary>
	///同步送礼信息 &#64;ID=20201
	[MessageInfo("同步送礼信息 &#64;ID=20201")]
	public sealed partial class LCSyncSendGiftInfoRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncSendGiftInfoRes; } }
	}
	///<summary>
	///向客户端同步返回设置数据 &#64;ID=20506
	[MessageInfo("向客户端同步返回设置数据 &#64;ID=20506")]
	public sealed partial class LCSyncSettingRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncSettingRes; } }
	}
	///<summary>
	///分享成功 同步 &#64;ID=4061
	[MessageInfo("分享成功 同步 &#64;ID=4061")]
	public sealed partial class LCSyncSharePosterRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncSharePosterRes; } }
	}
	///<summary>
	///同步单个头像框 &#64;ID=4062
	[MessageInfo("同步单个头像框 &#64;ID=4062")]
	public sealed partial class LCSyncSingleHeadFrame : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncSingleHeadFrame; } }
	}
	///<summary>
	///同步单个头像 &#64;ID=4063
	[MessageInfo("同步单个头像 &#64;ID=4063")]
	public sealed partial class LCSyncSingleHeadIcon : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncSingleHeadIcon; } }
	}
	///<summary>
	///同步单个问卷 &#64;ID=4064
	[MessageInfo("同步单个问卷 &#64;ID=4064")]
	public sealed partial class LCSyncSingleQuest : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSyncSingleQuest; } }
	}
	///<summary>
	///通知系统提示的 &#64;ID=4065
	[MessageInfo("通知系统提示的 &#64;ID=4065")]
	public sealed partial class LCSystemShowErrorMessageBox : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCSystemShowErrorMessageBox; } }
	}
	///<summary>
	///======================限时商城购买礼包========================================= &#64;ID=21600
	[MessageInfo("======================限时商城购买礼包========================================= &#64;ID=21600")]
	public sealed partial class LCTimeGiftBuyRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCTimeGiftBuyRes; } }
	}
	///<summary>
	///登陆推送商城礼包数据 &#64;ID=21601
	[MessageInfo("登陆推送商城礼包数据 &#64;ID=21601")]
	public sealed partial class LCTimeShopGiftList : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCTimeShopGiftList; } }
	}
	///<summary>
	/// 举报信息反馈 &#64;ID=22900
	[MessageInfo(" 举报信息反馈 &#64;ID=22900")]
	public sealed partial class LCTipOffRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCTipOffRes; } }
	}
	///<summary>
	/// 响应领取充值返利奖励 &#64;ID=20701
	[MessageInfo(" 响应领取充值返利奖励 &#64;ID=20701")]
	public sealed partial class LCTopupRebateGetAwardRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCTopupRebateGetAwardRe; } }
	}
	///<summary>
	/// 响应请求充值返利数据 &#64;ID=20700
	[MessageInfo(" 响应请求充值返利数据 &#64;ID=20700")]
	public sealed partial class LCTopupRebateGetDataRe : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCTopupRebateGetDataRe; } }
	}
	///<summary>
	///数据 &#64;ID=22300
	[MessageInfo("数据 &#64;ID=22300")]
	public sealed partial class LCTotalRechargeData : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCTotalRechargeData; } }
	}
	///<summary>
	///首页 &#64;ID=22301
	[MessageInfo("首页 &#64;ID=22301")]
	public sealed partial class LCTotalRechargeGetReward : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCTotalRechargeGetReward; } }
	}
	///<summary>
	///解锁头像框 &#64;ID=20505
	[MessageInfo("解锁头像框 &#64;ID=20505")]
	public sealed partial class LCUnlockHeadFrame : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCUnlockHeadFrame; } }
	}
	///<summary>
	///手动解锁头像，前提是已拥有。 &#64;ID=20503
	[MessageInfo("手动解锁头像，前提是已拥有。 &#64;ID=20503")]
	public sealed partial class LCUnlockHeadIcon : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCUnlockHeadIcon; } }
	}
	///<summary>
	///更新当前的新手信息 &#64;ID=4066
	[MessageInfo("更新当前的新手信息 &#64;ID=4066")]
	public sealed partial class LCUpCurNewGuideStepInfoRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCUpCurNewGuideStepInfoRes; } }
	}
	///<summary>
	///添加备注 &#64;ID=20213
	[MessageInfo("添加备注 &#64;ID=20213")]
	public sealed partial class LCUpdateFriendRemarkResult : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCUpdateFriendRemarkResult; } }
	}
	///<summary>
	///服务器时间返回普通的通知 &#64;ID=20016
	[MessageInfo("服务器时间返回普通的通知 &#64;ID=20016")]
	public sealed partial class LCUpdateServerTime : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCUpdateServerTime; } }
	}
	///<summary>
	///周卡数据 &#64;ID=23401
	[MessageInfo("周卡数据 &#64;ID=23401")]
	public sealed partial class LCWeekCardDataRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCWeekCardDataRes; } }
	}
	///<summary>
	///增加经验返回 &#64;ID=20011
	[MessageInfo("增加经验返回 &#64;ID=20011")]
	public sealed partial class LC_AddExp_RES : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_AddExp_RES; } }
	}
	///<summary>
	///同步玩家公会 ID 数据 &#64;ID=22015
	[MessageInfo("同步玩家公会 ID 数据 &#64;ID=22015")]
	public sealed partial class LC_Guild_Sync : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_Guild_Sync; } }
	}
	///<summary>
	///如需修改请联系中台同步修改编译网关 &#64;ID=1000
	[MessageInfo("如需修改请联系中台同步修改编译网关 &#64;ID=1000")]
	public sealed partial class LC_LOGIN_RET : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_LOGIN_RET; } }
	}
	///<summary>
	///米大师钻石充值压测占位 &#64;ID=4067
	[MessageInfo("米大师钻石充值压测占位 &#64;ID=4067")]
	public sealed partial class LC_MIDAS_DIAMOND_NTF : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_MIDAS_DIAMOND_NTF; } }
	}
	///<summary>
	///米大师钻石充值、道具直购、IOS 订阅发货成功 [c#] &#64;ID=4068
	[MessageInfo("米大师钻石充值、道具直购、IOS 订阅发货成功 [c#] &#64;ID=4068")]
	public sealed partial class LC_MIDAS_DILIVERY_RepeatPurchase : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_MIDAS_DILIVERY_RepeatPurchase; } }
	}
	///<summary>
	///米大师钻石充值、道具直购、IOS 订阅发货成功 [c#] &#64;ID=4069
	[MessageInfo("米大师钻石充值、道具直购、IOS 订阅发货成功 [c#] &#64;ID=4069")]
	public sealed partial class LC_MIDAS_DILIVERY_SUCCESS : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_MIDAS_DILIVERY_SUCCESS; } }
	}
	///<summary>
	///米大师道具直购压测占位 &#64;ID=4070
	[MessageInfo("米大师道具直购压测占位 &#64;ID=4070")]
	public sealed partial class LC_MIDAS_ITEM_NTF : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_MIDAS_ITEM_NTF; } }
	}
	///<summary>
	///通知客户端最后一个登录消息包 &#64;ID=20001
	[MessageInfo("通知客户端最后一个登录消息包 &#64;ID=20001")]
	public sealed partial class LC_PlayerData_Complate : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_PlayerData_Complate; } }
	}
	///<summary>
	///Logic 同步玩家数据 &#64;ID=20000
	[MessageInfo("Logic 同步玩家数据 &#64;ID=20000")]
	public sealed partial class LC_PlayerData_Sync : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_PlayerData_Sync; } }
	}
	///<summary>
	///Logic 同步玩家基础资源信息 &#64;ID=20009
	[MessageInfo("Logic 同步玩家基础资源信息 &#64;ID=20009")]
	public sealed partial class LC_PlayerResource_Sync : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_PlayerResource_Sync; } }
	}
	///<summary>
	///爬塔同步整包 &#64;ID=22101
	[MessageInfo("爬塔同步整包 &#64;ID=22101")]
	public sealed partial class LC_SyncTower : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_SyncTower; } }
	}
	///<summary>
	///爬塔首页 &#64;ID=22100
	[MessageInfo("爬塔首页 &#64;ID=22100")]
	public sealed partial class LC_TowerMain : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LC_TowerMain; } }
	}
	///<summary>
	/// 操作黑名单 &#64;ID=4071
	[MessageInfo(" 操作黑名单 &#64;ID=4071")]
	public sealed partial class LCblacklistOperationRes : ProtoBuf.IExtensible
	{
		public short ID { get { return Game.Core.MessageID.LCblacklistOperationRes; } }
	}
		#endregion
}