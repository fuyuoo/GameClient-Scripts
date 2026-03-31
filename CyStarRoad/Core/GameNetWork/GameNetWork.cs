#define _USE_LOCK_ // 如果开启这个宏定义，则网络数据包的Queue将使用Lock进行操作，否则直接在Unity中使用，不进行Lock操作

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using ProtoBuf;
using TcpSocket;
using Aurora.Game;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using UnityWebSocket;
using ErrorEventArgs = UnityWebSocket.ErrorEventArgs;

namespace Game.Core
{
    /// <summary>
    /// 微服务消息类型。
    /// </summary>
    public class MicroMsgType
    {
        public static string Http = "http";
        public static string Grpc = "grpc";
        public static string Ws = "ws";
    }
    
    /// <summary>
    /// todo 游戏网络系统，用于管理游戏客户端与服务器之间的网络通信, 待完整重构
    /// 重构思路：将网络层连接封装统一的Channel接口，目前只需要实现WebSocket实现和Tcp实现。
    /// 其他处理消息包编码和解码处理逻辑单独出来，处理方式一致，避免现在完全分裂的情况
    /// </summary>
    public partial class GameNetWorkSystem : BaseSystem
    {
        private static readonly ILog log = GameLog.GetLogger(typeof(GameNetWorkSystem));
        /// <summary>
        /// 发送的消息包信息
        /// </summary>
        public class SendPacketInfo
        {
            public short messageID;
            public IExtensible message;
            public float sendTime;
        }

        /// <summary>
        /// 客户端和服务器端通信的密钥
        /// </summary>
        public static readonly byte[] KeyValue = Encoding.UTF8.GetBytes(GlobalFieldDefine.EncryptKey);
        /// <summary>
        /// 最大消息队列长度
        /// </summary>
        readonly int maxPacketQueueLength = 1024;
        
        /// <summary>
        /// 每帧处理的最大消息数
        /// </summary>
        readonly int maxMessageCountInOneFrame = 1024;
        
        private long listenerGUID = 0;
        
        /// <summary>
        /// 未发送的消息包缓存队列
        /// </summary>
        public Queue<SendPacketInfo> noSendCachePackets = new Queue<SendPacketInfo>();
        
        /// <summary>
        /// 消息包队列
        /// </summary>
        ConcurrentQueue<TcpNetMessage> packetInfoQueue = new ConcurrentQueue<TcpNetMessage>();
        /**
         * 重置新的堆栈信息
         */
        public void ReSetPacketInfoQueue()
        {
            packetInfoQueue = new ConcurrentQueue<TcpNetMessage>();
        }

        bool isAppQuite = false; // app是否退出
        int port;
        // 事件监听器GameObject
        private GameObject go;
        // 网络消息回调监听器的map
        private Dictionary<short, List<Listener>> messageListenerList = new Dictionary<short, List<Listener>>(64);
        private Dictionary<short, List<Listener>> dependGameObjListenerList = new Dictionary<short, List<Listener>>(16);
		// private CodedInputStream codedInputStream = null;
		private Stack<Listener> listenerStack = new Stack<Listener>(4);

		List<short> removeListenerList = new List<short>(16);
        float checkMessageTime = 1;

        //用于微服务的处理
        private WebSocket webSocket;
        private string webSocketKey = "3598e4d63f4a0a87";       //微服务密钥
        #region ================ 单例 ===================
        // 单例
        private static GameNetWorkSystem m_InstGame;
        //Thread mMainThread = null;
        // private 构造函数, 禁止外部new操作，如果使用单例工厂需要暴露public构造函数，所以不使用单例工厂
        private GameNetWorkSystem() { systemState = SystemState.Null; }
        /// <summary>
        /// 单例  游戏服务器网络模块，用来控制连接/断开 游戏服务器
        /// </summary>
        public static GameNetWorkSystem Inst
        {
            get
            {
                if (m_InstGame == null)
                {
                    m_InstGame = new GameNetWorkSystem();
                }
                return m_InstGame;
            }
        }


        #endregion

