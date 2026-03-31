// //*********************************************************
// // Author:  zhouchen
// // Desc:	WebSocket的初始化
// // Date  :  Mon Jul  3 20:00:28 CST 2023
// //*********************************************************
//
// using Aurora.Framework;
// using System;
// using System.Collections;
// using System.Collections.Generic;
// using System.Reflection;
// // using Unity.VisualScripting;
// using UnityEngine;
// //using static UnityEditor.Profiling.FrameDataView;
//
// namespace Aurora.Game
// {
//     public class WebSocketInitComponent
//     {
//         public static WebSocketInitComponent Instance { get; set; }
//         public Dictionary<int, Type> WebSocketMsgTypes = new Dictionary<int, Type>();
//         public Dictionary<int, IWebSocketMsgHandlerCallback> WebSocketMsgHandlers = new Dictionary<int, IWebSocketMsgHandlerCallback>();
//     }
//
//     [ComponentSystem(typeof(WebSocketInitComponent))]
//     public static class WebSocketInitComponentSystem
//     {
//         //        [MethodAwake]
//         //        public static void OnAwake(WebSocketInitComponent self)
//         //        {
//         //            WebSocketInitComponent.Instance = self;
//
//         //            //self.Init();
//
//         ////             ChatMessage msg = new ChatMessage();
//         ////             msg.sender = "zhouchen";
//         ////             msg.timestamp = "aaaa";
//         //// 
//         ////             byte[] byteArray = WebSocketHelper.Serialize(msg);
//         //// 
//         ////             WebSocketMessage nResult = WebSocketHelper.Deserialize(byteArray);
//         //        }
//
//         // 进程启动时初始化
//         //public static void Init(this WebSocketInitComponent self)
//         //{
//         //    foreach (Type type in AssemblyManager.Instance.GetAllTypes<WebSocketMsgAttribute>())
//         //    {
//         //        // 整理Event
//         //        WebSocketMsgAttribute wsmAttr = type.GetCustomAttribute<WebSocketMsgAttribute>();
//         //        if (wsmAttr != null)
//         //        {
//         //            int id = wsmAttr.MessageID;
//         //            self.RegisterMsgTypes(id, wsmAttr.MsgType);
//         //        }
//         //    }
//         //    foreach (KeyValuePair<Type, List<string>> dic in AssemblyManager.Instance.GetAllTypeMethods<WebSocketMsgHandlerAttribute>())
//         //    {
//         //        for(int i = 0; i < dic.Value.Count; i ++)
//         //        {
//         //            var method = dic.Key.GetMethod(dic.Value[i]);
//         //            var msgMethodAttr = method.GetCustomAttribute<WebSocketMsgHandlerAttribute>();
//         //            if (msgMethodAttr == null)
//         //            {
//         //                continue;
//         //            }
//         //            var cb = WebSocketMsgHandlerBinder.Bind(msgMethodAttr, method);
//         //            //var myDelegate = Delegate.CreateDelegate(typeof(WebSocketMsgHandlerDelegate), method) as WebSocketMsgHandlerDelegate;
//         //            self.RegisterMsgHandlers(msgMethodAttr.MsgID, cb);
//         //        }
//         //    }
//         //}
//
//         public static Type GetMsgType(this WebSocketInitComponent self, int msgID)
//         {
//             Type tempType;
//             if (self.WebSocketMsgTypes.TryGetValue(msgID, out tempType)) 
//             {
//                 return tempType;
//             }
//
//             return null;
//         }
//
//         public static void RegisterMsgTypes(this WebSocketInitComponent self, int id, Type type)
//         {
//             if (self.WebSocketMsgTypes.ContainsKey(id))
//             {
//                 throw new Exception($"WebSocket RegisterMsgTypes id[{id} duplicated!!]");
//             }
//
//             self.WebSocketMsgTypes.Add(id, type);
//         }
//
//         public static IWebSocketMsgHandlerCallback GetMsgHandler(this WebSocketInitComponent self, int msgID)
//         {
//             IWebSocketMsgHandlerCallback tempDelegate;
//             if (self.WebSocketMsgHandlers.TryGetValue(msgID, out tempDelegate))
//             {
//                 return tempDelegate;
//             }
//
//             return null;
//         }
//
//         public static void RegisterMsgHandlers(this WebSocketInitComponent self, int msgID, IWebSocketMsgHandlerCallback handlerDel)
//         {
//             if (self.WebSocketMsgHandlers.ContainsKey(msgID))
//             {
//                 throw new Exception($"WebSocket RegisterMsgHandlers msgID[{msgID} duplicated!!]");
//             }
//
//             self.WebSocketMsgHandlers.Add(msgID, handlerDel);
//         }
//     }
// }
