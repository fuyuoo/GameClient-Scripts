// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameResUpdater.cs
// Time:        2025-05-19 17:01:04
// Author:      WangMeng
// Email:       WangMeng@cyou-inc.com
// Version:     V1.0.0
// Description: GameResUpdater 资源更新器。
// ========================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Logic
{

    /// <summary>
    /// 暂停状态，所有导致更新流程暂停并弹出对话框的状态
    /// </summary>
    public enum PauseState
    {
        CannotConnect = 1000,  // 无法连接资源服务器
        ServerConfigError,  // 远程资源配置错误
        HasNewBigVer,   // 有新的大版本需要单独下载更新
        HasNewSmallVer, // 有新的热更资源版本
        NoNet,          // 无网络环境(wifi/4g皆无)
        Only4G,         // 只有4g环境
        DiskFull,       // 磁盘已满
        DiskWriteError, // 磁盘写入异常
        APKError,       // 资源包文件解析异常
        FileDownError,  // 文件下载异常
    }

    /// <summary>
    /// 游戏资源更新器，负责管理和执行游戏资源的更新流程
    /// </summary>
    public class GameResUpdater
    {
        /// <summary>
        /// 是否完成更新。
        /// </summary>
        public bool IsFinish = false;
        
        /// <summary>
        /// 资源更新控制器实例
        /// </summary>
        public ResUpdateController mGrc = null;

        /// <summary>
        /// 当前资源更新状态
        /// </summary>
        private IResUpdateState mState = null;

        /// <summary>
        /// 当前包内版本信息。
        /// </summary>
        public static ResConfig StreamResConfig { get; set; }
        /// <summary>
        /// 当前缓存版本信息。
        /// </summary>
        public static ResConfig CacheResConfig { get; set; }
        /// <summary>
        /// 服务器版本信息
        /// </summary>
        public static ResConfig ServerResConfig { get; set; }

        /// <summary>
        /// 客户端包内版本号。
        /// </summary>
        public static string StreamVer { get; set; }
        /// <summary>
        /// 更新缓存目录版本号,同时代表客户端最终版本号 主要包的版本号。
        /// </summary>
        public static string CacheVer = "1.0.0.1";
        /// <summary>
        /// 服务器下发的客户端版本号。
        /// </summary>
        public static string ServerVer { set; get; }
        
        /// <summary>
        /// App下载地址。
        /// </summary>
        public static string AppDownloadURL { get; set; }
        
        /// <summary>
        /// 整包SVN版本号。
        /// </summary>
        public static string AppSVNVer = "0";
        /// <summary>
        /// 资源SVN版本号。
        /// </summary>
        public static string ResSVNVer { set; get; }

        /// <summary>
        /// 安装包里面的原始资源信息MD5。
        /// </summary>
        public static string StreamResInfoMd5  { get; set; }
        /// <summary>
        /// 安装包里面的原始资源信息MD5路径。
        /// </summary>
        public static string StreamResInfoRealPath { get; set; }

        /// <summary>
        /// 当前资源信息MD5
        /// </summary>
        public static string CurResInfoMd5  { get; set; }
        /// <summary>
        /// 当前资源信息(res_info.txt)实际路径
        /// </summary>
        public static string CurResInfoRealPath { get; set; }

        /// <summary>
        /// 服务器资源信息(res_info.txt)MD5
        /// </summary>m
        public static string ServerResInfoMd5  { get; set; }
        /// <summary>
        /// 服务器资源信息实际路径(res_info.txt)
        /// </summary>
        public static string ServerResInfoRealPath  { get; set; }

        /// <summary>
        /// 获取客户端包内 大版本号
        /// </summary>
        public static int CurStreamBigVer => ResUpdateHelper.GetBigVersion(StreamVer);

        /// <summary>
        /// 获取缓存目录 大版本号
        /// </summary>
        public static int CurCacheBigVer => ResUpdateHelper.GetBigVersion(CacheVer);
        /// <summary>
        /// 获取服务器大版本号
        /// </summary>
        public static int CurServerBigVer => ResUpdateHelper.GetBigVersion(ServerVer);

        /// <summary>
        /// 检查大版本号是否一致
        /// </summary>
        /// <returns>如果大版本号一致或服务器版本号无效，返回true；否则返回false</returns>
        public static bool IsBigVerSame()
        {
            if (CurServerBigVer == -1)
                return true;
            return CurServerBigVer == CurStreamBigVer;
        }
        
        /// <summary>
        /// 当前（客户端包内）streaming下的版本
        /// </summary>
        public static int CurStreamResVersion => ResUpdateHelper.GetResVersion(StreamVer);
        /// <summary>
        /// 当前cache下的版本
        /// </summary>
        public static int CurCacheResVersion => ResUpdateHelper.GetResVersion(CacheVer);
        /// <summary>
        /// 服务器派发的小版本号
        /// </summary>
        public static int CurServerResVersion => ResUpdateHelper.GetResVersion(ServerVer);


        /// <summary>
        /// 当前资源版本号，不是currStreamVersion就是currCacheVersion
        /// </summary>
        public static int CurResVersion { set; get; }
        
        /// <summary>
        /// 检查小版本号是否一致
        /// </summary>
        /// <returns>如果小版本号一致或服务器版本号无效，返回true；否则返回false</returns>
        public static bool IsResVerSame()
        {
            if (CurServerResVersion == -1)
                return true;
            return CurResVersion == CurServerResVersion;
        }

        /// <summary>
        /// 初始化游戏资源更新器
        /// </summary>
        /// <param name="grc">资源更新控制器实例</param>
        public GameResUpdater(ResUpdateController grc)
        {
            IsFinish = false;
            mGrc = grc;
        }

        /// <summary>
        /// 设置资源更新状态
        /// </summary>
        /// <param name="state">要设置的更新状态</param>
        public void SetState(UpdateState state)
        {
            if (mState != null && mState.GetState() == state)
                return;

            switch (state)
            {
                case UpdateState.CheckServerState:
                    mState = new CheckServerState(this);
                    break;
                case UpdateState.CheckWebGLServerState:
                    // mState = new CheckWebGLServerState(this);
                    break;
                case UpdateState.CheckResInfo:
                    mState = new CheckResInfoState(this);
                    break;
                case UpdateState.DownloadResVersion:
                    mState = new DownloadResVersionState(this);
                    break;
                case UpdateState.DownloadResInfo:
                    mState = new DownloadResInfoState(this);
                    break;
                case UpdateState.DownloadBunles:
                    mState = new DownloadBundlesState(this);
                    break;
                case UpdateState.DownloadFinish:
                    mState = new DownloadFinishState(this);
                    break;
                case UpdateState.DownloadNewAppPackage:
                    mState = new DownloadNewAppPackage(this);
                    break;
            }
        }

        /// <summary>
        /// 获取当前资源更新状态
        /// </summary>
        /// <returns>当前更新状态</returns>
        public UpdateState GetState()
        {
            return mState.GetState();
        }

        /// <summary>
        /// 更新当前状态的处理逻辑
        /// </summary>
        public void Update()
        {
            if (mState == null || mState.GetState() == UpdateState.None)
                return;
            mState.Handle();
        }

        /// <summary>
        /// 处理网络错误
        /// </summary>
        /// <param name="state">暂停状态</param>
        /// <param name="bTwoBtn">是否显示两个按钮</param>
        /// <param name="tipsText">提示文本</param>
        /// <param name="msgContent">消息内容</param>
        /// <param name="szOkBtn">确认按钮文本</param>
        /// <param name="doConfirm">确认回调</param>
        /// <param name="doCancel">取消回调</param>
        protected void OnNetError(PauseState state, bool bTwoBtn, string tipsText, string msgContent, string szOkBtn, Action doConfirm, Action doCancel = null)
        {
            GameLog.LogError("HotUpdate [资源更新]网络出现问题，更新失败！请检查网络环境或尝试重新更新！");
            mGrc.ShowMsgBox(state, bTwoBtn, msgContent, szOkBtn, doConfirm, doCancel);
        }

        /// <summary>
        /// 处理异常错误
        /// </summary>
        /// <param name="state">暂停状态</param>
        /// <param name="bTwoBtn">是否显示两个按钮</param>
        /// <param name="tipsText">提示文本</param>
        /// <param name="msgContent">消息内容</param>
        /// <param name="szOkBtn">确认按钮文本</param>
        /// <param name="doConfirm">确认回调</param>
        /// <param name="doCancel">取消回调</param>
        protected void ExceptionError(PauseState state, bool bTwoBtn, string tipsText, string msgContent, string szOkBtn, Action doConfirm, Action doCancel = null)
        {
            GameLog.LogError("HotUpdate [资源更新]更新出现异常:" + mState.ToString() + "," + msgContent + "");
            if (string.IsNullOrEmpty(tipsText))
                mGrc.SetProgressText(tipsText);
            mGrc.ShowMsgBox(state, bTwoBtn, msgContent, szOkBtn, doConfirm, doCancel);
        }

        /// <summary>
        /// 处理警告信息
        /// </summary>
        /// <param name="state">暂停状态</param>
        /// <param name="bTwoBtn">是否显示两个按钮</param>
        /// <param name="tipsText">提示文本</param>
        /// <param name="msgContent">消息内容</param>
        /// <param name="szOkBtn">确认按钮文本</param>
        /// <param name="doConfirm">确认回调</param>
        /// <param name="doCancel">取消回调</param>
        protected void WarningInfo(PauseState state, bool bTwoBtn, string tipsText, string msgContent, string szOkBtn, Action doConfirm, Action doCancel = null)
        {
            GameLog.LogWarning("[资源更新]警告信息:" + mState.ToString() + "," + msgContent + "");
            mGrc.ShowMsgBox(state, bTwoBtn, msgContent, szOkBtn, doConfirm, doCancel);
        }
        
        /// <summary>
        /// 显示消息框
        /// </summary>
        /// <param name="state">暂停状态</param>
        /// <param name="tipsText">提示文本</param>
        /// <param name="msgContent">消息内容</param>
        /// <param name="doConfirm">确认回调</param>
        /// <param name="doCancel">取消回调</param>
        public void ShowMsgBox(PauseState state, string tipsText, string msgContent, Action doConfirm, Action doCancel = null)
        {
            //速度重置
            mGrc.ResetSpeed();
            bool bTwoBtn = (doCancel != null);
            string szOkBtn = ConfigLocalDefault.Get(GlobalLocalDefine.OK);
            switch (state)
            {
                case PauseState.CannotConnect:
                    {
                        OnNetError(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                case PauseState.ServerConfigError:
                    {
                        ExceptionError(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                case PauseState.NoNet:
                    {
                        WarningInfo(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                case PauseState.HasNewBigVer:
                    {
                        WarningInfo(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                case PauseState.HasNewSmallVer:
                    {
                        WarningInfo(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                case PauseState.Only4G:
                    {
                        WarningInfo(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                case PauseState.DiskFull:
                case PauseState.DiskWriteError:
                case PauseState.FileDownError:
                    {
                        ExceptionError(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                case PauseState.APKError:
                    {
                        ExceptionError(state, bTwoBtn, tipsText, msgContent, szOkBtn, doConfirm, doCancel);
                    }
                    break;
                default:
                    break;
            }
            GameLog.Info("HotUpdate ShowMsgBox:" + state + ", " + msgContent);
        }

    
        /// <summary>
        /// 获取资源信息的完整路径(真实的-文件的全目录)
        /// </summary>
        /// <param name="resInfoMd5">资源信息的MD5值</param>
        /// <returns>完整的资源信息路径</returns>
        public static string GetRealResInfo(string resInfoMd5)
        {
            return ResUpdateHelper.ResName + "/res_info_" + resInfoMd5 + ResUpdateHelper.ResExFileName;
        }

        public void QuitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // 编辑器下不仅需要停止Application，还需要停止编辑器的运行
#endif
        }
    }
}
