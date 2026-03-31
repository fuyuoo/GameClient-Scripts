using System;
using System.Collections.Generic;
using System.IO;
using TcpSocket;
using UnityEngine;
#if UNITY_WEBGL
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using UnityWebSocket;
using ErrorEventArgs = UnityWebSocket.ErrorEventArgs;
#endif
namespace Game.Core
{
#if UNITY_WEBGL
    /// <summary>
    /// 管理 WebGL WebSocket 连接的类
    /// </summary>
    public class WebGLSocketManager
    {
        private static WebGLSocketManager instance;

        /// <summary>
        /// 获取 WebGLSocketManager 的单例实例
        /// </summary>
        public static WebGLSocketManager Inst
        {
            get
            {
                if (instance == null)
                {
                    instance = new WebGLSocketManager();
                    instance.init();
                }

                return instance;
            }
        }

        private WebSocket _webSocket = null;  //websocket
        private WebSocketAsyncReceiveState _webSocketAsyncReceiveState;
        private string _address;            //链接的地址
        private bool _logState = true;             //网络日志状态
        private int _receiveCount;          //接受到的数据的数量
        private string _logStr;             //日志的字符串

        private IWebSocketEncode _webSocketEncode;
        private IWebSocketDecode _webSocketDecode;
        private Queue<NetMessage> m_ReceivePacketPool;
        private bool _webSocketClosing = false;// 标记webSocket已经进行关闭  防止递归死循环
        /// <summary>
        /// 获取当前的 WebSocket 实例
        /// </summary>
        /// <returns>当前的 WebSocket 实例</returns>
        public WebSocket getWebSocket()
        {
            return _webSocket;
        }

