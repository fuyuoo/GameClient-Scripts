// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IPrefsManager.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IPrefsManager
// ========================================================================

namespace GameFramework.Core
{
	public interface IPrefsManager
	{
		/// <summary>
		/// 获取服务。
		/// </summary>
		IPrefsService Service
		{
			get;
		}
		
		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		void SetService(IPrefsService service);
		
		/// <summary>
		/// 获取全局缓存引用对象。
		/// </summary>
		/// <returns></returns>
		Preferences GetGlobalPrefs();

		/// <summary>
		/// 获取特性缓存引用对象。
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		Preferences GetPrefs(string name);

		/// <summary>
		/// 保存全部数据。
		/// </summary>
		void SaveAll();

		/// <summary>
		/// 删除所有数据。
		/// </summary>
		void DeleteAll();
	}
}