// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DescriptionAttribute.cs
// Time:        2022-03-11 14:43:10
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DescriptionAttribute
// ========================================================================

using System;

namespace GameFramework.Base
{
    public class DescriptionAttribute : Attribute
    {
        private readonly string m_Description;

        public string Description => m_Description;

        public DescriptionAttribute(string description)
        {
            m_Description = description;
        }
    }
}
