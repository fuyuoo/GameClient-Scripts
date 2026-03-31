// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UI_ResUpdateLoading_Logic.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: UI_ResUpdateLoading_Logic 热更界面。
// ========================================================================

using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using System.IO;
using System.Text;
using GameFramework.Core;
using UnityEngine.Networking;
using UnityEngine.UI;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace GameFramework.Logic
{
    public class UI_ResUpdateLoading_Logic : MonoBehaviour
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
        // ============= GameImage 控件==========
        /// 背景图片下
        public Image BgImgDown;
        // ============= GameSlider 控件==========
        /// <summary>
        /// 加载进度条
        /// </summary>
        public Slider LoadSlider;
        // ============= GameText 控件==========
        /// 速度
        /// </summary>
        public GameText info;
        // 当前下载量
        public GameText nowDown;
        // 总下载量
        public GameText totalDown;
        /// 当前状态
        /// </summary>
        public GameText tips;

        #region ===== 字段，属性 定义 ==================================
        float kilobit = 1000.0f;
        //速度
        string KBStr = string.Empty;
        //已下载
        string hasDownM = "";

        [SerializeField]
        [Sirenix.OdinInspector.LabelText("动画的进入时间")]
        private float animaInTime = 1.9f;
        [SerializeField]
        [Sirenix.OdinInspector.LabelText("动画的停留时间")]
        private float animaStayTime = 1.3f;
        [SerializeField]
        [Sirenix.OdinInspector.LabelText("动画的退出时间")]
        private float animaOutTime = 1f;
        [SerializeField]
        [Sirenix.OdinInspector.LabelText("背景动画的退出时间")]
        private float bgAnimaOutTime = 1f;
        [SerializeField]
        [Sirenix.OdinInspector.LabelText("切换动态立绘展示的包体大小(M)")]
        private float showCharSize = 100f;

        #endregion
        public void Awake()
        {
            GameLog.Info("HotUpdate UI_ResUpdateLoading_Logic awake");
        }

        public void Start()
        {
            // UIScreenAdapter();
#if !UNITY_WEBGL
            SetDownInfo(0, 0, 0);
#endif
        }

        public void OnDestroy()
        {
            BgImgDown = null;
            LoadSlider = null;
            tips = null;
            info = null;
            nowDown = null;
            totalDown = null;
        }
        #endregion

        #region ===== 公有方法 ================================================
        //显示隐藏更新界面
        public void ShowProgressBar(bool bShow, bool isNewApk = false)
        {
            //进度条
            LoadSlider.gameObject.SetActive(bShow);
            //下载信息
            totalDown.gameObject.SetActive(bShow);
            nowDown.gameObject.SetActive(bShow);
            //下载速度
            tips.gameObject.SetActive(bShow);
            info.gameObject.SetActive(bShow);
            GameLog.Info("HotUpdate ======1========totalResFileSize==========isNewApk===========" + ResUpdateHelper.totalResFileSize +"================="  +isNewApk);
            if (!bShow)
            {
                return;
            }
            GameLog.Info("HotUpdate ======2========totalResFileSize==========isNewApk===========" + ResUpdateHelper.totalResFileSize +"================="  +isNewApk);

            if (isNewApk || ResUpdateHelper.totalResFileSize >= showCharSize * 1024 * 1024)
            {
                // BgImgDown.gameObject.SetActive(false);
            }
        }
        #region 进度条信息

        //进度条
        public void SetProgress(float fValue)
        {
            LoadSlider.value = fValue;
        }
        
        //更新描述
        public void SetTipsText(string szMsg)
        {
#if !UNITY_WEBGL
            //网络状态
            tips.text = szMsg;
#endif
        }

        // 设置下载速度,参数单位:字节
        public void SetDownInfo(float _speed, float _hasDown, float _totalSize)
        {
#if !UNITY_WEBGL
            GameLog.Info($"【HotUpdate】 SetDownInfo : _speed = {_speed},_hasDown = {_hasDown}, _totalSize = {_totalSize}");
            if (_speed >= kilobit)
            {
                float KB_S_f = float.Parse((_speed / kilobit).ToString("F2"));
                KBStr = KB_S_f + " MB/s";
            }
            else
            {
                _speed = float.Parse((_speed).ToString("F2"));
                KBStr = _speed + " KB/s";
            }

            // 已下载量
            hasDownM = (_hasDown / (1024 * 1024)).ToString("F2") + "M";
            float totalM = _totalSize / (1024 * 1024);
            GameLog.Info($"HotUpdate KBStr = {KBStr},hasDownM = {hasDownM},totalM = {totalM:F2}M");

            //速度
            info.text = KBStr;
            
            //已下载
            nowDown.text = hasDownM;
            
            //一共下载
            totalDown.text = totalM.ToString("F2") + "M";
            
#endif
        }
        
        // 下载速度重置
        public void ResetSpeed()
        {
#if !UNITY_WEBGL
            //速度
            info.text = 0 + " KB/s";
#endif
        }

        #endregion
        #endregion

        #region ===== 私有方法 ================================================
        // private void UIScreenAdapter()
        // {
        //     float UIScale = 1;
        //     //标准适配比
        //     float standardScale = GlobalFieldDefine.standardResolutionRatio;
        //     //当前设备宽高比
        //     float currentScale = Screen.height * 1.0f / Screen.width;
        //     //如果当前设备宽高比大于标准设备宽高比采用以宽适配模式，否则采用以高适配模式
        //     if (currentScale > standardScale)
        //     {
        //         //当宽高比例大于标准分辨率时，以宽度适配，为了上下不留黑边，特此处理
        //         UIScale = currentScale / standardScale;
        //     }
        //     else
        //     {
        //         //当宽高比例小于Ipad时(比ipad更接近于正方形)为了两边不留黑边，特此处理
        //         if (currentScale < GlobalFieldDefine.maxResolutionRatio)
        //             UIScale = GlobalFieldDefine.maxResolutionRatio / currentScale;
        //     }
        //
        //     BgImgDown.rectTransform.sizeDelta *= UIScale;
        // }
        #endregion
    }
}