        /// <summary>
        /// 初始化系统，注册事件监听器，并添加帧更新监听器
        /// </summary>
        /// <param name="data">初始化数据</param>
        public sealed override void InitSystem(object data)
        {
            go = (GameObject)data;
            systemState = SystemState.InitIng;
            // 注册完就不用管了，直到游戏结束，go这个对象暂时不回去动它。
            Action<BaseGameEvent> action = new Action<BaseGameEvent>((obj) =>
            {
                isAppQuite = true;
                CloseSocketAll();
            });
            GameEvent.AddEventListenerDepend(CE_GameClientQuit.ID, go, action);
            systemState = SystemState.InitOver;

            GameTimer.RemoveUpdateListener(listenerGUID);
            listenerGUID = GameTimer.AddFrameUpdateListenerGlobal(1, -1, GameTimeAndUpdate);
        }
        private SendPacketInfo cacheLastSendPacketInfo = new SendPacketInfo();
        
        /// <summary>
        /// 获取最后发送的消息包信息
        /// </summary>
        /// <returns>最后发送的消息包信息</returns>
        public SendPacketInfo GetCacheLastSendPacketInfo()
        {
            return cacheLastSendPacketInfo;
        }

        /// <summary>
        /// 添加一个有生命周期的，网络消息的监听器，传入callback作为回调函数，在外部进行消息处理
        /// </summary>
        /// <param name="messageID">消息ID，参见：MessageID定义</param>
        /// <param name="callback">回调函数</param>
        /// <param name="lifeDepend">监听器生命周期所依赖的GameObjet</param>
        public long AddMessageListenerDepend(short messageID, GameObject lifeDepend, Action<IExtensible> callback)
        {
            return DoAddMessageListener(messageID, lifeDepend, callback);
        }

        /// <summary>
        /// 添加一个全局的网络消息监听器，必须手动调用RemoveMessageListeneer，否则监听器一直有效！
        /// </summary>
        /// <param name="messageID">消息ID，参见：MessageID定义</param>
        /// <param name="callback">回调函数</param>
        /// <returns></returns>
        public long AddMessageListenerGlobal(short messageID, Action<IExtensible> callback)
        {
            return DoAddMessageListener(messageID, GameFramework.Logic.GameMainController.Inst.gameObject, callback);
        }

        // 执行listener添加操作，上层已经对参数的有效性进行了判断，这里可以放心使用。
        private long DoAddMessageListener(short messageID, GameObject lifeDepend, Action<IExtensible> callback)
        {
			// 先判断是否有效，以及是否重复添加
			if (callback == null)
			{
				log.Error("AddMessageListenerDepend : callBack 是空！");
			}
			if (lifeDepend == null)
			{
				log.Error("AddMessageListenerDepend : lifeDepend 是空！");
			}
            List<Listener> listenerList;
            if (!messageListenerList.TryGetValue(messageID, out listenerList))
            {
                listenerList = new List<Listener>(4);
                messageListenerList.Add(messageID, listenerList);
            }
			int len = listenerList.Count;
            //GameLog.Log(messageID + "hashcode = " + callback.GetHashCode() + " , nameSpace = " + callback.Target.GetType().Namespace);
            for (int i = len - 1; i >= 0; i--)
            {
                var tempListener = listenerList[i];
                if (tempListener.lifeDependTarget == null) // target变成null的话则需要重新添加监听器，之前无效的监听器会在触发时删除掉。
                    continue;
                //bool isSameCallback = (tempListener.callback == callback);
                bool isSameDepend = (tempListener.lifeDependTarget == lifeDepend);
                bool isSameCallbackMethod = (tempListener.callback.GetHashCode() == callback.GetHashCode());
                if (isSameDepend
                    && isSameCallbackMethod) // 判断回调函数的唯一性
                {
                    if (string.IsNullOrEmpty(listenerList[i].ErrorLog))
                    {
                        StringBuilderEx strBuilder = StringBuilderEx.Inst;
                        strBuilder.Append("发现重复网络消息监听器 : isSameDepend = ").Append(isSameDepend)
                            .Append(" --- messageID = ").Append(messageID)
                            .Append(" --- lifeDepend = ").Append(lifeDepend)
                            .Append(" --- callback.Target = ").Append(callback.Target == null ? "null" : callback.Target.ToString())
                            .Append(" --- callback.Method = ").Append(callback.Method == null ? null : callback.Method.ToString())
                            .Append(" --- callback = ").Append(callback);
                        string errorstr = strBuilder.ToString();
                        log.Error(errorstr);
                        listenerList[i].ErrorLog = errorstr;
                    }
                    else
                    {
                        log.Error(listenerList[i].ErrorLog);
                    }
                    return listenerList[i].guid;
                }
            }
			//GameLog.Log("没有发现重复，添加一个新的 " + callback.Target);
			//GameLog.Log("添加前：" + len);
			// 没有重复对象则添加一个新的监听器
			Listener listener = null;
			if (listenerStack.Count > 0)
				listener = listenerStack.Pop();
			else
				listener = new Listener();
			listener.Init(lifeDepend, callback, ++listenerGUID);
            listenerList.Add(listener); // 需要判断是否有次callback，如果有则是重复添加，跳过！
										//GameLog.Log("添加后：" + listenerList.Count);
			if (lifeDepend != GameFramework.Logic.GameMainController.Inst.gameObject)
				DoAddDepMessageListener(messageID, lifeDepend, listener);
			return listener.guid;
        }

