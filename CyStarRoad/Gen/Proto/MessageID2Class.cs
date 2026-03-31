/**************************************************
 **这个文件是跟随proto协议一起自动生成的，不可手动修改！
 **************************************************/
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace Game.Core
{
	///<summary>
	/// 通过网络消息的消息ID，获取对应的消息实体对象。
	///</summary>
	public static class MessageID2Class
	{
		///<summary>
		/// ID到返回类型的映射集合，可以通过这个集合查找是否存在某个MessageID
		///</summary>
		public static Dictionary<short, Func<IExtensible>> messageIDMap = new Dictionary<short, Func<IExtensible>>();
		public static Dictionary<short, Func<IExtensible>> reqMessageIDMap = new Dictionary<short, Func<IExtensible>>();

		///<summary>
		/// 静态构造函数，用于初始化集合内容
		///</summary>
		static MessageID2Class()
		{
			#region ==================== CLProtocol 消息ID ====================
			reqMessageIDMap.Add(MessageID.CLGetActivityReward, () => { return new CLGetActivityReward(); });
			reqMessageIDMap.Add(MessageID.CLGetSevenDayActivityData, () => { return new CLGetSevenDayActivityData(); });
			reqMessageIDMap.Add(MessageID.CLArenaGetData, () => { return new CLArenaGetData(); });
			reqMessageIDMap.Add(MessageID.CLArenaReqChallenge, () => { return new CLArenaReqChallenge(); });
			reqMessageIDMap.Add(MessageID.CLFinishCommonExpBoxData, () => { return new CLFinishCommonExpBoxData(); });
			reqMessageIDMap.Add(MessageID.CLFirstChargeGetReward, () => { return new CLFirstChargeGetReward(); });
			reqMessageIDMap.Add(MessageID.CLBuyFirstChargeGift, () => { return new CLBuyFirstChargeGift(); });
			reqMessageIDMap.Add(MessageID.CLSyncAllFriendsReq, () => { return new CLSyncAllFriendsReq(); });
			reqMessageIDMap.Add(MessageID.CLSendSingleGiftReq, () => { return new CLSendSingleGiftReq(); });
			reqMessageIDMap.Add(MessageID.CLSendAllGiftReq, () => { return new CLSendAllGiftReq(); });
			reqMessageIDMap.Add(MessageID.CLReciveSingleGiftReq, () => { return new CLReciveSingleGiftReq(); });
			reqMessageIDMap.Add(MessageID.CLReciveAllGiftReq, () => { return new CLReciveAllGiftReq(); });
			reqMessageIDMap.Add(MessageID.CLRecommendNewFriendReq, () => { return new CLRecommendNewFriendReq(); });
			reqMessageIDMap.Add(MessageID.CLAddFriendApplyReq, () => { return new CLAddFriendApplyReq(); });
			reqMessageIDMap.Add(MessageID.CLApproveFriendApplyReq, () => { return new CLApproveFriendApplyReq(); });
			reqMessageIDMap.Add(MessageID.CLRemoveFriendApplyReq, () => { return new CLRemoveFriendApplyReq(); });
			reqMessageIDMap.Add(MessageID.CLGetFriendApplyListReq, () => { return new CLGetFriendApplyListReq(); });
			reqMessageIDMap.Add(MessageID.CLAddFriendPlayerReq, () => { return new CLAddFriendPlayerReq(); });
			reqMessageIDMap.Add(MessageID.CLDelFriendPlayerReq, () => { return new CLDelFriendPlayerReq(); });
			reqMessageIDMap.Add(MessageID.CLGetFriendPlayerListReq, () => { return new CLGetFriendPlayerListReq(); });
			reqMessageIDMap.Add(MessageID.CLUpdateFriendRemarkReq, () => { return new CLUpdateFriendRemarkReq(); });
			reqMessageIDMap.Add(MessageID.CLSearchFriendByParamReq, () => { return new CLSearchFriendByParamReq(); });
			reqMessageIDMap.Add(MessageID.CLGetFuncPrevReward, () => { return new CLGetFuncPrevReward(); });
			reqMessageIDMap.Add(MessageID.CLGachaBonusGetData, () => { return new CLGachaBonusGetData(); });
			reqMessageIDMap.Add(MessageID.CLGachaBonusGetAward, () => { return new CLGachaBonusGetAward(); });
			reqMessageIDMap.Add(MessageID.CL_LOGIN_REQ, () => { return new CL_LOGIN_REQ(); });
			reqMessageIDMap.Add(MessageID.CLLogout, () => { return new CLLogout(); });
			reqMessageIDMap.Add(MessageID.CLHeartBeat, () => { return new CLHeartBeat(); });
			reqMessageIDMap.Add(MessageID.CLGradedFundGetData, () => { return new CLGradedFundGetData(); });
			reqMessageIDMap.Add(MessageID.CLGradedFundBuyFund, () => { return new CLGradedFundBuyFund(); });
			reqMessageIDMap.Add(MessageID.CLGradedFundGetComWeal, () => { return new CLGradedFundGetComWeal(); });
			reqMessageIDMap.Add(MessageID.CLGradedFundGetSuperWeal, () => { return new CLGradedFundGetSuperWeal(); });
			reqMessageIDMap.Add(MessageID.CLGuildCreate, () => { return new CLGuildCreate(); });
			reqMessageIDMap.Add(MessageID.CLGuildHall, () => { return new CLGuildHall(); });
			reqMessageIDMap.Add(MessageID.CLGuildFastJoin, () => { return new CLGuildFastJoin(); });
			reqMessageIDMap.Add(MessageID.CLGuildApply, () => { return new CLGuildApply(); });
			reqMessageIDMap.Add(MessageID.CLGuildEdit, () => { return new CLGuildEdit(); });
			reqMessageIDMap.Add(MessageID.CLGuildApplyMgrList, () => { return new CLGuildApplyMgrList(); });
			reqMessageIDMap.Add(MessageID.CLGuildMemberMgrList, () => { return new CLGuildMemberMgrList(); });
			reqMessageIDMap.Add(MessageID.CLGuildApplyMgr, () => { return new CLGuildApplyMgr(); });
			reqMessageIDMap.Add(MessageID.CLGuildMemberMgr, () => { return new CLGuildMemberMgr(); });
			reqMessageIDMap.Add(MessageID.CLGuildQuit, () => { return new CLGuildQuit(); });
			reqMessageIDMap.Add(MessageID.CLGuildDismiss, () => { return new CLGuildDismiss(); });
			reqMessageIDMap.Add(MessageID.CLGuildDonate, () => { return new CLGuildDonate(); });
			reqMessageIDMap.Add(MessageID.CLGuildShop, () => { return new CLGuildShop(); });
			reqMessageIDMap.Add(MessageID.CLGuildShopBuy, () => { return new CLGuildShopBuy(); });
			reqMessageIDMap.Add(MessageID.CLGuildMergeList, () => { return new CLGuildMergeList(); });
			reqMessageIDMap.Add(MessageID.CLGuildMergeApply, () => { return new CLGuildMergeApply(); });
			reqMessageIDMap.Add(MessageID.CLGuildMerge, () => { return new CLGuildMerge(); });
			reqMessageIDMap.Add(MessageID.CLGuildBargainingInfo, () => { return new CLGuildBargainingInfo(); });
			reqMessageIDMap.Add(MessageID.CLGuildBargaining, () => { return new CLGuildBargaining(); });
			reqMessageIDMap.Add(MessageID.CLGuildBargainingBuy, () => { return new CLGuildBargainingBuy(); });
			reqMessageIDMap.Add(MessageID.CLGetGuildActiveInfo, () => { return new CLGetGuildActiveInfo(); });
			reqMessageIDMap.Add(MessageID.CLGuildActiveReceive, () => { return new CLGuildActiveReceive(); });
			reqMessageIDMap.Add(MessageID.CLGetGuildLogs, () => { return new CLGetGuildLogs(); });
			reqMessageIDMap.Add(MessageID.CLGuildInvite, () => { return new CLGuildInvite(); });
			reqMessageIDMap.Add(MessageID.CLGuildInviteList, () => { return new CLGuildInviteList(); });
			reqMessageIDMap.Add(MessageID.CLGuildInviteReply, () => { return new CLGuildInviteReply(); });
			reqMessageIDMap.Add(MessageID.CLGuildRankGet, () => { return new CLGuildRankGet(); });
			reqMessageIDMap.Add(MessageID.CLGuildMemberRankGet, () => { return new CLGuildMemberRankGet(); });
			reqMessageIDMap.Add(MessageID.CLGuildMemberRankHome, () => { return new CLGuildMemberRankHome(); });
			reqMessageIDMap.Add(MessageID.CLGetGuildDetail, () => { return new CLGetGuildDetail(); });
			reqMessageIDMap.Add(MessageID.CLGuildItemHelpList, () => { return new CLGuildItemHelpList(); });
			reqMessageIDMap.Add(MessageID.CLGuildItemHelp, () => { return new CLGuildItemHelp(); });
			reqMessageIDMap.Add(MessageID.CLGuildMemberHelpList, () => { return new CLGuildMemberHelpList(); });
			reqMessageIDMap.Add(MessageID.CLGuildMemberHelp, () => { return new CLGuildMemberHelp(); });
			reqMessageIDMap.Add(MessageID.CLGuildSearch, () => { return new CLGuildSearch(); });
			reqMessageIDMap.Add(MessageID.CLGuildMail, () => { return new CLGuildMail(); });
			reqMessageIDMap.Add(MessageID.CLHeavenlyDaoInfoReq, () => { return new CLHeavenlyDaoInfoReq(); });
			reqMessageIDMap.Add(MessageID.CLHeavenlyDaoPromoteReq, () => { return new CLHeavenlyDaoPromoteReq(); });
			reqMessageIDMap.Add(MessageID.CLOpenHookReq, () => { return new CLOpenHookReq(); });
			reqMessageIDMap.Add(MessageID.CLGetHookRewardReq, () => { return new CLGetHookRewardReq(); });
			reqMessageIDMap.Add(MessageID.CLGetHookExtraRewardReq, () => { return new CLGetHookExtraRewardReq(); });
			reqMessageIDMap.Add(MessageID.CLInviteTaskList, () => { return new CLInviteTaskList(); });
			reqMessageIDMap.Add(MessageID.CLInviteTaskShare, () => { return new CLInviteTaskShare(); });
			reqMessageIDMap.Add(MessageID.CLInviteTaskGetReward, () => { return new CLInviteTaskGetReward(); });
			reqMessageIDMap.Add(MessageID.CLUseItemReq, () => { return new CLUseItemReq(); });
			reqMessageIDMap.Add(MessageID.CLDivideItemReq, () => { return new CLDivideItemReq(); });
			reqMessageIDMap.Add(MessageID.CLMailAllListReq, () => { return new CLMailAllListReq(); });
			reqMessageIDMap.Add(MessageID.CLReadMailReq, () => { return new CLReadMailReq(); });
			reqMessageIDMap.Add(MessageID.CLReceiveMailReq, () => { return new CLReceiveMailReq(); });
			reqMessageIDMap.Add(MessageID.CLReceiveAllMailReq, () => { return new CLReceiveAllMailReq(); });
			reqMessageIDMap.Add(MessageID.CLDelMailReq, () => { return new CLDelMailReq(); });
			reqMessageIDMap.Add(MessageID.CLDelAllReadMailReq, () => { return new CLDelAllReadMailReq(); });
			reqMessageIDMap.Add(MessageID.CLMissionSubmit, () => { return new CLMissionSubmit(); });
			reqMessageIDMap.Add(MessageID.CLMissionSubmitById, () => { return new CLMissionSubmitById(); });
			reqMessageIDMap.Add(MessageID.CLOpenPowerBuyingReq, () => { return new CLOpenPowerBuyingReq(); });
			reqMessageIDMap.Add(MessageID.CLPowerBuyingReq, () => { return new CLPowerBuyingReq(); });
			reqMessageIDMap.Add(MessageID.CLPowerRewardReq, () => { return new CLPowerRewardReq(); });
			reqMessageIDMap.Add(MessageID.CLAllPowerRewardReq, () => { return new CLAllPowerRewardReq(); });
			reqMessageIDMap.Add(MessageID.CLOnePowerRewardReq, () => { return new CLOnePowerRewardReq(); });
			reqMessageIDMap.Add(MessageID.CLMonthlyCardGetData, () => { return new CLMonthlyCardGetData(); });
			reqMessageIDMap.Add(MessageID.CLMonthlyCardBuyCard, () => { return new CLMonthlyCardBuyCard(); });
			reqMessageIDMap.Add(MessageID.CLMonthlyCardNewGetData, () => { return new CLMonthlyCardNewGetData(); });
			reqMessageIDMap.Add(MessageID.CLMonthlyCardNewGetExtraReward, () => { return new CLMonthlyCardNewGetExtraReward(); });
			reqMessageIDMap.Add(MessageID.CLGuideStepFinishReq, () => { return new CLGuideStepFinishReq(); });
			reqMessageIDMap.Add(MessageID.CLClientTriggerGuideReq, () => { return new CLClientTriggerGuideReq(); });
			reqMessageIDMap.Add(MessageID.CL_PlayerData_REQ, () => { return new CL_PlayerData_REQ(); });
			reqMessageIDMap.Add(MessageID.CLChangeSignReq, () => { return new CLChangeSignReq(); });
			reqMessageIDMap.Add(MessageID.CLChangeGenderReq, () => { return new CLChangeGenderReq(); });
			reqMessageIDMap.Add(MessageID.CLGmReq, () => { return new CLGmReq(); });
			reqMessageIDMap.Add(MessageID.CLChangeNameReq, () => { return new CLChangeNameReq(); });
			reqMessageIDMap.Add(MessageID.CLUpdateServerTime, () => { return new CLUpdateServerTime(); });
			reqMessageIDMap.Add(MessageID.CLPaymentPreRequestReq, () => { return new CLPaymentPreRequestReq(); });
			reqMessageIDMap.Add(MessageID.CLDeleteAccount, () => { return new CLDeleteAccount(); });
			reqMessageIDMap.Add(MessageID.CLPlayerOtherInfo, () => { return new CLPlayerOtherInfo(); });
			reqMessageIDMap.Add(MessageID.CLPlayerSimpleInfo, () => { return new CLPlayerSimpleInfo(); });
			reqMessageIDMap.Add(MessageID.CLReplaceHeadIconReq, () => { return new CLReplaceHeadIconReq(); });
			reqMessageIDMap.Add(MessageID.CLReplaceHeadFrame, () => { return new CLReplaceHeadFrame(); });
			reqMessageIDMap.Add(MessageID.CLHeadIconReq, () => { return new CLHeadIconReq(); });
			reqMessageIDMap.Add(MessageID.CLUnlockHeadIcon, () => { return new CLUnlockHeadIcon(); });
			reqMessageIDMap.Add(MessageID.CLHeadFrame, () => { return new CLHeadFrame(); });
			reqMessageIDMap.Add(MessageID.CLUnlockHeadFrame, () => { return new CLUnlockHeadFrame(); });
			reqMessageIDMap.Add(MessageID.CLSyncSettingReq, () => { return new CLSyncSettingReq(); });
			reqMessageIDMap.Add(MessageID.CLGetQuestionReward, () => { return new CLGetQuestionReward(); });
			reqMessageIDMap.Add(MessageID.CLSendRaceLampReq, () => { return new CLSendRaceLampReq(); });
			reqMessageIDMap.Add(MessageID.CLRankList, () => { return new CLRankList(); });
			reqMessageIDMap.Add(MessageID.CLRankLike, () => { return new CLRankLike(); });
			reqMessageIDMap.Add(MessageID.CLReciveRankProgressGift, () => { return new CLReciveRankProgressGift(); });
			reqMessageIDMap.Add(MessageID.CLRankHome, () => { return new CLRankHome(); });
			reqMessageIDMap.Add(MessageID.CLRedeemCodeRewardReq, () => { return new CLRedeemCodeRewardReq(); });
			reqMessageIDMap.Add(MessageID.CLRedEnvelopeReq, () => { return new CLRedEnvelopeReq(); });
			reqMessageIDMap.Add(MessageID.CLMyRedEnvelopeReq, () => { return new CLMyRedEnvelopeReq(); });
			reqMessageIDMap.Add(MessageID.CLOpenRedEnvelopeReq, () => { return new CLOpenRedEnvelopeReq(); });
			reqMessageIDMap.Add(MessageID.CLSendRedEnvelopeReq, () => { return new CLSendRedEnvelopeReq(); });
			reqMessageIDMap.Add(MessageID.CLSevenSignInGetData, () => { return new CLSevenSignInGetData(); });
			reqMessageIDMap.Add(MessageID.CLSevenSignInGetAward, () => { return new CLSevenSignInGetAward(); });
			reqMessageIDMap.Add(MessageID.CLDailySignInGetData, () => { return new CLDailySignInGetData(); });
			reqMessageIDMap.Add(MessageID.CLDailySignInGetAward, () => { return new CLDailySignInGetAward(); });
			reqMessageIDMap.Add(MessageID.CLDailySignInGetAccruedAward, () => { return new CLDailySignInGetAccruedAward(); });
			reqMessageIDMap.Add(MessageID.CLGachaWheelReward, () => { return new CLGachaWheelReward(); });
			reqMessageIDMap.Add(MessageID.CLGiftBuy, () => { return new CLGiftBuy(); });
			reqMessageIDMap.Add(MessageID.CLWeekCardReq, () => { return new CLWeekCardReq(); });
			reqMessageIDMap.Add(MessageID.CLTimeGiftBuy, () => { return new CLTimeGiftBuy(); });
			reqMessageIDMap.Add(MessageID.CLTipOffReq, () => { return new CLTipOffReq(); });
			reqMessageIDMap.Add(MessageID.CLTopupRebateGetData, () => { return new CLTopupRebateGetData(); });
			reqMessageIDMap.Add(MessageID.CLTopupRebateGetAward, () => { return new CLTopupRebateGetAward(); });
			reqMessageIDMap.Add(MessageID.CLTotalRechargeGetReward, () => { return new CLTotalRechargeGetReward(); });
			reqMessageIDMap.Add(MessageID.CL_TowerMain, () => { return new CL_TowerMain(); });
			reqMessageIDMap.Add(MessageID.CL_TowerStart, () => { return new CL_TowerStart(); });
			#endregion
			
			#region ==================== LCProtocol 消息ID ====================
			messageIDMap.Add(MessageID.LCGetActivityReward, () => { return new LCGetActivityReward(); });
			messageIDMap.Add(MessageID.LCGetSevenDayActivityData, () => { return new LCGetSevenDayActivityData(); });
			messageIDMap.Add(MessageID.LCPushActivityInfo, () => { return new LCPushActivityInfo(); });
			messageIDMap.Add(MessageID.LCArenaGetData, () => { return new LCArenaGetData(); });
			messageIDMap.Add(MessageID.LCArenaChallengeResult, () => { return new LCArenaChallengeResult(); });
			messageIDMap.Add(MessageID.LCFinishCommonExpBoxData, () => { return new LCFinishCommonExpBoxData(); });
			messageIDMap.Add(MessageID.LCCommonExpBoxData, () => { return new LCCommonExpBoxData(); });
			messageIDMap.Add(MessageID.LCGetFristChargeRewardRe, () => { return new LCGetFristChargeRewardRe(); });
			messageIDMap.Add(MessageID.LCBuyFirstChargeGiftRet, () => { return new LCBuyFirstChargeGiftRet(); });
			messageIDMap.Add(MessageID.LCFirstChargeGetDataRe, () => { return new LCFirstChargeGetDataRe(); });
			messageIDMap.Add(MessageID.LCSyncAllFriendsRes, () => { return new LCSyncAllFriendsRes(); });
			messageIDMap.Add(MessageID.LCSyncSendGiftInfoRes, () => { return new LCSyncSendGiftInfoRes(); });
			messageIDMap.Add(MessageID.LCSyncRecGiftInfoRes, () => { return new LCSyncRecGiftInfoRes(); });
			messageIDMap.Add(MessageID.LCRecommendNewFriendResult, () => { return new LCRecommendNewFriendResult(); });
			messageIDMap.Add(MessageID.LCAddFriendApplyResult, () => { return new LCAddFriendApplyResult(); });
			messageIDMap.Add(MessageID.LCApproveFriendApplyResult, () => { return new LCApproveFriendApplyResult(); });
			messageIDMap.Add(MessageID.LCRemoveFriendApplyResult, () => { return new LCRemoveFriendApplyResult(); });
			messageIDMap.Add(MessageID.LCGetFriendApplyListResult, () => { return new LCGetFriendApplyListResult(); });
			messageIDMap.Add(MessageID.LCAddFriendResult, () => { return new LCAddFriendResult(); });
			messageIDMap.Add(MessageID.LCDelFriendResult, () => { return new LCDelFriendResult(); });
			messageIDMap.Add(MessageID.LCGetFriendPlayerListInfoResult, () => { return new LCGetFriendPlayerListInfoResult(); });
			messageIDMap.Add(MessageID.LCUpdateFriendRemarkResult, () => { return new LCUpdateFriendRemarkResult(); });
			messageIDMap.Add(MessageID.LCSearchFriendResult, () => { return new LCSearchFriendResult(); });
			messageIDMap.Add(MessageID.LCShowRecGift, () => { return new LCShowRecGift(); });
			messageIDMap.Add(MessageID.LCFriendPointChange, () => { return new LCFriendPointChange(); });
			messageIDMap.Add(MessageID.LCFuncPrevReward, () => { return new LCFuncPrevReward(); });
			messageIDMap.Add(MessageID.LCFunctionOpenPushAll, () => { return new LCFunctionOpenPushAll(); });
			messageIDMap.Add(MessageID.LCFuncPrevPushAll, () => { return new LCFuncPrevPushAll(); });
			messageIDMap.Add(MessageID.LCFunctionOpenSync, () => { return new LCFunctionOpenSync(); });
			messageIDMap.Add(MessageID.LCGachaBonusGetDataRe, () => { return new LCGachaBonusGetDataRe(); });
			messageIDMap.Add(MessageID.LCGachaBonusGetAwardRe, () => { return new LCGachaBonusGetAwardRe(); });
			messageIDMap.Add(MessageID.LC_LOGIN_RET, () => { return new LC_LOGIN_RET(); });
			messageIDMap.Add(MessageID.LCLogout, () => { return new LCLogout(); });
			messageIDMap.Add(MessageID.LCHeartBeat, () => { return new LCHeartBeat(); });
			messageIDMap.Add(MessageID.LCKick, () => { return new LCKick(); });
			messageIDMap.Add(MessageID.LCGradedFundGetDataRe, () => { return new LCGradedFundGetDataRe(); });
			messageIDMap.Add(MessageID.LCGradedFundBuyFundRe, () => { return new LCGradedFundBuyFundRe(); });
			messageIDMap.Add(MessageID.LCGradedFundGetComWealRe, () => { return new LCGradedFundGetComWealRe(); });
			messageIDMap.Add(MessageID.LCGradedFundGetSuperWealRe, () => { return new LCGradedFundGetSuperWealRe(); });
			messageIDMap.Add(MessageID.LCCommonAwardDisplay, () => { return new LCCommonAwardDisplay(); });
			messageIDMap.Add(MessageID.LCGuildCreate, () => { return new LCGuildCreate(); });
			messageIDMap.Add(MessageID.LCGuildHall, () => { return new LCGuildHall(); });
			messageIDMap.Add(MessageID.LCGuildFastJoin, () => { return new LCGuildFastJoin(); });
			messageIDMap.Add(MessageID.LCGuildApply, () => { return new LCGuildApply(); });
			messageIDMap.Add(MessageID.LCGuildEdit, () => { return new LCGuildEdit(); });
			messageIDMap.Add(MessageID.LCGuildApplyMgrList, () => { return new LCGuildApplyMgrList(); });
			messageIDMap.Add(MessageID.LCGuildMemberMgrList, () => { return new LCGuildMemberMgrList(); });
			messageIDMap.Add(MessageID.LCGuildApplyMgr, () => { return new LCGuildApplyMgr(); });
			messageIDMap.Add(MessageID.LCGuildMemberMgr, () => { return new LCGuildMemberMgr(); });
			messageIDMap.Add(MessageID.LCGuildQuit, () => { return new LCGuildQuit(); });
			messageIDMap.Add(MessageID.LCGuildDismiss, () => { return new LCGuildDismiss(); });
			messageIDMap.Add(MessageID.LCGuildDonate, () => { return new LCGuildDonate(); });
			messageIDMap.Add(MessageID.LCGuildShop, () => { return new LCGuildShop(); });
			messageIDMap.Add(MessageID.LCGuildShopBuy, () => { return new LCGuildShopBuy(); });
			messageIDMap.Add(MessageID.LCGuildRecommendList, () => { return new LCGuildRecommendList(); });
			messageIDMap.Add(MessageID.LC_Guild_Sync, () => { return new LC_Guild_Sync(); });
			messageIDMap.Add(MessageID.LCGuildMergeList, () => { return new LCGuildMergeList(); });
			messageIDMap.Add(MessageID.LCGuildMergeApply, () => { return new LCGuildMergeApply(); });
			messageIDMap.Add(MessageID.LCGuildMerge, () => { return new LCGuildMerge(); });
			messageIDMap.Add(MessageID.LCGuildBargainingInfo, () => { return new LCGuildBargainingInfo(); });
			messageIDMap.Add(MessageID.LCGuildBargaining, () => { return new LCGuildBargaining(); });
			messageIDMap.Add(MessageID.LCGuildBargainingBuy, () => { return new LCGuildBargainingBuy(); });
			messageIDMap.Add(MessageID.LCGetGuildActiveInfo, () => { return new LCGetGuildActiveInfo(); });
			messageIDMap.Add(MessageID.LCGuildActiveReceive, () => { return new LCGuildActiveReceive(); });
			messageIDMap.Add(MessageID.LCPlayerGuildResourceChange, () => { return new LCPlayerGuildResourceChange(); });
			messageIDMap.Add(MessageID.LCGetGuildLogs, () => { return new LCGetGuildLogs(); });
			messageIDMap.Add(MessageID.LCGuildInvite, () => { return new LCGuildInvite(); });
			messageIDMap.Add(MessageID.LCGuildInviteList, () => { return new LCGuildInviteList(); });
			messageIDMap.Add(MessageID.LCGuildInviteReply, () => { return new LCGuildInviteReply(); });
			messageIDMap.Add(MessageID.LCGuildInviteReceive, () => { return new LCGuildInviteReceive(); });
			messageIDMap.Add(MessageID.LCGuildRankGet, () => { return new LCGuildRankGet(); });
			messageIDMap.Add(MessageID.LCGuildMemberRankGet, () => { return new LCGuildMemberRankGet(); });
			messageIDMap.Add(MessageID.LCGuildMemberRankHome, () => { return new LCGuildMemberRankHome(); });
			messageIDMap.Add(MessageID.LCGetGuildDetail, () => { return new LCGetGuildDetail(); });
			messageIDMap.Add(MessageID.LCGuildItemHelpList, () => { return new LCGuildItemHelpList(); });
			messageIDMap.Add(MessageID.LCGuildItemHelp, () => { return new LCGuildItemHelp(); });
			messageIDMap.Add(MessageID.LCGuildMemberHelpList, () => { return new LCGuildMemberHelpList(); });
			messageIDMap.Add(MessageID.LCGuildMemberHelp, () => { return new LCGuildMemberHelp(); });
			messageIDMap.Add(MessageID.LCGuildSearch, () => { return new LCGuildSearch(); });
			messageIDMap.Add(MessageID.LCGuildMail, () => { return new LCGuildMail(); });
			messageIDMap.Add(MessageID.LCHeavenlyDaoInfoRes, () => { return new LCHeavenlyDaoInfoRes(); });
			messageIDMap.Add(MessageID.LCHeavenlyDaoPromoteRes, () => { return new LCHeavenlyDaoPromoteRes(); });
			messageIDMap.Add(MessageID.LCOpenHook, () => { return new LCOpenHook(); });
			messageIDMap.Add(MessageID.LCReceiveHook, () => { return new LCReceiveHook(); });
			messageIDMap.Add(MessageID.LCInviteTaskList, () => { return new LCInviteTaskList(); });
			messageIDMap.Add(MessageID.LCInviteTaskShare, () => { return new LCInviteTaskShare(); });
			messageIDMap.Add(MessageID.LCInviteTaskGetReward, () => { return new LCInviteTaskGetReward(); });
			messageIDMap.Add(MessageID.LCDropItemListRes, () => { return new LCDropItemListRes(); });
			messageIDMap.Add(MessageID.LCDivideItemRes, () => { return new LCDivideItemRes(); });
			messageIDMap.Add(MessageID.LCMailListRes, () => { return new LCMailListRes(); });
			messageIDMap.Add(MessageID.LCReadMailRes, () => { return new LCReadMailRes(); });
			messageIDMap.Add(MessageID.LCReceiveMailRes, () => { return new LCReceiveMailRes(); });
			messageIDMap.Add(MessageID.LCReceiveAllMailRes, () => { return new LCReceiveAllMailRes(); });
			messageIDMap.Add(MessageID.LCDelMailRes, () => { return new LCDelMailRes(); });
			messageIDMap.Add(MessageID.LCDelAllReadMailRes, () => { return new LCDelAllReadMailRes(); });
			messageIDMap.Add(MessageID.LCMissionSubmit, () => { return new LCMissionSubmit(); });
			messageIDMap.Add(MessageID.LCMissionGetData, () => { return new LCMissionGetData(); });
			messageIDMap.Add(MessageID.LCOpenPowerBuyingRes, () => { return new LCOpenPowerBuyingRes(); });
			messageIDMap.Add(MessageID.LCPowerBuyingRes, () => { return new LCPowerBuyingRes(); });
			messageIDMap.Add(MessageID.LCSyncPowerRewardList, () => { return new LCSyncPowerRewardList(); });
			messageIDMap.Add(MessageID.LCAllPowerRewardRes, () => { return new LCAllPowerRewardRes(); });
			messageIDMap.Add(MessageID.LCOnePowerRewardRes, () => { return new LCOnePowerRewardRes(); });
			messageIDMap.Add(MessageID.LCMonthlyCardGetDataRe, () => { return new LCMonthlyCardGetDataRe(); });
			messageIDMap.Add(MessageID.LCMonthlyCardBuyCardRe, () => { return new LCMonthlyCardBuyCardRe(); });
			messageIDMap.Add(MessageID.LCMonthlyCardNewGetDataRe, () => { return new LCMonthlyCardNewGetDataRe(); });
			messageIDMap.Add(MessageID.LCMonthlyCardNewGetExtraReward, () => { return new LCMonthlyCardNewGetExtraReward(); });
			messageIDMap.Add(MessageID.LCSyncNewGuideInfoRsp, () => { return new LCSyncNewGuideInfoRsp(); });
			messageIDMap.Add(MessageID.LC_PlayerData_Sync, () => { return new LC_PlayerData_Sync(); });
			messageIDMap.Add(MessageID.LC_PlayerData_Complate, () => { return new LC_PlayerData_Complate(); });
			messageIDMap.Add(MessageID.LC_PlayerResource_Sync, () => { return new LC_PlayerResource_Sync(); });
			messageIDMap.Add(MessageID.LCAttributeLevelUp, () => { return new LCAttributeLevelUp(); });
			messageIDMap.Add(MessageID.LC_AddExp_RES, () => { return new LC_AddExp_RES(); });
			messageIDMap.Add(MessageID.LCChangeSignRst, () => { return new LCChangeSignRst(); });
			messageIDMap.Add(MessageID.LCChangeGenderRst, () => { return new LCChangeGenderRst(); });
			messageIDMap.Add(MessageID.LCChangeNameRes, () => { return new LCChangeNameRes(); });
			messageIDMap.Add(MessageID.LCUpdateServerTime, () => { return new LCUpdateServerTime(); });
			messageIDMap.Add(MessageID.LCPaymentPreRequestRe, () => { return new LCPaymentPreRequestRe(); });
			messageIDMap.Add(MessageID.LCDeleteAccount, () => { return new LCDeleteAccount(); });
			messageIDMap.Add(MessageID.LCPlayerOtherInfo, () => { return new LCPlayerOtherInfo(); });
			messageIDMap.Add(MessageID.LCNotifyCrossDay, () => { return new LCNotifyCrossDay(); });
			messageIDMap.Add(MessageID.LCSyncBagItemListRst, () => { return new LCSyncBagItemListRst(); });
			messageIDMap.Add(MessageID.LCNotice, () => { return new LCNotice(); });
			messageIDMap.Add(MessageID.LCPaymentRequestTestRe, () => { return new LCPaymentRequestTestRe(); });
			messageIDMap.Add(MessageID.LCSyncChatInfo, () => { return new LCSyncChatInfo(); });
			messageIDMap.Add(MessageID.LCPlayerSimpleInfo, () => { return new LCPlayerSimpleInfo(); });
			messageIDMap.Add(MessageID.LCReplaceHeadIcon, () => { return new LCReplaceHeadIcon(); });
			messageIDMap.Add(MessageID.LCReplaceHeadFrame, () => { return new LCReplaceHeadFrame(); });
			messageIDMap.Add(MessageID.LCSyncHeadIconList, () => { return new LCSyncHeadIconList(); });
			messageIDMap.Add(MessageID.LCUnlockHeadIcon, () => { return new LCUnlockHeadIcon(); });
			messageIDMap.Add(MessageID.LCSyncHeadFrameList, () => { return new LCSyncHeadFrameList(); });
			messageIDMap.Add(MessageID.LCUnlockHeadFrame, () => { return new LCUnlockHeadFrame(); });
			messageIDMap.Add(MessageID.LCSyncSettingRes, () => { return new LCSyncSettingRes(); });
			messageIDMap.Add(MessageID.LCGetQuestionReward, () => { return new LCGetQuestionReward(); });
			messageIDMap.Add(MessageID.LCSyncRewardQuestion, () => { return new LCSyncRewardQuestion(); });
			messageIDMap.Add(MessageID.LCBroadcastSystemChatInfo, () => { return new LCBroadcastSystemChatInfo(); });
			messageIDMap.Add(MessageID.LCBroadcastRaceLamp, () => { return new LCBroadcastRaceLamp(); });
			messageIDMap.Add(MessageID.LCRankList, () => { return new LCRankList(); });
			messageIDMap.Add(MessageID.LCRankLike, () => { return new LCRankLike(); });
			messageIDMap.Add(MessageID.LCReciveRankProgressGift, () => { return new LCReciveRankProgressGift(); });
			messageIDMap.Add(MessageID.LCRankHome, () => { return new LCRankHome(); });
			messageIDMap.Add(MessageID.LCRedeemCodeRewardRst, () => { return new LCRedeemCodeRewardRst(); });
			messageIDMap.Add(MessageID.LCRedEnvelopeReq, () => { return new LCRedEnvelopeReq(); });
			messageIDMap.Add(MessageID.LCMyRedEnvelopeReq, () => { return new LCMyRedEnvelopeReq(); });
			messageIDMap.Add(MessageID.LCOpenRedEnvelopeReq, () => { return new LCOpenRedEnvelopeReq(); });
			messageIDMap.Add(MessageID.LCSendRedEnvelopeReq, () => { return new LCSendRedEnvelopeReq(); });
			messageIDMap.Add(MessageID.LCSevenSignInGetDataRe, () => { return new LCSevenSignInGetDataRe(); });
			messageIDMap.Add(MessageID.LCSevenSignInGetAwardRe, () => { return new LCSevenSignInGetAwardRe(); });
			messageIDMap.Add(MessageID.LCDailySignInGetDataRe, () => { return new LCDailySignInGetDataRe(); });
			messageIDMap.Add(MessageID.LCDailySignInGetAwardRe, () => { return new LCDailySignInGetAwardRe(); });
			messageIDMap.Add(MessageID.LCDailySignInGetAccruedAwardRe, () => { return new LCDailySignInGetAccruedAwardRe(); });
			messageIDMap.Add(MessageID.LCGachaWheelReward, () => { return new LCGachaWheelReward(); });
			messageIDMap.Add(MessageID.LCGiftBuyRes, () => { return new LCGiftBuyRes(); });
			messageIDMap.Add(MessageID.LCWeekCardDataRes, () => { return new LCWeekCardDataRes(); });
			messageIDMap.Add(MessageID.LCShopGiftList, () => { return new LCShopGiftList(); });
			messageIDMap.Add(MessageID.LCTimeGiftBuyRes, () => { return new LCTimeGiftBuyRes(); });
			messageIDMap.Add(MessageID.LCTimeShopGiftList, () => { return new LCTimeShopGiftList(); });
			messageIDMap.Add(MessageID.LCTipOffRes, () => { return new LCTipOffRes(); });
			messageIDMap.Add(MessageID.LCTopupRebateGetDataRe, () => { return new LCTopupRebateGetDataRe(); });
			messageIDMap.Add(MessageID.LCTopupRebateGetAwardRe, () => { return new LCTopupRebateGetAwardRe(); });
			messageIDMap.Add(MessageID.LCTotalRechargeData, () => { return new LCTotalRechargeData(); });
			messageIDMap.Add(MessageID.LCTotalRechargeGetReward, () => { return new LCTotalRechargeGetReward(); });
			messageIDMap.Add(MessageID.LC_TowerMain, () => { return new LC_TowerMain(); });
			messageIDMap.Add(MessageID.LC_SyncTower, () => { return new LC_SyncTower(); });
			#endregion
		}

		///<summary>
		/// 通过网络消息的消息ID，获取对应的消息实体对象。
		///</summary>

		public static ProtoBuf.IExtensible GetMessageByID(short id)
		{
			if(messageIDMap.ContainsKey(id))
			{
				return messageIDMap[id].Invoke();
			}
			else
			{
				UnityEngine.Debug.LogError("错误：没有找到messageID为 " + id + " 的数据类型,请确认ID是否正确！");
			}
			return null;
		}
	}
}
