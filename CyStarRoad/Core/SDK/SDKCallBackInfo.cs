using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.SDK;
using HotFix_Project;
using LitJson;
using UnityEngine;

namespace Game.Core
{
	public class SDKCallBackInfo : TSingleton<SDKCallBackInfo>
	{
		/// <summary>
		/// 本地显示的充值的相关信息
		/// </summary>
		public class SDKLocalGoodInfo
		{
			public string productId; //ccxtxm.gp.128
			public string type; //inapp
			public string price; //$69.48
			public string price_amount_micros; //6633991
			public string price_currency_code; //SGD
			public string title; //328元档 (Dragon Rider-CBT)
			public string description; //328元档
		}


#if UNITY_ANDROID
        public static string SdkType = "1";
#else
		public static string SdkType = "0";
#endif

		private GameObject SDKCallBackInfoObj;

		private JsonData loginData;

		private string _argsData;

		public string uuid;

		private string token;

		private string opCode;

		private string channelId;

		public int PrePayGoodId { get; private set; }
		public ChargeType PrePayGoodType { get; private set; }

		public PaymentModuleType PrePayModuleType { get; private set; }

		public string getArgsData()
		{
			return _argsData;
		}

		public string fireBaseToken { get; set; }

		private Dictionary<SDKAccountType, string> bindAccountDict = new Dictionary<SDKAccountType, string>();
		private Dictionary<string, SDKLocalGoodInfo> _cacheShowGoodsInfo = new Dictionary<string, SDKLocalGoodInfo>();

		public void PopTips(string text, int m_type = 0, string imageName = "", int num = 0)
		{
			// UI_NoticeTipsUP_Logic.Inst.PopTips(text, (NoticeType)m_type, imageName, num);
		}

		public bool VerifyToken(JsonData dataJson, string device_id)
		{
			if (dataJson == null)
			{
				GameLog.LogError("cysdk callback  data is null,content：" + dataJson.ToJson());
				return false;
			}

			string tokenTmp = "";
			string opcodeTmp = "";
			string channelIdTmp = "";
			string mcyid = "";
#if CY_CN_SDK //国内外sdk登录返回的json结构不一样，需要根据宏定义单独处理
			tokenTmp = dataJson["validateInfo"].ToString();
			token = tokenTmp;

			opcodeTmp = dataJson["opcode"].ToString();
			opCode = opcodeTmp;

			channelIdTmp = dataJson["channel_id"].ToString();
			channelId = channelIdTmp;
#elif CY_HW_SDK
            tokenTmp = dataJson["body"]["token"].ToString();
            token = tokenTmp;

            opcodeTmp = "";
            opCode = opcodeTmp;

            channelIdTmp = dataJson["channel_id"].ToString();
            channelId = channelIdTmp;

            mcyid = dataJson["body"]["cyid"].ToString();
            GameLog.Log("com.cyou.minigameforeign 聚合海外SDK        登陆成功  VerifyToken接口  tokenTmp：" + tokenTmp + "-----channelIdTmp:" + channelIdTmp + "----mcyid:" + mcyid);
            GameLog.Log("com.cyou.minigameforeign 聚合海外SDK        登陆成功  VerifyToken接口  device_id：" + device_id +"接口获取的device数值是："+ dataJson["body"]["device_id"].ToString());
#endif
			JsonData dataParam = new JsonData();
			dataParam["validateinfo"] = tokenTmp;
			dataParam["opcode"] = opcodeTmp;
			dataParam["channel_id"] = channelIdTmp;
			dataParam["device_id"] = device_id;
#if CY_HW_SDK
            dataParam["cyid"] = mcyid;
#endif
			_argsData = dataParam.ToJson();
			return true;
		}

		public void BindAccountSuccess()
		{
			// UI_Setting_AccountBindingPop_Logic logic =
			//     GameUISystem.Inst.TryGetUI<UI_Setting_AccountBindingPop_Logic>(UIID.UI_Setting_AccountBindingPop);
			// if (logic != null)
			// {
			//     logic.RefreshView();
			// }
		}

		public void SetSdkLoginState(bool loginSuccess)
		{
			UI_LoginGame_Logic uI_LoginGame_Logic = GameUISystem.Inst.TryGetUI<UI_LoginGame_Logic>(UIID.UI_LoginGame);
			if (uI_LoginGame_Logic != null)
			{
				if (loginSuccess)
				{
					uI_LoginGame_Logic.sdkLoginSuccess();
				}
				else
				{
					uI_LoginGame_Logic.InitUIState();
				}
			}
			else
			{
				ClientNetworkManager.Inst.ClearNetConnectAndNetCache();

				if (loginSuccess)
				{
					GameUtiles.LogOutToLoginScene(GlobalDataMgr.BackLoginUIFrom.Other);
				}
				else
				{
					GameUtiles.LogOutToLoginScene(GlobalDataMgr.BackLoginUIFrom.FirstLogin);
				}
			}
		}

