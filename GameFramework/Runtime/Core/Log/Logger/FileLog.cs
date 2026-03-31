/****************************************************************
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ E-MAIL: zhaochaofan@cyou-inc.com
 * @ CREATE TIME: 2025年12月18日 13:12:14
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年12月18日 13:22:58
 * @ DESCRIPTION:
 ****************************************************************/

using System;

namespace GameFramework.Core
{
    internal class FileLog : LogDefault
    {
        public FileLog(string name, FileLogFactory factory) : base(name, factory)
        {
        }

        public override void Debug(object message)
        {
            GameDebugger.Log(Format(message, "DEBUG"));
        }

        public override void Info(object message)
        {
            GameDebugger.Log(Format(message, "INFO"));
        }

        public override void Warn(object message)
        {
            GameDebugger.LogWarning(Format(message, "WARN"));
        }

        public override void Error(object message)
        {
            GameDebugger.LogError(Format(message, "ERROR"));
        }

        public override void Fatal(object message)
        {
            GameDebugger.LogError(Format(message, "FATAL"));
        }
    }
}