// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKPlatformData.cs
// Tag:         平台相关数据
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: SDKPlatformData 平台相关数据，暂时未使用。历史之前迁移过来
// ========================================================================

namespace GameFramework.SDK
{
	public class AndroidCallData
	{
		public string func { get; set; }
	}

	public class DeviceData
	{
		public string ChannelId { get; set; }
		public string MediaChannelId { get; set; }
		public string BIDeviceId { get; set; }
		public int AppVersionCode { get; set; }
		public string AppVersionName { get; set; }
		public int SdkVersionCode { get; set; }
		public string SdkVersionName { get; set; }
	}

	public class GoodsData
	{
		public int goods_number { get; set; }
		public int type;
		public string goods_register_id { get; set; }
		public double goods_price { get; set; }
		public string goods_describe { get; set; }
		public string goods_name { get; set; }
		public string goods_icon { get; set; }
		public int goods_id { get; set; }
	}

	public class PayHistoryData
	{
		public string order_id { get; set; }
		public double goods_price { get; set; }
		public int goods_number { get; set; }
		public string goods_name { get; set; }
		public int order_status { get; set; }
		public string create_date { get; set; }
		public string order_status_msg { get; set; }
	}

	public class ResultCallFlag
	{
		public bool result { get; set; }
	}

	public class ResultCallData
	{
		public bool result { get; set; }
		public string data { get; set; }
	}

	public class ResultCallHost
	{
		public bool result { get; set; }
		public int status { get; set; }
		public string desp { get; set; }
		public string re_url { get; set; }
		public string sl_url { get; set; }
		public string host { get; set; }
	}

	public class ResultMessage
	{
		public int state_code { get; set; }
		public string message { get; set; }
	}

	public class PayResultMessage
	{
		public bool result { get; set; }
		public string message { get; set; }
	}

	public class ShareResult3
	{
		public string result { get; set; }
		public int shareResultCode { get; set; }
	}

	public class ShareResult2
	{
		public ShareResult3 data { get; set; }
	}

	public class ShareResult1
	{
		public string data { get; set; }
	}

	public class LoginResult
	{
		public string userid { get; set; }
		public string extension { get; set; }
	}

	public class FailMessage
	{
		public int err_code { get; set; }
		public string message { get; set; }
	}

	public class FailResult
	{
		public FailMessage data { get; set; }
	}

	public class AuthData
	{
		public int auth_state { get; set; }
		public int age { get; set; }
		public string birthday { get; set; }
	}

	public class CertficateSuccess
	{
		public AuthData data { get; set; }
	}

	public class CertficateFailed
	{
		public string data { get; set; }
	}
}