		private void SetBindAccount(SDKAccountType loginType, string accountId)
		{
			if (string.IsNullOrEmpty(accountId))
				return;
			bindAccountDict.Add(loginType, accountId);
		}

		/**
		 * 获取已绑定的第三方账号ID,无绑定为""(空字符串)
		 */
		public string GetBindAccount(SDKAccountType type)
		{
			if (bindAccountDict == null || !bindAccountDict.ContainsKey(type))
				return "";
			return bindAccountDict[type];
		}

		private bool DealBindAccount(JsonData data)
		{
			bool retData = false;
			if (data.Keys.Contains("info"))
			{
				data = data["info"];
			}

			bindAccountDict.Clear();
			//账号绑定信息处理
			if (data.Keys.Contains("googleId") && data["googleId"] != null)
			{
				retData = true;
				SetBindAccount(SDKAccountType.Google, data["googleId"].ToString());
			}

			if (data.Keys.Contains("facebookId") && data["facebookId"] != null)
			{
				retData = true;
				SetBindAccount(SDKAccountType.Facebook, data["facebookId"].ToString());
			}

			if (data.Keys.Contains("appleId") && data["appleId"] != null)
			{
				retData = true;
				SetBindAccount(SDKAccountType.Apple, data["appleId"].ToString());
			}

			if (data.Keys.Contains("gamecenterId") && data["gamecenterId"] != null)
			{
				retData = true;
				SetBindAccount(SDKAccountType.GameCenter, data["gamecenterId"].ToString());
			}

			return retData;
		}

