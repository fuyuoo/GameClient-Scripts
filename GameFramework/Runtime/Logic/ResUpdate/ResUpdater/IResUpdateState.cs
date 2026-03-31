// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IResUpdateState.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: IResUpdateState 资源更新状态。
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;

namespace GameFramework.Logic
{
    /// <summary>
    /// 资源更新状态枚举
    /// </summary>
    public enum UpdateState
    {
        None,                   
        CheckServerState,       // 检查服务器状态，获取维护公告，进行版本对比，决定是否需要更新
        CheckWebGLServerState,       // 检查服务器状态，为WebGL平台进行版本对比，决定是否需要更新
        DownloadResVersion,     // 下载资源版本文件，获取最新的资源版本信息
        DownloadResInfo,        // 下载资源清单文件，获取需要更新的资源列表
        CheckResInfo,           // 检查本地资源完整性，对比本地和服务器资源差异
        DownloadBunles,         // 下载资源包，包括检查网络状态、磁盘空间，显示下载进度
        DownloadFinish,         // 资源下载完成，准备进入游戏
        DownloadNewAppPackage,  // 下载新版本安装包，当需要整包更新时使用
    }

    /// <summary>
    /// 资源更新状态基类，定义了资源更新的基本行为和状态
    /// </summary>
    public abstract class IResUpdateState
    {
        /// <summary>
        /// 当前更新状态
        /// </summary>
        protected UpdateState emState = UpdateState.None;

        /// <summary>
        /// 是否正在工作中
        /// </summary>
        public bool bWorking = false;

        /// <summary>
        /// 获取当前更新状态
        /// </summary>
        /// <returns>当前更新状态</returns>
        public UpdateState GetState()
        {
            return emState;
        }

        /// <summary>
        /// 资源更新器引用
        /// </summary>
        protected GameResUpdater mResUpdater = null;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">资源更新器</param>
        public IResUpdateState(GameResUpdater context)
        {
            mResUpdater = context;
            bWorking = false;
        }

        /// <summary>
        /// 处理当前状态的更新逻辑
        /// </summary>
        public abstract void Handle();

        /// <summary>
        /// 重试当前状态的更新操作
        /// </summary>
        public virtual void Retry() 
        {
            GameLog.Info("资源更新中断重试:" + emState.ToString());
        }

        /// <summary>
        /// 检查当前网络状态，并弹出提示框，同时返回网络状态
        /// </summary>
        /// <returns>
        /// <c>true</c> 表示网络连接正常；
        /// <c>false</c> 表示网络不可用，此时会弹出提示框提醒用户
        /// </returns>
        /// <remarks>
        /// 当检测到网络不可用时，会通过 ShowMsgBox 显示提示框，
        /// 并在用户确认后将 bWorking 设置为 false
        /// </remarks>
        public bool CheckNetEnvOK()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                //当前网络不可用，请检查是否连接了可用的WiFi或者移动网络! [3]
                mResUpdater.ShowMsgBox(PauseState.NoNet, "", "The current network is not available, please check if you are connected to a valid WiFi or mobile network! [3]", () =>
                {
                    GameLog.Info("点击更新了，关闭应用");
                    // mResUpdater.QuitGame();
                    bWorking = false;
                });
                return false;
            }
            return true;
        }
    }
}
