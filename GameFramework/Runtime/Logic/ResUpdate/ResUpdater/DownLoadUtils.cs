// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ConfigVersion.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: ConfigVersion 资源更新配置类
// ========================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using GameFramework.Logic;
using LitJson;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Logic
{
    /// <summary>
    /// 配置版本信息类
    /// </summary>
    public class ConfigVersion
    {
        /// <summary>
        /// 版本字符串
        /// </summary>
        public string versionStr;
        /// <summary>
        /// MD5校验值
        /// </summary>
        public string md5Str;
        /// <summary>
        /// 资源映射文件MD5 
        /// </summary>
        public string manifestMd5Str;
        
        /// <summary>
        /// SVN版本号
        /// </summary>
        public string svnVersionStr;
    }

    /// <summary>
    /// 下载工具类，提供资源版本配置和资源文件信息的解析功能
    /// </summary>
    public class DownLoadUtils
    {
        /// <summary>
        /// 从文件路径，获取version 的配置信息
        /// </summary>
        /// <param name="dataStr">包含版本信息的文件路径</param>
        /// <returns>解析后的ConfigVersion对象</returns>
        public static ConfigVersion GetConfigVersion(string dataStr)
        {
            if (string.IsNullOrEmpty(dataStr))
            {
                GameLog.LogError("【HotUpdate】 【资源下载】GetResConfig: dataStr参数为空");
                return null;
            }

            ResConfig resConfig = Utility.Json.ToObject<ResConfig>(dataStr);
            ConfigVersion retData = new ConfigVersion
            {
                    versionStr = resConfig.GetVersionStr(),
                    svnVersionStr = resConfig.SVNVersion,
                    md5Str = resConfig.ResInfoMd5,
                    manifestMd5Str = resConfig.ManifestMd5
            };
            return retData;
        }

        // /// <summary>
        // /// 从字节数组，获取version 的配置信息
        // /// </summary>
        // /// <param name="data">包含版本信息的字节数组</param>
        // /// <returns>解析后的ConfigVersion对象</returns>
        // public static ConfigVersion GetConfigVersion(byte[] data)
        // {
        //     if (data == null || data.Length == 0)
        //     {
        //         GameLog.LogError("【HotUpdate】 【资源下载】GetConfigVersion: data参数为空或长度为0");
        //         return null;
        //     }
        //
        //     ConfigVersion retData = null;
        //     using (MemoryStream ms = new MemoryStream(data))
        //     {
        //         using (StreamReader sr = new StreamReader(ms))
        //         {
        //             retData = GetConfigVersion(sr);
        //         }
        //     }
        //
        //     return retData;
        // }


        /// <summary>
        /// 从指定路径和编码，获取version 的配置信息
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="encoding">文件编码</param>
        /// <returns>解析后的ConfigVersion对象</returns>
        public static ConfigVersion GetConfigVersion(string path, Encoding encoding)
        {
            if (string.IsNullOrEmpty(path))
            {
                GameLog.LogError("HotUpdate 【资源下载】GetConfigVersion: path参数为空");
                return null;
            }

            if (encoding == null)
            {
                GameLog.LogError("HotUpdate 【资源下载】GetConfigVersion: encoding参数为空");
                return null;
            }

            ConfigVersion retData = null;
            using (StreamReader sr = new StreamReader(path, encoding))
            {
                retData = GetConfigVersion(sr);
            }
            return retData;
        }

        /// <summary>
        /// 从StreamReader对象解析 versionConfig 版本配置信息  
        /// </summary>
        /// <param name="sr">StreamReader对象</param>
        /// <returns>解析后的ConfigVersion对象</returns>
        public static ConfigVersion GetConfigVersion(StreamReader sr)
        {
            ConfigVersion configVersion = null;
            string majorVersion = "", appVersion = "", minorVersion = "", patchVersion = "", svnVersion = "", resInfoMd5 = "";
            
            while (!sr.EndOfStream)
            {
                string lineText = sr.ReadLine();
                // 跳过空行
                if (lineText == string.Empty)
                {
                    continue;
                }
                // 清理行首尾空格和特殊字符
                string trimmedLine = lineText.Trim().Trim('{', '}', ',');
                if (string.IsNullOrEmpty(trimmedLine)) continue;
                // 按冒号分割键值对（处理键名可能带引号的情况）
                string[] keyValue = trimmedLine.Split(new[] { ':' }, 2);
                if (keyValue.Length != 2) continue;
                
                string key = keyValue[0].Trim().Trim('"'); // 提取键名（去除引号和空格）
                string value = keyValue[1].Trim().Trim('"'); // 提取值（去除引号和空格）
                
                // 根据键名匹配并赋值
                switch (key)
                {
                    case "MajorVersion":
                        majorVersion = value;
                        break;
                    case "AppVersion":
                        appVersion = value;
                        break;
                    case "MinorVersion":
                        minorVersion = value;
                        break;
                    case "PatchVersion":
                        patchVersion = value;
                        break;
                    case "SVNVersion":
                        svnVersion = value;
                        break;
                    case "ResInfoMd5":
                        resInfoMd5 = value;
                        break;
                }
            }
            
            // 构造版本字符串（模仿原ResConfig.GetVersionStr()的组合逻辑）
            string versionStr = $"{majorVersion}.{appVersion}.{minorVersion}.{patchVersion}";

            // 返回解析后的配置对象
            return new ConfigVersion
            {
                versionStr = versionStr,
                svnVersionStr = svnVersion,
                md5Str = resInfoMd5
            };
        }

        /// <summary>
		/// 资源 列表 的配置信息
        /// 从字节数组填充资源文件信息列表
        /// </summary>
        /// <param name="dataStr">包含资源信息的字节数组</param>
        public static ResInfoConfig GetResFileInfos(string dataStr)
        {
            return JsonMapper.ToObject<ResInfoConfig>(dataStr);
        }
        
        /// <summary>
        /// 资源 列表 的配置信息
        /// 从字节数组填充资源文件信息列表
        /// </summary>
        /// <param name="dataBuff">包含资源信息的字节数组</param>
        public static ResInfoConfig GetResFileInfos(byte[] dataBuff)
        {
            return JsonMapper.ToObject<ResInfoConfig>(Encoding.UTF8.GetString(dataBuff));
        }

        /// <summary>
        /// 从指定路径和编码获取资源文件信息列表,version 的配置信息
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="encoding">文件编码</param>
        /// <returns>资源文件信息列表</returns>
        public static ResInfoConfig GetResFileInfosByPath(string path, Encoding encoding)
        {
            string str = File.ReadAllText(path, encoding);
            return JsonMapper.ToObject<ResInfoConfig>(str);
        }

        /// <summary>
        /// 初始化缓存的版本和资源MD5信息
        /// </summary>
        public static void InitCacheVersionAndResMd5()
        {
            if (ResUpdateHelper.cacheResFileInfoMap.Count > 1)
            {
                return;
            }
            // 2,读取客户端本地缓存的res_version.txt
            string cacheVerFile = ResUpdateHelper.ResCachePath + ResUpdateHelper.resVersionFile;
            GameLog.Info("【HotUpdate】 DownloadFinishState CheckCacheResFileInfoMap 11111 cacheVerFile:" + cacheVerFile);
            ConfigVersion configVersion;
            if (File.Exists(cacheVerFile))
            {
                GameLog.Info("【HotUpdate】 DownloadFinishState CheckCacheResFileInfoMap 22222 cacheVerFile:" + cacheVerFile);
                configVersion = GetConfigVersion(cacheVerFile, Encoding.Default);
                if (configVersion != null)
                {
                    GameResUpdater.ResSVNVer = configVersion.svnVersionStr;
                    GameResUpdater.CacheVer = configVersion.versionStr;
                    GameLog.Info("【HotUpdate】 缓存目录version:" + GameResUpdater.CurResVersion + ", md5:" + configVersion.md5Str);
                    string cacheResListFile = ResUpdateHelper.ResCachePath + ResUpdateHelper.GetPlatformStr() + "/res_info_"  + configVersion.md5Str + ResUpdateHelper.ResExFileName;
                    if (File.Exists(cacheResListFile))
                    {
                        ResInfoConfig resFileInfos = GetResFileInfosByPath(cacheResListFile, Encoding.Default);
                        ResUpdateHelper.SetNewestResInfo(resFileInfos);
                    }
                    else
                    {
                        //无法获得本地缓存版本信息
                        GameLog.LogError("【HotUpdate】 【资源下载】解析本地cache中 [" + cacheVerFile + "]异常！！！");
                    }
                }
            }
        }
        /// <summary>
        /// 获取WebGL平台的新资源信息
        /// </summary>
        /// <param name="serverMs5">服务器MD5值</param>
        /// <returns>协程枚举器</returns>
        public static IEnumerator WebGlNewResInfo(string serverMs5)
        {
            string streamInfoFile = ResUpdateHelper.GetFileResStreamURL(ResUpdateHelper.ResName + "/" + serverMs5);
            //1,解析安装包内的res_info.txt内容
            GameLog.Info("HotUpdate 解析安装包内的res_info.txt内容 CheckNewResInfo::" + streamInfoFile);
            using (UnityWebRequest wwwLocalResInfo = UnityWebRequest.Get(streamInfoFile))
            {
                wwwLocalResInfo.timeout = GameUtil.WebRequestTimeOutSecond;
                wwwLocalResInfo.SendWebRequest();
                while (!wwwLocalResInfo.isDone)
                {
                    yield return null;
                }
                if (!string.IsNullOrEmpty(wwwLocalResInfo.error))
                {
                    // SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListParseFailure);
                    ShowDownloadErrorNotice();
                    yield break;
                }
                // SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.VersionListUpdateSuccess);
                ResUpdateHelper.StreamResInfo = GetResFileInfos(wwwLocalResInfo.downloadHandler.data);
                ResUpdateHelper.SetNewestResInfo(ResUpdateHelper.StreamResInfo);
            }
        }
        
        /// <summary>
        /// 文件下载报错提示 重新来
        /// </summary>
        public static void ShowDownloadErrorNotice()
        {
            if (ResUpdateController.Inst != null)
            {
                //GameResUpdateControler.Inst.ShowMsgBox(PauseState.FileDownError, false, "下载的资源文件不正确，请重启客户端。", "确认", () =>
                ResUpdateController.Inst.ShowMsgBox(PauseState.FileDownError, false, "The downloaded resource file is incorrect. Please restart the client.", "OK", () =>
                {
                    // WXUtils.Ins.ResetStartGame();
                    Application.Quit();
                },null);
            }
        }

        /// <summary>
        /// 文件下载报错提示1 重新来
        /// </summary>

        public static void ShowDownloadErrorNotice1()
        {
            if (GlobalFieldDefine.NewGuiding)
            {
                ShowDownloadErrorNotice();
            }
        }

        /// <summary>
        /// 文件下载报错提示 重新来
        /// </summary>
        public static void ShowDownloadErrorNotice2()
        {
            if (ResUpdateController.Inst != null)
            {
                // GameResUpdateControler.Inst.ShowMsgBox(PauseState.FileDownError, false, "下载的资源文件不正确，请重启客户端。", "确认", () =>
                ResUpdateController.Inst.ShowMsgBox(PauseState.FileDownError, false, "The downloaded resource file is incorrect. Please restart the client", "OK", () =>
                {
                    Application.Quit();
                },null);
            }
        }
        /// <summary>
        /// WX CheckSession  已經過期了
        /// </summary>
        public static void ShowSessionTimeOutErrorNotice()
        {
            if (ResUpdateController.Inst != null)
            {
                // GameResUpdateControler.Inst.ShowMsgBox(PauseState.FileDownError, false, "登录已过期，请重新进入游戏", "确认", () =>
                ResUpdateController.Inst.ShowMsgBox(PauseState.FileDownError, false, "Login has expired, please re-enter the game", "OK", () =>
                {
                    Application.Quit();
                },null);
            }
        }
        /// <summary>
        /// 初始化包版本和资源MD5信息
        /// </summary>
        /// <returns>协程枚举器</returns>
        public static IEnumerator InitPackageVersionAndResMd5()
        {
#if UNITY_SERVER
            yield break;
#endif
            if (ResUpdateHelper.cacheResFileInfoMap.Count > 1)
            {
                yield break;
            }
            
            //1,读取安装包内的res_version.txt
            // string streamVerFile = ResUpdateHelper.StreamingAssetsURL + ResUpdateHelper.resVersionFile;
            // GameLog.Log("HotUpdate DownloadFinishState CheckCacheResFileInfoMap 111streamVerFile:" + streamVerFile);
//             byte[] buffer = ResUtility.ReadStreamingAssetsFile(ResUpdateHelper.resVersionFile);
//             GameLog.Log("HotUpdate InitPackageVersionAndResMd5 DownloadFinishState CheckCacheResFileInfoMap222 streamVerFile:" + ResUpdateHelper.resVersionFile);
//             ConfigVersion configVersion = DownLoadUtils.GetConfigVersion(buffer);
//             if (configVersion != null)
//             {
//                 GameResUpdater.StreamVer = configVersion.versionStr;
//                 GameResUpdater.AppSVNVer = configVersion.svnVersionStr;
//                 GameResUpdater.CacheVer = GameResUpdater.StreamVer;
//                 GameLog.Log("HotUpdate InitPackageVersionAndResMd5 version:" + GameResUpdater.StreamVer + ", md5:" + configVersion.md5Str + ",,," + GameResUpdater.AppSVNVer);
// #if UNITY_EDITOR
//                 // yield break;
// #endif
//                 string cacheResListFile = ResUpdateHelper.StreamingAssetsURL + ResUpdateHelper.GetPlatformStr() + "/" + configVersion.md5Str + ResUpdateHelper.ResExFileName;
//                 using (UnityWebRequest wwwLocalResInfo1 = UnityWebRequest.Get(cacheResListFile))
//                 {
//                     wwwLocalResInfo1.timeout = GameUtil.WebRequestTimeOutSecond;
//                     yield return wwwLocalResInfo1.SendWebRequest();
//                     while (!wwwLocalResInfo1.isDone)
//                     {
//                         yield return null;
//                     }
//                     if (!string.IsNullOrEmpty(wwwLocalResInfo1.error))
//                     {
//                         GameLog.LogError("HotUpdate 【资源下载】 加载解析Streaming中的 [" + cacheResListFile + "] 文件异常！！！" +
//                                          wwwLocalResInfo1.error);
//                         yield break;
//                     }
//                 
//                     List<ResFileInfo> resFileInfos =
//                         DownLoadUtils.GetResFileInfos(
//                             Encoding.Default.GetBytes(wwwLocalResInfo1.downloadHandler.text));
//                     GameLog.Log("HotUpdate InitPackageVersionAndResMd5::111111111111");
//                     ResUpdateHelper.SetNewestResInfo(resFileInfos);
//                 }
//             }
            
            // using (UnityWebRequest wwwLocalResInfo = UnityWebRequest.Get(streamVerFile))
            // {
            //     wwwLocalResInfo.timeout = GameUtil.WebRequestTimeOutSecond;
            //     wwwLocalResInfo.SendWebRequest();
            //     while (!wwwLocalResInfo.isDone)
            //     {
            //         yield return null;
            //     }
            //     if (!string.IsNullOrEmpty(wwwLocalResInfo.error))
            //     {
            //         GameLog.LogError("HotUpdate 【资源下载】 加载解析Streaming中的 [" + streamVerFile + "] 文件异常！！！" + wwwLocalResInfo.error);
            //         ShowDownloadErrorNotice();
            //         yield break;
            //     }
            // }
        }
    }
}