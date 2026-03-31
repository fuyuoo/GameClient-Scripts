// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PopUIManager.cs
// Time:        2025-09-12 11:24:24
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: PopUIManager 游戏内UI弹出界面管理器，参照PopUIPriority表来显示优先级
// ========================================================================
using Game.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;

// 弹出界面显示优先级，参照PopUIPriority表, 注意以下定义顺序、数量需与表中保持一致
public enum PopUIPriority
{
    UI_FuncOpen = 1,//功能解锁弹窗
    UI_PlayerLevelUp = 2,//玩家升级弹窗
    UI_Fight_FailGuidePop = 3,//战斗失败弹窗    
}

public class PopUIManager
{
    class PopUIPriorityInfo
    {
        public PopUIPriority emPriority;
        public string  szUIName;
        public Queue<Action> UILogicList = new Queue<Action>();

        public int NeedShowCount
        {
            get
            {
                return UILogicList.Count;
            }
        }

        public void PushShowUI(Action initCall)
        {
            GameLog.Log("弹窗压栈:" + szUIName);
            UILogicList.Enqueue(initCall);
        }

        public void PopShowUI()
        {
            Action popAction = UILogicList.Dequeue();
            if (popAction != null)
                popAction();
        }

        public void Clear()
        {
            UILogicList.Clear();
        }
    }

    public bool m_IsClearPopList = false;//  是否清除当前余下指定弹窗类型队列
    HashSet<string> mPopUIType = new HashSet<string>();
    List<PopUIPriorityInfo> listAllPopTypeInfo = new List<PopUIPriorityInfo>();
    private int m_TotalShowUICount;
    public int TotalShowUICount
    {
        get { return m_TotalShowUICount; }
        set { m_TotalShowUICount = value; }
    }
    Action allFinishCall = null;    // 所有弹窗结束后需要执行的回调
    // 需要在等登录钱收到弹窗消息，但想在登录后弹出的弹窗
    List<KeyValuePair<PopUIPriority, Action>> delayPopupUIList = new List<KeyValuePair<PopUIPriority, Action>>();

    public void Init()
    { 
        // 根据PopUIPriority表初始化
        List<TablePopUIPriority> tbList = TablePopUIPriority.GetAllData();
        PopUIPriorityInfo info;
        for (int i = 0; i < tbList.Count; ++i)
        {
            info = new PopUIPriorityInfo();
            info.emPriority = (PopUIPriority)tbList[i].ID;
            info.szUIName = tbList[i].PopUIName;

            mPopUIType.Add(info.szUIName);
            listAllPopTypeInfo.Add(info);
        }       
    }

    /// <summary>
    ///   initCall：各弹出界面的初始化回调,注意回调中必须创建对应的弹窗界面,没有创建界面的行为会导致队列出错
    ///   allFinishCall：如果有需要在一帧内所有弹窗都结束后再执行的代码写在allFinishCall中
    /// </summary>
    public void PushShowUI(PopUIPriority priorityUI, Action initCall, Action allFinishCall = null)
    {
        PopUIPriorityInfo popInfo = GetPopInfo(priorityUI);
        if(popInfo == null)
        {
            GameLog.LogError("压入弹窗界面:" + priorityUI + "，该界面在PopUIPriority中找不到对应配置!");
            return;
        }

        if (allFinishCall != null)
            this.allFinishCall = allFinishCall;

        if (initCall != null)
        {
            popInfo.PushShowUI(initCall);

            TotalShowUICount++;
        }


        if(TotalShowUICount <= 1 && initCall != null)
        {
            PopPopUI();
        }

        if (TotalShowUICount == 0)
        {
            if(allFinishCall != null)
            {
                allFinishCall();
                this.allFinishCall = null;
            }

            // GameEventSystem.Inst.DispatchEvent(CE_CLEAR_POPUILIST.ID);
            GameLog.Log("PushShowUI : DispatchEvent : CE_CLEAR_POPUILIST " );
        }

#if UNITY_EDITOR
        GameLog.Log("压入弹窗界面:" + priorityUI + ", 注意压入的界面必须被手动关闭！");
        if(TotalShowUICount > 1)
        {
            GameLog.Log("当前弹窗队列中弹窗数量: " + TotalShowUICount);
            for (int i = 0; i < listAllPopTypeInfo.Count; ++i)
            {
                if (listAllPopTypeInfo[i].NeedShowCount != 0)
                {
                    GameLog.Log("弹窗:" + listAllPopTypeInfo[i].szUIName + ", 待显示数量:" + listAllPopTypeInfo[i].NeedShowCount);
                }
            }
        }
#endif

        //调用新手暂停
        //HotFix_Project.GameGuideManager.Inst.PauseGuide();
    }   