		//非全局消息事件加入队列
        void DoAddDepMessageListener(short messageID, GameObject lifeDepend, Listener listener)
		{
			List<Listener> depListenerList;
			if (!dependGameObjListenerList.TryGetValue(messageID, out depListenerList))
			{
				depListenerList = new List<Listener>(4);
				dependGameObjListenerList.Add(messageID, depListenerList);
			}
			depListenerList.Add(listener);
		}

        /// <summary>
        /// RemoveMessageListener
        /// </summary>
        /// <param name="listenerId"></param>
        public void RemoveMessageListener(long listenerId)
        {
            foreach(var kv in messageListenerList)
            {
                var msgId = kv.Key;
                var listListener = kv.Value;

                var listener = listListener.Find(l => l.guid == listenerId);
                if(listener != null)
                {
                    listListener.Remove(listener);

                    listener.lifeDependTarget = null;
                    listenerStack.Push(listener);

                    if(dependGameObjListenerList.TryGetValue(msgId, out var depList))
                    {
                        listener = depList.Find(l => l.guid == listenerId);
                        if(listener != null)
                        {
                            depList.Remove(listener);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 当通道激活时调用
        /// </summary>
        /// <param name="channel">通道名称</param>
        /// <returns>操作成功与否</returns>
        public bool OnChannelActive(string channel)
        {
            if (log.IsInfoEnabled)
                log.Info("[Hotfix][NetWork]" + channel + " OnChannelActive");
            m_IsLobbyConnected = true;
            m_LastLobbyReceiveTime = DateTimeUtility.currentUTCTimeSeconds;
            //todo FireEvent
            GameEvent.DispatchEvent(CE_SOCKETCONNECTED.ID);
            //链接成功打点
            return true;
        }

        /// <summary>
        /// 当通道不活跃时调用
        /// </summary>
        /// <param name="channel">通道名称</param>
        /// <returns>操作成功与否</returns>
        public bool OnChannelInActive(string channel)
        {
            if (log.IsInfoEnabled)
                log.Info("[Hotfix][NetWork]" + channel + "  OnChannelInActive");
            m_IsLobbyConnected = false;
            GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });
            return true;
        }

        /// <summary>
        /// 当通道异常时调用
        /// </summary>
        /// <param name="channel">通道名称</param>
        /// <returns>操作成功与否</returns>
        public bool OnChannelException(string channel)
        {
            if (log.IsWarnEnabled)
                log.Warn("[Hotfix][NetWork]" + channel + " OnChannelException");
#if UNITY_WEBGL
#else
              m_IsLobbyConnected = false;
            //TODO 重连
             GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });        
#endif
            return true;
        }

        /// <summary>
        /// 当接收到数据包时调用
        /// </summary>
        /// <param name="netMessageId">消息ID</param>
        /// <param name="bytes">数据包内容</param>
        /// <returns>操作成功与否</returns>
        public int OnReceivePacketCallbackLobby(short netMessageId, byte[] bytes)
        {
            // GameLog.Debug("[Hotfix][NetWork]OnReceivePacketCallbackLobby id={0}, len={1}", netMessageId, bytes.Length);

            TcpNetMessage tcpNetMessage = new TcpNetMessage();
            tcpNetMessage.PacketId = netMessageId;
            tcpNetMessage.Body = bytes;
            tcpNetMessage.BodyLen = bytes.Length;

            if (GlobalFieldDefine.encryptEnable)
            {
                CodeKit.coding(tcpNetMessage.Body, 0, tcpNetMessage.BodyLen, KeyValue);
            }

            packetInfoQueue.Enqueue(tcpNetMessage);
            if (packetInfoQueue.Count > maxPacketQueueLength)
            {
                // 可能是断点等情况导致主线程锁住，主线程没有Dequeue，子线程一直在Enqueue, 导致数据包挤压.
                log.Error("数据包队列超出上限" + maxPacketQueueLength + " PushPacketBytesInSharedBufferQueueInThread- 可能是断点等情况导致游戏主线程暂停，主线程没有处理消息队列中的消息，而子线程一直在接收消息，最终导致数据包积压过多超过默认的上限值.");
                CloseSocketAll();
                GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID);
            }

            return 0;
        }

