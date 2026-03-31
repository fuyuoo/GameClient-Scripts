using GameFramework.Logic;
using System;
using System.Collections.Generic;
using System.Reflection;
using GameFramework.Core;
using LitJson;
using UnityEngine;

namespace GameFramework.Logic
{
	public class HotfixUtils
	{
		#region 单例

		private static HotfixUtils instance;

		public static HotfixUtils Inst
		{
			get
			{
				if (instance == null)
					instance = new HotfixUtils();
				return instance;
			}
		}

		#endregion

		#region 内部字段

		//GameSystemInitController.Init 热更工程启动入口
		private bool hasHotFixInitMethod = true;

		//参数暂定最多缓存4个
		private object[] hotFixParams1 = new object[1];
		private object[] hotFixParams2 = new object[2];
		private object[] hotFixParams3 = new object[3];
		private object[] hotFixParams4 = new object[4];
		private object[] hotFixParams5 = new object[5];
		private object[] hotFixParams6 = new object[6];

		//主工程的类型和对象缓存
		Dictionary<string, CodeClassType?> codeInstanceMethodDic;

		#endregion

		#region 调用热更工程启动入口

		//调用热更工程启动入口
		public void HotFixInit()
		{
			if (null == codeInstanceMethodDic)
			{
				codeInstanceMethodDic = new Dictionary<string, CodeClassType?>();
			}

			PreloaderCoder.Invoke("HotFix_Project.GameInitController", "Init", null);
		}

		#endregion

		#region =====================外部调用===================

		#region 新手引导阶段相关

		//新手引导的按钮事件
		public void SendGuideBtnEvent(int instanceID)
		{
			hotFixParams1[0] = instanceID;
			GetHotFixData<bool>("HotFix_Project.GameGuideManager", "SendGuideBtnEvent", null, hotFixParams1);
		}

		//新手引导的按钮事件, 引导实现的简直让崩溃，耦合性太强
		public void SendWeakGuideBtnEvent(int instanceID)
		{
			// hotFixParams1[0] = instanceID;
			// GetHotFixData<bool>("HotFix_Project.GameGuideManager", "SendWeakGuideBtnEvent", null, hotFixParams1);
		}

		//引导阶段屏蔽 点击到的其他物体
		public bool IgnoreOtherObjClick(int instanceID)
		{
			hotFixParams1[0] = instanceID;
			return GetHotFixData<bool>("HotFix_Project.GameGuideManager", "IgnoreOtherObjClick", null, hotFixParams1);
		}

		public bool CanDrag()
		{
			return GetHotFixData<bool>("HotFix_Project.GameGuideManager", "CanDrag", null);
		}

		#endregion

		#region 加载动态纹理

		//加载动态纹理(主工程采用此方式调用)
		public bool LoadImgFromDynamicImg(string imgName, GameImage gameImage)
		{
			hotFixParams2[0] = imgName;
			hotFixParams2[1] = gameImage;
			return Inst.GetHotFixData<bool>("Game.Core.GameUISystem", "LoadImgFromDynamicImg", null, hotFixParams2);
		}

		#endregion

		#region GetUISystem相关信息

		public string GetUIFontColor(int id)
		{
			hotFixParams1[0] = id;
			try
			{
				var color = GetHotFixData<string>("Game.Core.GameUISystem", "GetFontColor", null, hotFixParams1);
				return color;
			}
			catch (Exception e)
			{
				Debug.LogError($"{e.Message}\n{e.StackTrace}");
			}

			return "ffffff";
		}

		public Canvas GetUIRootCanva(int index)
		{
			hotFixParams1[0] = index;
			return Inst.GetHotFixData<Canvas>("Game.Core.GameUISystem", "GetUIRootCanva", null, hotFixParams1);
		}

		public Vector2 GetUIRootCanvasSize()
		{
			return Inst.GetHotFixData<Vector2>("Game.Core.GameUISystem", "GetUIRootCanvasSize", null);
		}

		public int[] GetCanvasInfo()
		{
			return Inst.GetHotFixData<int[]>("Game.Core.GameUISystem", "GetCanvasInfo", null);
		}

		public Camera GetUICamera()
		{
			return Inst.GetHotFixData<Camera>("Game.Core.GameUISystem", "getUICamera", null);
		}

		#region GetUIMaterial

