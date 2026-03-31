using System.IO;

namespace Game.Core
{
#if UNITY_WEBGL || UNITY_EDITOR
    public interface IWebSocketEncode
    {
        void Encode(NetMessage msg, byte[] byteBuf);
    }
#endif
}