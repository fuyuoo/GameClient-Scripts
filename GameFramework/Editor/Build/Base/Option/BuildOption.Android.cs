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
using GameFramework.Base;
using GameFrameworkEditor;
using NDesk.Options;
using UnityEditor;

namespace GameFrameworkEditor
{
    public sealed partial class BuildOption
    {
        /// <summary>
        /// 构建应用选项，安卓选项参数。
        /// </summary>
        public class Android
        {
            public Android()
            {
                Architectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
                IsUseObb = false;
                IsAppBundle = false;
            }

            /// <summary>
            /// 参数解析
            /// </summary>
            /// <param name="args"></param>
            public Android(string args) : this()
            {
                OptionSet optionSet = new OptionSet()
                {
                    {
                        "IsUseObb=", "IsUseObb", s =>
                        {
                            IsUseObb = Convert.ToBoolean(s);
                        }
                    },
                    {
                        "IsAppBundle=", "IsAppBundle", s =>
                        {
                            IsAppBundle = Convert.ToBoolean(s);
                        }
                    }
                };

                try
                {
                    optionSet.Parse(BuildUtility.GetCommandLineArgs(args));
                }
                catch (Exception e)
                {
                    throw new FrameworkException(e.Message);
                }
            }

            /// <summary>
            /// 编译架构。
            /// </summary>
            public AndroidArchitecture Architectures
            {
                get;
                set;
            }

            /// <summary>
            /// 是否输出Google新格式aab格式。
            /// </summary>
            public bool IsAppBundle
            {
                get;
                set;
            }

            /// <summary>
            /// 是否使用obb。
            /// </summary>
            public bool IsUseObb
            {
                get;
                set;
            }

            /// <summary>
            /// 签名名称。
            /// </summary>
            public string KeyaliasPass
            {
                get;
                set;
            }

            /// <summary>
            /// 签名密码。
            /// </summary>
            public string KeystorePass
            {
                get;
                set;
            }
        }
    }
}
