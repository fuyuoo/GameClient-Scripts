/*********
- 1.设备适配管理 ：根据不同移动设备的硬件性能（内存大小、CPU核心数、GPU显存等）自动选择合适的配置级别（高、中、低）。
- 2.配置文件加载 ：
- 从持久化数据路径加载配置文件
- 如果持久化路径没有配置文件，则从StreamingAssets加载

- 3.性能参数设置 ：根据设备性能设置不同的游戏参数，包括：
- 资源卸载时间（UI、角色、音频、特效等）
- 实例化每帧数量限制
- 异步加载最大数量
- 分辨率限制
- 着色器LOD级别

- 4.平台特定优化 ：
- 针对Android和iOS平台有不同的优化策略
- 根据CPU核心数调整实例化和异步加载参数
- 根据GPU显存大小调整着色器LOD

- 5.内存管理 ：
- 设置各类资源的卸载时间
- 控制缓存列表的最大数量
- 管理UI缓存大小
**************/


using LitJson;
using System;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameFramework.Logic
{
	/// <summary>
	/// 移动设备配置（高中低配）辅助类，用于根据设备性能加载不同级别的配置
	/// </summary>
	public sealed class AdapterMobileController : TSingleton<AdapterMobileController>
	{
		/// <summary>
		/// 高中低配置数据
		/// </summary>
		private GameConfig_HML gameConfig_HML;

		/// <summary>
		/// 加载移动设备配置
		/// </summary>
		/// <param name="callback">加载完成回调，参数为是否成功</param>
		public void Apply(Action<bool> callback = null)
		{
			var systemMemorySize = SystemInfo.systemMemorySize * 0.001f;
			string gameConfigName = GlobalFieldDefine.GameConfigName;
#if UNITY_ANDROID
		if (PlayerPrefs.HasKey(GlobalFieldDefine.mobile_FactorLevel))
		{
			GlobalFieldDefine.MobileLevel = PlayerPrefs.GetInt(GlobalFieldDefine.mobile_FactorLevel, 3);
		}
		else
		{
			if (systemMemorySize >= GlobalFieldDefine.systemMemorySize_Android[1])
				GlobalFieldDefine.MobileLevel = 3;
			else if (systemMemorySize <= GlobalFieldDefine.systemMemorySize_Android[0])
				GlobalFieldDefine.MobileLevel = 1;
			else
				GlobalFieldDefine.MobileLevel = 2;
		}
		if (GlobalFieldDefine.MobileLevel == 3)
			gameConfigName += "_high.json";
		else if (GlobalFieldDefine.MobileLevel == 2)
			gameConfigName += "_mid.json";
		else
			gameConfigName += "_low.json";
#elif UNITY_IOS
		if (PlayerPrefs.HasKey(GlobalFieldDefine.mobile_FactorLevel))
		{
			GlobalFieldDefine.MobileLevel = PlayerPrefs.GetInt(GlobalFieldDefine.mobile_FactorLevel, 3);
		}
		else
		{
			if (systemMemorySize >= GlobalFieldDefine.systemMemorySize_IOS[1])
				GlobalFieldDefine.MobileLevel = 3;
			else if (systemMemorySize <= GlobalFieldDefine.systemMemorySize_IOS[0])
				GlobalFieldDefine.MobileLevel = 1;
			else
				GlobalFieldDefine.MobileLevel = 2;
		}
		if (GlobalFieldDefine.MobileLevel == 3)
			gameConfigName += "_high.json";
		else if (GlobalFieldDefine.MobileLevel == 2)
			gameConfigName += "_mid.json";
		else
			gameConfigName += "_low.json";
#elif UNITY_WEBGL
		gameConfigName += "_low.json";
#elif UNITY_OPENHARMONY
		gameConfigName += "_low.json";
#else
			gameConfigName += "_low.json";
#endif
			if (String.IsNullOrEmpty(gameConfigName))
			{
				return;
			}

			GameRes.LoadAssetAsync<TextAsset>(gameConfigName, (result) =>
			{
				if (result.isDone)
				{
					gameConfig_HML = JsonMapper.ToObject<GameConfig_HML>(result.textAsset.text);
					InitRule((isSuccess) =>
					{
						OnInitFinish(isSuccess);
						callback?.Invoke(isSuccess);
					});
				}
			});
		}
		
		/// <summary>
		/// 初始化规则。
		/// </summary>
		/// <param name="result"></param>
		private void OnInitFinish(bool result)
		{
			if (!result)
			{
				GameLog.LogError("[AdapterMobile] GameConfig.json加载失败");
				return;
			}

			// 根据机型设置品质
			InitQualitySettings();
			// 输出当前设备信息
			LogCurrentDeviceInfo();
		}

		/// <summary>
		/// 初始化游戏品质
		/// </summary>
		private void InitQualitySettings()
		{
			// 初始值：默认中档机型
			// Quality Level
			var qualityLevel = 1;
			// Graphics Tier Level
			var tierLevel = GraphicsTier.Tier2;
			//根据机型分级设置各项值
			if (GlobalFieldDefine.MobileLevel == 1)
			{
				//低档机型
				qualityLevel = 0;
				tierLevel = GraphicsTier.Tier1;
			}
			else if (GlobalFieldDefine.MobileLevel == 3)
			{
				//高档机型
				qualityLevel = 0;
				tierLevel = GraphicsTier.Tier2;
			}

			QualitySettings.SetQualityLevel(qualityLevel);
			Graphics.activeTier = tierLevel;
			Shader.globalMaximumLOD = GlobalFieldDefine.ShaderLOD;
		}

		/// <summary>
		/// 输出当前脚本环境变量设置情况，预编译条件
		/// </summary>
		[System.Diagnostics.Conditional("_LOG")]
		private void LogCurrentDeviceInfo()
		{
			GameLog.Info("*********************************************************");
			GameLog.Info("**** 当前运行环境：" + Application.platform + " ****");
			GameLog.Info("**** 当前使用的HotFix逻辑代码类型：DLL" + " ****");

			StringBuilderEx strBuilder = StringBuilderEx.Inst;
			strBuilder.Append("电量 : ").Append(SystemInfo.batteryLevel * 100 + "%");
			switch (SystemInfo.batteryStatus)
			{
				case BatteryStatus.Charging:
					strBuilder.Append(" 充电中");
					break;
				case BatteryStatus.Discharging:
					strBuilder.Append(" 非充电中"); //未插上电源,不在充电
					break;
				case BatteryStatus.Full:
					strBuilder.Append(" 已充满");
					break;
				case BatteryStatus.NotCharging:
					strBuilder.Append(" 非充电中"); //已插上电源,但不在充电
					break;
				case BatteryStatus.Unknown:
					strBuilder.Append(" 充电状态未知");
					break;
			}

			if (Application.internetReachability == NetworkReachability.NotReachable)
				strBuilder.Append("  网络:不可用");
			else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
				strBuilder.Append("  网络:移动网络");
			else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
				strBuilder.Append("  网络:WIFI");
			GameLog.Info("**** " + strBuilder.ToString() + " **** ");
			GameLog.Info("*********************************************************");
		}

		/// <summary>
		/// 初始化规则，将配置应用到全局变量
		/// </summary>
		/// <param name="callback">初始化完成回调，参数为是否成功</param>
		private void InitRule(Action<bool> callback)
		{
			#region 内存
			GlobalFieldDefine.UI_UnloadTime = gameConfig_HML.UI_UnloadTime;
			GlobalFieldDefine.CharacterUnloadTime = gameConfig_HML.Character_UnloadTime;
			GlobalFieldDefine.AudioUnloadTime = gameConfig_HML.Dress_UnloadTime;
			GlobalFieldDefine.SingleSpriteImage_UnloadTime = gameConfig_HML.SingleSpriteImage_UnloadTime;
			GlobalFieldDefine.Effect_UnloadTime = gameConfig_HML.Effect_UnloadTime;
			GlobalFieldDefine.Scene_UnloadTime = gameConfig_HML.Scene_UnloadTime;
			GlobalFieldDefine.CharacterVoiceMouth_UnloadTime = gameConfig_HML.CharacterVoiceMouth_UnloadTime;
			GlobalFieldDefine.HeadFrameUnloadTime = gameConfig_HML.HeadFrame_UnloadTime;
			GlobalFieldDefine.AudioUnloadTime = gameConfig_HML.AudioUnloadTime;
			GlobalFieldDefine.Other_UnloadTime = gameConfig_HML.Other_UnloadTime;
			GlobalFieldDefine.CharacterUnloadListMax = gameConfig_HML.CharacterUnloadListMax;
			GlobalFieldDefine.SceneUnloadListMax = gameConfig_HML.SceneUnloadListMax;
			GlobalFieldDefine.DrawUnloadListMax = gameConfig_HML.DrawUnloadListMax;
			GlobalFieldDefine.CacheUISize = gameConfig_HML.CacheUISize;
			GlobalFieldDefine.FreamCreateDropNum = gameConfig_HML.FreamCreateDropNum;

			#endregion
			#region 最大分辨率 如果超了就按这个尺寸计算

			//GlobalFieldDefine.maxResolutionSize = new Vector2Int(gameConfig_HML.MaxResolutionSize_X, gameConfig_HML.MaxResolutionSize_Y);
			//GlobalFieldDefine.lowResolutionSize = new Vector2Int(gameConfig_HML.LowResolutionSize_X, gameConfig_HML.LowResolutionSize_Y);
			GameResolutionSystem.Inst.SetResolutionSize(
					new Vector2Int(gameConfig_HML.MaxResolutionSize_X, gameConfig_HML.MaxResolutionSize_Y),
					new Vector2Int(gameConfig_HML.LowResolutionSize_X, gameConfig_HML.LowResolutionSize_Y)
			);

			#endregion

#if UNITY_ANDROID || UNITY_OPENHARMONY
        #region CPU核心数适配方案
        GlobalFieldDefine.InstantaiteCountPerFrame =
 gameConfig_HML.InstantaiteCountPerFrame + SystemInfo.processorCount;
		GlobalFieldDefine.AsyncLoadMax = gameConfig_HML.AsyncLoadMax + SystemInfo.processorCount * 2;
		#endregion

		#region GPU显存适配方案
		if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
		{
			GlobalFieldDefine.ShaderLOD = 100;
		}
		else
		{
			if (SystemInfo.graphicsShaderLevel < 50)
			{
				GlobalFieldDefine.ShaderLOD = 200;
			}
			else
			{
				if (SystemInfo.graphicsMemorySize >= 2048)
					GlobalFieldDefine.ShaderLOD = 600;
				else if (SystemInfo.graphicsMemorySize > 1024)
					GlobalFieldDefine.ShaderLOD = 400;
				else
					GlobalFieldDefine.ShaderLOD = 200;
			}
		}
		#endregion
#elif UNITY_IOS
		#region CPU核心数适配方案
		GlobalFieldDefine.InstantaiteCountPerFrame = 8;
		GlobalFieldDefine.AsyncLoadMax = 16;
		#endregion
#endif

			#region 主频方案

			var processorFrequency = SystemInfo.processorFrequency * 0.000001f;
			if (processorFrequency > 1.6)
			{
			}
			else if (processorFrequency > 1.2)
			{
			}
			else
			{
			}

			#endregion

			callback?.Invoke(true);
			Clear();
		}
	}
}