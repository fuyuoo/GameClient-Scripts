using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Game.Core
{
#if UNITY_WEBGL
    /// <summary>
    /// WebSocket解码类。
    /// </summary>
    public class WebSocketDecode : IWebSocketDecode
    {
        /// <summary>
        /// 获取头部长度。
        /// </summary>
        public int HeaderLength
        {
            get { return 6; }
        }
        // 最大消息体缓冲区大小。
        private int MaxBodyBufferSize = 256 * 1024;
        // 最小消息ID。
        private short MinPacketId = 0;
        private short MaxPacketId = 32767;// 最大消息ID

        public WebSocketDecode()
        {
        }

        /// <summary>
        /// 初始化WebSocket解码类，并设置参数。
        /// </summary>
        /// <param name="maxBodyBufferSize">最大消息体缓冲区大小。</param>
        /// <param name="minPacketId">最小消息ID。</param>
        /// <param name="maxPacketId">最大消息ID。</param>
        public WebSocketDecode(int maxBodyBufferSize, short minPacketId, short maxPacketId)
        {
            MaxBodyBufferSize = maxBodyBufferSize;
            MinPacketId = minPacketId;
            MaxPacketId = maxPacketId;
        }

        private byte[] headerBuffer = new byte[sizeof(short) + sizeof(int)];
        /// <summary>
        /// 解码头部信息。
        /// </summary>
        /// <param name="byteBuf">包含头部信息的内存流。</param>
        /// <param name="packetHeader">用于存储解码后的头部信息的对象。</param>

        public void decodeHeader(MemoryStream byteBuf, IGLNetMessageHeader packetHeader)
        {
            if (packetHeader.Parsed)
            {
                throw new Exception("IPacketHeader is already parsed");
            }

            byteBuf.Position = 0;
            byteBuf.Read(headerBuffer, 0, HeaderLength);
            packetHeader.PacketId = System.Net.IPAddress.NetworkToHostOrder(BitConverter.ToInt16(headerBuffer, 0));
            packetHeader.PacketBodyLength =
                System.Net.IPAddress.NetworkToHostOrder(BitConverter.ToInt32(headerBuffer, sizeof(short)));
            if (packetHeader.PacketBodyLength >= MaxBodyBufferSize)
            {
                throw new Exception(string.Format("PacketBodyLength({0}) >= PacketBodyLength({1})",
                    packetHeader.PacketBodyLength, MaxBodyBufferSize));
            }

            if (packetHeader.PacketId <= 0)
            {
                throw new Exception(string.Format("PacketId({0}) <= MinPacketId({1})", packetHeader.PacketId,
                    MinPacketId));
            }

            if (packetHeader.PacketId >= MaxPacketId)
            {
                throw new Exception(string.Format("PacketId({0}) >= MinPacketId({1})", packetHeader.PacketId,
                    MaxPacketId));
            }
            if (packetHeader.PacketBodyLength > MaxBodyBufferSize)
            {
                throw new Exception(string.Format("PacketId({0}) PacketBodyLength({1}) > MaxBodyBufferSize({2})",
                    packetHeader.PacketId, packetHeader.PacketBodyLength, MaxBodyBufferSize));
            }
            byteBuf.SetLength(packetHeader.PacketBodyLength + HeaderLength);
            packetHeader.Parsed = true;
        }
        /// <summary>
        /// 解码网络消息。
        /// </summary>
        /// <param name="byteBuf">包含消息体的内存流。</param>
        /// <param name="packetHeader">消息的头部信息。</param>
        /// <param name="list">用于存储解码后的网络消息的队列。</param>
        public void decode(MemoryStream byteBuf, IGLNetMessageHeader packetHeader, Queue<NetMessage> list)
        {
            GLNetPacketHeader fPacketHeader = (GLNetPacketHeader)packetHeader;
            NetMessage packet = new NetMessage();
            packet.PacketId = fPacketHeader.PacketId;
            packet.Body = new byte[fPacketHeader.PacketBodyLength];
            packet.BodyLen = fPacketHeader.PacketBodyLength;
            GameLog.Log("PacketId:" + packet.PacketId);
            //byteBuf.Position = 0;
            byteBuf.Read(packet.Body, 0, fPacketHeader.PacketBodyLength);
            list.Enqueue(packet);
        }
    }
#endif
}