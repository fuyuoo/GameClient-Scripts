// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DownloadFinishState.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: DownloadFinishState 资源下载完成状态。
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Core;
using GameFramework.SDK;

namespace GameFramework.Logic
{
    /// <summary>
    /// 下载完成状态类，处理资源更新完成后的逻辑
    /// </summary>
    public class DownloadFinishState : IResUpdateState
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">游戏资源更新器上下文</param>
        public DownloadFinishState(GameResUpdater context) : base(context)
        {
            emState = UpdateState.DownloadFinish;
        }
    
        /// <summary>
        /// 处理下载完成后的状态逻辑
        /// </summary>
        public override void Handle()
        {
            if (bWorking) 
                return;
            bWorking = true;

            mResUpdater.mGrc.SetProgress(1.0f);
            ResUpdateHelper.CheckMD5Count--;
            GameLog.Info("【HotUpdate】 版本更新完毕, ResUpdateHelper.CheckMD5Count = " + ResUpdateHelper.CheckMD5Count);
            if (ResUpdateHelper.IsResUpdateValid)
            {
                GameLog.Info("【HotUpdate】 更新流程开启中：");
                if (ResUpdateHelper.CheckMD5Count > 0)
                {
                    GameLog.Info("【HotUpdate】 冲走更新流程，剩余更新流程次数：" + ResUpdateHelper.CheckMD5Count);
                    bWorking = false;// 重置update进入标记。
                    ResUpdateHelper.Reset();//先重置ResUpdateHelper内部缓存数据，然后再重新走更新流程。
                    mResUpdater.SetState(UpdateState.CheckServerState);
                }
                else
                {
                    GameLog.Info("【HotUpdate】 尝试更新流程次数耗尽：进入游戏前，对dll版本文件，版本号文件等 进行一次校验, ResUpdateHelper.CheckMD5Count = " + ResUpdateHelper.CheckMD5Count);
                    bool isDllOk = CheckDLLMD5AndResInfoVer();
                    if (isDllOk)
                    {
                        GameLog.Info("【HotUpdate】 校验完毕，整个更新流程结束，准备进入游戏");
                        // 更新完毕，切换场景
                        LoadInitScene();
                    }
                    else
                    {
                        if (GameResUpdater.StreamVer.EndsWith("2"))
                        {
                            //频繁出包的时候。有些包不想维护更新
                            //以 尾号  2  不更新资源。  直接进游戏。 包里的资源是全的
                            LoadInitScene();//包内版本尾号是2，直接进入游戏。
                        }
                        else
                        {
                            GameLog.Info("【HotUpdate】 游戏校验失败，清空Res目录，重新下载资源！");
                            ResUpdateHelper.DeleteFolder(ResUpdateHelper.ResCachePath);// 删除Res缓存目录
                            // 更新的资源存在问题，需要重新更新！
                            string msgStr = ConfigLocalDefault.Get(GlobalLocalDefine.RES_UPDATE_ISSUES);
                            mResUpdater.ShowMsgBox(PauseState.APKError, "", msgStr, () =>
                            {
                                //重新走一次更新流程
                                ResUpdateHelper.CheckMD5Count++;//版本遇到问题不匹配了，更新次数加1
                                bWorking = false;// 重置update进入标记。
                                ResUpdateHelper.Reset();//先重置ResUpdateHelper内部缓存数据，然后再重新走更新流程。
                                mResUpdater.SetState(UpdateState.CheckServerState);
                            });
                        }
                    }
                }
            }
            else
            {
                GameLog.Info("【HotUpdate】 禁用更新流程，直接进入游戏");
                bWorking = false;
            }
        }
    
