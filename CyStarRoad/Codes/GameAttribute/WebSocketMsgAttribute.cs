//*********************************************************
// Author:  zhouchen
// Desc:	WebSocketMsgAttribute
// Date  :  Tue Jul  4 17:19:19 CST 2023
//*********************************************************

using Aurora.Framework;
using System;
//using UnityEditor.VersionControl;

namespace Aurora.Game
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class WebSocketMsgAttribute : AuroraAttribute
    {
        public Type MsgType { get; }
        public int MessageID { get; }

        public WebSocketMsgAttribute(Type msgType, int messageID)
        {
            MsgType = msgType;
            MessageID = messageID;
        }
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class WebSocketMsgHandlerAttribute : AuroraMethodAttribute
    {
        public Type MsgType { get; }
        public int MsgID { get; }

        public WebSocketMsgHandlerAttribute(Type msgType, int messageID)
        {
            MsgType = msgType;
            MsgID = messageID;
        }
    }
}


