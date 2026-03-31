// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedureCheckCache.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedureCheckCache 缓存检查。
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using GameFramework.Core;
using UnityEngine;
using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Logic
{
    /// <summary>
    /// 应用检查。
    /// </summary>
    public class ProcedureCheckCache : GameFramework.Logic.ProcedureAbsBase
    {
        private bool m_IsDone = false;
        
        public override bool IsNative
        {
            get
            {
                return false;
            }
        }

        private string VerCachePath
        {
            get
            {
                return Path.Combine(Application.persistentDataPath, "ver");
            }
        }

        protected override void OnEnter(ProcedureOwner procedureOwner)
        {
            base.OnEnter(procedureOwner);

            m_IsDone = false;
            
            // 1：直接读取应用版本号信息。
            string appVerStr = Application.version;
            // 2：读取本地可读写目录下的ver.txt中的 app版本号（此文件会在第一次启动后生成）
            string persistentVerPath = Path.Combine(VerCachePath, "ver.txt");//本地可读写缓存目录下的ver.txt路径;
            // 3：比较两个版本号，确定是否需要删除缓存
            if (File.Exists(persistentVerPath))
            {
                string oldVerStr = File.ReadAllText(persistentVerPath);//读取缓存的版本号文本
                if (oldVerStr != appVerStr) // 如果包内的APP版本跟本地缓存APP版本不一致,清空缓存，写入新版本号。
                {
                    GameLog.Info("[Version] 客户端版本不匹配，清空缓存，重写ver.txt");
                    DeleteUpdateResFolder();// 清空本地缓存
                    File.WriteAllText(persistentVerPath, appVerStr);//将包内的版本号作为新版本号写入本地缓存文件ver.txt中去
                }
            }
            else
            {
                GameLog.Info("[Version] 缺少ver.txt，清空缓存，生成ver.txt");
                DeleteUpdateResFolder();// 清空本地缓存
                File.WriteAllText(persistentVerPath, appVerStr);//将包内的版本号作为新版本号写入本地缓存文件ver.txt中去
            }

            m_IsDone = true;
        }

        protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
        {
            base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);

            if (m_IsDone)
            {
                ChangeState<ProcedureInitSDK>(procedureOwner);
            }
        }
        
        private void DeleteUpdateResFolder()
        {
            if (Directory.Exists(VerCachePath))
            {
                Directory.Delete(VerCachePath, true);
            }
            Directory.CreateDirectory(VerCachePath);
            
            if (Directory.Exists(ResUtility.PersistentDataResPath))
            {
                Directory.Delete(ResUtility.PersistentDataResPath, true);
            }
        }
    }
}
