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
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class MessageBallHandlerAttribute : AuroraMethodAttribute
    {
        public int m_iFuncID { get; }
        public Type MsgType { get; }
        

        public MessageBallHandlerAttribute(int iFuncID, Type msgType)
        {
            m_iFuncID = iFuncID;
            MsgType = msgType;
        }
    }
}


