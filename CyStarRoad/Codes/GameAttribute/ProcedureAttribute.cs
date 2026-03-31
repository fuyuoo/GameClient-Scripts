//*********************************************************
// Game
// Author:  Jasen
// Date  :  2022-12-7
//*********************************************************

using Aurora.Framework;
using System;

namespace Aurora.Game
{
    //ProcedureÁ÷³ÌµÄAttribute
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class ProcedureAttribute : AuroraAttribute
    {
        public ProcedureAttribute()
        {
        }
    }
}


