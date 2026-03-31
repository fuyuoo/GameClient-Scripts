// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IEventManager.cs
// Time:        2021-01-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IEventManager
// ========================================================================

using System;

namespace GameFramework.Base
{
    public abstract class FrameworkEventArgs : EventArgs, IReference
    {
        protected FrameworkEventArgs()
        {
        }

        public abstract void Clear();
    }
}