        public bool IsSocketConnect
        {
            get { return (m_IsLobbyConnected && !isAppQuite); }
            set
            {
                if (log.IsInfoEnabled)
                    log.Info("IsSocketConnect:" + IsSocketConnect);
                m_IsLobbyConnected = value;
            }
        }
        private bool m_IsLobbyConnected = false;
        private long m_LastLobbyReceiveTime = 0;
        private bool isDealyShowPacket = false;
        
        /// <summary>
        /// 设置是否延迟显示数据包
        /// </summary>
        /// <param name="isDealyShowPacket">是否延迟</param>
        /// <param name="para">参数</param>
        public void SetIsDealyShowPacket(bool isDealyShowPacket,int para=0)
        {
            this.isDealyShowPacket = isDealyShowPacket;
            if (log.IsInfoEnabled)
                log.Info("setIsDealyShowPacket:"+ isDealyShowPacket+"----para:"+ para);
        }
        
        /// <summary>
        /// 获取是否延迟显示数据包
        /// </summary>
        /// <returns>是否延迟</returns>
        public bool GetIsDealyShowPacket()
        {
           return isDealyShowPacket ;
        }

        /// <summary>
        /// 检查Socket是否连接
        /// </summary>
        /// <returns>是否连接</returns>
		public bool SocketIsConnect()
		{
			return this.IsSocketConnect;
		}
        
		ConcurrentQueue<TcpNetMessage> cachePacketInfoQueue = new ConcurrentQueue<TcpNetMessage>();
       
        /// <summary>
        /// 重置缓存数据包队列
        /// </summary>
        public void ReSetCachePacketInfoQueue()
        {
            cachePacketInfoQueue = new ConcurrentQueue<TcpNetMessage>();
        }
        
        private int m_count = 0;
        private int m_i = 0;
        
