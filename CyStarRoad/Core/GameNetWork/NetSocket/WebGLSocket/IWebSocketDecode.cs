using System.Collections.Generic;
using System.IO;

namespace Game.Core
{
#if UNITY_WEBGL || UNITY_EDITOR
    public interface IWebSocketDecode
    {
        int HeaderLength { get; }

        void decodeHeader(MemoryStream byteBuf, IGLNetMessageHeader packetHeader);

        void decode(MemoryStream byteBuf, IGLNetMessageHeader packetHeader, Queue<NetMessage> list);
    }
#endif
}