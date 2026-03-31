// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResUtility.cs
// Time:        2022-03-28 11:08:47
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResUtility
// ========================================================================

using System;
using System.Collections;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFramework.SDK;
using UnityEngine;

namespace GameFramework.Core
{
    public static class ResUtility
    {
        private static string s_StreamingAssetsPath;
        private static string s_StreamingAssetsResPath;

        private static string s_PersistentDataPath;
        private static string s_PersistentDataResPath;

        public static string StreamingAssetsPath
        {
            get
            {
                return s_StreamingAssetsPath ?? (s_StreamingAssetsPath = PlatformMgr.Inst.GetStreamAssetsPath());
            }
        }

        public static string StreamingAssetsResPath
        {
            get
            {
                return s_StreamingAssetsResPath ?? (s_StreamingAssetsResPath = string.Format("{0}{1}/", StreamingAssetsPath, GetResDir()));
            }
        }

        public static string PersistentDataPath
        {
            get
            {
                return s_PersistentDataPath ?? (s_PersistentDataPath = PlatformMgr.Inst.GetPersistentDataPath());
            }
            set
            {
                s_PersistentDataPath = value;
            }
        }

        public static string PersistentDataResPath
        {
            get
            {
                return s_PersistentDataResPath ?? (s_PersistentDataResPath = string.Format("{0}{1}/", PersistentDataPath, GetResDir()));
            }
            set
            {
                s_PersistentDataResPath = value;
            }
        }

        /// <summary>
        /// 读取包体里面非Bundle路径。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetStreamingAssetsPath(string fileName)
        {
            return Utility.Text.Format("{0}{1}", StreamingAssetsPath, fileName);
        }

        /// <summary>
        /// 获取包体里面Bundle路径。
        /// </summary>
        /// <param name="resName"></param>
        /// <returns></returns>
        public static string GetStreamingAssetsResPath(string resName)
        {
            return Utility.Text.Format("{0}{1}", StreamingAssetsResPath, resName);
        }

        /// <summary>
        /// 获取本地包非Bundle路径。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetPersistentDataPath(string fileName)
        {
            return Utility.Text.Format("{0}{1}", PersistentDataPath, fileName);
        }

        /// <summary>
        /// 获取补丁包Bundle路径。
        /// </summary>
        /// <param name="resName"></param>
        /// <returns></returns>
        public static string GetPersistentDataResPath(string resName)
        {
            return Utility.Text.Format("{0}{1}", PersistentDataResPath, resName);
        }

        /// <summary>
        /// 获取资源真实名称。
        /// </summary>
        /// <param name="bundleKey"></param>
        /// <returns></returns>
        public static string GetResName(string bundleKey)
        { 
            return GameRes.Loader.Manifest.GetBundleInfoByName(bundleKey).GetPath();
        }

        /// <summary>
        /// 获取AssetBundle路径。
        /// </summary>
        /// <param name="bundlePath"></param>
        /// <returns></returns>
        public static string GetPersistentDataOrStreamingAssetResPath(string bundlePath)
        {
            string persistentAssetBundlePath = Utility.Text.Format("{0}{1}", PersistentDataResPath, bundlePath);
            if (File.Exists(persistentAssetBundlePath))
            {
                return persistentAssetBundlePath;
            }
            return GetStreamingAssetsResPath(bundlePath);
        }
        
        /// <summary>
        /// 获取资源依赖配置文件。
        /// </summary>
        /// <param name="manifestHash"></param>
        /// <returns></returns>
        public static string GetResManifest(string manifestHash)
        {
            return Utility.Text.Format("{0}_{1}{2}", Context.PlatformTypeName.ToLower(), manifestHash, GDef.BundleSuffix);
        }

        /// <summary>
        /// 读取持久化或本地目录文件为字节流。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] ReadPersistentDataOrStreamingAssetsResFile(string fileName)
        {
            return ResConst.IsStreamingOnly ? ReadStreamingAssetsResFile(fileName) : ReadPersistentDataResFile(fileName) ?? ReadStreamingAssetsResFile(fileName);
        }

        /// <summary>
        /// 读取持久化或本地目录文件String。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string ReadPersistentDataOrStreamingAssetsResString(string fileName)
        {
            byte[] bytes = ReadPersistentDataOrStreamingAssetsResFile(fileName);
            if (bytes == null)
            {
                return null;
            }
            return Encoding.UTF8.GetString(bytes);
        } 

