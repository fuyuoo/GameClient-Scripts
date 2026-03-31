// ========================================================================
// Copyright (c) 2021 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    RefTypePropertyAttribute.cs
// Time:        2025-4-10 10:09:22
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: 引用类型属性配置。
// ========================================================================

using System;

namespace GameFramework.Base
{
	public class RefTypePropertyAttribute : Attribute
	{
		private readonly int m_maxCapacity;

		public int MaxCapacity => m_maxCapacity;

		public RefTypePropertyAttribute(int maxCapacity)
		{
			m_maxCapacity = maxCapacity;
		}
	}
}