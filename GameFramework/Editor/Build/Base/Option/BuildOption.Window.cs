// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuildOption.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuildOption
// ========================================================================

using System;
using UnityEditor;

namespace GameFrameworkEditor
{
    public sealed partial class BuildOption
    {
        /// <summary>
        /// 构建选项，Window机选型。
        /// </summary>
        public class Window
        {
            [Obsolete("Obsolete")]
            public Window()
            {
                DisplayResolutionDialog = ResolutionDialogSetting.Enabled;
            }

            [Obsolete("Obsolete")]
            public Window(string args) : this()
            {
            }

            [Obsolete("Obsolete")]
            public ResolutionDialogSetting DisplayResolutionDialog
            {
                get;
                set;
            }

            /// <summary>
            /// 渠道标记类型。
            /// </summary>
            public ushort ChannelFlagType
            {
                get;
                set;
            }
        }
    }
}
