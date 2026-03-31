// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IProcedureManager.cs
// Time:        2022-02-14 15:28:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IProcedureManager
// ========================================================================

using System;

namespace GameFramework.Core
{
    public interface IProcedureManager
    {
        ProcedureBase CurrentProcedure
        {
            get;
        }

        float CurrentProcedureTime
        {
            get;
        }

        void Init(IFsmManager fsmManager, params ProcedureBase[] procedures);

        void StartProcedure<T>() where T : ProcedureBase;

        void StartProcedure(Type procedureType);

        bool HasProcedure<T>() where T : ProcedureBase;

        bool HasProcedure(Type procedureType);

        ProcedureBase GetProcedure<T>() where T : ProcedureBase;

        ProcedureBase GetProcedure(Type procedureType);
    }
}
