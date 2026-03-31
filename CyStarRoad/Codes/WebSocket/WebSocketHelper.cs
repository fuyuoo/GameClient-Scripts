//*********************************************************
// Author:  zhouchen
// Desc:	WebSocket相关的工具类
// Date  :  Tue Jul  4 15:38:43 CST 2023
//*********************************************************

using System;
using System.Collections.Generic;
using System.IO;

namespace Aurora.Game
{
    public static class WebSocketHelper
    {
        static WebSocketHelper()
        {

        }
        public static byte[] Serialize(WebSocketMessage msg)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
                binaryWriter.Write((int)msg.GetMessageID());

                ProtoBuf.Serializer.Serialize(memoryStream, msg);
                //var strPayload = JsonUtility.ToJson(msg);
                //binaryWriter.Write(Encoding.UTF8.GetBytes(strPayload));
                return memoryStream.ToArray();
            }
        }

        public static WebSocketMessage Deserialize(byte[] bytes)
        {
            MemoryStream stream = new MemoryStream(bytes, 0, bytes.Length);
            using (BinaryReader br = new BinaryReader(stream))
            {
                int msgID = br.ReadInt32();
                if (msgID == 0)
                {
                    Type msgType = typeof(ChatMessage);// WebSocketInitComponent.Instance.GetMsgType(msgID);
                    if (msgType != null)
                    {
                        return ProtoBuf.Serializer.Deserialize(msgType, stream) as WebSocketMessage;
                        //byte[] msgStr = br.ReadBytes(bytes.Length - sizeof(int));
                        //return JsonUtility.FromJson(Encoding.UTF8.GetString(msgStr), msgType) as WebSocketMessage;
                    }
                    //Console.WriteLine("{0},{1},{2}", i1, s, b);
                }
                if(msgID == 1)
                {
                    Type msgType = typeof(ResponseOfflineMessage);
                    if(msgType != null)
                    {
                        return ProtoBuf.Serializer.Deserialize(msgType, stream) as WebSocketMessage;
                    }
                }

                if(msgID == 3)
                {
                    Type msgType = typeof(ResponseGetChatSetting);
                    if (msgType != null)
                    {
                        return ProtoBuf.Serializer.Deserialize(msgType, stream) as WebSocketMessage;
                    }
                }
            }
            return null;
        }
    }

    public abstract class WebSocketMessage
    {
        public abstract WebSocketMessageIDWebSc GetMessageID();
    }

}
