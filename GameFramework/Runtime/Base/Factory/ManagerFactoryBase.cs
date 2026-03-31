// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ManagerFactoryBase.cs
// Time:        2025-09-12 20:37:26
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ManagerFactoryBase 管理器基类工厂
// ========================================================================

#nullable enable
using System;
using System.Collections.Generic;

namespace GameFramework.Base
{
	public abstract class ManagerFactoryBase<T> : IManagerFactory where T : new()
	{
		private readonly LinkedList<FrameworkManagerAbs> m_FrameworkList = new LinkedList<FrameworkManagerAbs>();
		
		/// <summary>
		/// 模块实例。
		/// </summary>
		private static T? s_Inst;

		/// <summary>
		/// 模块实例。
		/// </summary>
		public static T Inst
		{
			get { return s_Inst ?? (s_Inst = new T()); }
		}

		public void Init()
		{
			OnInit();
		}

		/// <summary>
		/// 获取指定类型管理器。
		/// </summary>
		/// <typeparam name="TMgr"></typeparam>
		/// <returns></returns>
		public TMgr? GetManager<TMgr>() where TMgr : class
		{
			return GetManager(typeof(TMgr)) as TMgr;
		}

		/// <summary>
		/// 获取指定类型管理器。
		/// </summary>
		/// <param name="managerType"></param>
		/// <returns></returns>
		public FrameworkManagerAbs GetManager(Type managerType)
		{
			foreach (FrameworkManagerAbs manager in m_FrameworkList)
			{
				if (manager.IsShutdown)
				{
					continue;
				}
				if (manager.GetType() == managerType)
				{
					return manager;
				}
			}

			return CreateManager(managerType);
		}

		/// <summary>
		/// 创建指定类型管理器。
		/// </summary>
		/// <typeparam name="TMgr"></typeparam>
		/// <returns></returns>
		private TMgr? CreateManager<TMgr>() where TMgr : class
		{
			return CreateManager(typeof(TMgr)) as TMgr;
		}
		
		/// <summary>
		/// 创建指定类型管理器。
		/// </summary>
		/// <param name="managerType"></param>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		private FrameworkManagerAbs CreateManager(Type managerType)
		{
			FrameworkManagerAbs manager = (FrameworkManagerAbs) Activator.CreateInstance(managerType);
			if (manager == null)
			{
				throw new FrameworkException(Utility.Text.Format("Can not create manager '{0}'.", managerType.FullName));
			}

			LinkedListNode<FrameworkManagerAbs>? current = m_FrameworkList.First;
			while (current != null)
			{
				if (manager.Priority > current.Value.Priority)
				{
					break;
				}

				current = current.Next;
			}
			if (current != null)
			{
				m_FrameworkList.AddBefore(current, manager);
			}
			else
			{
				m_FrameworkList.AddLast(manager);
			}
			manager.Init();
			return manager;
		}

		public void Update(float deltaTime, float realElapseSeconds)
		{
			LinkedListNode<FrameworkManagerAbs>? node = m_FrameworkList.First;
			while (node != null)
			{
				node.Value.Update(deltaTime, realElapseSeconds);
				node = node.Next;
			}
		}

		/// <summary>
		/// 清理。
		/// </summary>
		/// <param name="shutdownType"></param>
		public void Clear(ShutdownType shutdownType)
		{
			for (LinkedListNode<FrameworkManagerAbs>? current = m_FrameworkList.Last; current != null; current = current.Previous)
			{
				current.Value.Clear();
			}
			m_FrameworkList.Clear();
		}

		/// <summary>
		/// 初始化子类实现。
		/// </summary>
		protected abstract void OnInit();

		/// <summary>
		/// 清理子类实现。
		/// </summary>
		/// <param name="shutdownType"></param>
		protected abstract void OnClear(ShutdownType shutdownType);
	}
}
