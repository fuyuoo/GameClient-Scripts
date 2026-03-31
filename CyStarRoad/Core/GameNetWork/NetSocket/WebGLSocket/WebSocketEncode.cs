using System;
using System.IO;

namespace Game.Core
{
#if UNITY_WEBGL || UNITY_EDITOR
    /// <summary>
    /// webSocket 信息
    /// </summary>
    public class WebSocketEncode : IWebSocketEncode
    {
        public void Encode(NetMessage msg, byte[] byteBuf)
        {
            var bytes1 = BitConverter.GetBytes(System.Net.IPAddress.HostToNetworkOrder(msg.PacketId));
            Buffer.BlockCopy(bytes1, 0, byteBuf, 0, bytes1.Length);

            var bytes2 = BitConverter.GetBytes(System.Net.IPAddress.HostToNetworkOrder(msg.Body.Length));
            Buffer.BlockCopy(bytes2, 0, byteBuf, bytes1.Length, bytes2.Length);

            Buffer.BlockCopy(msg.Body, 0, byteBuf, bytes1.Length + bytes2.Length, msg.Body.Length);
        }
    }
#endif
}