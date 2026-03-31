// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GLocalDefine.cs
// Time:        2022-05-19 17:01:04
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: GLocalDefine 启动阶段本地化key定义，不可热更
// ========================================================================

namespace GameFramework.Logic
{
	/// <summary>
	/// 框架层本地化定义，业务层机制定义在这里。
	/// </summary>
	public static class GlobalLocalDefine
	{
		/// <summary>
		///游戏初始化。
		/// </summary>
		public const int GAME_INIT = 1001;
		/// <summary>
		/// 游戏配置初始化。
		/// </summary>
		public const int GAME_CONFIG_INIT = 1002;
		/// <summary>
		/// 游戏退出。
		/// </summary>
		public const int GAME_QUIT = 1003;
		/// <summary>
		///	 游戏重启。
		/// </summary>
		public const int GAME_RESTART = 1004;
		/// <summary>
		/// 游戏网络错误。
		/// </summary>
		public const int GAME_NET_ERROR = 1005;
		/// <summary>
		/// 解析资源信息。
		/// </summary>
		public const int PARSE_RES_INFO = 1006;
		/// <summary>
		/// 获取最新版本信息。
		/// </summary>
		public const int PARSE_LAST_VERSION = 1007;
		/// <summary>
		/// 安装包异常。
		/// </summary>
		public const int PKG_EXP = 1008;
		/// <summary>
		/// 应用更新提示。
		/// </summary>
		public const int UPDATE_APP = 1009;
		/// <summary>
		/// 应用更新提示。
		/// </summary>
		public const int SERVER_ERR = 1010;
		/// <summary>
		/// 资源版本信息。
		/// </summary>
		public const int RES_VERSION_INFO = 1011;
		/// <summary>
		/// 资源服务器失败。
		/// </summary>
		public const int RES_CONNECT_FAIL = 1012;
		/// <summary>
		/// 资源列表信息。
		/// </summary>
		public const int RES_INFO_LIST = 1013;
		/// <summary>
		/// 设备内存不足。
		/// </summary>
		public const int RES_MEM_NOT_ENOUGH = 1014;
		/// <summary>
		/// 资源下载信息。移动网络
		/// </summary>
		public const int RES_DOWNLOAD_INFO_MOBILE = 1015;
		/// <summary>
		/// 资源下载信息。WIFI网络
		/// </summary>
		public const int RES_DOWNLOAD_INFO_WIFI = 1016;
		/// <summary>
		/// 确认。
		/// </summary>
		public const int OK = 1017;
		/// <summary>
		/// 取消。
		/// </summary>
		public const int CANCEL = 1018;
		/// <summary>
		/// 资源下载失败。
		/// </summary>
		public const int RES_DOWNLOAD_FAIL = 1019;
		/// <summary>
		/// 资源下载中。
		/// </summary>
		public const int RES_LOADING = 1020;
		/// <summary>
		/// 网络不可用。
		/// </summary>
		public const int NO_NETWORK_REACHABLE = 1021;
		/// <summary>
		/// 网络不可用。
		/// </summary>
		public const int NO_NETWORK = 1022;
		/// <summary>
		/// 资源更新异常。
		/// </summary>
		public const int RES_UPDATE_ISSUES = 1023;
		/// <summary>
		/// 移动网络切换为移动网络。
		/// </summary>
		public const int NET_SWITCH_MOBILE = 1023;
	}
}