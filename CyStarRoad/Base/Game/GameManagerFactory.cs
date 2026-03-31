// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameManagerFactory.cs
// Time:        2025-05-27 20:35:55
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameManagerFactory GamePlay管理器工厂
// ========================================================================

#nullable enable
using System;
using System.Linq;
using System.Reflection;
using GameFramework.Base;
using GameFramework.Core;

namespace HotFix_Project
{
	public class GameManagerFactory : ManagerFactoryBase<GameManagerFactory>
	{
		private static readonly Type s_ManagerBaseType = typeof(GameManagerBase<>);

		/// <summary>
		/// 游戏玩法管理器初始化。
		/// </summary>
		protected override void OnInit()
		{
			// 获取当前程序集所有的 GameManager
			var curAssembly = Assembly.GetExecutingAssembly();
			var targetTypeWithAttr = curAssembly.GetTypes()
					.Select(t => (Type: t, ManagerAttr: t.GetCustomAttributes<ManagerAttribute>().FirstOrDefault()))
					.Where(x => x.ManagerAttr != null)
					.ToList();
			foreach (var (type, containerAttr) in targetTypeWithAttr)
			{
				var instProperty = type.BaseType.GetProperty("Inst", BindingFlags.Static | BindingFlags.Public);
				if (instProperty != null && instProperty.CanRead && type.BaseType?.GetGenericTypeDefinition() == s_ManagerBaseType)
				{
					instProperty.GetValue(null);
				}
				else
				{
					GameLog.LogError($"[GameManagerFactory] {type} Inst is invalid.");
				}
			}
			GameLog.Info("[GameManagerFactory] 当前所有数据容器已初始化结束");
		}

		/// <summary>
		/// 游戏玩法管理器清理。
		/// </summary>
		protected override void OnClear(ShutdownType shutdownType)
		{
		}
	}
}
