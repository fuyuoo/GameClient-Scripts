// //*********************************************************
// // Author:  zhouchen
// // Desc:	WebSocket��Handler����
// // Date  :  Thu Jul  6 17:45:45 CST 2023
// //*********************************************************
//
// using Aurora.Framework;
// using System.Collections;
// using System.Collections.Generic;
// using System;
// using System.Reflection;
//
// namespace Aurora.Game
// {
//     public interface IWebSocketMsgHandlerCallback
//     {
//         public void Invoke(WebSocket es, WebSocketMessage msg);
//     }
//
//     public class WebSocketMsgHandlerCallback<T> : IWebSocketMsgHandlerCallback where T : WebSocketMessage
//     {
//         public Action<WebSocket, T> Callback;
//         public WebSocketMsgHandlerCallback(Action<WebSocket, T> cb)
//         {
//             Callback = cb;
//         }
//         public void Invoke(WebSocket es, WebSocketMessage msg)
//         {
//             if (Callback != null)
//             {
//                 Callback(es, msg as T);
//             }
//         }
//     }
//
//     public static class WebSocketMsgHandlerBinder
//     {
//         public static IWebSocketMsgHandlerCallback Bind(WebSocketMsgHandlerAttribute attr, MethodInfo mi)
//         {
//             Type actionGenericType = typeof(Action<,>);
//             Type actionType = actionGenericType.MakeGenericType(new Type[] { typeof(WebSocket), attr.MsgType });
//
//             Type callbackGenericType = typeof(WebSocketMsgHandlerCallback<>);
//             Type callbackType = callbackGenericType.MakeGenericType(new Type[] { attr.MsgType });
//             return Activator.CreateInstance(callbackType, new object[] { Delegate.CreateDelegate(actionType, mi) }) as IWebSocketMsgHandlerCallback;
//         }
//     }
// }