        /// <summary>
        /// 游戏时间更新和消息处理
        /// </summary>
        /// <param name="fEvent">帧回调事件</param>
        public void GameTimeAndUpdate(FrameCallbackEvent fEvent)
        {
            if (isAppQuite) return;
            m_count = cachePacketInfoQueue.Count;
            //优先处理缓存队列
            if (!isDealyShowPacket && m_count >0)
            {
                for (m_i = 0; m_i < m_count; m_i++)
                {
                    if (!cachePacketInfoQueue.TryDequeue(out var packetInfo))
                    {
                        break;
                    }
                    DealPackMessage(packetInfo);
                }
            }
            m_count = packetInfoQueue.Count;
            for (m_i = 0; m_i < m_count; m_i++)
            {
                if (!packetInfoQueue.TryDequeue(out var packetInfo))
                {
                    break;
                }
                if (!isDealyShowPacket)
                {
                    DealPackMessage(packetInfo);
                }
                else
                {
                    DealPackMessage(packetInfo);
                }
            }

            checkMessageTime -= Time.deltaTime;
            if (checkMessageTime <= 0)
            {
				if (dependGameObjListenerList.Count <= 0)	return;
				RemoveDepMessageListener();
				checkMessageTime = 1;
            }
        }

        /// <summary>
        /// 获取缓存数据包队列大小
        /// </summary>
        /// <returns>队列大小</returns>
        public int GetcachePacketInfoQueueSize()
        {
            return cachePacketInfoQueue.Count;
        }

        /// <summary>
        /// 处理接收到的数据包
        /// </summary>
        /// <param name="tcpNetMessage">网络消息</param>
        private void DealPackMessage(TcpNetMessage tcpNetMessage)
        {
            ////GameLog.Log("调试：主循环开始处理消息包：packetID：" + packetInfo.messageID + " 索引：" + i);
            IExtensible message = DeserializePackage(tcpNetMessage.Body, tcpNetMessage.PacketId);
            try
            {
                Execute(message, tcpNetMessage.PacketId);
            }
            catch (Exception e)
            {
                if (log.IsErrorEnabled)
                    log.Error("DealPackMessage", e);
            }
        }

        /// <summary>
        /// 移除依赖消息监听器
        /// </summary>
        void RemoveDepMessageListener()
		{
			removeListenerList.Clear();
			IEnumerator<KeyValuePair<short, List<Listener>>> itor = dependGameObjListenerList.GetEnumerator();
			while (itor.MoveNext())
			{
				KeyValuePair<short, List<Listener>> item = itor.Current;
				for (int i = item.Value.Count - 1; i >= 0; i--)
				{
					Listener eventListener = item.Value[i];
					if (null == eventListener.lifeDependTarget)
					{
						listenerStack.Push(eventListener);
						item.Value.Remove(eventListener);
						messageListenerList[item.Key].Remove(eventListener);
					}
				}
				if (messageListenerList[item.Key].Count == 0)
				{
					messageListenerList.Remove(item.Key);
				}
				if (item.Value.Count == 0)
				{
					removeListenerList.Add(item.Key); // 保存需要删除的事件
				}
			}

			int len = removeListenerList.Count;
			for (int i = 0; i < len; i++)
			{
				dependGameObjListenerList.Remove(removeListenerList[i]);
			}
		}

        /// <summary>
        /// 关闭所有Socket连接
        /// </summary>
        public void CloseSocketAll()
        {
            if (log.IsInfoEnabled)
                log.Info("CloseSocketAll");
            m_IsLobbyConnected = false;
#if UNITY_WEBGL
            WebGLSocketManager.Inst.ClientClose();
#elif !UNITY_SERVER
            TcpNetworkModuleIL.Instance.Socket.StopNetwork(TcpSocket.TcpSocket.ChannelTypeEnum.Lobby);
#endif
        }

        /// <summary>
        /// 关闭Lobby Socket连接
        /// </summary>
        void CloseSocketLobby()
        {
            if (log.IsInfoEnabled)
                log.Info("CloseSocketLobby");
            m_IsLobbyConnected = false;
#if UNITY_WEBGL
            WebGLSocketManager.Inst.ClientClose();
#elif !UNITY_SERVER
            TcpNetworkModuleIL.Instance.Socket.StopNetwork(TcpSocket.TcpSocket.ChannelTypeEnum.Lobby);
#endif
        }

        /// <summary>
        /// 断开与游戏服务器的连接
        /// </summary>
        public void DeConnectToGameServer()
        {
            m_IsLobbyConnected = false;
            CloseSocketLobby();
        }

