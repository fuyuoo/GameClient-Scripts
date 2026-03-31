// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProcedureBBase.cs
// Time:        2022-02-14 17:23:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ProcedureBBase
// ========================================================================

namespace GameFramework.Logic
{
    public abstract class ProcedureAbsBase : Core.ProcedureBase
    {
        /// <summary>
        /// 是否为本地系统流程。
        /// </summary>
        public abstract bool IsNative
        {
            get;
        }
    }
}