		public Material GetUIMaterialByType(int id)
		{
			hotFixParams1[0] = id;
			return GetHotFixData<Material>("Game.Core.GameUIShaderHelper", "GetUIMaterialByType", null, hotFixParams1);
		}

		#endregion

		public void ExecuteCommandBuffer(
				Func<UnityEngine.Rendering.CommandBuffer, UnityEngine.Rendering.CameraEvent> cbFunc,
				CameraCommandBufferExecuter.CBType type = CameraCommandBufferExecuter.CBType.Once,
				GameObject dependedGO = null)
		{
			hotFixParams2[0] = cbFunc;
			hotFixParams2[1] = type;
			Inst.GetHotFixData<Int32>("Game.Core.GameUISystem", "PushCommandBufferFunc", null, hotFixParams2);
		}

		public void UIScreenShotBeforLogic(bool show)
		{
			hotFixParams1[0] = show;
			Inst.GetHotFixData<int>("Game.Core.GameUISystem", "UIScreenShotBeforLogic", null, hotFixParams1);
		}

		#endregion

		#region LocalSaveSystem

		public string GetTableUnicodeRegex(int ID)
		{
			string tableUnicodeRegex = null;
			tableUnicodeRegex = GetHotFixData<string>("HotFix_Project.GlobalDataMgr", "GetTableUnicodeRegex", null, ID);
			return tableUnicodeRegex;
		}

		#endregion

		#region FhttpHandler相关

		public void ILResponse(int id, bool isSucess, string text)
		{
			hotFixParams3[0] = id;
			hotFixParams3[1] = isSucess;
			hotFixParams3[2] = text;
			Inst.GetHotFixData<bool>("GameFramework.Logic.FhttpHandler", "ILResponse", null, hotFixParams3);
		}

		#endregion

		#region SDK回调接口START

		public void PopTips(string text, int m_type = 0, string imageName = "", int num = 0)
		{
			hotFixParams4[0] = text;
			hotFixParams4[1] = m_type;
			hotFixParams4[2] = imageName;
			hotFixParams4[3] = num;
			GetHotFixData<int>(
					"Game.Core.SDKCallBackInfo"
					, "PopTips", null, hotFixParams4);
		}

		public void SaveImageToAlbumResult(string text)
		{
			hotFixParams1[0] = text;
			GetHotFixData<int>(
					"Game.Core.SDKCallBackInfo"
					, "SaveImageToAlbumResult", null
					, hotFixParams1);
		}

		public void OnAndroidPermissionsResult(string text)
		{
			hotFixParams1[0] = text;
			GetHotFixData<int>(
					"Game.Core.SDKCallBackInfo"
					, "OnAndroidPermissionsResult", null
					, hotFixParams1);
		}

		public void CallBackHotFixScriptCallback(JsonData data)
		{
			hotFixParams1[0] = data;
			GetHotFixData<string>(
					"Game.Core.SDKCallBackInfo"
					, "CallBackHotFixScriptCallback", null, hotFixParams1
			);
		}

		#endregion

		#region Shader

		public Shader GetUIShader(String shaderName)
		{
			hotFixParams1[0] = shaderName;
			return GetHotFixData<Shader>(
					"Game.Core.GameShaderSystem"
					, "GetCustomShader", null
					, hotFixParams1);
		}

		#endregion

		#region 分享相关

		public void ShareScreenShot()
		{
			GetHotFixData<int>(
					"ShareContainer"
					, "ShareScreenShot", null);
		}

		public void CLShareRewardReq()
		{
			GetHotFixData<int>(
					"ShareContainer"
					, "CLShareRewardReq", null);
		}

		#endregion

		#region GameNetSenderSystm相关

		public void SendCL_MIDAS_QUERY_DIAMOND(int id)
		{
			hotFixParams1[0] = id;
			GetHotFixData<int>(
					"GameFramework.Logic.GameNetSenderSystm"
					, "SendCL_MIDAS_QUERY_DIAMOND", null
					, hotFixParams1);
		}

		public void SendCL_MIDAS_QUERY_DIAMONDLocal(int id)
		{
			hotFixParams1[0] = id;
			GetHotFixData<int>(
					"GameFramework.Logic.GameNetSenderSystm"
					, "SendCL_MIDAS_QUERY_DIAMONDLocal", null
					, hotFixParams1);
		}

