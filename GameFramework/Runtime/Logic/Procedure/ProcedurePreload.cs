// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedurePreload.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedurePreload
// ========================================================================

using System.Collections.Generic;
using GameFramework.Core;
using ProcedureOwner = GameFramework.Core.IFsm<GameFramework.Core.IProcedureManager>;

namespace GameFramework.Logic
{
    public class ProcedurePreload : ProcedureAbsBase
    {
        enum LoadedStatus
        {
            Waiting = 0,// 等待
            Success = 1,// 成功
            Failure = 2,// 失败
        }
        
        private readonly Dictionary<string, LoadedStatus> m_LoadedFlag = new();

        private bool m_IsDone;
        
        private bool m_IsInitRes;
        private bool m_IsPreload;
        
        private bool m_IsFailed;
        
        public override bool IsNative
        {
            get
            {
                return false;
            }
        }

        protected override void OnEnter(ProcedureOwner procedureOwner)
        {
            base.OnEnter(procedureOwner);
            
            m_IsDone = false;
            m_IsPreload = false;
            m_IsInitRes = false;
            
            InitResManifest();
        }

        protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
        {
            base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
            if (m_IsFailed)
            {
                return;
            }
            foreach (KeyValuePair<string, LoadedStatus> loadedFlag in m_LoadedFlag)
            {
                if (loadedFlag.Value == LoadedStatus.Waiting)
                {
                    return;
                }
                if (loadedFlag.Value == LoadedStatus.Failure)
                {
                    m_IsFailed = true;
                    GameLog.LogError($"loadedFlag failed {loadedFlag.Key}");
                    return;
                }
            }
            if (!m_IsDone && m_IsPreload && m_IsInitRes)
            {
                m_IsDone = true;
                ChangeState<ProcedureAdapter>(procedureOwner);
            }
        }

        /// <summary>
        /// 开始预加载资源。
        /// </summary>
        private void InitResManifest()
        {
            GameRes.Init(Context.ManifestMd5, (isSuccess) =>
            {
                if (!isSuccess)
                {
                    return;
                }
                m_IsInitRes = true;
                PreloadController.Inst.Start(OnPreloadFinish);
            });
        }

        /// <summary>
        /// 预加载完成。
        /// </summary>
        /// <param name="assetInfo"></param>
        private void OnPreloadFinish(PreloadAssetInfo assetInfo)
        {
            if (assetInfo.GetProgress() >= 1)
            {
                m_IsPreload = true;
            }
        }
    }
}