		/// <summary>
		/// sdk回调信息
		/// </summary>
		/// <param name="jsonData"></param>
		public void CallBackHotFixScriptCallback(JsonData jsonData)
		{
			GameLog.Info("[SDKCallback] 收到sdk回调，开始进行回调处理"); //这里进行国内、国外区分，方便后序管理
			if (!Context.IsSDK)
			{
				return;
			}

			int eventCode = (int)jsonData["state_code"];
			switch (eventCode)
			{
				case SDKResultCodeWarp.LOGIN_SUCCESS:
				{
					GameLog.Info("spr----sdk------获取账号信息成功");
					// PlatformGame.game().getBindInfo();
					// PlatformGame.game().getFirebaseTokenString();
					loginData = jsonData["data"];
					VerifyToken(loginData, SDKManager.Inst.Config.GetDeviceId());
					SetSdkLoginState(true);
					break;
				}
				case SDKResultCodeWarp.SWITCH_ACCOUNT_SUCCESS:
				{
					GameLog.Info("spr----sdk------获取账号信息成功");
					// PlatformGame.game().getBindInfo();
					// PlatformGame.game().getFirebaseTokenString();
					loginData = jsonData["data"];
					if (VerifyToken(loginData, SDKManager.Inst.Config.GetDeviceId()))
					{
						SetSdkLoginState(true);
					}
					else
					{
						// string str = GameLocalization.GetText(1080664);
						// UI_NoticeTipsUP_Logic.Inst.PopTips(str);
					}
					break;
				}
				case SDKResultCodeWarp.SWITCH_ACCOUNT_FAILED:
				{
					GameLog.Info("spr----sdk------" + jsonData["data"].ToString());
					int errCodeState = (int)jsonData["data"]["err_code"];
					if (errCodeState == 12501)
					{
						// string str = GameLocalization.GetText(1080667);
						// UI_NoticeTipsUP_Logic.Inst.PopTips(str);
					}
					else
					{
						// UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["data"]["message"].ToString());
					}
					break;
				}
				case SDKResultCodeWarp.BIND_INFO_FAILED:
				{
					// UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["data"]["message"].ToString());
					break;
				}
				case SDKResultCodeWarp.LOGIN_FAILED:
				{
					GameLog.LogError("spr----sdk------ login error：ResultCode.LOGIN_FAILED：" + jsonData["data"].ToString());
					// UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["message"].ToString());
					SetSdkLoginState(false);
					SDKManager.Inst.sdkLogin();
					break;
				}
				case SDKResultCodeWarp.BIND_INFO_SUCCESS:
				{
					JsonData data = jsonData["data"];
					GameLog.Info("spr----sdk------获取到账号绑定信息:" + data.ToString());
					bool bangDing = DealBindAccount(data);
					// if (bangDing)
					// {
					//     UI_NoticeTipsUP_Logic.Inst.PopTips("您现在是访客登录，为防止账号丢失，请尽快关联正式账号");
					// }
					BindAccountSuccess();
					break;
				}
				case SDKResultCodeWarp.BIND_ACCOUNT_SUCCESS:
				{
					GameLog.Info("spr----sdk------绑定第三方账号成功");
					JsonData data = jsonData["data"];
					// PlatformGame.game().getBindInfo();
					GameLog.Info("spr----sdk------获取到账号绑定信息:" + data.ToString());
					SDKManager.Inst.appsflyer_CustomEvent("af_account");
					break;
				}
				case SDKResultCodeWarp.FIREBASE_TOKEN_SUCCESS:
				{
					JsonData fbData = jsonData["data"];
					GameLog.Info("spr----sdk------FIREBASE_TOKEN_SUCCESS");
					if (fbData != null && fbData.Keys.Contains("firebase_token"))
					{
						fireBaseToken = fbData["firebase_token"].ToString();
						GameLog.Info("spr----sdk------GetFireBaseToken Success->" + fbData.ToString());
					}
					break;
				}
				case SDKResultCodeWarp.BIND_ACCOUNT_FAILED:
				{
					GameLog.Info("spr----sdk------get firebase token fail", true);
					int errCodeState = (int)jsonData["data"]["err_code"];
					if (errCodeState == 12501)
					{
						// string str = GameLocalization.GetText(1080666);
						// UI_NoticeTipsUP_Logic.Inst.PopTips(str);
					}
					else
					{
						// UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["data"]["message"].ToString());
					}
					break;
				}
				case SDKResultCodeWarp.FIREBASE_TOKEN_FAILED:
				{
					// GameLog.Info("spr----sdk------get firebase token fail", true);
					// UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["data"]["message"].ToString());
					break;
				}
				case SDKResultCodeWarp.LOCAL_GOODS_SUCCESS:
				{
					JsonData data = jsonData["data"];
					GameLog.Log("spr----sdk------LOCAL_GOODS_SUCCESS 拉取商品列表成功,data: " + data);
					InitLocalGoodsDataCallback(data);
					break;
				}
				case SDKResultCodeWarp.GOODS_FAILED:
				{
					GameLog.Info("spr----sdk------get goodsData fail", true);
					var dataStr = jsonData["data"].ToString();
					if (dataStr.Length < 1)
					{
						// UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["message"].ToString());
					}
					else
					{
						// UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["data"]["message"].ToString());
					}
					break;
				}
				case SDKResultCodeWarp.PAY_SUCCESS:
				{
					// GameLog.Info("spr----sdk------支付成功");
					// UI_NoticeTipsUP_Logic.Inst.PopTips(GameLocalization.GetText(1000336));

					// 橙柚返回格式：{"state_code":100,"message":"支付成功","data":{"uid":"514001190042104","order_id":"debug25022115122764262586","price":"0.01"}}
					JsonData data = jsonData["data"];
					// if (_cacheGoodsInfo.ContainsKey( data["productId"].ToString()))
					// {
					//     Goods goods = _cacheGoodsInfo[data["productId"].ToString()];
					//     GameLog.Log("spr----sdk------AF PurchaseCompletio 上报"+goods.goodsPrice+goods.goodsRegisterId);
					//     var t2 = new Dictionary<string, object>();
					//     t2.Add(goods.goodsRegisterId, goods.goodsRegisterId.ToString());
					//     SDKManager.Inst.appsflyer_EventPurchaseCompletion(goods.goodsPrice.ToString(), t2);
					// }
					break;
				}
				case SDKResultCodeWarp.PAY_FAILED:
				{
					// GameLog.Info("spr----sdk------支付失败");
					// UI_NoticeTipsUP_Logic.Inst.PopTips(GameLocalization.GetText(1000337));
					break;
				}
				case SDKResultCodeWarp.PAY_PATCH_SUCCESS:
				{
					GameLog.LogError("com.cyou.minigameforeign 聚合海外SDK        补单成功");
					break;
				}
				case SDKResultCodeWarp.PAY_PATCH_FAILED:
				{
					// var dataStr = jsonData["data"].ToString();
					// if (dataStr.Length < 1)
					// {
					// 	UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["message"].ToString());
					// }
					// else
					// {
					// 	UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["data"]["message"].ToString());
					// }
					break;
				}
				case SDKResultCodeWarp.LOCAL_GOODS_FAILED:
				{
					// var dataStr = jsonData["data"].ToString();
					// if (dataStr.Length < 1)
					// {
					// 	UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["message"].ToString());
					// }
					// else
					// {
					// 	UI_NoticeTipsUP_Logic.Inst.PopTips(jsonData["data"]["message"].ToString());
					// }
					break;
				}
				case SDKResultCodeWarp.LOGOUT:
				{
					GameLog.LogWarning("收到SDK登出消息");
					//TODO 
					// NetSender.Instance.SendCL_PlayerData_LoginOut();
					// SDKManager.Inst.logout();
					// GameUtiles.LogOutToLoginScene(GlobalDataSystem.BackLoginUIFrom.Logout);
					break;
				}
				case SDKResultCodeWarp.CERTIFICATE_OPEN_TIME_END:
				{
					GameLog.LogWarning("收到SDK 防沉迷未成年开放时间结束消息");
					//TODO 
					LoginManager.Inst.Logout();
					break;
				}
			}
		}