        private void init()
        {
            _webSocketEncode = new WebSocketEncode();
            _webSocketDecode = new WebSocketDecode();
            _webSocketAsyncReceiveState = new WebSocketAsyncReceiveState();
        }
        /// <summary>
        /// 连接到指定地址的 WebSocket
        /// </summary>
        /// <param name="address">WebSocket 地址</param>
        public void ConnectSocket(string address)
        {
            try
            {
                if (_webSocket != null && _webSocket.ReadyState != WebSocketState.Closed)
                {
                    _webSocket.CloseAsync();
                    _webSocket = null;
                }

                //GameLog.LogError("11111111111111ConnectSocket:" + address);
                _address = address;
                //GameLog.LogError("22222222222222ConnectSocket:" + address);
                _webSocket = new WebSocket(address);
                //GameLog.LogError("3333333333333ConnectSocket:" + address);
                _webSocket.OnOpen += Socket_OnOpen;
                //GameLog.LogError("4444444444444ConnectSocket:" + address);
                _webSocket.OnMessage += Socket_OnMessage;
                //GameLog.LogError("5555555555555ConnectSocket:" + address);
                _webSocket.OnClose += Socket_OnClose;
                //GameLog.LogError("666666666666ConnectSocket:" + address);
                _webSocket.OnError += Socket_OnError;
                //GameLog.LogError("777777777777ConnectSocket:" + address);
                _webSocketAsyncReceiveState.PacketHander = new GLNetPacketHeader();
                //GameLog.LogError("8888888888888ConnectSocket:" + address);
                _webSocketAsyncReceiveState.ResetReceiveHeader();
                leftLength = 0;
                AddLog(string.Format("Connecting..."));
                _webSocket.ConnectAsync();
            }
            catch (Exception e)
            {
                GameLog.LogError("ConnectSocket: " + e.ToString());
            }
        }
        /// <summary>
        /// 发送客户端消息
        /// </summary>
        /// <param name="packetId">消息 ID</param>
        /// <param name="packet">消息内容</param>
        public void SendClientMessage(short packetId, byte[] packet)
        {
            GameLog.Log("WebGLSocketManager SendClientMessage:" + packetId);
            NetMessage netMessage = new NetMessage();
            netMessage.PacketId = packetId;
            netMessage.BodyLen = packet.Length;
            netMessage.Body = packet;
            try
            {
                byte[] packetBytes = new byte[netMessage.BodyLen + 6];
                _webSocketEncode.encode(netMessage, packetBytes);
                SendMessage(packetBytes);
            }
            catch (Exception e)
            {
                GameLog.LogError("WebGLSocketManager SendClientMessage:" + e.ToString());
            }
        }
        /// <summary>
        /// 发送数据信息
        /// </summary>
        /// <param name="sendData">要发送的数据</param>
        public void SendMessage(byte[] sendData)
        {
            if (_webSocket != null && _webSocket.ReadyState == WebSocketState.Open)
            {
                // var bytes = System.Text.Encoding.UTF8.GetBytes("hello world::::::");
                GameLog.Log("WebGLSocketManager SendMessageSendMessageSendMessage:" + sendData.Length);
                _webSocket.SendAsync(sendData);
            }
            else
            {
                GameLog.Log("网络链接 没有准备好：" + _webSocket.ReadyState);
                GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });  
            }
        }
        /// <summary>
        /// 发送字符串消息
        /// </summary>
        /// <param name="strData">要发送的字符串</param>
        public void SendMessageString(string strData)
        {
            if (_webSocket != null && _webSocket.ReadyState == WebSocketState.Open)
            {
                // var bytes = System.Text.Encoding.UTF8.GetBytes("hello world::::::");
                GameLog.Log("WebGLSocketManager SendMessageStringSendMessageStringSendMessageString:" + strData.Length);
                _webSocket.SendAsync(strData);
            }
            else
            {
                GameLog.Log("网络链接 没有准备好：" + _webSocket.ReadyState);
            }
        }
        private Queue<NetMessage> _netMessages = new Queue<NetMessage>();
        /// <summary>
        /// 链接建立成功
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void Socket_OnOpen(object sender, OpenEventArgs e)
        {
//            GameLog.LogError(string.Format("Connected: {0}", _address));
            GameNetWorkSystem.Inst.IsSocketConnect = true;
            //m_LastLobbyReceiveTime = DateTimeUtility.currentUTCTimeSeconds;
            GameEvent.DispatchEvent(CE_SOCKETCONNECTED.ID);
            // WebSocketTest.Ins.complateCallBack();
            _webSocketClosing = false;
        }
        private  long leftLength = 0;
        /// <summary>
        /// 监听接到的数据信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Socket_OnMessage(object sender, MessageEventArgs e)
        {
            GameLog.Log("WebGLSocketManager Socket_OnMessageSocket_OnMessage");
            if (e.IsBinary)
            {
                GameLog.Log(string.Format("Receive Bytes:" + e.RawData.Length));
                if (e.RawData.Length > 0)
                {
                    // WebSocketTest.Ins.receive(e.RawData);
                    // return;
                    if (_webSocketAsyncReceiveState.IsHeadParsed())
                    {
                        _webSocketAsyncReceiveState.Stream.Write(e.RawData, 0, e.RawData.Length);
                        for (int i = 0; i < 100; i++)
                        {
                            if (e.RawData.Length + leftLength  >= _webSocketAsyncReceiveState.Stream.Length)
                            {
                                _webSocketDecode.decode(_webSocketAsyncReceiveState.Stream,
                                    _webSocketAsyncReceiveState.PacketHander, _netMessages);
                                leftLength += _webSocketAsyncReceiveState.Stream.Length;

                                NetMessage packetTmp =  _netMessages.Dequeue();
                                int? ret = TcpHelper.OnReceivePacketCallbackLobby?.Invoke(packetTmp.PacketId, packetTmp.Body);
                                if (e.RawData.Length + leftLength == _webSocketAsyncReceiveState.Stream.Length)
                                {
                                    leftLength = 0;
                                    _webSocketAsyncReceiveState.ResetReceiveHeader();
                                    break;
                                }

                                _webSocketAsyncReceiveState.ResetReceiveHeader();
                                if (leftLength < e.RawData.Length)
                                {
                                    _webSocketAsyncReceiveState.Stream.Write(e.RawData, (int)leftLength, e.RawData.Length - (int)leftLength);
                                }
                                else
                                {
                                    break;
                                }
                            }
                            else
                            {
                                _webSocketAsyncReceiveState.ResetReceiveBody();
                                break;
                            }
                        }
                    }
                    else
                    {
                        _webSocketAsyncReceiveState.Stream.Write(e.RawData, 0, e.RawData.Length);
                        leftLength = 0;
                        for (int i = 0; i < 100; i++)
                        {
                            _webSocketDecode.decodeHeader(_webSocketAsyncReceiveState.Stream,
                                _webSocketAsyncReceiveState.PacketHander);
                            if (e.RawData.Length >= _webSocketAsyncReceiveState.Stream.Length)
                            {
                                _webSocketDecode.decode(_webSocketAsyncReceiveState.Stream,
                                    _webSocketAsyncReceiveState.PacketHander, _netMessages);

                                NetMessage packetTmp =  _netMessages.Dequeue();
                                int? ret = TcpHelper.OnReceivePacketCallbackLobby?.Invoke(packetTmp.PacketId, packetTmp.Body);
                                if (e.RawData.Length == _webSocketAsyncReceiveState.Stream.Length)
                                {
                                    leftLength = 0;
                                    _webSocketAsyncReceiveState.ResetReceiveHeader();
                                    break;
                                }
                                leftLength += _webSocketAsyncReceiveState.Stream.Length;
                                _webSocketAsyncReceiveState.ResetReceiveHeader();

                                if(leftLength < e.RawData.Length)
                                {
                                    _webSocketAsyncReceiveState.Stream.Write(e.RawData, (int)leftLength, e.RawData.Length - (int)leftLength);
                                }
                                else
                                {
                                    break;
                                }
                            }
                            else
                            {
                                _webSocketAsyncReceiveState.ResetReceiveBody();
                                leftLength = e.RawData.Length - leftLength;

                                if (leftLength < e.RawData.Length)
                                {
                                    _webSocketAsyncReceiveState.Stream.Write(e.RawData, (int)leftLength, e.RawData.Length - (int)leftLength);
                                }
                                break;
                            }
                        }
                    }
                }
            }
            else if (e.IsText)
            {
                AddLog(string.Format("Receive: {0}", e.Data));
            }
            _receiveCount += 1;
        }

        /// <summary>
        /// 响应 关闭 链接 Server Close
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Socket_OnClose(object sender, CloseEventArgs e)
        {
            AddLog(string.Format("Closed: StatusCode: {0}, Reason: {1}", e.StatusCode, e.Reason));
        }
        /// <summary>
        /// 客户端 关闭 客户端链接
        /// </summary>
        public void ClientClose()
        {
            GameNetWorkSystem.Inst.IsSocketConnect = false;
            if (_webSocket != null&&_webSocketClosing)
            {
                _webSocketClosing = true;
                _webSocket.CloseAsync();
                _webSocket = null;
            }
        }
        /// <summary>
        /// 链接错误响应
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Socket_OnError(object sender, ErrorEventArgs e)
        {
            if ( _webSocket != null)
            {
                AddLog(string.Format("Error: {0}", e.Message));
                GameEvent.DispatchEvent(CE_CLIENT_DISCONNECTED.ID, new CE_CLIENT_DISCONNECTED { args = 1 });  
            }
        }

        /// <summary>
        /// 日志的数据
        /// </summary>
        /// <param name="str"></param>
        private void AddLog(string str)
        {
            if (!_logState)
            {
                return;
            }
            // if (str.Length > 100)
            // {
            //     str = str.Substring(0, 100) + "...";
            // }
            // _logStr = str + "\n";
            // if (_logStr.Length > 22 * 1024)
            // {
            //     _logStr = _logStr.Substring(_logStr.Length - 22 * 1024);
            // }
            GameLog.Log("netLog:" + _logStr);
        }
    }
#endif
}