        /// <summary>
        /// 连接到游戏服务器
        /// </summary>
        /// <param name="ip">服务器IP</param>
        /// <param name="port">服务器端口</param>
        public void ConnectToGameServer(string ip, int port)
        {
            ConnectLobby(ip, port);
        }

        private void ConnectLobby(string ipStr, int portNum)
        {
#if UNITY_WEBGL
            WebGLSocketManager.Inst.ConnectSocket((ipStr.EndsWith("changyou.com") ? "wss://" : "ws://") + ipStr + ":" + portNum + "/websocket");
#elif !UNITY_SERVER
            TcpNetworkModuleIL.Instance.Socket.ConnectLobby(ipStr, portNum);
#endif
        }
        
        /// <summary>
        /// 发送消息包到服务器
        /// </summary>
        /// <param name="messageID">消息ID</param>
        /// <param name="message">消息内容</param>
        /// <returns>是否成功发送</returns>
        public bool SendPacketToServerEx(short messageID, IExtensible message)
        {
            if (!IsSocketConnect)
            {
                if (messageID != MessageID.CL_LOGIN_REQ && messageID != MessageID.CL_PlayerData_REQ)
                {
                    if (messageID != MessageID.CLUpdateServerTime && messageID != MessageID.CLHeartBeat)
                    {
                        SendPacketInfo sendPacketInfoTmp = new SendPacketInfo();
                        sendPacketInfoTmp.messageID = messageID;
                        sendPacketInfoTmp.message = message;
                        
                        if (noSendCachePackets.Count > 10)
                        {
                            noSendCachePackets.Dequeue();  //丢弃一个
                        }
                        noSendCachePackets.Enqueue(sendPacketInfoTmp);
                    }
                }
                return false;
            }
            SendToLobby(messageID, message);
            return true;
        }

        /// <summary>
        /// 发送到Lobby
        /// </summary>
        /// <param name="netMessageId">消息ID</param>
        /// <param name="message">消息内容</param>
        void SendToLobby(short netMessageId, IExtensible message)
        {
            byte[] array = SerializePackageIL(netMessageId, message);
            if (netMessageId != MessageID.CL_LOGIN_REQ && netMessageId != MessageID.CL_PlayerData_REQ)
            {
                if (netMessageId != MessageID.CLUpdateServerTime && netMessageId != MessageID.CLHeartBeat)
                {
                    cacheLastSendPacketInfo.messageID = netMessageId;
                    cacheLastSendPacketInfo.message = message;
                    cacheLastSendPacketInfo.sendTime = Time.realtimeSinceStartup;
                }
                else if (Time.realtimeSinceStartup - cacheLastSendPacketInfo.sendTime > 0.5f)
                {
                    cacheLastSendPacketInfo.messageID = 0;
                    cacheLastSendPacketInfo.message = null;
                }
            }
#if UNITY_WEBGL
            if(WebGLSocketManager.Inst.getWebSocket()==null)
            {
                GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, data:new CE_CLIENT_DISCONNECTED { args = 1 });
                return;
            }

            WebGLSocketManager.Inst.SendClientMessage(netMessageId, array);
#elif !UNITY_SERVER
            TcpNetworkModuleIL.Instance.Socket.SendNetMessageLobby(netMessageId, array);
#endif
        }

        /// <summary>
        /// 序列化消息包
        /// </summary>
        /// <param name="netMessageId">消息ID</param>
        /// <param name="message">消息内容</param>
        /// <returns>序列化后的字节数组</returns>
        public byte[] SerializePackageIL(short netMessageId, IExtensible message)
        {
            //=============== 原 Google.Protobuf 序列化 ===========
            // byte[] array = message.ToByteArray();
            
            //============== ProtoBuf-Net 序列化===================
            byte[] array = null;
            using (MemoryStream stream = new MemoryStream())
            {
                ProtoBuf.Serializer.Serialize(stream, message);
                stream.Position = 0;
                array = new byte[stream.Length];
                stream.Read(array, 0, array.Length);
            }
            
            if (GlobalFieldDefine.encryptEnable)
            {
                CodeKit.coding(array, 0, array.Length, KeyValue);
            }
            LogCS_SC(netMessageId, false, message);
            return array;
        }
        
