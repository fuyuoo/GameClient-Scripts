// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PushMgr.cs
// Tag:         推送管理器
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PushMgr 推送管理器
// ========================================================================

using GameFramework.Base;

namespace GameFramework.SDK
{
    public class PushMgr : TSingleton<PushMgr>
    {
        /// <summary>
        /// 初始化推送管理器
        /// </summary>
        /// <param name="initParams"></param>
        public void Init(string initParams)
        {
            GameJPush.Game().Init(initParams);
        }

        /// <summary>
        /// 获取当前设备的 Registration Id。
        /// </summary>
        public string GetPushID()
        {
            return GameJPush.Game().GetRegistrationId();
        }

        /// <summary>
        /// 设置是否开启 Debug 模式。
        /// </summary>
        public void SetDebug(bool enable)
        {
            GameJPush.Game().SetDebug(enable);
        }
    }
}

