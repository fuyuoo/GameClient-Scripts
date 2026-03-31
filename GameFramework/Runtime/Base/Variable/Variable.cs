// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Variable.cs
// Time:        2022-02-14 16:16:16
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: Variable
// ========================================================================

using System;

namespace GameFramework.Base
{
    public abstract class Variable
    {
        protected Variable()
        {
        }

        public abstract Type Type
        {
            get;
        }

        public abstract object GetValue();

        public abstract void SetValue(object value);

        public abstract void Reset();
    }
}
