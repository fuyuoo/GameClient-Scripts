// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLDouYin.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLDouYin
// ========================================================================

using System;
using System.IO;
using System.Threading.Tasks;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
#if UNITY_WEBGL && UNITY_CHANNEL_WEICHAT
using WeChatWASM;
#endif

using Object = UnityEngine.Object;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGLDouYin : AppBuilderWebGL
	{
		public AppBuilderWebGLDouYin(BuildOption option) : base(option)
		{
		}
	}
}
