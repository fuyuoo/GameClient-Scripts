namespace Game.Core
{
#if UNITY_WEBGL || UNITY_EDITOR
    /// <summary>
    /// 定义了一个WebGL网络消息头部的接口。
    /// </summary>
    public interface IGLNetMessageHeader
    {
        /// <summary>
        /// 获取或设置数据包的ID。
        /// </summary>
        short PacketId { get; set; }

        /// <summary>
        /// 获取或设置消息头部是否已经被解析。
        /// </summary>
        bool Parsed { get; set; }

        /// <summary>
        /// 获取或设置消息头部的长度。
        /// </summary>
        int PacketHeaderLength { get; set; }

        /// <summary>
        /// 获取或设置消息主体的长度。
        /// </summary>
        int PacketBodyLength { get; set; }

        /// <summary>
        /// 重置消息头部的所有属性。
        /// </summary>
        void Reset();
    }
#endif
}