		/**
		 * 拉取到商品列表的回调函数
		 */
		public void InitLocalGoodsDataCallback(JsonData jsonGoods)
		{
			GameLog.Log("InitLocalGoodsDataCall111back:" + jsonGoods.ToJson());
			GameLog.Log("InitLocalGoodsDataCall222back:" + jsonGoods.Count);
			_cacheShowGoodsInfo.Clear();

            JsonData jsonGoodsLocalList = jsonGoods["goodsLocalList"];
            GameLog.Log("InitLocalGoodsDataCall333back:" + jsonGoodsLocalList.Count);
            for (int i = 0; i < jsonGoodsLocalList.Count; i++)
            {
                JsonData jd = jsonGoodsLocalList[i];
                GameLog.Log("localgoodInfo:" + jd.ToJson());
                var localGoodInfo = new SDKLocalGoodInfo();

                localGoodInfo.productId = jd["goods_register_id"].ToString();
                localGoodInfo.type = "";
                localGoodInfo.price = jd["local_goods_price"].ToString();
                localGoodInfo.price_amount_micros = "";
                localGoodInfo.price_currency_code = jd["local_goods_currencyCode"].ToString();
                localGoodInfo.title = jd["local_goods_name"].ToString();
                localGoodInfo.description = jd["local_goods_describe"].ToString();

                GameLog.Log("localgoodInfo::productId::" + localGoodInfo.productId);
                _cacheShowGoodsInfo.Add(localGoodInfo.productId, localGoodInfo);
            }
		}

		public void SetPrePayGoods(int payGoodsId, PaymentModuleType moduleType, ChargeType chargeType)
		{
			PrePayGoodId = payGoodsId;
			PrePayGoodType = chargeType;
			PrePayModuleType = moduleType;
		}

		public void ClearPrePayGoods()
		{
			PrePayGoodId = -1;
			PrePayGoodType = ChargeType.None;
			PrePayModuleType = PaymentModuleType.Shop;
		}

		/// <summary>
		/// 充值接口
		/// </summary>
		/// <param name="payGoodsId"></param>
		/// <param name="moduleType"></param>
		/// <param name="chargeType"></param>
		public void PayGoodsId(int payGoodsId, PaymentModuleType moduleType, ChargeType chargeType,
				string serverToken = "")
		{
			GameLog.Debug("PayGoodsId:" + payGoodsId + ",,," + chargeType + ",,," + "0" + ",,," +
			            GlobalDataMgr.Inst.playerBaseInfo.PlatformID + ",,," +
			            GlobalDataMgr.Inst.playerBaseInfo.NickName + 
					" ServerToken:" + serverToken);
			String platGoodsId = GetPayPlatGoodsId(payGoodsId, chargeType);

			//非sdk包模拟gm指令发送
			if (!Context.IsSDK)
			{
				CLGmReq dataReq = new CLGmReq();
				dataReq.Content = string.Format($"19 {(int)moduleType} {payGoodsId}");
				GameNetWorkSystem.Inst.SendPacketToServerEx(dataReq.ID, dataReq);
				return;
			}

			SDKGoodsWarp goodsWarp = SDKManager.Inst.Game.GetGoods(platGoodsId);
			if (goodsWarp != null)
			{ 
				goodsWarp.setGoodsId(GlobalDataMgr.Inst.playerBaseInfo.PlatformID.ToString());
				goodsWarp.setServerId(GlobalDataMgr.Inst.playerBaseInfo.BornServerId);  //设置服务器id
				goodsWarp.setServerName(GlobalDataMgr.Inst.playerBaseInfo.BornServerId.ToString());
				goodsWarp.setRoleName(GlobalDataMgr.Inst.playerBaseInfo.NickName);
				goodsWarp.setPushInfo(serverToken);
				SDKManager.Inst.Game.Pay(goodsWarp);
			}
			else
			{
				//重新请求商品列表
				SDKManager.Inst.getSdkGoodsList();
				//提示错误信息  1000338  未找到配置项
				// UI_NoticeTipsUP_Logic.Inst.PopTips(GameLocalization.GetText(1000338));
			}
		}

