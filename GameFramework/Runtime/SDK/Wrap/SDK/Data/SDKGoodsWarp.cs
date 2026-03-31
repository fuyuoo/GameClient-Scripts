// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SDKGoodsWarp.cs
// Tag:         sdk商品类型包装
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SDKGoodsWarp sdk商品类型包装，特别留意与内部goods接口是否一致
// ========================================================================

namespace GameFramework.SDK
{
	public class SDKGoodsWarp
	{
		public string goodsName;
		public string goodsRegisterId;
		public int goodsNumber;
		public double goodsPrice;
		public string goodsIcon;
		public string goodsDescribe;
		public string goodsId;

		public string roleId;
		public string roleName;
		public int roleLevel;
		public string partyName;
		public int balance;
		public int vipLevel;

		public int serverId;
		public string serverName;
		public string WXZoneId;

		public double totalPrice;
		public int type;
		public string pushInfo;
		public string gameGoodsId;

		public string jsonParam;

		public SDKGoodsWarp(string goodsName, int goodsNumber, string goodsId, string goodsRegisterId,
				double goodsPrice)
		{
			this.goodsName = goodsName;
			this.goodsNumber = goodsNumber;
			this.goodsId = goodsId;
			this.goodsRegisterId = goodsRegisterId;
			this.goodsPrice = goodsPrice;
		}

		public SDKGoodsWarp(string goodsName, int goodsNumber, string goodsId, string goodsRegisterId,
				double goodsPrice, string goodsIcon, string goodsDescribe, string roleId, string roleName,
				int roleLevel, string partyName, int balance, int vipLevel, int serverId, string serverName,
				double totalPrice, int type, string pushInfo, string gameGoodsId)
		{
			this.goodsName = goodsName;
			this.goodsRegisterId = goodsRegisterId;
			this.goodsNumber = goodsNumber;
			this.goodsPrice = goodsPrice;
			this.goodsIcon = goodsIcon;
			this.goodsDescribe = goodsDescribe;
			this.goodsId = goodsId;
			this.roleId = roleId;
			this.roleName = roleName;
			this.roleLevel = roleLevel;
			this.partyName = partyName;
			this.balance = balance;
			this.vipLevel = vipLevel;
			this.serverId = serverId;
			this.serverName = serverName;
			this.totalPrice = totalPrice;
			this.type = type;
			this.pushInfo = pushInfo;
			this.gameGoodsId = gameGoodsId;
		}

		public SDKGoodsWarp()
		{
		}

		/// <summary>
		/// 商品名称，从商品列表接口获得
		/// </summary>
		public SDKGoodsWarp setGoodsName(string goodsName)
		{
			this.goodsName = goodsName;
			return this;
		}

		public string getGoodsName()
		{
			return goodsName;
		}

		/// <summary>
		/// 商品ID，从商品列表接口获得
		/// </summary>
		public SDKGoodsWarp setGoodsRegisterId(string goodsRegisterId)
		{
			this.goodsRegisterId = goodsRegisterId;
			return this;
		}

		public string getGoodsRegisterId()
		{
			return goodsRegisterId;
		}

		/// <summary>
		/// 商品数量，从商品列表接口获得
		/// </summary>
		public SDKGoodsWarp setGoodsNumber(int goodsNumber)
		{
			this.goodsNumber = goodsNumber;
			return this;
		}

		public int getGoodsNumber()
		{
			return goodsNumber;
		}

		/// <summary>
		/// 商品价格，从商品列表接口获得，随意购(type==3)需要设置成用户输入的价格
		/// </summary>
		public SDKGoodsWarp setGoodsPrice(double goodsPrice)
		{
			this.goodsPrice = goodsPrice;
			return this;
		}

		public double getGoodsPrice()
		{
			return goodsPrice;
		}

		/// <summary>
		/// 商品icon，可以从商品列表获得，也可自定义或传空
		/// </summary>
		public SDKGoodsWarp setGoodsIcon(string goodsIcon)
		{
			this.goodsIcon = goodsIcon;
			return this;
		}

		public string getGoodsIcon()
		{
			return goodsIcon;
		}

		/// <summary>
		/// 商品描述，从商品列表接口获得
		/// </summary>
		public SDKGoodsWarp setGoodsDescribe(string goodsDescribe)
		{
			this.goodsDescribe = goodsDescribe;
			return this;
		}

