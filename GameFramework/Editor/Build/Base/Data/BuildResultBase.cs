// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildResult.cs
// Time:        2023-04-24 16:59:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildResult
// ========================================================================

using System;
using GameFramework.Base;
using GameFrameworkEditor;

namespace GameFrameworkEditor
{
    public abstract class BuildResultBase
    {
        public abstract PlatformType PlatformType
        {
            get;
            protected set;
        }

        public abstract BuildOption Option
        {
            get;
            protected set;
        }

        public abstract TimeSpan TotalTime
        {
            get;
            protected set;
        }

        public abstract DateTime StartTime
        {
            get;
            protected set;
        }

        public abstract DateTime EndTime
        {
            get;
            protected set;
        }

        public abstract BuildResultStatus Status
        {
            get;
            protected set;
        }
    }
}
