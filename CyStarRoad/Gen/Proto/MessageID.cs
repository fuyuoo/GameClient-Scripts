/**************************************************
 **这个文件是跟随proto协议一起自动生成的，不可手动修改！
 **************************************************/
namespace Game.Core
{
	/// <summary>
	/// 消息ID列表
	/// </summary>
	public static class MessageID
	{
		#region ==================== PublicMessage 消息ID ====================
		#endregion
		#region ==================== CLProtocol 消息ID ====================
		///<summary>
		///好友申请 &#64;ID=20206
		public const short CLAddFriendApplyReq = 20206;
		///</summary>
		///<summary>
		///好友拉黑 &#64;ID=20210
		public const short CLAddFriendPlayerReq = 20210;
		///</summary>
		///<summary>
		///添加好友 &#64;ID=3000
		public const short CLAddOneFriendReq = 3000;
		///</summary>
		///<summary>
		///同意好友 &#64;ID=3001
		public const short CLAgreeFriendReq = 3001;
		///</summary>
		///<summary>
		///同步  每次打开界面在同步一下 &#64;ID=3002
		public const short CLAllFriendInvitationReq = 3002;
		///</summary>
		///<summary>
		///请求好友礼物 &#64;ID=3003
		public const short CLAllGiftReq = 3003;
		///</summary>
		///<summary>
		/// 请求一键领取食堂餐食 空字段 &#64;ID=22603
		public const short CLAllPowerRewardReq = 22603;
		///</summary>
		///<summary>
		///同意好友申请 &#64;ID=20207
		public const short CLApproveFriendApplyReq = 20207;
		///</summary>
		///<summary>
		///竞技场获取数据 &#64;ID=22700
		public const short CLArenaGetData = 22700;
		///</summary>
		///<summary>
		///竞技场请求挑战对手 &#64;ID=22701
		public const short CLArenaReqChallenge = 22701;
		///</summary>
		///<summary>
		///BI &#64;ID=3004
		public const short CLBILog = 3004;
		///</summary>
		///<summary>
		///购买首冲礼包 &#64;ID=23301
		public const short CLBuyFirstChargeGift = 23301;
		///</summary>
		///<summary>
		///修改玩家性别 &#64;ID=20013
		public const short CLChangeGenderReq = 20013;
		///</summary>
		///<summary>
		///玩家修改名字 &#64;ID=20015
		public const short CLChangeNameReq = 20015;
		///</summary>
		///<summary>
		///修改个性签名 &#64;ID=20012
		public const short CLChangeSignReq = 20012;
		///</summary>
		///<summary>
		///客户端领取广告奖励 &#64;ID=3005
		public const short CLClientAdReceive = 3005;
		///</summary>
		///<summary>
		///客户端触发新手引导组 &#64;ID=21901
		public const short CLClientTriggerGuideReq = 21901;
		///</summary>
		///<summary>
		/// 请求领取每日签到累签奖励 &#64;ID=20604
		public const short CLDailySignInGetAccruedAward = 20604;
		///</summary>
		///<summary>
		/// 请求领取每日签到奖励 &#64;ID=20603
		public const short CLDailySignInGetAward = 20603;
		///</summary>
		///<summary>
		/// 请求每日签到信息 &#64;ID=20602
		public const short CLDailySignInGetData = 20602;
		///</summary>
		///<summary>
		///一键删除邮件 &#64;ID=20405
		public const short CLDelAllReadMailReq = 20405;
		///</summary>
		///<summary>
		///删除一个好友 &#64;ID=20211
		public const short CLDelFriendPlayerReq = 20211;
		///</summary>
		///<summary>
		///玩家删除邮件 &#64;ID=20404
		public const short CLDelMailReq = 20404;
		///</summary>
		///<summary>
		///删除一个好友 &#64;ID=3006
		public const short CLDelOneFriendReq = 3006;
		///</summary>
		///<summary>
		/// 删除账号 &#64;ID=20018
		public const short CLDeleteAccount = 20018;
		///</summary>
		///<summary>
		///物品分解 &#64;ID=20301
		public const short CLDivideItemReq = 20301;
		///</summary>
		///<summary>
		///分享 &#64;ID=3007
		public const short CLEnterInvitationCodeReq = 3007;
		///</summary>
		///<summary>
		///完成阶段宝箱 &#64;ID=21200
		public const short CLFinishCommonExpBoxData = 21200;
		///</summary>
		///<summary>
		///======================首冲礼包========================================= &#64;ID=23300
		public const short CLFirstChargeGetReward = 23300;
		///</summary>
		///<summary>
		///领取对应玩家所有任务奖励 &#64;ID=3008
		public const short CLFriendGrowthQuestReceiveAllRewardReq = 3008;
		///</summary>
		///<summary>
		///领取对应玩家任务奖励 &#64;ID=3009
		public const short CLFriendGrowthQuestReceiveRewardReq = 3009;
		///</summary>
		///<summary>
		///打开对应玩家任务 &#64;ID=3010
		public const short CLFriendGrowthQuestRewardReq = 3010;
		///</summary>
		///<summary>
		///领取拉新奖励 &#64;ID=3011
		public const short CLFriendRasinRewardReq = 3011;
		///</summary>
		///<summary>
		///同步功能解锁 &#64;ID=3012
		public const short CLFuntionUnLockReq = 3012;
		///</summary>
		///<summary>
		///请求千抽奖励 &#64;ID=21501
		public const short CLGachaBonusGetAward = 21501;
		///</summary>
		///<summary>
		///请求千抽信息 &#64;ID=21500
		public const short CLGachaBonusGetData = 21500;
		///</summary>
		///<summary>
		/// 轮盘抽奖 &#64;ID=20605
		public const short CLGachaWheelReward = 20605;
		///</summary>
		///<summary>
		/// 领取活动奖励 &#64;ID=21100
		public const short CLGetActivityReward = 21100;
		///</summary>
		///<summary>
		///获取好友申请列表 &#64;ID=20209
		public const short CLGetFriendApplyListReq = 20209;
		///</summary>
		///<summary>
		///获取好友列表 &#64;ID=20212
		public const short CLGetFriendPlayerListReq = 20212;
		///</summary>
		///<summary>
		/// 领取功能预告对应奖励 &#64;ID=21800
		public const short CLGetFuncPrevReward = 21800;
		///</summary>
		///<summary>
		/// 公会活跃度激励获取信息 &#64;ID=22022
		public const short CLGetGuildActiveInfo = 22022;
		///</summary>
		///<summary>
		/// 获取公会详情 &#64;ID=22033
		public const short CLGetGuildDetail = 22033;
		///</summary>
		///<summary>
		/// 公会日志获取 &#64;ID=22025
		public const short CLGetGuildLogs = 22025;
		///</summary>
		///<summary>
		/// 点击领取后发送领取额外奖励请求  &#64;ID=22802
		public const short CLGetHookExtraRewardReq = 22802;
		///</summary>
		///<summary>
		/// 点击领取发送领取奖励请求 &#64;ID=22801
		public const short CLGetHookRewardReq = 22801;
		///</summary>
		///<summary>
		/// 领取问卷奖励 &#64;ID=21700
		public const short CLGetQuestionReward = 21700;
		///</summary>
		///<summary>
		/// 请求七日活动数据 &#64;ID=21101
		public const short CLGetSevenDayActivityData = 21101;
		///</summary>
		///<summary>
		///======================商城购买礼包========================================= &#64;ID=23400
		public const short CLGiftBuy = 23400;
		///</summary>
		///<summary>
		///gm 指令 &#64;ID=20014
		public const short CLGmReq = 20014;
		///</summary>
		///<summary>
		///请求购买等级基金 &#64;ID=20901
		public const short CLGradedFundBuyFund = 20901;
		///</summary>
		///<summary>
		///请求领取普通等级基金  &#64;ID=20902
		public const short CLGradedFundGetComWeal = 20902;
		///</summary>
		///<summary>
		///请求充值返利数据 &#64;ID=20900
		public const short CLGradedFundGetData = 20900;
		///</summary>
		///<summary>
		///请求领取超级等级基金 &#64;ID=20903
		public const short CLGradedFundGetSuperWeal = 20903;
		///</summary>
		///<summary>
		///强制引导组完成(非正常情况调用) &#64;ID=3013
		public const short CLGuideGroupFinishReq = 3013;
		///</summary>
		///<summary>
		///引导步骤完成 &#64;ID=21900
		public const short CLGuideStepFinishReq = 21900;
		///</summary>
		///<summary>
		/// 公会活跃度激励领取奖励 &#64;ID=22023
		public const short CLGuildActiveReceive = 22023;
		///</summary>
		///<summary>
		///公会申请 &#64;ID=22003
		public const short CLGuildApply = 22003;
		///</summary>
		///<summary>
		///公会申请列表操作 &#64;ID=22007
		public const short CLGuildApplyMgr = 22007;
		///</summary>
		///<summary>
		///公会申请列表 &#64;ID=22005
		public const short CLGuildApplyMgrList = 22005;
		///</summary>
		///<summary>
		///公会砍价礼包砍价 &#64;ID=22020
		public const short CLGuildBargaining = 22020;
		///</summary>
		///<summary>
		///公会砍价礼包购买 &#64;ID=22021
		public const short CLGuildBargainingBuy = 22021;
		///</summary>
		///<summary>
		///公会砍价礼包查询 &#64;ID=22019
		public const short CLGuildBargainingInfo = 22019;
		///</summary>
		///<summary>
		///公会 BOSS 挑战 &#64;ID=3014
		public const short CLGuildBossAtkBegin = 3014;
		///</summary>
		///<summary>
		///公会 BOSS 次数购买 &#64;ID=3015
		public const short CLGuildBossBuyCount = 3015;
		///</summary>
		///<summary>
		///公会 BOSS 进入 &#64;ID=3016
		public const short CLGuildBossEnter = 3016;
		///</summary>
		///<summary>
		///公会 BOSS 总排行 &#64;ID=3017
		public const short CLGuildBossRank = 3017;
		///</summary>
		///<summary>
		///公会 BOSS 扫荡 &#64;ID=3018
		public const short CLGuildBossSweep = 3018;
		///</summary>
		///<summary>
		///创建公会 &#64;ID=22000
		public const short CLGuildCreate = 22000;
		///</summary>
		///<summary>
		///解散公会 &#64;ID=22010
		public const short CLGuildDismiss = 22010;
		///</summary>
		///<summary>
		///公会捐献 &#64;ID=22011
		public const short CLGuildDonate = 22011;
		///</summary>
		///<summary>
		///修改公会信息 &#64;ID=22004
		public const short CLGuildEdit = 22004;
		///</summary>
		///<summary>
		///一键加入 &#64;ID=22002
		public const short CLGuildFastJoin = 22002;
		///</summary>
		///<summary>
		///公会大厅 &#64;ID=22001
		public const short CLGuildHall = 22001;
		///</summary>
		///<summary>
		///弹劾会长 &#64;ID=3019
		public const short CLGuildImpeach = 3019;
		///</summary>
		///<summary>
		/// 发起公会邀请 &#64;ID=22026
		public const short CLGuildInvite = 22026;
		///</summary>
		///<summary>
		///公会邀请加入 &#64;ID=3020
		public const short CLGuildInviteJoin = 3020;
		///</summary>
		///<summary>
		/// 获取公会邀请玩家列表 &#64;ID=22027
		public const short CLGuildInviteList = 22027;
		///</summary>
		///<summary>
		/// 公会邀请回复 &#64;ID=22028
		public const short CLGuildInviteReply = 22028;
		///</summary>
		///<summary>
		///公会互助物品请求 &#64;ID=22035
		public const short CLGuildItemHelp = 22035;
		///</summary>
		///<summary>
		///公会互助物品列表查询 &#64;ID=22034
		public const short CLGuildItemHelpList = 22034;
		///</summary>
		///<summary>
		///公会日志 &#64;ID=3021
		public const short CLGuildLog = 3021;
		///</summary>
		///<summary>
		/// 公会邮件 &#64;ID=22039
		public const short CLGuildMail = 22039;
		///</summary>
		///<summary>
		///主按钮请求 &#64;ID=3022
		public const short CLGuildMain = 3022;
		///</summary>
		///<summary>
		///公会互助给成员助力 &#64;ID=22037
		public const short CLGuildMemberHelp = 22037;
		///</summary>
		///<summary>
		///公会互助成员列表查询 &#64;ID=22036
		public const short CLGuildMemberHelpList = 22036;
		///</summary>
		///<summary>
		///公会成员管理 &#64;ID=22008
		public const short CLGuildMemberMgr = 22008;
		///</summary>
		///<summary>
		///公会成员管理 &#64;ID=22006
		public const short CLGuildMemberMgrList = 22006;
		///</summary>
		///<summary>
		/// 获取公会内成员排行 &#64;ID=22031
		public const short CLGuildMemberRankGet = 22031;
		///</summary>
		///<summary>
		/// 公会排行榜大厅 &#64;ID=22032
		public const short CLGuildMemberRankHome = 22032;
		///</summary>
		///<summary>
		/// 公会合并请求操作 &#64;ID=22018
		public const short CLGuildMerge = 22018;
		///</summary>
		///<summary>
		/// 公会合并请求 &#64;ID=22017
		public const short CLGuildMergeApply = 22017;
		///</summary>
		///<summary>
		/// 公会合并请求列表 &#64;ID=22016
		public const short CLGuildMergeList = 22016;
		///</summary>
		///<summary>
		///退出公会 &#64;ID=22009
		public const short CLGuildQuit = 22009;
		///</summary>
		///<summary>
		///公会排行榜 &#64;ID=3023
		public const short CLGuildRank = 3023;
		///</summary>
		///<summary>
		/// 获取公会排行榜 &#64;ID=22030
		public const short CLGuildRankGet = 22030;
		///</summary>
		///<summary>
		///公会搜索 &#64;ID=22038
		public const short CLGuildSearch = 22038;
		///</summary>
		///<summary>
		///发送私聊邀请 &#64;ID=3024
		public const short CLGuildSendPlayerInvite = 3024;
		///</summary>
		///<summary>
		///发送世界邀请 &#64;ID=3025
		public const short CLGuildSendWorldInvite = 3025;
		///</summary>
		///<summary>
		///公会商店 &#64;ID=22012
		public const short CLGuildShop = 22012;
		///</summary>
		///<summary>
		///公会商店购买 &#64;ID=22013
		public const short CLGuildShopBuy = 22013;
		///</summary>
		///<summary>
		///公会科技 &#64;ID=3026
		public const short CLGuildTech = 3026;
		///</summary>
		///<summary>
		///公会科技强化 &#64;ID=3027
		public const short CLGuildTechLevelup = 3027;
		///</summary>
		///<summary>
		///公会科技重置 &#64;ID=3028
		public const short CLGuildTechReset = 3028;
		///</summary>
		///<summary>
		///公会 TOP 请求 &#64;ID=3029
		public const short CLGuildTopList = 3029;
		///</summary>
		///<summary>
		/// 请求头像框信息 &#64;ID=20504
		public const short CLHeadFrame = 20504;
		///</summary>
		///<summary>
		/// 请求头像信息 &#64;ID=20502
		public const short CLHeadIconReq = 20502;
		///</summary>
		///<summary>
		///客户端到服务器的 heartbeat    消息 的 id 必须是固定的 1002 &#64;ID=1002
		public const short CLHeartBeat = 1002;
		///</summary>
		///<summary>
		/// 请求当前信息 &#64;ID=22500
		public const short CLHeavenlyDaoInfoReq = 22500;
		///</summary>
		///<summary>
		/// 请求晋升 &#64;ID=22501
		public const short CLHeavenlyDaoPromoteReq = 22501;
		///</summary>
		///<summary>
		///领取邀请奖励 &#64;ID=22402
		public const short CLInviteTaskGetReward = 22402;
		///</summary>
		///<summary>
		///邀请任务列表 &#64;ID=22400
		public const short CLInviteTaskList = 22400;
		///</summary>
		///<summary>
		///邀请分享 &#64;ID=22401
		public const short CLInviteTaskShare = 22401;
		///</summary>
		///<summary>
		/// 退出游戏 &#64;ID=1001
		public const short CLLogout = 1001;
		///</summary>
		///<summary>
		///请求邮件信息 &#64;ID=20400
		public const short CLMailAllListReq = 20400;
		///</summary>
		///<summary>
		///请求提交任务 （领取任务奖励） &#64;ID=21000
		public const short CLMissionSubmit = 21000;
		///</summary>
		///<summary>
		///请求提交任务 （领取任务奖励） &#64;ID=21001
		public const short CLMissionSubmitById = 21001;
		///</summary>
		///<summary>
		///请求购买月卡数据 &#64;ID=20801
		public const short CLMonthlyCardBuyCard = 20801;
		///</summary>
		///<summary>
		///请求月卡数据 &#64;ID=20800
		public const short CLMonthlyCardGetData = 20800;
		///</summary>
		///<summary>
		///请求月卡2.0数据 &#64;ID=21401
		public const short CLMonthlyCardNewGetData = 21401;
		///</summary>
		///<summary>
		///请求月卡2.0额外奖励 &#64;ID=21402
		public const short CLMonthlyCardNewGetExtraReward = 21402;
		///</summary>
		///<summary>
		/// 我的红包 &#64;ID=23001
		public const short CLMyRedEnvelopeReq = 23001;
		///</summary>
		///<summary>
		///新手客户端触发的新手信息 &#64;ID=3030
		public const short CLNewGuideClientStartReq = 3030;
		///</summary>
		///<summary>
		///新手的下一步操作信息 &#64;ID=3031
		public const short CLNewGuideStepInfoReq = 3031;
		///</summary>
		///<summary>
		/// 请求领取指定体力包 &#64;ID=22604
		public const short CLOnePowerRewardReq = 22604;
		///</summary>
		///<summary>
		/// 请求打开挂机奖励页面 &#64;ID=22800
		public const short CLOpenHookReq = 22800;
		///</summary>
		///<summary>
		/// 请求打开体力界面 &#64;ID=22600
		public const short CLOpenPowerBuyingReq = 22600;
		///</summary>
		///<summary>
		/// 打开红包 &#64;ID=23002
		public const short CLOpenRedEnvelopeReq = 23002;
		///</summary>
		///<summary>
		/// 付款预请求 &#64;ID=20017
		public const short CLPaymentPreRequestReq = 20017;
		///</summary>
		///<summary>
		///请求其他玩家信息 &#64;ID=20019
		public const short CLPlayerOtherInfo = 20019;
		///</summary>
		///<summary>
		///请求玩家简略信息 &#64;ID=20026
		public const short CLPlayerSimpleInfo = 20026;
		///</summary>
		///<summary>
		/// 请求购买体力 &#64;ID=22601
		public const short CLPowerBuyingReq = 22601;
		///</summary>
		///<summary>
		/// 请求打开食堂餐食界面 空字段 &#64;ID=22602
		public const short CLPowerRewardReq = 22602;
		///</summary>
		///<summary>
		/// 聊天去掉私聊红点 &#64;ID=3032
		public const short CLPrivateRed = 3032;
		///</summary>
		///<summary>
		///问卷奖励邮件 &#64;ID=3033
		public const short CLQuestAwardToMailReq = 3033;
		///</summary>
		///<summary>
		/// 问卷去掉红点 &#64;ID=3034
		public const short CLQuestRed = 3034;
		///</summary>
		///<summary>
		///打开问卷页面 &#64;ID=3035
		public const short CLQuestReq = 3035;
		///</summary>
		///<summary>
		/// 排行榜首页 &#64;ID=23203
		public const short CLRankHome = 23203;
		///</summary>
		///<summary>
		/// 排行榜点赞 &#64;ID=23201
		public const short CLRankLike = 23201;
		///</summary>
		///<summary>
		/// 排行榜列表 &#64;ID=23200
		public const short CLRankList = 23200;
		///</summary>
		///<summary>
		///玩家读取一封邮件的 &#64;ID=20401
		public const short CLReadMailReq = 20401;
		///</summary>
		///<summary>
		///玩家领取所有邮件 &#64;ID=20403
		public const short CLReceiveAllMailReq = 20403;
		///</summary>
		///<summary>
		///玩家领取东西 &#64;ID=20402
		public const short CLReceiveMailReq = 20402;
		///</summary>
		///<summary>
		///一键领取 &#64;ID=20204
		public const short CLReciveAllGiftReq = 20204;
		///</summary>
		///<summary>
		/// 领取排行进度奖励 &#64;ID=23202
		public const short CLReciveRankProgressGift = 23202;
		///</summary>
		///<summary>
		///领取单个礼物 &#64;ID=20203
		public const short CLReciveSingleGiftReq = 20203;
		///</summary>
		///<summary>
		///请求推荐好友 &#64;ID=3036
		public const short CLRecommendFriendReq = 3036;
		///</summary>
		///<summary>
		///请求推荐好友 &#64;ID=20205
		public const short CLRecommendNewFriendReq = 20205;
		///</summary>
		///<summary>
		/// 红包列表 &#64;ID=23000
		public const short CLRedEnvelopeReq = 23000;
		///</summary>
		///<summary>
		/// 领取礼包码对应道具奖励 &#64;ID=21300
		public const short CLRedeemCodeRewardReq = 21300;
		///</summary>
		///<summary>
		///拒绝好友 &#64;ID=3037
		public const short CLRefuseFriendReq = 3037;
		///</summary>
		///<summary>
		///拒绝好友申请 &#64;ID=20208
		public const short CLRemoveFriendApplyReq = 20208;
		///</summary>
		///<summary>
		///替换头像框 &#64;ID=20501
		public const short CLReplaceHeadFrame = 20501;
		///</summary>
		///<summary>
		///替换头像 &#64;ID=20500
		public const short CLReplaceHeadIconReq = 20500;
		///</summary>
		///<summary>
		///好友搜索 &#64;ID=20214
		public const short CLSearchFriendByParamReq = 20214;
		///</summary>
		///<summary>
		///一键赠送 &#64;ID=20202
		public const short CLSendAllGiftReq = 20202;
		///</summary>
		///<summary>
		/// 聊天 &#64;ID=3038
		public const short CLSendChatInfo = 3038;
		///</summary>
		///<summary>
		/// 发送跑马灯 &#64;ID=23100
		public const short CLSendRaceLampReq = 23100;
		///</summary>
		///<summary>
		/// 发送红包 &#64;ID=23003
		public const short CLSendRedEnvelopeReq = 23003;
		///</summary>
		///<summary>
		///赠送礼物 &#64;ID=20201
		public const short CLSendSingleGiftReq = 20201;
		///</summary>
		///<summary>
		///自动领取七日签到奖励信息 &#64;ID=3039
		public const short CLSevenDaySignInRewardRequest = 3039;
		///</summary>
		///<summary>
		/// 请求领取七日签到奖励 &#64;ID=20601
		public const short CLSevenSignInGetAward = 20601;
		///</summary>
		///<summary>
		/// 请求七日签到信息 &#64;ID=20600
		public const short CLSevenSignInGetData = 20600;
		///</summary>
		///<summary>
		///分享 &#64;ID=3040
		public const short CLSharePosterReq = 3040;
		///</summary>
		///<summary>
		///请求签到消息 &#64;ID=3041
		public const short CLSignInInfoRequest = 3041;
		///</summary>
		///<summary>
		///领取签到奖励信息 &#64;ID=3042
		public const short CLSignInRewardRequest = 3042;
		///</summary>
		///<summary>
		///一键领取签到奖励信息 &#64;ID=3043
		public const short CLSignMonthRewardRequest = 3043;
		///</summary>
		///<summary>
		///请求好友信息 (会同步好友列表，好友申请列表和黑名单) &#64;ID=20200
		public const short CLSyncAllFriendsReq = 20200;
		///</summary>
		///<summary>
		///向服务端同步设置数据 &#64;ID=20506
		public const short CLSyncSettingReq = 20506;
		///</summary>
		///<summary>
		///======================限时商城购买礼包========================================= &#64;ID=21600
		public const short CLTimeGiftBuy = 21600;
		///</summary>
		///<summary>
		/// 举报信息 &#64;ID=22900
		public const short CLTipOffReq = 22900;
		///</summary>
		///<summary>
		///请求领取充值返利奖励 &#64;ID=20701
		public const short CLTopupRebateGetAward = 20701;
		///</summary>
		///<summary>
		///请求充值返利数据 &#64;ID=20700
		public const short CLTopupRebateGetData = 20700;
		///</summary>
		///<summary>
		///首页 &#64;ID=22300
		public const short CLTotalRechargeGetReward = 22300;
		///</summary>
		///<summary>
		///手动解锁头像框，前提是已拥有。 &#64;ID=20505
		public const short CLUnlockHeadFrame = 20505;
		///</summary>
		///<summary>
		///手动解锁头像，前提是已拥有。 &#64;ID=20503
		public const short CLUnlockHeadIcon = 20503;
		///</summary>
		///<summary>
		///添加备注 &#64;ID=20213
		public const short CLUpdateFriendRemarkReq = 20213;
		///</summary>
		///<summary>
		///请求服务器的时间 &#64;ID=20016
		public const short CLUpdateServerTime = 20016;
		///</summary>
		///<summary>
		///物品使用 &#64;ID=20300
		public const short CLUseItemReq = 20300;
		///</summary>
		///<summary>
		///周卡领取 &#64;ID=23401
		public const short CLWeekCardReq = 23401;
		///</summary>
		///<summary>
		/// 聊天拉取 &#64;ID=3044
		public const short CLWorldMsgGet = 3044;
		///</summary>
		///<summary>
		///如需修改请联系中台同步修改编译网关 &#64;ID=1000
		public const short CL_LOGIN_REQ = 1000;
		///</summary>
		///<summary>
		///玩家注销登出 &#64;ID=3045
		public const short CL_PlayerData_LoginOut = 3045;
		///</summary>
		///<summary>
		///玩家数据请求 &#64;ID=20000
		public const short CL_PlayerData_REQ = 20000;
		///</summary>
		///<summary>
		///首页 &#64;ID=22100
		public const short CL_TowerMain = 22100;
		///</summary>
		///<summary>
		///爬塔开始 &#64;ID=22101
		public const short CL_TowerStart = 22101;
		///</summary>
		///<summary>
		///操作黑名单 &#64;ID=3046
		public const short CLblacklistOperationReq = 3046;
		///</summary>
		#endregion
		#region ==================== LCProtocol 消息ID ====================
		///<summary>
		///AF 埋点相关数据 &#64;ID=4000
		public const short LCAFData = 4000;
		///</summary>
		///<summary>
		///好友申请返回 &#64;ID=20206
		public const short LCAddFriendApplyResult = 20206;
		///</summary>
		///<summary>
		///好友拉黑 &#64;ID=20210
		public const short LCAddFriendResult = 20210;
		///</summary>
		///<summary>
		///同步全部物品信息 &#64;ID=4001
		public const short LCAllItemList = 4001;
		///</summary>
		///<summary>
		/// 服务器响应领取体力包结果 &#64;ID=22603
		public const short LCAllPowerRewardRes = 22603;
		///</summary>
		///<summary>
		/// 点击好友申请返回 &#64;ID=4002
		public const short LCApplyFriendRes = 4002;
		///</summary>
		///<summary>
		///同意好友申请返回 &#64;ID=20207
		public const short LCApproveFriendApplyResult = 20207;
		///</summary>
		///<summary>
		///竞技场请求挑战对手 &#64;ID=22701
		public const short LCArenaChallengeResult = 22701;
		///</summary>
		///<summary>
		///竞技场获取数据 &#64;ID=22700
		public const short LCArenaGetData = 22700;
		///</summary>
		///<summary>
		///属性升级 回包 &#64;ID=20010
		public const short LCAttributeLevelUp = 20010;
		///</summary>
		///<summary>
		/// 黑名单列表 &#64;ID=4003
		public const short LCBlackPlayerRes = 4003;
		///</summary>
		///<summary>
		/// 广播协会消息 &#64;ID=4004
		public const short LCBroadcastGuideChatInfo = 4004;
		///</summary>
		///<summary>
		/// 私聊通知消息 &#64;ID=4005
		public const short LCBroadcastPrivateChatInfo = 4005;
		///</summary>
		///<summary>
		/// 广播跑马灯 &#64;ID=23101
		public const short LCBroadcastRaceLamp = 23101;
		///</summary>
		///<summary>
		/// 广播系统消息 &#64;ID=23100
		public const short LCBroadcastSystemChatInfo = 23100;
		///</summary>
		///<summary>
		///购买首冲礼包 &#64;ID=23301
		public const short LCBuyFirstChargeGiftRet = 23301;
		///</summary>
		///<summary>
		///兑换码 &#64;ID=4006
		public const short LCCDKeyUse = 4006;
		///</summary>
		///<summary>
		///申请销号返回 &#64;ID=4007
		public const short LCCancellationRst = 4007;
		///</summary>
		///<summary>
		///修改玩家性别返回 &#64;ID=20013
		public const short LCChangeGenderRst = 20013;
		///</summary>
		///<summary>
		///改名 &#64;ID=20015
		public const short LCChangeNameRes = 20015;
		///</summary>
		///<summary>
		///修改个性签名返回 &#64;ID=20012
		public const short LCChangeSignRst = 20012;
		///</summary>
		///<summary>
		///广告客户端上报数据 &#64;ID=4008
		public const short LCClientAdData = 4008;
		///</summary>
		///<summary>
		///======================奖励通用展示开始========================================== &#64;ID=20904
		public const short LCCommonAwardDisplay = 20904;
		///</summary>
		///<summary>
		///阶段宝箱相关数据 &#64;ID=21201
		public const short LCCommonExpBoxData = 21201;
		///</summary>
		///<summary>
		/// 请求领取每日签到累签奖励 &#64;ID=20604
		public const short LCDailySignInGetAccruedAwardRe = 20604;
		///</summary>
		///<summary>
		/// 请求领取每日签到奖励 &#64;ID=20603
		public const short LCDailySignInGetAwardRe = 20603;
		///</summary>
		///<summary>
		/// 请求每日签到信息 &#64;ID=20602
		public const short LCDailySignInGetDataRe = 20602;
		///</summary>
		///<summary>
		///一键删除返回 &#64;ID=20405
		public const short LCDelAllReadMailRes = 20405;
		///</summary>
		///<summary>
		///删除好友 &#64;ID=20211
		public const short LCDelFriendResult = 20211;
		///</summary>
		///<summary>
		///删除一封邮件返回 &#64;ID=20404
		public const short LCDelMailRes = 20404;
		///</summary>
		///<summary>
		/// 删除账号 &#64;ID=20018
		public const short LCDeleteAccount = 20018;
		///</summary>
		///<summary>
		///物品分解 &#64;ID=20301
		public const short LCDivideItemRes = 20301;
		///</summary>
		///<summary>
		///掉落道具同步展示 &#64;ID=20300
		public const short LCDropItemListRes = 20300;
		///</summary>
		///<summary>
		///完成阶段宝箱 &#64;ID=21200
		public const short LCFinishCommonExpBoxData = 21200;
		///</summary>
		///<summary>
		///首冲礼包数据同步消息 &#64;ID=23302
		public const short LCFirstChargeGetDataRe = 23302;
		///</summary>
		///<summary>
		///打开界面同步 &#64;ID=4009
		public const short LCFriendInvitationMainRes = 4009;
		///</summary>
		///<summary>
		/// 友好度变更 &#64;ID=20216
		public const short LCFriendPointChange = 20216;
		///</summary>
		///<summary>
		///	登录领取列表下发 &#64;ID=21802
		public const short LCFuncPrevPushAll = 21802;
		///</summary>
		///<summary>
		/// 领取解锁奖励结果 &#64;ID=21800
		public const short LCFuncPrevReward = 21800;
		///</summary>
		///<summary>
		///	登录开放列表下发 &#64;ID=21801
		public const short LCFunctionOpenPushAll = 21801;
		///</summary>
		///<summary>
		///	功能开放同步前端 &#64;ID=21803
		public const short LCFunctionOpenSync = 21803;
		///</summary>
		///<summary>
		/// 返回领取千抽奖励 &#64;ID=21501
		public const short LCGachaBonusGetAwardRe = 21501;
		///</summary>
		///<summary>
		/// 返回千抽信息 &#64;ID=21500
		public const short LCGachaBonusGetDataRe = 21500;
		///</summary>
		///<summary>
		/// 轮盘抽奖 &#64;ID=20605
		public const short LCGachaWheelReward = 20605;
		///</summary>
		///<summary>
		///领取活动奖励 &#64;ID=21100
		public const short LCGetActivityReward = 21100;
		///</summary>
		///<summary>
		///好友申请列表返回 &#64;ID=20209
		public const short LCGetFriendApplyListResult = 20209;
		///</summary>
		///<summary>
		///好友列表返回 &#64;ID=20212
		public const short LCGetFriendPlayerListInfoResult = 20212;
		///</summary>
		///<summary>
		///领取首冲礼包奖励成功失败返回 &#64;ID=23300
		public const short LCGetFristChargeRewardRe = 23300;
		///</summary>
		///<summary>
		/// 公会活跃度激励获取信息 &#64;ID=22022
		public const short LCGetGuildActiveInfo = 22022;
		///</summary>
		///<summary>
		/// 获取公会详情 &#64;ID=22033
		public const short LCGetGuildDetail = 22033;
		///</summary>
		///<summary>
		/// 公会日志获取 &#64;ID=22025
		public const short LCGetGuildLogs = 22025;
		///</summary>
		///<summary>
		/// 领取问卷奖励 &#64;ID=21700
		public const short LCGetQuestionReward = 21700;
		///</summary>
		///<summary>
		///开放中的七日活动数据 &#64;ID=21101
		public const short LCGetSevenDayActivityData = 21101;
		///</summary>
		///<summary>
		///======================商城购买礼包========================================= &#64;ID=23400
		public const short LCGiftBuyRes = 23400;
		///</summary>
		///<summary>
		///响应购买等级基金 &#64;ID=20901
		public const short LCGradedFundBuyFundRe = 20901;
		///</summary>
		///<summary>
		///响应领取普通等级基金  &#64;ID=20902
		public const short LCGradedFundGetComWealRe = 20902;
		///</summary>
		///<summary>
		///响应请求等级基金数据 &#64;ID=20900
		public const short LCGradedFundGetDataRe = 20900;
		///</summary>
		///<summary>
		///响应领取超级等级基金 &#64;ID=20903
		public const short LCGradedFundGetSuperWealRe = 20903;
		///</summary>
		///<summary>
		/// 跨天通知 &#64;ID=4010
		public const short LCGuild = 4010;
		///</summary>
		///<summary>
		/// 公会活跃度激励领取奖励 &#64;ID=22023
		public const short LCGuildActiveReceive = 22023;
		///</summary>
		///<summary>
		///公会申请 &#64;ID=22003
		public const short LCGuildApply = 22003;
		///</summary>
		///<summary>
		///公会申请列表操作 &#64;ID=22007
		public const short LCGuildApplyMgr = 22007;
		///</summary>
		///<summary>
		///公会申请列表 &#64;ID=22005
		public const short LCGuildApplyMgrList = 22005;
		///</summary>
		///<summary>
		///公会砍价礼包砍价 &#64;ID=22020
		public const short LCGuildBargaining = 22020;
		///</summary>
		///<summary>
		///公会砍价礼包购买 &#64;ID=22021
		public const short LCGuildBargainingBuy = 22021;
		///</summary>
		///<summary>
		///公会砍价礼包查询 &#64;ID=22019
		public const short LCGuildBargainingInfo = 22019;
		///</summary>
		///<summary>
		///公会 BOSS 挑战开始 &#64;ID=4011
		public const short LCGuildBossAtkBegin = 4011;
		///</summary>
		///<summary>
		///公会 BOSS 次数购买 &#64;ID=4012
		public const short LCGuildBossBuyCount = 4012;
		///</summary>
		///<summary>
		///公会 BOSS 进入 &#64;ID=4013
		public const short LCGuildBossEnter = 4013;
		///</summary>
		///<summary>
		///公会 BOSS 总排行 &#64;ID=4014
		public const short LCGuildBossRank = 4014;
		///</summary>
		///<summary>
		///公会 BOSS 扫荡 &#64;ID=4015
		public const short LCGuildBossSweep = 4015;
		///</summary>
		///<summary>
		/// 创建公会 &#64;ID=22000
		public const short LCGuildCreate = 22000;
		///</summary>
		///<summary>
		///解散公会 &#64;ID=22010
		public const short LCGuildDismiss = 22010;
		///</summary>
		///<summary>
		///公会捐献 &#64;ID=22011
		public const short LCGuildDonate = 22011;
		///</summary>
		///<summary>
		///修改公会信息 &#64;ID=22004
		public const short LCGuildEdit = 22004;
		///</summary>
		///<summary>
		/// 加入公会回复 &#64;ID=22002
		public const short LCGuildFastJoin = 22002;
		///</summary>
		///<summary>
		///公会大厅 &#64;ID=22001
		public const short LCGuildHall = 22001;
		///</summary>
		///<summary>
		///弹劾会长 &#64;ID=4016
		public const short LCGuildImpeach = 4016;
		///</summary>
		///<summary>
		/// 公会邀请回复 &#64;ID=22026
		public const short LCGuildInvite = 22026;
		///</summary>
		///<summary>
		///公会邀请加入 &#64;ID=4017
		public const short LCGuildInviteJoin = 4017;
		///</summary>
		///<summary>
		/// 获取公会邀请玩家列表 &#64;ID=22027
		public const short LCGuildInviteList = 22027;
		///</summary>
		///<summary>
		/// 被邀请的玩家接收的邀请弹窗 &#64;ID=22029
		public const short LCGuildInviteReceive = 22029;
		///</summary>
		///<summary>
		/// 公会邀请回复 &#64;ID=22028
		public const short LCGuildInviteReply = 22028;
		///</summary>
		///<summary>
		///公会互助物品请求 &#64;ID=22035
		public const short LCGuildItemHelp = 22035;
		///</summary>
		///<summary>
		///公会互助物品列表查询 &#64;ID=22034
		public const short LCGuildItemHelpList = 22034;
		///</summary>
		///<summary>
		///公会日志 &#64;ID=4018
		public const short LCGuildLog = 4018;
		///</summary>
		///<summary>
		/// 公会邮件 &#64;ID=22039
		public const short LCGuildMail = 22039;
		///</summary>
		///<summary>
		///公会大厅主界面（已在公会中） &#64;ID=4019
		public const short LCGuildMain = 4019;
		///</summary>
		///<summary>
		///公会互助给成员助力 &#64;ID=22037
		public const short LCGuildMemberHelp = 22037;
		///</summary>
		///<summary>
		///公会互助成员列表查询 &#64;ID=22036
		public const short LCGuildMemberHelpList = 22036;
		///</summary>
		///<summary>
		///公会成员管理 &#64;ID=22008
		public const short LCGuildMemberMgr = 22008;
		///</summary>
		///<summary>
		///公会成员管理 &#64;ID=22006
		public const short LCGuildMemberMgrList = 22006;
		///</summary>
		///<summary>
		/// 获取公会内成员排行 &#64;ID=22031
		public const short LCGuildMemberRankGet = 22031;
		///</summary>
		///<summary>
		/// 公会成员榜大厅 &#64;ID=22032
		public const short LCGuildMemberRankHome = 22032;
		///</summary>
		///<summary>
		/// 公会合并请求操作 &#64;ID=22018
		public const short LCGuildMerge = 22018;
		///</summary>
		///<summary>
		/// 公会合并请求 &#64;ID=22017
		public const short LCGuildMergeApply = 22017;
		///</summary>
		///<summary>
		/// 公会合并请求列表 &#64;ID=22016
		public const short LCGuildMergeList = 22016;
		///</summary>
		///<summary>
		///退出公会 &#64;ID=22009
		public const short LCGuildQuit = 22009;
		///</summary>
		///<summary>
		///公会排行榜 &#64;ID=4020
		public const short LCGuildRank = 4020;
		///</summary>
		///<summary>
		/// 获取公会排行榜 &#64;ID=22030
		public const short LCGuildRankGet = 22030;
		///</summary>
		///<summary>
		///公会推荐列表界面（不在公会时） &#64;ID=22014
		public const short LCGuildRecommendList = 22014;
		///</summary>
		///<summary>
		///公会搜索 &#64;ID=22038
		public const short LCGuildSearch = 22038;
		///</summary>
		///<summary>
		///发送私聊邀请 &#64;ID=4021
		public const short LCGuildSendPlayerInvite = 4021;
		///</summary>
		///<summary>
		///发送世界邀请 &#64;ID=4022
		public const short LCGuildSendWorldInvite = 4022;
		///</summary>
		///<summary>
		///公会商店 &#64;ID=22012
		public const short LCGuildShop = 22012;
		///</summary>
		///<summary>
		///公会商店购买 &#64;ID=22013
		public const short LCGuildShopBuy = 22013;
		///</summary>
		///<summary>
		///公会科技 &#64;ID=4023
		public const short LCGuildTech = 4023;
		///</summary>
		///<summary>
		///公会科技强化 &#64;ID=4024
		public const short LCGuildTechLevelup = 4024;
		///</summary>
		///<summary>
		///公会科技重置 &#64;ID=4025
		public const short LCGuildTechReset = 4025;
		///</summary>
		///<summary>
		///公会 TOP 请求 &#64;ID=4026
		public const short LCGuildTopList = 4026;
		///</summary>
		///<summary>
		///服务器到客户端的 heartbeat &#64;ID=1002
		public const short LCHeartBeat = 1002;
		///</summary>
		///<summary>
		/// 请求当前信息 &#64;ID=22500
		public const short LCHeavenlyDaoInfoRes = 22500;
		///</summary>
		///<summary>
		/// 晋升结果 &#64;ID=22501
		public const short LCHeavenlyDaoPromoteRes = 22501;
		///</summary>
		///<summary>
		///初始化新手的步骤信息 &#64;ID=4027
		public const short LCInitNewGuideStepInfoRes = 4027;
		///</summary>
		///<summary>
		///领取邀请奖励 &#64;ID=22402
		public const short LCInviteTaskGetReward = 22402;
		///</summary>
		///<summary>
		///邀请任务列表 &#64;ID=22400
		public const short LCInviteTaskList = 22400;
		///</summary>
		///<summary>
		///邀请分享 &#64;ID=22401
		public const short LCInviteTaskShare = 22401;
		///</summary>
		///<summary>
		/// 踢玩家下线 &#64;ID=1003
		public const short LCKick = 1003;
		///</summary>
		///<summary>
		/// 登录世界 和协会 &#64;ID=4028
		public const short LCLoginGetAllChatInfo = 4028;
		///</summary>
		///<summary>
		/// 登录私聊 &#64;ID=4029
		public const short LCLoginGetAllPrivateChatInfo = 4029;
		///</summary>
		///<summary>
		///服务器登陆返回的时间 &#64;ID=4030
		public const short LCLoginUpdateServerTime = 4030;
		///</summary>
		///<summary>
		/// 退出游戏 &#64;ID=1001
		public const short LCLogout = 1001;
		///</summary>
		///<summary>
		///返回所有的邮件 &#64;ID=20400
		public const short LCMailListRes = 20400;
		///</summary>
		///<summary>
		///问卷奖励邮件返回 &#64;ID=4031
		public const short LCMailQuestionAwardRes = 4031;
		///</summary>
		///<summary>
		///响应请求任务数据 &#64;ID=21002
		public const short LCMissionGetData = 21002;
		///</summary>
		///<summary>
		///响应提交任务 （领取任务奖励） &#64;ID=21000
		public const short LCMissionSubmit = 21000;
		///</summary>
		///<summary>
		/// 响应请求购买月卡 &#64;ID=20801
		public const short LCMonthlyCardBuyCardRe = 20801;
		///</summary>
		///<summary>
		/// 响应请求月卡数据 &#64;ID=20800
		public const short LCMonthlyCardGetDataRe = 20800;
		///</summary>
		///<summary>
		/// 响应请求月卡2.0数据 &#64;ID=21401
		public const short LCMonthlyCardNewGetDataRe = 21401;
		///</summary>
		///<summary>
		/// 响应请求月卡2.0额外奖励 &#64;ID=21402
		public const short LCMonthlyCardNewGetExtraReward = 21402;
		///</summary>
		///<summary>
		/// 我的红包 &#64;ID=23001
		public const short LCMyRedEnvelopeReq = 23001;
		///</summary>
		///<summary>
		///同步新手的步骤信息 &#64;ID=4032
		public const short LCNewGuideStepInfoRes = 4032;
		///</summary>
		///<summary>
		///醒目提示 &#64;ID=20023
		public const short LCNotice = 20023;
		///</summary>
		///<summary>
		///服务器提醒客户端跨天 &#64;ID=20021
		public const short LCNotifyCrossDay = 20021;
		///</summary>
		///<summary>
		/// 服务器响应领取指定体力包 &#64;ID=22604
		public const short LCOnePowerRewardRes = 22604;
		///</summary>
		///<summary>
		///挂机面板回包 &#64;ID=22800
		public const short LCOpenHook = 22800;
		///</summary>
		///<summary>
		/// 响应打开体力界面 返回可购买次数 &#64;ID=22600
		public const short LCOpenPowerBuyingRes = 22600;
		///</summary>
		///<summary>
		/// 打开红包 &#64;ID=23002
		public const short LCOpenRedEnvelopeReq = 23002;
		///</summary>
		///<summary>
		/// 响应付款预请求 &#64;ID=20017
		public const short LCPaymentPreRequestRe = 20017;
		///</summary>
		///<summary>
		/// 非SDK正式充值情况下，充值逻辑功能返回消息 &#64;ID=20024
		public const short LCPaymentRequestTestRe = 20024;
		///</summary>
		///<summary>
		/// 玩家公会资源变化 &#64;ID=22024
		public const short LCPlayerGuildResourceChange = 22024;
		///</summary>
		///<summary>
		///请求其他玩家信息 &#64;ID=20019
		public const short LCPlayerOtherInfo = 20019;
		///</summary>
		///<summary>
		///请求玩家简略信息 &#64;ID=20026
		public const short LCPlayerSimpleInfo = 20026;
		///</summary>
		///<summary>
		/// 响应体力购买  买完后剩余次数 &#64;ID=22601
		public const short LCPowerBuyingRes = 22601;
		///</summary>
		///<summary>
		///======================活动开始========================================= &#64;ID=21102
		public const short LCPushActivityInfo = 21102;
		///</summary>
		///<summary>
		/// 排行榜首页 &#64;ID=23203
		public const short LCRankHome = 23203;
		///</summary>
		///<summary>
		/// 排行榜点赞 &#64;ID=23201
		public const short LCRankLike = 23201;
		///</summary>
		///<summary>
		/// 排行榜列表 &#64;ID=23200
		public const short LCRankList = 23200;
		///</summary>
		///<summary>
		///排行榜操作 &#64;ID=4033
		public const short LCRankListRes = 4033;
		///</summary>
		///<summary>
		///排行榜排行奖励操作 &#64;ID=4034
		public const short LCRankRewardRes = 4034;
		///</summary>
		///<summary>
		///断线重连成功结束标识 &#64;ID=4035
		public const short LCReConnectComplete = 4035;
		///</summary>
		///<summary>
		///重连成功后通知客户端重连成功 补充消息包用的 &#64;ID=4036
		public const short LCReNetReconnect = 4036;
		///</summary>
		///<summary>
		///读取邮件返回 &#64;ID=20401
		public const short LCReadMailRes = 20401;
		///</summary>
		///<summary>
		///玩家领取所有邮件 &#64;ID=20403
		public const short LCReceiveAllMailRes = 20403;
		///</summary>
		///<summary>
		/// 领取挂机奖励 (额外奖励也用这个) &#64;ID=22801
		public const short LCReceiveHook = 22801;
		///</summary>
		///<summary>
		///领取扫荡奖励 &#64;ID=4037
		public const short LCReceiveHookSweep = 4037;
		///</summary>
		///<summary>
		///领取奖励返回 &#64;ID=20402
		public const short LCReceiveMailRes = 20402;
		///</summary>
		///<summary>
		/// 领取排行进度奖励 &#64;ID=23202
		public const short LCReciveRankProgressGift = 23202;
		///</summary>
		///<summary>
		///同步推荐好友 &#64;ID=20205
		public const short LCRecommendNewFriendResult = 20205;
		///</summary>
		///<summary>
		/// 红包列表 &#64;ID=23000
		public const short LCRedEnvelopeReq = 23000;
		///</summary>
		///<summary>
		/// 返回使用礼包码结果 &#64;ID=21300
		public const short LCRedeemCodeRewardRst = 21300;
		///</summary>
		///<summary>
		///拒绝好友申请返回 &#64;ID=20208
		public const short LCRemoveFriendApplyResult = 20208;
		///</summary>
		///<summary>
		///替换头像框 &#64;ID=20501
		public const short LCReplaceHeadFrame = 20501;
		///</summary>
		///<summary>
		///替换头像数据 &#64;ID=20500
		public const short LCReplaceHeadIcon = 20500;
		///</summary>
		///<summary>
		///场景里面里面掉落 &#64;ID=4038
		public const short LCSceneDropItemListRes = 4038;
		///</summary>
		///<summary>
		///好友搜索 &#64;ID=20214
		public const short LCSearchFriendResult = 20214;
		///</summary>
		///<summary>
		/// 发送红包 &#64;ID=23003
		public const short LCSendRedEnvelopeReq = 23003;
		///</summary>
		///<summary>
		/// 在线 5 点消息通知 &#64;ID=4039
		public const short LCServerTimeDailyFiveRes = 4039;
		///</summary>
		///<summary>
		/// 返回领取七日签到奖励 &#64;ID=20601
		public const short LCSevenSignInGetAwardRe = 20601;
		///</summary>
		///<summary>
		/// 返回七日签到信息 &#64;ID=20600
		public const short LCSevenSignInGetDataRe = 20600;
		///</summary>
		///<summary>
		///登陆推送商城礼包数据 &#64;ID=23402
		public const short LCShopGiftList = 23402;
		///</summary>
		///<summary>
		///领取礼物展示恭喜获得 &#64;ID=20215
		public const short LCShowRecGift = 20215;
		///</summary>
		///<summary>
		/// 签到奖励信息确认 &#64;ID=4040
		public const short LCSignInGetRewardResponse = 4040;
		///</summary>
		///<summary>
		///签到信息返回 &#64;ID=4041
		public const short LCSignInInfoResponse = 4041;
		///</summary>
		///<summary>
		/// 月签到一键领取签到奖励信息 &#64;ID=4042
		public const short LCSignMonthGetRewardResponse = 4042;
		///</summary>
		///<summary>
		/// 七日签到领取奖励 &#64;ID=4043
		public const short LCSignSevenRewardResponse = 4043;
		///</summary>
		///<summary>
		///同步单个物品信息 &#64;ID=4044
		public const short LCSingleItem = 4044;
		///</summary>
		///<summary>
		/// 同意 增加好友返回 &#64;ID=4045
		public const short LCSyncAddFriendRes = 4045;
		///</summary>
		///<summary>
		///登录同步 &#64;ID=4046
		public const short LCSyncAllFriendInvitationRes = 4046;
		///</summary>
		///<summary>
		///同步所有好友信息 &#64;ID=20200
		public const short LCSyncAllFriendsRes = 20200;
		///</summary>
		///<summary>
		///背包物品同步 &#64;ID=20022
		public const short LCSyncBagItemListRst = 20022;
		///</summary>
		///<summary>
		///充值标记同步 &#64;ID=4047
		public const short LCSyncChargeRes = 4047;
		///</summary>
		///<summary>
		/// 同步消息 &#64;ID=20025
		public const short LCSyncChatInfo = 20025;
		///</summary>
		///<summary>
		///同步好友创建时间 &#64;ID=4048
		public const short LCSyncCreateFriendTime = 4048;
		///</summary>
		///<summary>
		/// 删除好友返回 &#64;ID=4049
		public const short LCSyncDelOneFriendRes = 4049;
		///</summary>
		///<summary>
		///邀请码状态 &#64;ID=4050
		public const short LCSyncEnterInvitationCodeRes = 4050;
		///</summary>
		///<summary>
		///社交分裂任务列表 &#64;ID=4051
		public const short LCSyncFriendGrowthQuestRewardRes = 4051;
		///</summary>
		///<summary>
		///同步社交分裂任务 &#64;ID=4052
		public const short LCSyncFriendGrowthReceiveRewardRes = 4052;
		///</summary>
		///<summary>
		///同步单条奖励领取 &#64;ID=4053
		public const short LCSyncFriendInvitationRes = 4053;
		///</summary>
		///<summary>
		///同步礼物信息 &#64;ID=4054
		public const short LCSyncGiftInfoRes = 4054;
		///</summary>
		///<summary>
		///同步头像框列表 &#64;ID=20504
		public const short LCSyncHeadFrameList = 20504;
		///</summary>
		///<summary>
		///同步头像列表 &#64;ID=20502
		public const short LCSyncHeadIconList = 20502;
		///</summary>
		///<summary>
		///新手引导信息同步 &#64;ID=21900
		public const short LCSyncNewGuideInfoRsp = 21900;
		///</summary>
		///<summary>
		/// 服务端响应可领取的体力包列表 &#64;ID=22602
		public const short LCSyncPowerRewardList = 22602;
		///</summary>
		///<summary>
		///同步生效的问卷列表 &#64;ID=4055
		public const short LCSyncQuestList = 4055;
		///</summary>
		///<summary>
		///同步收礼信息 &#64;ID=20203
		public const short LCSyncRecGiftInfoRes = 20203;
		///</summary>
		///<summary>
		///同步推荐好友 &#64;ID=4056
		public const short LCSyncRecommendFriendRes = 4056;
		///</summary>
		///<summary>
		///红点 &#64;ID=4057
		public const short LCSyncRedDotData = 4057;
		///</summary>
		///<summary>
		/// 拒绝好友返回 &#64;ID=4058
		public const short LCSyncRefuseFriendRes = 4058;
		///</summary>
		///<summary>
		///申请列表 增加好友 &#64;ID=4059
		public const short LCSyncRequestAddOneFriendRes = 4059;
		///</summary>
		///<summary>
		/// 登录推送已领取过奖励的问卷 &#64;ID=21701
		public const short LCSyncRewardQuestion = 21701;
		///</summary>
		///<summary>
		///同步已发出申请的好友 &#64;ID=4060
		public const short LCSyncSendApplyFriend = 4060;
		///</summary>
		///<summary>
		///同步送礼信息 &#64;ID=20201
		public const short LCSyncSendGiftInfoRes = 20201;
		///</summary>
		///<summary>
		///向客户端同步返回设置数据 &#64;ID=20506
		public const short LCSyncSettingRes = 20506;
		///</summary>
		///<summary>
		///分享成功 同步 &#64;ID=4061
		public const short LCSyncSharePosterRes = 4061;
		///</summary>
		///<summary>
		///同步单个头像框 &#64;ID=4062
		public const short LCSyncSingleHeadFrame = 4062;
		///</summary>
		///<summary>
		///同步单个头像 &#64;ID=4063
		public const short LCSyncSingleHeadIcon = 4063;
		///</summary>
		///<summary>
		///同步单个问卷 &#64;ID=4064
		public const short LCSyncSingleQuest = 4064;
		///</summary>
		///<summary>
		///通知系统提示的 &#64;ID=4065
		public const short LCSystemShowErrorMessageBox = 4065;
		///</summary>
		///<summary>
		///======================限时商城购买礼包========================================= &#64;ID=21600
		public const short LCTimeGiftBuyRes = 21600;
		///</summary>
		///<summary>
		///登陆推送商城礼包数据 &#64;ID=21601
		public const short LCTimeShopGiftList = 21601;
		///</summary>
		///<summary>
		/// 举报信息反馈 &#64;ID=22900
		public const short LCTipOffRes = 22900;
		///</summary>
		///<summary>
		/// 响应领取充值返利奖励 &#64;ID=20701
		public const short LCTopupRebateGetAwardRe = 20701;
		///</summary>
		///<summary>
		/// 响应请求充值返利数据 &#64;ID=20700
		public const short LCTopupRebateGetDataRe = 20700;
		///</summary>
		///<summary>
		///数据 &#64;ID=22300
		public const short LCTotalRechargeData = 22300;
		///</summary>
		///<summary>
		///首页 &#64;ID=22301
		public const short LCTotalRechargeGetReward = 22301;
		///</summary>
		///<summary>
		///解锁头像框 &#64;ID=20505
		public const short LCUnlockHeadFrame = 20505;
		///</summary>
		///<summary>
		///手动解锁头像，前提是已拥有。 &#64;ID=20503
		public const short LCUnlockHeadIcon = 20503;
		///</summary>
		///<summary>
		///更新当前的新手信息 &#64;ID=4066
		public const short LCUpCurNewGuideStepInfoRes = 4066;
		///</summary>
		///<summary>
		///添加备注 &#64;ID=20213
		public const short LCUpdateFriendRemarkResult = 20213;
		///</summary>
		///<summary>
		///服务器时间返回普通的通知 &#64;ID=20016
		public const short LCUpdateServerTime = 20016;
		///</summary>
		///<summary>
		///周卡数据 &#64;ID=23401
		public const short LCWeekCardDataRes = 23401;
		///</summary>
		///<summary>
		///增加经验返回 &#64;ID=20011
		public const short LC_AddExp_RES = 20011;
		///</summary>
		///<summary>
		///同步玩家公会 ID 数据 &#64;ID=22015
		public const short LC_Guild_Sync = 22015;
		///</summary>
		///<summary>
		///如需修改请联系中台同步修改编译网关 &#64;ID=1000
		public const short LC_LOGIN_RET = 1000;
		///</summary>
		///<summary>
		///米大师钻石充值压测占位 &#64;ID=4067
		public const short LC_MIDAS_DIAMOND_NTF = 4067;
		///</summary>
		///<summary>
		///米大师钻石充值、道具直购、IOS 订阅发货成功 [c#] &#64;ID=4068
		public const short LC_MIDAS_DILIVERY_RepeatPurchase = 4068;
		///</summary>
		///<summary>
		///米大师钻石充值、道具直购、IOS 订阅发货成功 [c#] &#64;ID=4069
		public const short LC_MIDAS_DILIVERY_SUCCESS = 4069;
		///</summary>
		///<summary>
		///米大师道具直购压测占位 &#64;ID=4070
		public const short LC_MIDAS_ITEM_NTF = 4070;
		///</summary>
		///<summary>
		///通知客户端最后一个登录消息包 &#64;ID=20001
		public const short LC_PlayerData_Complate = 20001;
		///</summary>
		///<summary>
		///Logic 同步玩家数据 &#64;ID=20000
		public const short LC_PlayerData_Sync = 20000;
		///</summary>
		///<summary>
		///Logic 同步玩家基础资源信息 &#64;ID=20009
		public const short LC_PlayerResource_Sync = 20009;
		///</summary>
		///<summary>
		///爬塔同步整包 &#64;ID=22101
		public const short LC_SyncTower = 22101;
		///</summary>
		///<summary>
		///爬塔首页 &#64;ID=22100
		public const short LC_TowerMain = 22100;
		///</summary>
		///<summary>
		/// 操作黑名单 &#64;ID=4071
		public const short LCblacklistOperationRes = 4071;
		///</summary>
		#endregion
		}
}
