using System;
using UnityEngine;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine.UI;
using System.Collections.Generic;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
    public class UI_ServerSelectPanel_Logic : GameFramework.Logic.BaseUILogic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======

        // ============= GameButton 控件==========
        /// <summary>
        /// 服务器列表关闭
        /// </summary>
        public GameButton closebg_0_btn;

        // ============= GridLayoutGroup 控件==========
        /// <summary>
        /// content
        /// </summary>
        public GridLayoutGroup GameToggleGroup_0_glg;

        // ============= GameScrollRectList 控件==========
        /// <summary>
        /// GameScrollView
        /// </summary>
        public GameScrollRect ScrollView_0_gsr;

        // 控件初始化接口
        protected sealed override void InitUIComBind()
        {
            closebg_0_btn = uiBinder.GameButtonList[0].btn;
            GameToggleGroup_0_glg = uiBinder.GridLayoutGroupList[0].gridLayoutGroup;
            ScrollView_0_gsr = uiBinder.GameScrollRectList[0].gsr;
        }

        // 控件清理接口
        protected sealed override void ClearComBind()
        {
            closebg_0_btn = null;
            GameToggleGroup_0_glg = null;
            ScrollView_0_gsr = null;
        }

        #endregion

        #region ===== 字段，属性 定义 ==================================

        private List<ServerListData> ServerDataList = new List<ServerListData>();
        private List<ServerListToggle_Logic> serverList = new List<ServerListToggle_Logic>();
        private int curServerIndex = -1;

        #endregion

        #region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。

        public void Awake(BaseUI ui)
        {
            base.InitUILogic(ui);
            ui.PlayUIInAnim();
            Event_Register(); //事件注册（按钮事件，网络回包，事件监听等）
            // TODO.....
        }

        public void Start()
        {
            // TODO.....
        }

        public void OnDestroy()
        {
            base.ClearUILogic(); //手动释放一下绑定。
            // TODO.....
        }

        override public void OnAsyncCompleted(string abName, System.Object param)
        {
            InitServerList();
        }

        #endregion

        #region ===== 公有方法 ================================================

        void InitServerList()
        {
            GameToggleGroup_0_glg.gameObject.SetActive(true);
            ServerDataList = ResUpdateHelper.SdkServerInfoList;
            int curWebServerId = GlobalDataMgr.Inst.curWebServerId;
            bool isOn = false;
            ServerListToggle_Logic serverItem;
            for (int i = 0; i < ServerDataList.Count; i++)
            {
                if (serverList.Count <= i)
                {
                    var tempserverItem = ScrollView_0_gsr.CreateChildItem<BaseUICom>(GameToggleGroup_0_glg.transform);
                    serverItem = new ServerListToggle_Logic(tempserverItem);
                    serverList.Add(serverItem);
                }
                else
                {
                    serverItem = serverList[i];
                }

                if (curWebServerId == ServerDataList[i].ServerId)
                {
                    curServerIndex = i;
                    isOn = true;
                }
                else
                {
                    isOn = false;
                }

                serverItem.gameObject.SetActive(true);
                serverItem.SetServerItemData(ServerDataList[i].ServerName);
                serverItem.SetServerStatus((ServerStatus)ServerDataList[i].Status);
                GameToggle gameToggle = serverItem.ServerListToggle_0_tgl;
                int index = i;
                gameToggle.isOn = isOn;
                gameToggle.onValueChanged.AddListener((bool value) => OnToggleClick(gameToggle, value, index));
            }

            if (curServerIndex < 0)
            {
                curServerIndex = 0;
            }

            GameToggleGroup_0_glg.SetLayoutVertical();
        }

        #endregion

        #region ===== 私有方法 ================================================

        private void Event_Register()
        {
            #region ===== 按钮点击事件监听注册 ==================================

            closebg_0_btn.onClick = () => { ClosePanel(); };

            #endregion

            #region ===== 事件监听注册 ==========================================

            // TODO.....

            #endregion

            #region ===== 网络回包事件监听注册 ==================================

            // TODO.....

            #endregion
        }

        private void ClosePanel()
        {
            GameUISystem.Inst.RemoveUIPlayOutAnim(UIID.UI_ServerSelectPanel);

            if (ServerDataList != null && ServerDataList.Count > 0
                                       && curServerIndex >= 0 && curServerIndex < ServerDataList.Count)
            {
                OnGetLoginInfo(
                    ServerDataList[curServerIndex].ServerId,
                    ServerDataList[curServerIndex].ServerName,
                    ServerDataList[curServerIndex].Status);
            }
        }

        private void OnToggleClick(GameToggle toggle, bool value, int index)
        {
            //向web请求登录信息
            if (value && curServerIndex != index)
            {
                if (index >= 0 && index < ServerDataList.Count && ServerDataList[index] != null)
                {
                    curServerIndex = index;
                    GlobalDataMgr.Inst.curWebServerId = ServerDataList[index].ServerId;
                }
            }
        }

        private void OnGetLoginInfo(int serverId, string serverName, int serverStatus)
        {
            UI_LoginGame_Logic loginLogic = GameUISystem.Inst.TryGetUI<UI_LoginGame_Logic>(UIID.UI_LoginGame);
            if (loginLogic != null)
            {
                loginLogic.updateServerInfo(serverId, serverName, serverStatus);
            }
        }

        #endregion
    }
}