        /// <summary>
        /// 序列换消息包为二进制结构。
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public byte[] SerializePackage(IExtensible message)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                ProtoBuf.Serializer.Serialize(stream, message);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// 反序列化消息包
        /// </summary>
        /// <param name="reciveBuffer">接收到的字节数组</param>
        /// <param name="messageID">消息ID</param>
        /// <returns>反序列化后的消息对象</returns>
        public IExtensible DeserializePackage(byte[] reciveBuffer, short messageID)
        {
            //=============== 原 Google.Protobuf 反序列化 ===========
            /*if (MessageID2Class.messageIDMap.ContainsKey(messageID))
            {
				if (null != codedInputStream)
					codedInputStream.Reset(reciveBuffer);
				else
					codedInputStream = new CodedInputStream(reciveBuffer);
                ProtoBuf.IExtensible message;
                try
                {
                	message = MessageID2Class.GetMessageByID(messageID);
                    message.MergeFrom(codedInputStream);
                }
                catch (System.Exception ex)
                {
                    GameLog.LogError("DeserializePackage failed id=" + messageID);
                    throw ex;
                }
				LogCS_SC(messageID, true, message);// Log日志
                return message;
            }*/
            
            //============== ProtoBuf-Net 反序列化===================
            if (MessageID2Class.messageIDMap.ContainsKey(messageID))
            {
                IExtensible message;
                try
                {
                    message = MessageID2Class.GetMessageByID(messageID);
                    using (MemoryStream stream = new MemoryStream(reciveBuffer))
                    {
                        message = (IExtensible) ProtoBuf.Serializer.Deserialize(message.GetType(), stream);
                    }

                }
                catch (System.Exception ex)
                {
                    if (log.IsWarnEnabled)
                        log.WarnFormat("DeserializePackage failed id={0}", messageID);
                    throw ex;
                }
                LogCS_SC(messageID, true, message);// Log日志
                return message;
            }
            else
            {
                if (log.IsErrorEnabled)
                {
                    log.ErrorFormat("收到消息[{0}]没有注册，请在BasePacket_ID2Type.cs中注册消息ID ", messageID);
                    if (reciveBuffer != null)
                        reciveBuffer.Log();
                    else
                        log.Error("reciveBuffer = null");
                }
                return null;
            }
        }

        /// <summary>
        /// 执行消息
        /// </summary>
        /// <param name="message">消息对象</param>
        /// <param name="messageID">消息ID</param>
        public void Execute(IExtensible message, short messageID)
        {
            List<Listener> list;
            if (messageListenerList.TryGetValue(messageID, out list))
            {
				int len = list.Count;
				for (int i = 0; i < len; i++)
                {
                    GameObject lifedepend = list[i].lifeDependTarget;
                    Action<IExtensible> callback = list[i].callback;

                    if(null != lifedepend &&  null != callback)
                    {
                        callback(message);
                    }
                }
            }
        }
        
		/// <summary>
		/// 打印Log日志
		/// </summary>
		/// <param name="msgId">消息包ID</param>
		/// <param name="isSC">是否是客户端发送的消息</param>
		/// <param name="msg">是否是客户端发送的消息</param>
        [System.Diagnostics.Conditional("_LOG")]
        private void LogCS_SC(short msgId, bool isSC, IExtensible msg)
        {
            if (log.IsDebugEnabled)
            {
                // 心跳包不再打印
                if (msgId == MessageID.LCHeartBeat || msgId == MessageID.CLHeartBeat)
                    return;
                Type type = msg.GetType();
                MessageInfoAttribute info = type.GetCustomAttributes(typeof(MessageInfoAttribute), false).FirstOrDefault() as MessageInfoAttribute;
                if (info == null)
                    info = new MessageInfoAttribute("\" \"");
                string logColor = type.Name.Contains("Guild") ? "green" : "yellow";
                if (isSC)
                    log.Debug($"<color={logColor}>[Socket]收到消息：<-- msgId： {msgId} msgName: {type.Name}, 注释：{info.commentsString}, 消息数据: {LitJson.JsonMapper.ToJson(msg)}</color>");
                else
                    log.Debug($"<color={logColor}>[Socket]发送消息：--> msgId: {msgId} msgName: {type.Name}, 注释：{info.commentsString}, 消息数据: {LitJson.JsonMapper.ToJson(msg)}</color>");
            }
        }

