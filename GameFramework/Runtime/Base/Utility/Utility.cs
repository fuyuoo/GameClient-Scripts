// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Utitity.Random.cs
// Time:        2021-06-23 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 辅助工具。
// ========================================================================

using System.Net;
using UnityEngine;

namespace GameFramework.Base
{
    public static partial class Utility
    {
        /// <summary>
        /// 网络可用。
        /// </summary>
        public static bool IsNetworkAvailable
        {
            get
            {
                return Application.internetReachability != NetworkReachability.NotReachable;
            }
        }

        /// <summary>
        /// 是否是无线
        /// </summary>
        public static bool IsWifi
        {
            get
            {
                return Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
            }
        }

        /// <summary>
        /// 获取运行时平台类型。
        /// </summary>
        /// <returns></returns>
        public static PlatformType GetRuntimePlatformType()
        {
            RuntimePlatform currentType = Application.platform;
            switch (currentType)
            {
                case RuntimePlatform.WindowsEditor:
                case RuntimePlatform.WindowsPlayer:
                    return PlatformType.Window;

                case RuntimePlatform.OSXEditor:
                case RuntimePlatform.OSXPlayer:
                    return PlatformType.MacOS;

                case RuntimePlatform.Android:
                    return PlatformType.Android;

                case RuntimePlatform.IPhonePlayer:
                    return PlatformType.iOS;
                
                case RuntimePlatform.WebGLPlayer:
                    return PlatformType.WebGL;
                
                case RuntimePlatform.LinuxEditor:
                case RuntimePlatform.LinuxPlayer:
                    return PlatformType.Linux;
                
                default:
                    return PlatformType.Invalid;
            }
        }

        /// <summary>
        /// 获取运行时平台类型名称。
        /// </summary>
        /// <returns></returns>
        public static string GetRuntimePlatformTypeName()
        {
            return GetRuntimePlatformType().ToString().ToLower();
        }

        /// <summary>
        /// 获取主机的ip地址。
        /// </summary>
        /// <returns></returns>
        public static string GetHostIpAddress()
        {
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }

            return null;
        }

        /// <summary>
        /// 获取主机ipv6的地址。
        /// </summary>
        /// <returns></returns>
        public static string GetHostIpv6Address()
        {
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                {
                    return ip.ToString();
                }
            }

            return null;
        }
    }
}
