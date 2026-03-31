// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderWebGLWeiChat.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderWebGLWeiChat 微信打包基类
// ========================================================================

using System;
using System.IO;
using System.Threading.Tasks;
using GameFrameworkEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameFrameworkEditor
{
	public partial class AppBuilderWebGLFacebook : AppBuilderWebGL
	{
		public AppBuilderWebGLFacebook(BuildOption option) : base(option)
		{
		}
	}
}
