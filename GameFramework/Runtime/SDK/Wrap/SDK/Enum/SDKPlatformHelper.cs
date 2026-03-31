// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKPlatformHelper.cs
// Tag:         sdk平台辅助类
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: SDKPlatformHelper sdk平台辅助类，当前只定义BI枚举，没有改名字，避免相关引用修改
// ========================================================================

public class SDKPlatformHelper
{
	public enum EEventID
	{
		//InitGame = 10000,                   // 初始化                                     10000
		InitSDKSuccess = 10001, // sdk初始化成功                          10001
		InitSDKFailure, //sdk初始化失败                                  10002
		SplashComplete, //加载platform.txt结束 	                       10003
		ConnectResServerComplete, //连接资源配置服务器成功                          10004
		ConnectResServerFailure, //连接资源配置服务器失败                           10005
		RequestVersionInfoSuccess, //请求版本信息成功                                10006
		RequestVersionInfoFailure, //请求版本信息失败                                10007
		ResourceInitComplete, //版本号信息初始化完成                            10008
		DownloadPackStart, //开始下载 整包更新   跳转到商店                   10009
		DownloadVersionFileSuccess, //下载资源版本res_version 文件成功                 10010
		DownloadVersionFileFailure, //下载资源版本res_version 文件失败                10011
		VersionListUpdateSuccess, //版本资源列表更新成功                            10012
		VersionListParseSuccess, //版本资源列表解析成功,资源检查完成                 10013
		VersionListParseFailure, //版本资源列表解析失败                             10014
		ResourceUpdateStart, //资源更新开始                                    10015
		ResourceUpdateAllComplete, //资源更新全部完成                                 10016
		ResourceUpdateSuccess, //资源更新成功                                    10017
		ResourceUpdateFailure, //资源更新失败                                    10018
		EnterLoginUI, //进入登录界面                                    10019
		ClientStartLogin, //游戏开始登录                                    10020
		ClientStartSendLogin, //游戏发送登录请求                                 10021
		ClientReceiveToken, //向web获取到Token 成功                           10022
		ClientReceiveTokenFailed, //向web获取到Token 失败                           10023
		ClientLoginLobbyStart, //向Lobby发送登录                                 10024
		ServerLobbyToWebStart, //   游戏服务端  向web发送登录                     10025
		ServerLobbyToWebResult, //  游戏服务端  登录结果token                     10026
		ServerLobbyPlayerReadyed, // 游戏服务端    服务器的玩家的数据准备好            10027
		ClientRecLoginSuccess, //     客户端接  接受成功消息                       10028
		ClientRecLoginFailed, //     客户端接收 接受验证失败                      10029
		ClientToLobbyFristPack, //    客户端向Lobby 发送第一个 消息包请求数据        10030
		ServerToClientPlayerData, // 游戏服务端    服务器端返回玩家数据                10031
		PlayerDataResError, //玩家数据请求失败                                  10032
		GoToGame, //开始切场景到游戏                                  10033
		EnterGameOK, //成功进入主界面                                    10034

		//=============新手引导id占用eventID段，其他在此之前加====
		GuideStartEventID = 1000000,
	}

	public class AFDownLoadEvent
	{
		public const string af_hotupdate_begin = "af_hotupdate_begin";
		public const string af_hotupdate_fail = "af_hotupdate_fail";
		public const string af_hotupdate_succeed = "af_hotupdate_succeed";
	}
}