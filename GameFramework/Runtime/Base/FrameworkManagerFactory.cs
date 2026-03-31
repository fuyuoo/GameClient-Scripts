// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkManagerFactory.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 框架模块管理器工厂，负责创建获取更新管理器。
// ========================================================================

namespace GameFramework.Base
{
	public class FrameworkManagerFactory : ManagerFactoryBase<FrameworkManagerFactory>
	{
		/// <summary>
		/// 当前框架版本。
		/// </summary>
		public static readonly string Version = "2.0.0";
		/// <summary>
		/// 资源是否为编辑器模式。
		/// </summary>
		public static bool IsEditorRes;
		/// <summary>
		/// 代码是否为编辑器模式。
		/// </summary>
		public static bool IsEditorCode;

		protected override void OnInit()
		{
		}

		protected override void OnClear(ShutdownType shutdownType)
		{
		}
	}
}