namespace Game.Core
{
#if UNITY_WEBGL
    /// <summary>
    /// 定义了一个WebGL网络消息头部的类。
    /// </summary>
    public class GLNetPacketHeader : IGLNetMessageHeader
    {
        /// <summary>
        /// 获取或设置数据包的ID。
        /// </summary>
        public short PacketId { get; set; }

        /// <summary>
        /// 获取或设置消息头部是否已经被解析。
        /// </summary>
        public bool Parsed { get; set; }

        /// <summary>
        /// 获取或设置消息头部的长度。
        /// </summary>
        public int PacketHeaderLength { get; set; }

        /// <summary>
        /// 获取或设置消息主体的长度。
        /// </summary>
        public int PacketBodyLength { get; set; }

        /// <summary>
        /// 重置消息头部的所有属性。
        /// </summary>
        public void Reset()
        {
            Parsed = false;
        }
    }
#endif
}