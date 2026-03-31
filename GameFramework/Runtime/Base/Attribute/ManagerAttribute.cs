// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ManagerAttribute.cs
// Time:        2022-03-11 14:43:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ManagerAttribute 管理对象属性标签
// ========================================================================

using System;

namespace GameFramework.Base
{
	[AttributeUsage(AttributeTargets.Class)]
	public class ManagerAttribute : Attribute
	{
		private readonly string m_Name;

		public ManagerAttribute(string name = "")
		{
			m_Name = name;
		}

		public string Name => m_Name;
	}
}