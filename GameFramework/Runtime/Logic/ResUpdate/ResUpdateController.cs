// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResUpdateController.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: ResUpdateController 资源热更新控制器，当前仅仅控制显示。
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameFramework.Core;
using GameFramework.SDK;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    /// <summary>
    /// 游戏资源更新控制器，负责管理游戏资源的更新、下载和缓存处理
    /// </summary>
    public class ResUpdateController : MonoBehaviour
    {
        /// <summary>
        /// 是否是本地资源模式。
        /// </summary>
        public static readonly bool IsLocalResMode = true; 
        
        /// <summary>
        /// MsgBox消息框显示对象
        /// </summary>
        public GameObject MsgBox;

        /// <summary>
        /// MsgBox消息框文本组件
        /// </summary>
        public TextMeshProUGUI MsgBoxTxt;

        /// <summary>
        /// 确认更新按钮
        /// </summary>
        public Button OkBtn;

        /// <summary>
        /// 退出按钮
        /// </summary>
        public Button CancelBtn;

        /// <summary>
        /// 确认按钮的文本组件
        /// </summary>
        public TextMeshProUGUI OkBtnTxt;

        /// <summary>
        /// 退出按钮的文本组件
        /// </summary>
        public TextMeshProUGUI CancelBtnTxt;

        /// <summary>
        /// 单确认按钮
        /// </summary>
        public Button ConfirmBtn;

        /// <summary>
        /// 单按钮模式下的确认文本组件
        /// </summary>
        public TextMeshProUGUI ConfirmText;

        /// <summary>
        /// 游戏资源更新器实例
        /// </summary>
        private GameResUpdater mGru = null;

        /// <summary>
        /// 资源更新加载界面逻辑组件
        /// </summary>
        public UI_ResUpdateLoading_Logic loadingLogic = null;

        /// <summary>
        /// 游戏资源更新控制器的单例实例
        /// </summary>
        public static ResUpdateController Inst = null;

        /// <summary>
        /// MsgBox消息框确认回调方法
        /// </summary>
        Action mCallConfirm = null;

        /// <summary>
        /// MsgBox消息框取消回调方法
        /// </summary>
        Action mCallCancel = null;

        /// <summary>
        /// MsgBox ok回调方法
        /// </summary>
        Action mCallOk = null;

        /// <summary>
        /// 当前暂停状态
        /// </summary>
        PauseState stateNow;
        /// <summary>
        /// Unity Awake生命周期方法，初始化组件
        /// </summary>
        private void Awake()
        {
            GameLog.Info("[ResUpdateController] Awake");
            Inst = this;
            UIScreenAdapter();
        }

        private void Start()
        {
            InitUI();
        }

        /// <summary>
        /// 初始化UI组件
        /// </summary>
        private void InitUI()
        {
            if (null != loadingLogic)
            {
                loadingLogic.gameObject.SetActive(true);
            }
            ShowProgressBar(false);

            OkBtn.onClick.AddListener(OnOkBtn);
            CancelBtn.onClick.AddListener(OnCancelBtn);
            ConfirmBtn.onClick.AddListener(OnConfirm);
        }


        /// <summary>
        /// Unity Update生命周期方法，处理游戏时间系统和资源更新
        /// </summary>
        public void Update()
        {
            // GameTimer.Update(Time.deltaTime, Time.unscaledDeltaTime);
            if (mGru == null)
            {
                return;
            }
            mGru.Update();
        }

        /// <summary>
        /// Unity LateUpdate生命周期方法，处理游戏时间系统的后期更新。
        /// </summary>
        public void LateUpdate()
        {
            // GameTimer.LateUpdate();
        }

        /// <summary>
        /// 显示MsgBox提示窗口
        /// </summary>
        /// <param name="state">暂停状态</param>
        /// <param name="bTwoBtn">是否显示两个按钮</param>
        /// <param name="msg">消息内容</param>
        /// <param name="szConfirm">确认按钮文本</param>
        /// <param name="doConfirm">确认回调方法</param>
        /// <param name="doCancel">取消回调方法</param>
        public void ShowMsgBox(PauseState state, bool bTwoBtn, string msg, string szConfirm, Action doConfirm, Action doCancel)
        {
            MsgBox.SetActive(true);
            MsgBoxTxt.text = msg;
            stateNow = state;
            if (bTwoBtn)
            {
                OkBtn.gameObject.SetActive(true);
                ConfirmBtn.gameObject.SetActive(false);
                OkBtnTxt.text = szConfirm;
                CancelBtnTxt.text = ConfigLocalDefault.Get(GlobalLocalDefine.CANCEL); // 取消
                mCallConfirm = doConfirm;
                mCallCancel = doCancel;
            }
            else
            {
                OkBtn.gameObject.SetActive(false);
                ConfirmBtn.gameObject.SetActive(true);
                ConfirmText.text = szConfirm;
                mCallOk = doConfirm;
            }
        }

        /// <summary>
        /// 设置进度条上方文字
        /// </summary>
        /// <param name="msg">显示的文本内容</param>
        public void SetProgressText(string msg)
        {
            if (loadingLogic == null)
            {
                GameLog.LogError("loadingLogic is null when SetProgressText");
                return;
            }
            loadingLogic.SetTipsText(msg);
        }

        /// <summary>
        /// 设置进度条上方文字
        /// </summary>
        /// <param name="msgId"></param>
        public void SetProgressText(int msgId)
        {
            if (loadingLogic == null)
            {
                GameLog.LogError("loadingLogic is null when SetProgressText");
                return;
            }
            loadingLogic.SetTipsText(ConfigLocalDefault.Get(msgId));
        }

        /// <summary>
        /// 设置下载信息文本
        /// </summary>
        /// <param name="_speed">下载速度</param>
        /// <param name="_hasDown">已下载大小</param>
        /// <param name="_totalSize">总大小</param>
        public void SetDownInfoText(float _speed, float _hasDown, float _totalSize)
        {
            if (_speed <= 0) return;
            if (loadingLogic == null)
            {
                GameLog.LogError("loadingLogic is null when SetDownInfoText");
                return;
            }
            loadingLogic.SetDownInfo(_speed, _hasDown, _totalSize);
        }

        /// <summary>
        /// 重置下载速度
        /// </summary>
        public void ResetSpeed()
        {
            if (loadingLogic == null)
            {
                GameLog.LogError("loadingLogic is null when ResetSpeed");
                return;
            }
            loadingLogic.ResetSpeed();
        }

        /// <summary>
        /// 显示或隐藏进度条
        /// </summary>
        /// <param name="bShow">是否显示</param>
        /// <param name="isNewApk">是否为新APK更新</param>
        public void ShowProgressBar(bool bShow, bool isNewApk = false)
        {
            if (loadingLogic == null)
            {
                GameLog.LogError("loadingLogic is null when ShowProgressBar");
                return;
            }
            loadingLogic.ShowProgressBar(bShow, isNewApk);
        }

        /// <summary>
        /// 设置进度条进度
        /// </summary>
        /// <param name="fProgress">进度值(0-1)</param>
        public void SetProgress(float fProgress)
        {
            if (loadingLogic == null)
            {
                GameLog.LogError("loadingLogic is null when SetProgress");
                return;
            }
            loadingLogic.SetProgress(fProgress);
        }

        /// <summary>
        /// 处理单个协程
        /// </summary>
        /// <param name="enumerator">要处理的协程</param>
        public void IEnumeratorDealFun(IEnumerator enumerator)
        {
            StartCoroutine(enumerator);
        }


        /// <summary>
        /// 处理多个协程
        /// </summary>
        /// <param name="enumerators">要处理的协程数组</param>
        /// <returns>协程迭代器</returns>
        public IEnumerator IEnumeratorsDealFun(IEnumerator [] enumerators)
        {
            foreach (var VARIABLE in enumerators)
            {
                yield return VARIABLE;
            }
        }

        /// <summary>
        /// 确认按钮点击处理
        /// </summary>
        private void OnOkBtn()
        {
            if (MsgBox == null)
            {
                GameLog.LogError("MsgBox is null when OnOkBtn");
                return;
            }
            MsgBox.SetActive(false);

            if (mCallConfirm != null)
                mCallConfirm.Invoke();
        }

        /// <summary>
        /// 退出按钮点击处理
        /// </summary>
        private void OnCancelBtn()
        {
            if (MsgBox == null)
            {
                GameLog.LogError("MsgBox is null when OnCancelBtn");
                return;
            }
            MsgBox.SetActive(false);
            if (mCallCancel != null)
            {
                GameLog.Info("MsgBox OnCancelBtn:" + stateNow);
                mCallCancel.Invoke();
            }
        }
        /// <summary>
        /// 单确认按钮点击处理
        /// </summary>
        private void OnConfirm()
        {
            if (MsgBox == null)
            {
                GameLog.LogError("MsgBox is null when OnConfirm");
                return;
            }
            MsgBox.SetActive(false);
            if (mCallOk != null)
            {
                GameLog.Info("MsgBox OnConfirm:" + stateNow);
                mCallOk.Invoke();
            }
        }

        /// <summary>
        ///  清理操作
        /// </summary>
        public void OnDestroy()
        {
            Inst = null;
            OkBtn.onClick.RemoveListener(OnOkBtn);
            CancelBtn.onClick.RemoveListener(OnCancelBtn);
            ConfirmBtn.onClick.RemoveListener(OnConfirm);
            loadingLogic = null;
            MsgBox = null;
            MsgBoxTxt = null;
            OkBtn = null;
            CancelBtn = null;
            OkBtnTxt = null;
            CancelBtnTxt = null;
            ConfirmBtn = null;
            ConfirmText = null;
            if (null != mGru)
            {
                mGru.mGrc = null;
                mGru = null;
            }
        }

        /// <summary>
        /// UI屏幕适配处理
        /// </summary>
        private void UIScreenAdapter()
        {
// #if UNITY_EDITOR
            var size = ScreenFitUtil.Inst.GetNotchSizeByUnity();
            ScreenFitUtil.Inst.SetNotchInfo(size > 0, false, size);
// #endif
            ScreenFitUtil.Inst.uiAdaptationUpdate();
        }
        
        /// <summary>
        /// Android刘海屏回调处理
        /// </summary>
        /// <param name="data">刘海屏信息数据</param>
        public void OnNotchCallBack(System.Object data)
        {
            PlatformMgr.Inst.SetNotchInfo(data);
        }
    }
}