		public string getGoodsDescribe()
		{
			return goodsDescribe;
		}

		/// <summary>
		/// 商品编号，从商品列表接口获得
		/// </summary>
		public SDKGoodsWarp setGoodsId(string goodsId)
		{
			this.goodsId = goodsId;
			return this;
		}

		public string getGoodsId()
		{
			return goodsId;
		}

		/// <summary>
		/// 角色id，研发根据角色信息传入
		/// </summary>
		public SDKGoodsWarp setRoleId(string roleId)
		{
			this.roleId = roleId;
			return this;
		}

		public string getRoleId()
		{
			return roleId;
		}

		/// <summary>
		/// 角色名，研发根据角色信息传入
		/// </summary>
		public SDKGoodsWarp setRoleName(string roleName)
		{
			this.roleName = roleName;
			return this;
		}

		public string getRoleName()
		{
			return roleName;
		}

		/// <summary>
		/// 角色等级，研发根据角色信息传入
		/// </summary>
		public SDKGoodsWarp setRoleLevel(int roleLevel)
		{
			this.roleLevel = roleLevel;
			return this;
		}

		public int getRoleLevel()
		{
			return roleLevel;
		}

		/// <summary>
		/// 工会名称，研发根据角色信息传入，如没有传空字符串
		/// </summary>
		public SDKGoodsWarp setPartyName(string partyName)
		{
			this.partyName = partyName;
			return this;
		}

		public string getPartyName()
		{
			return partyName;
		}

		/// <summary>
		/// 玩家当前元宝数，研发根据角色信息传入，如没有可传0
		/// </summary>
		public SDKGoodsWarp setBalance(int balance)
		{
			this.balance = balance;
			return this;
		}

		public int getBalance()
		{
			return balance;
		}

		/// <summary>
		/// vip等级，研发根据角色信息传入，如没有可传0
		/// </summary>
		public SDKGoodsWarp setVipLevel(int vipLevel)
		{
			this.vipLevel = vipLevel;
			return this;
		}

		public int getVipLevel()
		{
			return vipLevel;
		}

		/// <summary>
		/// 服务器id，Billing配置多分区回调，则传入对应支付回调服务器id
		/// </summary>
		public SDKGoodsWarp setServerId(int serverId)
		{
			this.serverId = serverId;
			return this;
		}

		public int getServerId()
		{
			return serverId;
		}

		/// <summary>
		/// 服务器名称，研发根据角色信息传入
		/// </summary>
		public SDKGoodsWarp setServerName(string serverName)
		{
			this.serverName = serverName;
			return this;
		}

		public string getServerName()
		{
			return serverName;
		}

		/// <summary>
		/// 微信小程序专用分区ID，在微信后台配置
		/// </summary>
		public SDKGoodsWarp setWXZoneId(string wxZoneId)
		{
			this.WXZoneId = wxZoneId;
			return this;
		}

		public string getWXZoneId()
		{
			return WXZoneId;
		}

		/// <summary>
		/// 总价格，随意购商品(商品type==3)使用，其他类型可传0
		/// </summary>
		public SDKGoodsWarp setTotalPrice(double totalPrice)
		{
			this.totalPrice = totalPrice;
			return this;
		}

		public double getTotalPrice()
		{
			return totalPrice;
		}

		/// <summary>
		/// 商品类型，从商品列表接口获得
		/// </summary>
		public SDKGoodsWarp setType(int type)
		{
			this.type = type;
			return this;
		}

		public int getType()
		{
			return type;
		}

		/// <summary>
		/// 透传参数，支付完成后会回传给游戏服
		/// </summary>
		public SDKGoodsWarp setPushInfo(string pushInfo)
		{
			this.pushInfo = pushInfo;
			return this;
		}

		public string getPushInfo()
		{
			return pushInfo;
		}

		/// <summary>
		/// 游戏商品ID，可以从商品列表获得，游戏如果没有用到可传空
		/// </summary>
		public SDKGoodsWarp setGameGoodsId(string gameGoodsId)
		{
			this.gameGoodsId = gameGoodsId;
			return this;
		}

		public string getGameGoodsId()
		{
			return gameGoodsId;
		}

		public void setJsonParam(string param)
		{
			jsonParam = param ?? string.Empty;
		}
		
		public string getJsonParam()
		{
			return jsonParam;
		}
	}
}