		public void OnMidasPayFinished(int id)
		{
			hotFixParams1[0] = id;
			GetHotFixData<int>(
					"HotFix_Project.ChargeContainer"
					, "RemoveTimer", null
					, hotFixParams1);
		}

		#endregion

		#region 潘多拉相关

		//潘多拉退出
		public void PandoraLogout()
		{
			GetHotFixData<int>(
					"HotFix_Project.TencentPandoraContainer"
					, "PandoraLogout", null);
		}

		//潘多拉分享回调
		public void PandoraShareResult(int code)
		{
			hotFixParams1[0] = code;
			GetHotFixData<int>(
					"HotFix_Project.TencentPandoraContainer"
					, "PandoraShareResult", null, hotFixParams1);
		}

		#endregion

		#region 任务相关

		public string GetDes(int tableMissionId, int tableMissionTriggerId, int Conditionprocess)
		{
			hotFixParams3[0] = tableMissionId;
			hotFixParams3[1] = tableMissionTriggerId;
			hotFixParams3[2] = Conditionprocess;
			return GetHotFixData<string>(
					"HotFix_Project.HotFixContainerUtils"
					, "GetDes", null, hotFixParams3);
		}

		#endregion

		#endregion

		#region ====================内部函数===================

		#region 调用热更dll中的单例函数统一接口

		/// <summary>
		/// 调用热更dll中的单例函数统一接口
		/// </summary>
		/// <typeparam name="T">返回值类型</typeparam>
		/// <param name="spaceName">命名空间.类名</param>
		/// <param name="types">函数名</param>
		/// <param name="methodName">函数名</param>
		/// <param name="param">带入的参数</param>
		/// <returns></returns>
		private T GetHotFixData<T>(string spaceName, string methodName, Type[] types, params object[] param)
		{
			object objResult = null;

			CodeClassType? codeClassType = GetInstance(spaceName);
			if (codeClassType == null)
			{
				GameLog.LogError("沒有找命名空间：" + spaceName);
			}
			else
			{
				MethodInfo method = null;
				if (types == null)
				{
					method = codeClassType.Value.type.GetMethod(methodName);
				}
				else
				{
					method = codeClassType.Value.type.GetMethod(methodName, types);
				}
				if (null == method)
				{
					return default(T);
				}
				objResult = method.Invoke(codeClassType.Value.obj, param);
			}
			if (null == objResult)//如果没有返回值默认
				return default(T);
			if (objResult.GetType() != typeof(T))
			{
				GameLog.LogError(spaceName + "." + methodName + "函数的返回类型和实际值类型不一致，请火速处理！" + objResult.GetType() + " <==> " + typeof(T));
				return default(T);
			}
			return (T)objResult;
		}

		#endregion

		#region 获取热更单例统一接口

		//获取主工程单例统一接口
		private CodeClassType? GetInstance(string className)
		{
			CodeClassType? codeClassType;
			if (!codeInstanceMethodDic.TryGetValue(className, out codeClassType))
			{
				Type type = PreloaderCoder.LoadedTypes(className);
				Type baseType = type.BaseType;
				MethodInfo instMethod;
				if (baseType != null && baseType.IsGenericType)
				{
					instMethod = baseType.GetMethod("get_Inst");    
				}
				else
				{
					instMethod = type.GetMethod("get_Inst");    
				}
				if (instMethod != null)
				{
					object obj = instMethod.Invoke(null, null);
					codeClassType = new CodeClassType(type, obj);
					codeInstanceMethodDic.Add(className, codeClassType);
					return codeClassType;
				}
				GameLog.LogError("{0} 中单例不存在!", className);
				return null;
			}
			return codeInstanceMethodDic[className];
		}

		#endregion

		#endregion

		#region ===============自定义Data数据=====================

		/// <summary>
		/// 热更工程的IType和Obj对象
		/// </summary>
		private struct HotFixClassType
		{
			public Type type;
			public object obj;

			public HotFixClassType(Type type, object obj)
			{
				this.type = type;
				this.obj = obj;
			}
		}

		/// <summary>
		/// //主工程的Type和Obj对象
		/// </summary>
		private struct CodeClassType
		{
			public Type type;
			public object obj;

			public CodeClassType(Type type, object obj)
			{
				this.type = type;
				this.obj = obj;
			}
		}

		#endregion
	}
}