        /// <summary>
        /// 检查下载的Dll的MD5是否正确,resinfo和resVer是否正确，不正确的话会清空整个res目录并重新走下载流程
        /// </summary>
        /// <returns>检查结果，true表示检查通过，false表示检查失败</returns>
        private bool CheckDLLMD5AndResInfoVer()
        {
            bool isOk = true;
            // ResFileInfo resFileInfo = null;
            // string localDllMD5 = "";
            // //GameLog.Info("HotUpdate serverResInfo = " + ResUpdateHelper.serverResInfo.Count);
            // //GameLog.Info("HotUpdate cacheResInfo = " + ResUpdateHelper.cacheResInfo.Count);
            // //GameLog.Info("HotUpdate streamResInfo = " + ResUpdateHelper.streamResInfo.Count);
            // //GameLog.Info("HotUpdate cacheFileList = " + ResUpdateHelper.cacheFileList.Count);
            // // 尝试获取server的资源配置文件中的dll的MD5，如果没有更新操作（没下载过server的resinfo文件）就获取本地资源配置文件获取dll的MD5.
            //
            // if (ResUpdateHelper.ServerResInfo.GetCount() > 0)
            // {
            //     var serverDllFileInfo = ResUpdateHelper.ServerResInfo.ResInfoList.Find((item) => item.Path == "code/cystarroad");
            //     if (serverDllFileInfo != null)
            //     {
            //         resFileInfo = serverDllFileInfo;
            //         GameLog.Info("【HotUpdate】 serverdllMD5  data MD5 1 = " + resFileInfo.Md5);
            //     }
            // }
            // else
            // {
            //     DownLoadUtils.InitCacheVersionAndResMd5();
            //     if (ResUpdateHelper.CacheResInfo.GetCount() > 0)
            //     {
            //         foreach (var fileInfo in ResUpdateHelper.CacheResInfo.ResInfoList)
            //         {
            //             if (fileInfo.Path.EndsWith("Code/CyStarRoad"))
            //             {
            //                 resFileInfo = fileInfo;
            //                 GameLog.Info("【HotUpdate】 serverdllMD5  data MD5 2 = " + resFileInfo.Md5);
            //                 break;
            //             }
            //         }
            //     }
            // }
            // // 如果 服务器和本地都没有更新过dll，那么直接返回true，回去读取包内的dll。
            // if (resFileInfo != null)
            // {
            //     // 获取本地dll文件并计算其MD5
            //     var path = ResUpdateHelper.ResCachePath + resFileInfo.GetRealPath();
            //     if (System.IO.File.Exists(path))
            //     {
            //         var hashedDataBytes = System.IO.File.ReadAllBytes(path);
            //         System.Text.StringBuilder tmp = new System.Text.StringBuilder();
            //         using (System.Security.Cryptography.MD5CryptoServiceProvider md5Hasher = new System.Security.Cryptography.MD5CryptoServiceProvider())
            //         {
            //             hashedDataBytes = md5Hasher.ComputeHash(hashedDataBytes);
            //             for (int k = 0; k < hashedDataBytes.Length; k++)
            //             {
            //                 tmp.Append(hashedDataBytes[k].ToString("x2"));
            //             }
            //         }
            //         localDllMD5 = tmp.ToString();
            //         GameLog.Info("【HotUpdate】 serverdllMD5 = " + resFileInfo.Md5 + ", localdllMD5 = " + localDllMD5);
            //         // 比较 服务器的dll的MD5与本地计算出来的MD5是否一致
            //         if (!string.IsNullOrEmpty(localDllMD5))
            //             isOk = resFileInfo.Md5 == localDllMD5;
            //     }
            //     else
            //     {
            //         isOk = false;// 更新下来的资源列表中有dll的MD5，但是没有找到下载下来的dll文件（可能被删除）
            //     }
            // }
            // GameLog.Info("【HotUpdate】 Data MD5 校验结果： " + isOk);
            // if (isOk == false) 
            //     return false; // md5校验失败，直接返回，跳过后续检查

            // 检查版本文件是否存在 ：res_version.txt 以及 res_info.txt（暂时只能校验本地文件，这里应该去服务器获取最新的文件）
            var localResVersionTxtPath = ResUpdateHelper.ResCachePath + ResUpdateHelper.resVersionFile;
            var localResInfoTxtPath = ResUpdateHelper.ResCachePath + GameResUpdater.CurResInfoRealPath;
            var platformFolder = ResUpdateHelper.ResCachePath + ResUpdateHelper.GetPlatformStr();
            if (File.Exists(localResVersionTxtPath))
            {
                isOk = File.Exists(localResInfoTxtPath); // 客户端下有res_version.txt 就必须有res_info.txt
                GameLog.Info("【HotUpdate】 isOK1 = " + isOk);
            }
            else if (File.Exists(localResInfoTxtPath))
            {
                isOk = false; // 只有res_info.txt 没有 res_version.txt 也是错误的
                GameLog.Info("【HotUpdate】 isOK2 = " + isOk);
            }
            return isOk;
        }
        
        /// <summary>
        /// 异步加载主场景。
        /// </summary>
        private void LoadInitScene()
        {
            GameLog.Info("【HotUpdate】 LoadInitScene, ResUpdateHelper.CheckMD5Count = " + ResUpdateHelper.CheckMD5Count);
            mResUpdater.mGrc.IEnumeratorDealFun(AllCompleteEnterLoginScene());
        }
    
        /// <summary>
        /// 所有更新完成后进入登录场景的协程。
        /// </summary>
        /// <returns>协程迭代器</returns>
        private IEnumerator AllCompleteEnterLoginScene()
        {
            DownLoadUtils.InitCacheVersionAndResMd5();
            yield return DownLoadUtils.InitPackageVersionAndResMd5();

            GameLog.Info("【HotUpdate】 LoadInitScene, ResUpdateHelper.CheckMD5Count = " + ResUpdateHelper.CheckMD5Count);
            mResUpdater.mGrc.SetProgress(1.0f);

            // 进游戏前，清空下载目录
            if (Directory.Exists(DownloadNewAppPackage.DownloadFolder))
                Directory.Delete(DownloadNewAppPackage.DownloadFolder, true);

            SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.ResourceUpdateSuccess);
            
            // ProcedureResUpdate 流程继续
            mResUpdater.IsFinish = true;
        }
    }
}