        ///--------------------------------- 连接微服务相关 ----------------------///

        /// <summary>
        /// 生成token
        /// </summary>
        private string GenerateToken(string guid, string zone, long timestamp)
        {
            var rawString = $"{guid}#{zone}#{timestamp}#{webSocketKey}";
            using var md5 = System.Security.Cryptography.MD5.Create();
            var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(rawString));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        /// <summary>
        /// 连接微服务
        /// </summary>
        /// <param name="address"></param> 微服务地址
        /// <param name="guid"></param> 玩家guid
        /// <param name="zone"></param> 服务区
        public void ConnectMicroService(string address, string guid, string zone)
        {
            if (log.IsInfoEnabled)
                log.InfoFormat("ConnectMicroService, address: {0}, guid: {1}, zone={2}", address, guid, zone);
            //webSocket = new WebSocket(address, guid, zone);
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var token = GenerateToken(guid, zone, timestamp);
            var uribd = new UriBuilder(address)
            {
                Query = $"guid={guid}&zoneworld={zone}&time={timestamp}&token={token}"
            };
            webSocket = new WebSocket(uribd.ToString());
            if (webSocket != null)
            {
                webSocket.OnOpen += this.MicroServiceOnOpen;
                webSocket.OnClose += this.MicroServiceOnClose;
                webSocket.OnError += this.MicroServiceOnError;
                webSocket.OnMessage += this.MicroServiceOnMessage;
                webSocket.ConnectAsync();
            }
        }


        /// <summary>
        /// 连接微服务已打开的消息响应
        /// </summary>
        public void MicroServiceOnOpen(object sender, OpenEventArgs args)
        {
            if (log.IsInfoEnabled)
                log.Info("MicroServiceOnOpen websocket success!");
            //ChatMsgMgr.Inst.OnTestSystemChat();
        }

        /// <summary>
        /// 连接微服务已关闭的消息响应
        /// </summary>
        public void MicroServiceOnClose(object sender, CloseEventArgs args)
        {
            if (log.IsInfoEnabled)
                log.Info("MicroServiceOnClose websocket OnClose!");
        }

        /// <summary>
        /// 连接微服务发生错误的消息响应
        /// </summary>
        public void MicroServiceOnError(object sender, ErrorEventArgs args)
        {
            if (log.IsErrorEnabled)
                log.ErrorFormat("MicroServiceOnError websocket OnError: {0}", args.Message);
        }

        /// <summary>
        /// 连接微服务回复消息的消息响应, todo 处理有问题 只处理，聊天，不应该抛出一个事件吗？？
        /// </summary>
        public void MicroServiceOnMessage(object sender, MessageEventArgs args)
        {
            if (log.IsDebugEnabled)
                log.Debug("MicroServiceOnMessage websocket OnMessage!");
            WebSocketMessage msg = WebSocketHelper.Deserialize(args.RawData);
            if (msg != null)
            {
               // todo 
            }
        }

        /// <summary>
        /// 发送数据给微服务
        /// </summary>
        /// <param name="message"></param>   
        public void SendMessageToMicroService(WebSocketMessage message)
        {
            byte[] msgByteArray = WebSocketHelper.Serialize(message);
            webSocket.SendAsync(msgByteArray);
        }

        //主动断开聊天微服务
        public void CloseMicroService()
        {
            if (webSocket != null && webSocket.ReadyState == WebSocketState.Open)
            {
                webSocket.CloseAsync();
            }
        }

    }
}
