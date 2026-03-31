using System;
using UnityEngine;
using Game.Core;
using HotFix_Project;
using TMPro;
using Aurora.Game;
using System.Collections.Generic;
using GameFramework.Core;

namespace HotFix_Project
{
    #region 弹框类

    /// <summary>
    /// 弹框类
    /// </summary>
    public class MessageBoxData : BaseUIData
    {
        public BoxType boxType;
        public string title;
        public Action m_OnOkClicked = null;
        public Action m_OnCancelClicked = null;
        public Action m_OnCreated = null;

        public override void Clear()
        {
            base.Clear();
            boxType = BoxType.BOX_TYPE_TEXT;
            title = "";
            m_OnOkClicked = null;
            m_OnCancelClicked = null;
            m_OnCreated = null;
        }
    }

    /// <summary>
    /// 纯文本确认
    /// </summary>
    public class MessageBoxTextType : MessageBoxData
    {
        public string text;
        public bool bClickBgCloseable = true; // 点击背景是否允许关闭
        public int sureTxt; //确认文本
        public int cancelTxt; //取消文本

        public override void Clear()
        {
            base.Clear();
            text = "";
            bClickBgCloseable = true;
            sureTxt = 0;
            cancelTxt = 0;
        }
    }

    /// <summary>
    /// 广告和内购获取资源弹框类
    /// </summary>
    public class MessageBoxAdBuyData : MessageBoxData
    {
        public Action m_OnFreeClicked = null;
        public Action m_OnBuyClicked = null;
        public Action m_OnCloseClicked = null;
        public string titleFree;
        public string titleBuy;

        public override void Clear()
        {
            base.Clear();
            boxType = BoxType.BOX_TYPE_ADFREE_OR_BUY;
            title = "";
            titleFree = "";
            titleBuy = "";
            m_OnFreeClicked = null;
            m_OnBuyClicked = null;
            m_OnCloseClicked = null;
        }
    }

    /// <summary>
    /// 带有勾选的弹窗
    /// </summary>
    public class MessageBoxChoiceItem : MessageBoxData
    {
        public string text;
        public string selectedText;
    }
    
    /// <summary>
    /// 通用文本提示 UI 数据
    /// </summary>
    public class CommonTextTipData : BaseUIData
    {
        public string TitleText;
        public string ContentText;
        public string CancelText;
        public string ConfirmText;
        public Action OnConfirmClick;
        public Action OnCancelClick;
        
        public override void Clear()
        {
            base.Clear();
            TitleText = "";
            ContentText = "";
            CancelText = "";
            ConfirmText = "";
            OnConfirmClick = null;
            OnCancelClick = null;
        }
    }
    
    #endregion

    #region 通用滑动条信息

    /// <summary>
    /// 通用滑动条信息
    /// </summary>
    public class ProsBarPanelData : BaseUIData
    {
        public int useItemID;
        public int totalNum;
        public int opType;
        public int costItemID; //暂时商店花费金钱对应道具表d
        public int price; //单价
        public Action<int, int> okCallBack;
        public Action cancleCallBack;
        public string btnDesc;
        public int extraParam1;
        public int extraParam2;

        public void InitData(int useItemID = -1
            , int totalNum = -1
            , int costItemID = -1
            , int price = -1
            , int opType = -1
            , Action<int, int> okCallBack = null
            , Action cancleCallBack = null
            , string btnDesc = ""
            , int extraParam1 = -1
            , int extraParam2 = -1)
        {
            this.useItemID = useItemID;
            this.totalNum = totalNum;
            this.costItemID = costItemID;
            this.price = price;
            this.opType = opType;
            this.okCallBack = okCallBack;
            this.cancleCallBack = cancleCallBack;
            this.btnDesc = btnDesc;
            this.extraParam1 = extraParam1;
            this.extraParam2 = extraParam2;
        }
    }

    #endregion

    #region UI_IMessage_Tel

    public class UI_IMessage_TelData : BaseUIData
    {
        public int contactID = -1;
        public int stroyID = -1;
        public int themeID = -1;

        public void InitData(int contactID, int stroyID, int themeID)
        {
            this.contactID = contactID;
            this.stroyID = stroyID;
            this.themeID = themeID;
        }
    }

