// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ContainerAttribute.cs
// Time:        2022-03-11 14:43:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ContainerAttribute 数据容器标签
// ========================================================================

using System;

namespace GameFramework.Base
{
	[AttributeUsage(AttributeTargets.Class)]
	public class ContainerAttribute : Attribute
	{
		private readonly string m_Name;
		private readonly int m_Priority; // 越小越往前

		public ContainerAttribute(string name, int priority = 0)
		{
			m_Name = name;
			m_Priority = priority;
		}

		public string Name => m_Name;
		public int Priority => m_Priority;
	}
}