        /// <summary>
        /// 读取本地文件为字节流。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] ReadStreamingAssetsResFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                Debug.LogError("fileName is null");
                return null;
            }
            string filePath = GetStreamingAssetsResPath(fileName);
            return PlatformMgr.Inst.ReadFile(filePath);
        }

        /// <summary>
        /// 读取持久化目录文件为JsonObject。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] ReadPersistentDataResFile(string fileName)
        {
            return ResLoader.LoadFile(GetPersistentDataResPath(fileName));
        }

        /// <summary>
        /// 读取持久化目录文件为string。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string ReadPersistentDataResString(string fileName)
        {
            byte[] bytes = ReadPersistentDataResFile(fileName);
            if (bytes == null)
            {
                return null;
            }
            return Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// 读取本地文件为字节流。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] ReadStreamingAssetsFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                Debug.LogError("fileName is null");
                return null;
            }
            string filePath = GetStreamingAssetsResPath(fileName);
            return PlatformMgr.Inst.ReadFile(filePath);
        }
        
        /// <summary>
        /// 读取本地文件为字节流。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string ReadStreamingAssetsString(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                Debug.LogError("fileName is null");
                return null;
            }
            byte[] bytes = ReadStreamingAssetsFile(fileName);
            return Encoding.UTF8.GetString(bytes);
        }
        
        /// <summary>
        /// 读取本地文件为字节流。
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="callBack"></param>
        public static void ReadStreamingAssetsFileAsync(string fileName, Action<byte[]> callBack)
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                string filePath = GetStreamingAssetsPath(fileName);
                ResLoader.LoadFileAsync(filePath, (request) =>
                {
                    callBack?.Invoke(request.isDone ? request.bytes : null);
                });
            }
            else
            {
                byte[] bytes = PlatformMgr.Inst.ReadFile(fileName);
                callBack?.Invoke(bytes);
            }
        }

        /// <summary>
        /// 读取本地文件为字节流。
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="callBack"></param>
        public static void ReadStreamingAssetsStringAsync(string fileName, Action<string> callBack)
        {
            ReadStreamingAssetsFileAsync(fileName, (bytes) =>
            {
                callBack?.Invoke(bytes != null ? Encoding.UTF8.GetString(bytes) : null);
            });
        }
        
        /// <summary>
        /// 读取持久化目录文件为JsonObject。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] ReadPersistentDataFile(string fileName)
        {
            return ResLoader.LoadFile(GetPersistentDataPath(fileName));
        }

        /// <summary>
        /// 读取持久化目录文件为string。
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string ReadPersistentDataString(string fileName)
        {
            byte[] bytes = ReadPersistentDataFile(fileName);
            if (bytes == null)
            {
                return null;
            }
            return Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// 加载资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        public static IEnumerator LoadAssetAsync(string assetPath, Action<ResAssetResult> callback)
        {
            bool isDone = false;
            GameRes.LoadAssetAsync(assetPath, (result) =>
            {
                callback?.Invoke(result);
                isDone = true;
            });
            while (!isDone)
            {
                yield return null;
            }
        }
        
        /// <summary>
        /// 获取场景名称。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        public static string GetSceneName(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                GameLog.LogError("Scene asset name is invalid.");
                return null;
            }

            int sceneNamePosition = assetPath.LastIndexOf('/');
            if (sceneNamePosition + 1 >= assetPath.Length)
            {
                GameLog.LogError("Scene asset name '{0}' is invalid.", assetPath);
                return null;
            }

            string sceneName = assetPath.Substring(sceneNamePosition + 1);
            sceneNamePosition = sceneName.LastIndexOf(".unity");
            if (sceneNamePosition > 0)
            {
                sceneName = sceneName.Substring(0, sceneNamePosition);
            }
            return sceneName;
        }

        public static string GetAppConfigName()
        {
            return "app_config.json";
        }

        public static string GetPreloadConfigName()
        {
            return "preloadlist.json";
        }

        public static string GetPreloadCustomConfigName()
        {
            return "preloadcustomlist.json";
        }

        public static string GetResConfigName()
        {
            return "res_config.json";
        }

        public static string GetResDir()
        {
            return "res";
        }

        public static string GetBundleDir()
        {
            return "res/bundle";
        }
    }
}
