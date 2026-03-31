using System.IO;

namespace Game.Core
{
#if UNITY_WEBGL || UNITY_EDITOR
    /// <summary>
    /// WebSocket异步接收状态的类。
    /// </summary>
    public class WebSocketAsyncReceiveState
    {
        // 默认缓冲区长度。
        private const int DefaultBufferLength = 1024 * 8;

        /// <summary>
        /// 获取或设置内存流。
        /// </summary>
        public MemoryStream Stream { get; }
        /// <summary>
        /// 获取或设置消息头部处理器。
        /// </summary>
        public IGLNetMessageHeader PacketHander { get; set; }

        public WebSocketAsyncReceiveState()
        {
            Stream = new MemoryStream(DefaultBufferLength);
        }
        /// <summary>
        /// 重置接收头部。
        /// </summary>
        public void ResetReceiveHeader()
        {
            PacketHander.Parsed = false;
            Stream.Position = 0;
            Stream.SetLength(PacketHander.PacketHeaderLength);
        }
        /// <summary>
        /// 重置接收消息体。
        /// </summary>
        public void ResetReceiveBody()
        {
            PacketHander.Parsed = true;
            Stream.Position = 0;
            Stream.SetLength(PacketHander.PacketBodyLength);
        }

        /// <summary>
        /// 检查头部是否已解析。
        /// </summary>
        /// <returns>如果头部已解析，则返回true；否则返回false。</returns>
        public bool IsHeadParsed()
        {
            return PacketHander.Parsed;
        }
    }
#endif
}