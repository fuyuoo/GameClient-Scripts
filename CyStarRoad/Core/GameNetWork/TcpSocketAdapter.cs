using Game.Core;
using GameFramework.Core;
using TcpSocket;

/// <summary>
/// 设置TcpSocket插件，需要的Helper
/// </summary>
public class TcpSocketAdapter
{
    private static ILog log = GameLog.GetLogger(typeof(TcpSocketAdapter));
    public static void SetHelpers()
    {
        TcpHelper.LogDebug = OnLogDebug;
        TcpHelper.LogInfo = OnLogInfo;
        TcpHelper.LogWarning = OnLogWarning;
        TcpHelper.LogError = OnLogError;

        TcpHelper.OnChannelActive = GameNetWorkSystem.Inst.OnChannelActive;
        TcpHelper.OnChannelInActive = GameNetWorkSystem.Inst.OnChannelInActive;
        TcpHelper.OnChannelException = GameNetWorkSystem.Inst.OnChannelException;
        TcpHelper.OnReceivePacketCallbackLobby = GameNetWorkSystem.Inst.OnReceivePacketCallbackLobby;
    }

    private static void OnLogDebug(object o, object[] objects)
    {
        if (log.IsDebugEnabled)
            log.DebugFormat(o.ToString(), objects);
    }

    private static void OnLogInfo(object o, object[] objects)
    {
        if (log.IsInfoEnabled)
            log.InfoFormat(o.ToString(), objects);
    }

    private static void OnLogWarning(object o, object[] objects)
    {
        if (log.IsWarnEnabled)
            log.WarnFormat(o.ToString(), objects);
    }

    private static void OnLogError(object o, object[] objects)
    {
        if (log.IsErrorEnabled)
            log.ErrorFormat(o.ToString(), objects);
    }

}
