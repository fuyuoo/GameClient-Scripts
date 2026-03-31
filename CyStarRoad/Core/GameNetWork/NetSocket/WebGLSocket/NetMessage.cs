namespace Game.Core
{
#if UNITY_WEBGL || UNITY_EDITOR
    public class NetMessage
    {
        /// <summary>
        /// 消息id
        /// </summary>
        public short PacketId { get; set; }
        /// <summary>
        /// 消息的长度
        /// </summary>
        public int BodyLen { get; set; }
        /// <summary>
        /// 消息体数据
        /// </summary>
        public byte[] Body { get; set; }
    }
#endif
}