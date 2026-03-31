// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ChannelStruct.cs
// Time:        2025-09-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: ChannelStruct 发送给webserver的结构
// ========================================================================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameFramework.Logic
{
    /// <summary>
    /// 发送给webserver的结构
    /// </summary>
    public class ChannelStruct
    {
        /// <summary>
        /// 渠道信息
        /// </summary>
        public string channel;
        /// <summary>
        /// 渠道返回的唯一id
        /// 非SDK登录 账号名
        /// MSDK登录 gOpenId
        /// </summary>
        public string uuid;
        /// <summary>
        /// SDK类型
        /// </summary>
        public string sdktype;
        /// <summary>
        /// 双渠道信息
        /// </summary>
        public string bichannel;
        /// <summary>
        /// MSDK登录 鉴权MD5校验码
        /// </summary>
        public string code;
        /// <summary>
        /// 平台信息
        /// </summary>
        public string platform;
        /// <summary>
        /// 版本信息
        /// </summary>
        public string version;
        /// <summary>
        /// SVN版本信息
        /// </summary>
        public string svnVersion;
        /// <summary>
        /// cysdk 客户端登录成功后接受的数据
        /// </summary>
        public string data;
        /// <summary>
        /// 4位ServerID，在国内环境中需要做为参数传递上来（由选服列表提供）
	    /// 海外环境不需要客户端传递上来，只是根据uuid是否注册过来使用已注册过的账号，目前可以理解为一个UUID只能有一个账号角色，不能选服。
        /// </summary>
        public int logicServerId;
    }
    /// <summary>
    /// 这里是Gateway服务器返回的数据结构。
    /// </summary>
    // public class LobbyInfo
    // {
    //     /// <summary>
    //     /// 服务器ID
    //     /// </summary>
    //     public int serverID { get; set; }
    //     /// <summary>
    //     /// 服务器主机地址
    //     /// </summary>
    //     public string host { get; set; }
    //     /// <summary>
    //     /// 服务器端口
    //     /// </summary>
    //     public int port { get; set; }
    //     /// <summary>
    //     /// WebSocket端口
    //     /// </summary>
    //     public int ws_port { get; set; }
    // }
    
    /// <summary>
    /// 服务器返回的结果数据，webserver下发的json中的数据结构，属性名称大小写要匹配json中的key
    /// </summary>
    public class ResultData
    {
        // /// <summary>
        // /// 大厅服务器信息
        // /// </summary>
        // public LobbyInfo lobbyInfo { get; set; }
        /// <summary>
        /// 验证令牌
        /// </summary>
        public string token { get; set; }
        /// <summary>
        /// 平台ID
        /// </summary>
        public long platformID { get; set; }
        /// <summary>
        /// 米大师的数据信息
        /// </summary>
        public string midasZoneId { get; set; }
        /// <summary>
        /// SDK数据
        /// </summary>
        public string sdkData { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string errorContent { get; set; }
        /// <summary>
        /// gateway服务器地址
        /// </summary>
        public string gatewayAddr { get; set; }
        /// <summary>
        /// gateway服务器地址, websocket服务器地址
        /// </summary>
        public string gatewayWsAddr { get; set; }
        /// <summary>
        /// 服务器ID
        /// </summary>
        public int logicServerId { get; set; }

        public SdkVerifyData sdkVerifyData { get; set; }

        public List<MicroServiceData> chatServices { get; set; }
        public List<MicroServiceData> friendServices { get; set; }
        public List<MicroServiceData> playerInfoServices { get; set; }
        public List<MicroServiceData> rankServices { get; set; }
        public List<MicroServiceData> redeemCodeServices { get; set; }
    }

    /// <summary>
    /// 微服务数据
    /// </summary>
    public class MicroServiceData
    {
        public string id { get; set; }
        public string name { get; set; }
        public List<MicroServiceAddressData> addresses { get; set; }
    }

    /// <summary>
    /// 微服务地址数据
    /// </summary>
    public class MicroServiceAddressData
    {
        public string host { get; set; }
        public int port { get; set; }
        public string url { get; set; }
        public string type { get; set; }
    }
    
    public class SdkVerifyData
    {
        public bool flag { get; set; }
        public string gameUid { get; set; }
        public string channelOid { get; set; }
        public string accessToken { get; set; }
    }
    
    /// <summary>
    /// Web服务器返回的JSON数据结构，属性名称大小写要匹配json中的key。
    /// 注意：只可以是class，不能是struct，否则il会报错 不能对字段类型进行操作之类的。。。
    /// </summary>
    public class WebServerResultJsonStruct
    {
        /// <summary>
        /// 结果代码
        /// </summary>
        public int result { get; set; }
        /// <summary>
        /// 提示类型
        /// </summary>
        public string msg { get; set; }
        /// <summary>
        /// 返回的数据
        /// </summary>
        public ResultData data { get; set; }
    }
    ///// <summary>
    ///// 服务端的请求数据
    ///// </summary>
    //public class ServerDoRequest
    //{
    //    /// <summary>
    //    /// 平台类型（android或ios）
    //    /// </summary>
    //    public string platform;
    //    /// <summary>
    //    /// 平台号（如4001等）
    //    /// </summary>
    //    public string store;
    //    /// <summary>
    //    /// 统计信息
    //    /// </summary>
    //    public string quality;
    //    /// <summary>
    //    /// 当前版本信息
    //    /// </summary>
    //    public string version;
    //    /// <summary>
    //    /// 客户端服务器列表时间戳
    //    /// </summary>
    //    public string stime;
    //    /// <summary>
    //    /// 最新公告的时间
    //    /// </summary>
    //    public string atime;
    //    /// <summary>
    //    /// 客户端时间戳
    //    /// </summary>
    //    public string timestamp;
    //}
    /// <summary>
    /// SDK服务器信息
    /// </summary>
    public class SdkServerInfo
    {
        /// <summary>
        /// 平台ID
        /// </summary>
        public int plat { get; set; }
        /// <summary>
        /// 服务器IP
        /// </summary>
        public String serverIp { get; set; }
        /// <summary>
        /// 服务器端口
        /// </summary>
        public String serverPort { get; set; }
        /// <summary>
        /// 服务器名称
        /// </summary>
        public String serverName { get; set; }
    }
    
    /// <summary>
    /// 公告信息
    /// </summary>
    public class AnnounceInfo
    {
	    public String NoticeId { get; set; }
	    public string Title { get; set; }
	    public string Priority { get; set; }
	    public String Context1 { get; set; }
	    public String Context2 { get; set; }
	    public String Context3 { get; set; }
	    public string CreateTime { get; set; }
	    public string LastTime { get; set; }
	    public int AutoOpen { get; set; }
	    public string BgUrl { get; set; }
    }
    
    public class WebAnnounceJsonStruct
	{
	    public int result { get; set; }
	    public int autoOpen { get; set; }
	    public List<AnnounceInfo> noticelistdata { get; set; }
	}

	public class WebAnnounceResponse
	{
		public List<AnnounceInfo> data { get; set; }
	}

	public class WebServerListJsonStruct
	{
		public int result { get; set; }
		public List<ServerListData> serverlistdata { get; set; }
	}

	public class ServerListData
	{
		// public string Ip { get; set; }
		// public int Port { get; set; }
		public int Recommend { get; set; }
		public int ServerId { get; set; }
		public string ServerName { get; set; }
		public int Status { get; set; }
		public int ServerBigId { get; set; }
		public ServerInfo ServerInfo { get; set; }
		public string ServerOpenTime { get; set; }
		public int IsNew { get; set; }
	}

	public class ServerInfo
	{
		public string ServerPlayerCount { get; set; }
		public string ServerStatus { get;set; }
		public int ServerId { get; set; }
	}

    ///// <summary>
    ///// 服务器响应数据
    ///// </summary>
    //public class ServerDoResponse
    //{
    //    /// <summary>
    //    /// 登录game ip
    //    /// </summary>
    //    public string gameIP { get; set; }
    //    /// <summary>
    //    /// 登录game port
    //    /// </summary>
    //    public int gamePort { get; set; }
    //    /// <summary>
    //    /// 服务器配置的最新版本
    //    /// </summary>
    //    public string serverVersion { get; set; }
    //    /// <summary>
    //    /// 是否为高级白名单用户
    //    /// </summary>
    //    public int advanced { get; set; }
    //    /// <summary>
    //    /// 登录需要的大版本号
    //    /// </summary>
    //    public int loginNeedBigNum { get; set; }
    //}

    ///// <summary>
    ///// Web服务器响应的JSON数据结构，属性名称大小写要匹配json中的key。
    ///// 注意：只可以是class，不能是struct，否则il会报错
    ///// </summary>
    //public class WebServerDoResultJsonStruct
    //{
    //    /// <summary>
    //    /// 结果代码
    //    /// </summary>
    //    public int result { get; set; }
    //    /// <summary>
    //    /// 响应数据
    //    /// </summary>
    //    public ServerDoResponse data { get; set; }
    //}

    /// <summary>
    /// Web服务器响应的JSON数据结构，属性名称大小写要匹配json中的key。
    /// 注意：只可以是class，不能是struct，否则il会报错
    /// </summary>
    public class WebServerVersionJsonStruct
    {
        /// <summary>
        /// 结果代码
        /// </summary>
        public int result { get; set; }
        /// <summary>
        /// 响应数据
        /// </summary>
        public VersionResponse data { get; set; }
    }
    
    /// <summary>
    /// Web服务器选择结果的JSON数据结构，属性名称大小写要匹配json中的key。
    /// 注意：只可以是class，不能是struct，否则il会报错
    /// </summary>
    public class WebServerSelectResultJsonStruct
    {
        /// <summary>
        /// 结果代码
        /// </summary>
        public int result { get; set; }
        /// <summary>
        /// 服务器选择结果数据
        /// </summary>
        public ServerSelectResultData data { get; set; }
    }
    /// <summary>
    /// 服务器选择结果数据
    /// </summary>
    public class ServerSelectResultData
    {
        /// <summary>
        /// 最后登录的服务器ID
        /// </summary>
        public int lastLoinServerId { get; set; }
        /// <summary>
        /// 角色所在服务器列表
        /// </summary>
        public List<ServerRoleData> haveRoleServerList { get; set; }
        /// <summary>
        /// 推荐服务器列表
        /// </summary>
        public List<ServerSelectData> allServerList { get; set; }
    }
    /// <summary>
    /// 服务器角色数据
    /// </summary>
    public class ServerRoleData
    {
        /// <summary>
        /// 本地服务器ID
        /// </summary>
        public int localServerId { get; set; }
        /// <summary>
        /// 平台ID
        /// </summary>
        public long platformID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string nickName { get; set; }
        /// <summary>
        /// 等级
        /// </summary>
        public int level { get; set; }
        /// <summary>
        /// 战斗力
        /// </summary>
        public string powCombat { get; set; }
        /// <summary>
        /// 头像图标
        /// </summary>
        public string headIcon { get; set; }
        /// <summary>
        /// 是否在线
        /// </summary>
        public int isOnline { get; set; }
        /// <summary>
        /// 离线开始时间
        /// </summary>
        public int offlineStartTime { get; set; }
    }
    /// <summary>
    /// 服务器选择数据
    /// </summary>
    public class ServerSelectData
    {
        /// <summary>
        /// 逻辑服务器ID
        /// </summary>
        public int logicServerId { get; set; }
        /// <summary>
        /// 逻辑服务器名称
        /// </summary>
        public string logicServerName { get; set; }
        /// <summary>
        /// 逻辑服务器组ID
        /// </summary>
        public int logicGroupId { get; set; }
        /// <summary>
        /// 逻辑服务器组名称
        /// </summary>
        public string logicGroupName { get; set; }
        /// <summary>
        /// 是否推荐
        /// </summary>
        public int tuiJian { get; set; }
        /// <summary>
        /// 服务器状态
        /// </summary>
        public int state { get; set; }
        /// <summary>
        /// 显示状态
        /// </summary>
        public int showStatus { get; set; }
    }

    /// <summary>
    /// 版本请求数据
    /// </summary>
    public class VersionRequest
    {
        /// <summary>
        /// 平台类型（android或ios）
        /// </summary>
        public string platform;
        /// <summary>
        /// 平台号（如4001等）
        /// </summary>
        public string channel;
        /// <summary>
        /// 当前版本信息
        /// </summary>
        public string version;
    }

    /// <summary>
    /// 服务器响应数据
    /// </summary>
    public class VersionResponse
    {
        /// <summary>
        /// 服务器信息列表
        /// </summary>
        public string serverListUrl { get; set; }
        /// <summary>
        /// 公告信息列表
        /// </summary>
        public string announceInfoUrl { get; set; }

        /// <summary>
        /// web服务器URL
        /// </summary>
        public string webUrl { get; set; }

        /// <summary>
        /// 包的URL，命名规则："ccxt_1234_AB3DF2.apk"（文件名:ccxt 包体大小:1234 crc32校验码:AB3DF2）
        /// </summary>
        public String apUrl { get; set; }
        /// <summary>
        /// 资源URL
        /// </summary>
        public String resUrl { get; set; }
        /// <summary>
        /// 资源文件的MD5
        /// </summary>
        public string resVersionMd5 { get; set; }
        /// <summary>
        /// 服务器配置的最新版本
        /// </summary>
        public string serverVersion { get; set; }

        /// <summary>
        /// 登录需要的大版本号
        /// </summary>
        public int loginNeedBigNum { get; set; }
    }
}
