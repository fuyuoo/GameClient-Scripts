namespace Game.Core
{
    class JumpUtils
    {
        /// <summary>
        /// 跳转属性强化界面 页签1234 
        /// </summary>
        public const int JumpTo_UI_CharacterUpgrade_Tab1 = 10000;

        /// <summary>
        /// <param name="panelID"></param>
        /// <param name="para0"></param>
        /// <param name="para1"></param>
        /// <param name="para2"></param>
        /// <param name="para3"></param>
        /// <returns></returns>
        //新增参数：para1,para2，目前为了为跳转关卡扫荡界面时使用 
        public static bool JumpToPanel(int panelID, int para0 = 0, int para1 = -1)
        {
            if (panelID <= 0)
            {
                return false;
            }

            //判断时候
            if (IsCanJump(panelID, para0))
            {
                //跳转
                ClosePopPanel();
                JumpTo(panelID, para0, para1);
                return true;
            }
            else
                return false;
        }

        private static bool IsCanJump(int panelID, int para0 = 0)
        {
            bool flag = true;
            switch (panelID)
            {
                case JumpTo_UI_CharacterUpgrade_Tab1:
                    // 如果涉及功能开启, 请使用 FunctionOpenMgr
                    break;
            }

            return flag;
        }

        private static void JumpTo(int panelID, int para0 = 0, int para1 = -1)
        {
            if (panelID <= 0)
            {
                return;
            }

            bool flag = true;
            switch (panelID)
            {
                case JumpTo_UI_CharacterUpgrade_Tab1:
                {
                    // UI_CharacterUpgrade_Logic characterUpgrade =
                    //     GameUISystem.Inst.TryGetUI<UI_CharacterUpgrade_Logic>(UIID.UI_CharacterUpgrade);
                    // if (characterUpgrade != null)
                    // {
                    //     TanlentDataMgr.Inst.tabIndex = 0;
                    //     characterUpgrade.JumptoIndex();
                    // }
                    // else
                    // {
                    //     TanlentDataMgr.Inst.tabIndex = 0;
                    //     UI_MainBottom_Logic mainView =
                    //         GameUISystem.Inst.TryGetUI<UI_MainBottom_Logic>(UIID.UI_MainBottom);
                    //     if (mainView != null)
                    //     {
                    //         mainView.JumptoIndex(0);
                    //     }
                    // }
                }
                    break;
                default:
                    flag = false;
                    return;
            }
        }

        public static void ClosePopPanel()
        {
            foreach (var tableUiLogicManager in TableUILogicManager.GetAllData())
            {
                if (tableUiLogicManager.UIName == UIID.UI_Main
                    || tableUiLogicManager.UIName == UIID.UI_NoticeTipsUP
                    || tableUiLogicManager.UIName == UIID.UI_MainBottom
                    // || tableUiLogicManager.UIName == UIID.UI_DropAnimation
                    || tableUiLogicManager.UIName == UIID.UI_WeakGuide
                    || tableUiLogicManager.UIName == UIID.UI_Test
                    || tableUiLogicManager.UIName == UIID.UI_GuideView
                    // || tableUiLogicManager.UIName == UIID.UI_Fight_FailTip
                    // || tableUiLogicManager.UIName == UIID.UI_Fight_PausePop
                    // || tableUiLogicManager.UIName == UIID.UI_Instance_RewardPop
                    || tableUiLogicManager.UIName == UIID.UI_GetReward
                    // || tableUiLogicManager.UIName == UIID.UI_Fight_ResultPop
                    // || tableUiLogicManager.UIName == UIID.UI_Activity_RacingChampionshipResult
                    // || tableUiLogicManager.UIName == UIID.UI_Instance_HellChallengeResultPop
                    // || tableUiLogicManager.UIName == UIID.UI_Instance_DpsResultPop
                    // || tableUiLogicManager.UIName == UIID.UI_Guide_BossFight
                    // || tableUiLogicManager.UIName == UIID.UI_Fight_FailGuidePop
                    // || tableUiLogicManager.UIName == UIID.UI_Activity_TreasureDig
                    // || tableUiLogicManager.UIName == UIID.UI_Activity_TreasureDigRank
                   )
                {
                    continue;
                }

                RemovePopUI(tableUiLogicManager.UIName);
            }
        }

        private static void RemovePopUI(string UIID)
        {
            if (GameUISystem.Inst.HasUI(UIID))
            {
                GameUISystem.Inst.RemoveUIPlayOutAnim(UIID);
            }
        }
    }
}