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

using UnityEditor;

namespace GameFrameworkEditor
{
    public sealed partial class BuildOption
    {
        /// <summary>
        /// 构建选项，苹果手机选项。
        /// </summary>
        public class iOS
        {
            public iOS()
            {
                ProfileType = ProvisioningProfileType.Automatic;
            }
            
            public iOS(string args) : this()
            {
            }


            /// <summary>
            /// 应用Id。
            /// </summary>
            public string AppleId
            {
                get;
                set;
            }

            /// <summary>
            /// 构建类型。
            /// </summary>
            public ProvisioningProfileType ProfileType
            {
                get;
                set;
            }

            /// <summary>
            /// 证书Id。
            /// </summary>
            public string ProfileId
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