    // 满足需要在收到弹窗消息，但想在登录后弹出的需求
    public void PushDelayShowUI(PopUIPriority priorityUI, Action initCall)
    {
        GameLog.Log("PushDelayShowUI");
        delayPopupUIList.Add(new KeyValuePair<PopUIPriority, Action>(priorityUI, initCall));
    }

    // 登陆后检查是否有延迟显示的PopupUI
    public void CheckDelayShowUI()
    {
        if (delayPopupUIList.Count == 0)
            return;

        GameLog.Log("CheckDelayShowUI:" + delayPopupUIList.Count);
        for(int i = 0; i < delayPopupUIList.Count; ++i)
        {
            PushShowUI(delayPopupUIList[i].Key, delayPopupUIList[i].Value);
        }

        delayPopupUIList.Clear();
    }

    PopUIPriorityInfo GetPopInfo(PopUIPriority priorityUI)
    {
        for(int i = 0; i < listAllPopTypeInfo.Count; ++i)
        {
            if (listAllPopTypeInfo[i].emPriority == priorityUI)
                return listAllPopTypeInfo[i];
        }

        return null;
    }

    // popupUI队列中是否存在是定类型UI
    public bool IsHasPopUI(PopUIPriority priorityUI)
    {
        PopUIPriorityInfo popuiInfo = GetPopInfo(priorityUI);
        if (popuiInfo != null)
        {
            return popuiInfo.NeedShowCount != 0;
        }

        return false;
    }

    public bool IsPopType(string szType)
    {
        if (mPopUIType.Contains(szType))
            return true;

        return false;
    }

    public void PopPopUI()
    {
        if (TotalShowUICount == 0)
        {
            return;
        } 

        for (int i = 0; i < listAllPopTypeInfo.Count; ++i)
        {
            if (listAllPopTypeInfo[i].NeedShowCount != 0)
            {
                listAllPopTypeInfo[i].PopShowUI();
                GameLog.Log("弹窗出栈:" + listAllPopTypeInfo[i].szUIName);
                return;
            }
        }
    }

    public void RemovePopUI(string _uiid)
    {
        if (TotalShowUICount <= 0)
            return;

        TotalShowUICount--;
        //清除指定UI的list
        // if (_uiid == UIID.UI_TopicUnlock || _uiid == UIID.UI_Call)
        // {
        //     for (int i = 0; i < listAllPopTypeInfo.Count; i ++)
        //     {
        //         if (m_IsClearPopList && listAllPopTypeInfo[i].szUIName == _uiid)
        //         {
        //             TotalShowUICount -=  listAllPopTypeInfo[i].UILogicList.Count;
        //             //话题解锁只打开一次
        //             listAllPopTypeInfo[i].UILogicList.Clear();
        //             break;
        //         }  
        //     }
        // }
        m_IsClearPopList = false;

        if(TotalShowUICount == 0)
        {
            if (allFinishCall != null)
            {
                allFinishCall();
                allFinishCall = null;
            }
            
            // GameEventSystem.Inst.DispatchEvent(CE_CLEAR_POPUILIST.ID);
            GameLog.Log("PushShowUI : RemovePopUI : CE_CLEAR_POPUILIST ");
            //调用新手继续
            //HotFix_Project.GameGuideManager.Inst.ReStartGuide();
        }
    }

    public void ClearAll()
    {
        TotalShowUICount = 0;

        for (int i = 0; i < listAllPopTypeInfo.Count; ++i)
        {
            if (listAllPopTypeInfo[i].NeedShowCount != 0)
            {
                listAllPopTypeInfo[i].Clear();
            }
        }
    }
}
