// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkManager.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 框架模块管理器基类。
// ========================================================================

namespace GameFramework.Base
{
    public abstract class FrameworkManager
    {
        /// <summary>
        /// 框架优先级。
        /// </summary>
        internal virtual int Priority
        {
            get
            {
                return 0;
            }
        }
        
        internal virtual bool IsShutdown { get; private set; }

        /// <summary>
        /// 模块管理器更新。
        /// </summary>
        /// <param name="deltaTime"></param>
        /// <param name="unscaledDeltaTime"></param>
        public abstract void OnUpdate(float deltaTime, float unscaledDeltaTime);

        /// <summary>
        /// 模块管理器清理。
        /// </summary>
        public virtual void Shutdown()
        {
            IsShutdown = true;
        }
    }
}