    public class UI_IMessage_ChatRecordData : BaseUIData
    {
        public int contactID = -1;
        public int themeID = -1;
    }

    public class UI_IMessage_RedBagSendPopData : BaseUIData
    {
        public int contactID = -1;
        public int redBagID = -1;
    }

    public class UI_IMessage_RedBagRecPopData : BaseUIData
    {
        public int redBagID = -1;
        public bool hasGet = false;
    }

    #endregion

    public enum UI_LoadingType
    {
        ToMainScene = 0,
        ToLoginScene,
    }

    //load界面的处理
    public class UI_LoadingData : BaseUIData
    {
        public UI_LoadingType fromType = 0; //  0  登录到主要场景    1  主场景到登录界面
    }

    public class UI_LevelUp_Data : BaseUIData
    {
        public LC_AddExp_RES data = null;
    }
    public class UI_CommonAward_Data : BaseUIData
    {
        public bool isShowTips = false;
        // 添加回调字段
        public Action onCloseCallback;
    }

    //获取途径
    public class UI_ItemAcquisitionData : BaseUIData
    {
        public int index;
    }

    public class UI_CharacterMessage_Data : BaseUIData
    {
        public bool isMyself = false; //是否是自己的信息
        public bool isSetting=false;//是否直接是设置界面
    }

    #region 战令

    public class UI_BattlePassShow_Data : BaseUIData
    {
        public bool firstEnter = false; //是否是首次进入
    }

    #endregion


    #region 现金券

    public class UI_CheckOutWay_Data : BaseUIData
    {
        public int tableId = 0; //表id
        public int goodsId = 0; //商品id
        public int type = 0; //请求类型 0:钻石商城请求  1：礼包请求
    }

    #endregion

    #region 邮件

    public class UI_Mail_Data : BaseUIData
    {
        public PBMail pBMail;
    }

    #endregion

    /// <summary>
    /// 文字显示弹窗
    /// </summary>
    public class UI_CommonPop_Data : BaseUIData
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string title;

        /// <summary>
        /// 内容
        /// </summary>
        public string content;

        /// <summary>
        /// 确定按钮文本
        /// </summary>
        public string okText;

        /// <summary>
        /// 取消按钮文本
        /// </summary>
        public string cancelText;

        /// <summary>
        /// 确定按钮回调
        /// </summary>
        public Action okCallBack;

        /// <summary>
        /// 取消按钮回调
        /// </summary>
        public Action cancelCallBack;

        /// <summary>
        /// 是否显示一个按钮 显示是确定按钮
        /// </summary>
        public bool ShowOneBtn = false;
    }
    /// <summary>
    /// 是否为重连
    /// </summary>
    public class UI_ReConnect_Data : BaseUIData
    {
        public bool reConnect;
    }
    /// <summary>
    /// 转盘界面数据
    /// </summary>
    public class UI_SpinDraw_Data : BaseUIData
    {
        public int index;
    }
    
    #region 玩家信息
    public class UI_PlayerInfoData : BaseUIData
    {
        public FriendPlayerBase playerBaseInfo;
        public PersonType personType=PersonType.Stranger ;
    }

    public class UI_PlayerUidData : BaseUIData
    {
        public ulong PlayerUID = 0;
    }

    /// <summary>
    /// 玩家信息
    /// </summary>
    public class UI_PlayerBaseData : BaseUIData
    {
        public ulong PlatformID { get; set; }
        public string NickName { get; set; } = "";
        public int Level { get; set; }
        public int HeadFrameId { get; set; }
        public int HeadIconId { get; set; }
        public long GuildId { get; set; }
        public string GuildName { get; set; } = "";
        public int ServerId { get; set; }
        public string ServerName { get; set; } = "";
        public PersonalType PersonalType { get; set; }
        public string Remark { get; set; } = "";
        public int Sex { get; set; }
        public int FriendPoint { get; set; }
        public int FriendPointLevel { get; set; }
        public int CurWeekFriendPoint { get; set; }
        public long LastFriendPointTime { get; set; }
    }

    #endregion
}