		/// <summary>
		/// 获取本地显示的 货币信息
		/// </summary>
		/// <param name="payGoodsId"></param>
		/// <param name="chargeType"></param>
		/// <returns></returns>
		public SDKLocalGoodInfo getSdkLocalGoodInfo(int payGoodsId, ChargeType chargeType)
		{
			GameLog.Log("getSdkLocalGoodInfo:" + payGoodsId + ",,," + chargeType);
			String platGoodsId = GetPayPlatGoodsId(payGoodsId, chargeType);
			SDKLocalGoodInfo retData = null;
			if (!_cacheShowGoodsInfo.TryGetValue(platGoodsId, out retData))
			{
				// //重新请求商品列表
				// SDKManager.Inst.getSdkGoodsList();
				// //提示错误信息  1000347  未找到配置项
				// UI_NoticeTipsUP_Logic.Inst.PopTips(GameLocalization.GetText(1000338));
			}

			return retData;
		}

		/// <summary>
		/// 显示价格
		/// </summary>
		/// <param name="payGoodsId"></param>
		/// <param name="chargeType"></param>
		/// <returns></returns>
		public string getGoodPrice(int payGoodsId, ChargeType chargeType)
		{
			SDKLocalGoodInfo sdkLocalGoodInfo = getSdkLocalGoodInfo(payGoodsId, chargeType);
			if (null == sdkLocalGoodInfo)
			{
				if (chargeType == ChargeType.Diamond)
				{
					TableMidasDiamond tableMidasDiamond = TableMidasDiamond.GetDataByID(payGoodsId);
					int paymentID = tableMidasDiamond.PaymentID;
					TablePayment payment = TablePayment.GetDataByID(paymentID);
					return formatPrice("$" + payment.PriceShow.ToString());
				}
				else
				{
					TableMidasItem tableMidasItem = TableMidasItem.GetDataByID(payGoodsId);
					return formatPrice("$" + tableMidasItem.RmbPayShow);
				}
			}
			else
			{
				string price = sdkLocalGoodInfo.price;
				return formatPrice(price);
				// return sdkLocalGoodInfo.price;
			}
		}

		private string formatPrice(string price)
		{
			// 查找小数点的位置
			if (price.EndsWith(".00")) //去掉 .00
			{
				price = price.Substring(0, price.Length - 3);
			}

			return price;
		}

		public SDKGoodsWarp GetGoodsInfo(int payGoodsId, ChargeType chargeType)
		{
			String platGoodsId = GetPayPlatGoodsId(payGoodsId, chargeType);
			SDKGoodsWarp goodsWarp = SDKManager.Inst.Game.GetGoods(platGoodsId);
			return goodsWarp;
		}

		public string GetPayPlatGoodsId(int payGoodsId, ChargeType chargeType)
		{
			String retData = "";
			if (chargeType == ChargeType.Item)
			{
				TableMidasItem tableMidasItem = TableMidasItem.GetDataByID(payGoodsId);
				if ("1".Equals(SdkType)) //android
				{
					retData = tableMidasItem.AndroidStoreID;
				}
				else
				{
#if CY_CN_SDK
					retData = tableMidasItem.IOSStoreID;
#elif CY_HW_SDK
                    retData = tableMidasItem.IOSHWStoreID;
#endif
				}
			}
			else
			{
				TableMidasDiamond tableMidasDiamond = TableMidasDiamond.GetDataByID(payGoodsId);
				if (tableMidasDiamond != null)
				{
					if ("1".Equals(SdkType)) //android
					{
						retData = tableMidasDiamond.AndroidStoreID;
					}
					else
					{
						retData = tableMidasDiamond.IOSStoreID;
					}
				}
			}

			return retData;
		}
	}
}