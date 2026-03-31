using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Logic
{
	/// <summary>
	/// 框架层的全局定义，业务层禁止写在这里。
	/// </summary>
	public class GlobalFieldDefine
	{
		#region 资源系统相关

		//每一帧最多Instantaite几个Prefab
		public static int InstantaiteCountPerFrame = 4;

		//异步每帧加载的最大数量
		public static int AsyncLoadMax = 5;

		//UIdestroy之后间隔多久去卸载
		public static int UI_UnloadTime = 30;

		//角色destroy之后间隔多久去卸载
		public static int CharacterUnloadTime = 5;

		//Dress destroy之后间隔多久去卸载
		public static int Dress_UnloadTime = 5;

		//动态纹理destroy之后间隔多久去卸载
		public static int SingleSpriteImage_UnloadTime = 30;

		//特效destroy之后间隔多久去卸载
		public static int Effect_UnloadTime = 30;

		//场景destroy之后间隔多久去卸载
		public static int Scene_UnloadTime = 5;

		//角色的口型资源destroy之后间隔多久去卸载
		public static int CharacterVoiceMouth_UnloadTime = 10;

		//头像资源destroy之后间隔多久去卸载
		public static int HeadFrameUnloadTime = 10;

		//其他資源destroy之后间隔多久去卸载
		public static int Other_UnloadTime = 10;

		//Character资源卸载队列最大数量(超过后强制卸载) 场景 1 宠物 3 龙14 场景里面的怪的种类 10 角色 1 武器
		public static int CharacterUnloadListMax = 32;

		//Scene资源卸载队列最大数量(超过后强制卸载)
		public static int SceneUnloadListMax = 3;

		//立绘资源卸载队列最大数量(超过后强制卸载)
		public static int DrawUnloadListMax = 3;

		//缓存 UI的数量
		public static int CacheUISize = 20;

		//每帧创建的掉落的数量
		public static int FreamCreateDropNum = 5;

		//每帧创建的怪的数量
		public static int FreamCreateMonsterNum = 5;

		//音频资源卸载间隔
		public static int AudioUnloadTime = 16;
		//每隔一段时间或多少帧UnloadUnusedAssets一次(9000帧大约300秒)
		//public static int UnloadUnusedAssetsTime = 6000;

		#endregion

		#region 机型参数相关
		//高中低机型本地缓存的玩家偏好
		public static readonly string mobile_FactorLevel = "Mobile_FactorLevel";
		//Android高中低端机内存标准单位GB
		public static float[] systemMemorySize_Android = new float[2] { 4.5f, 7.5f };
		//IOS高中低端机内存标准单位GB
		public static float[] systemMemorySize_IOS = new float[2] { 2.5f, 3.5f };
		//Android高中低端机核心线程数量标准
		public static int[] processorCount_Android = new int[2] { 2, 4 };
		//IOS高中低端机核心线程数量标准
		public static int[] processorCount_IOS = new int[2] { 1, 1 };
		//RT的格式 根据机型来决定
		public static RenderTextureFormat RTFormat
		{
			get
			{
				//if (GlobalFieldDefine.MobileLevel > 1)
				//	return RenderTextureFormat.ARGB32;
				//else
				//	return RenderTextureFormat.ARGB1555;
				return RenderTextureFormat.ARGB32;
			}
		}
#if UNITY_WEBGL
		//高中低机型 // 1低 2中 3高
		public static int MobileLevel = 1;
#else
		//高中低机型 // 1低 2中 3高
		public static int MobileLevel = 3;
#endif


		//Shader的lod // 200低 400中 600高
		public static int ShaderLOD = 600;

		////标准最大分辨率 如果超了就按这个尺寸计算
		//public static Vector2Int maxResolutionSize = new Vector2Int(1080, 1920);
		////小场景和小模型的rt分辨率
		//public static Vector2Int lowResolutionSize = new Vector2Int(384, 684);
		////标准分辨率
		//public static Vector2Int standardResolutionSize = new Vector2Int(1080, 1920);
		////场景标准分辨率
		//public static readonly Vector2Int sceneResolutionSize = new Vector2Int(1080, 1920);
		////标准分辨率 高/宽比例
		//public static readonly float standardResolutionRatio = 1.777778f;
		////标准最大分辨率 高/宽比例
		//public static readonly float maxResolutionRatio = 1.33333f;
		////Spine的缩放因子
		//public static readonly float SpineFactor = 0.95f;
		////Spine的缩放因子（刘海平）
		//public static readonly float SpineFactorLiuhai = 0.98f;

		#endregion

		#region 新手相关
		//新手引导标记
		public static bool NewGuiding = false;
		//所有东西不能点击状态
		public static bool CanClick = true;
		#endregion

		#region 剧情相关
		/// <summary>
		/// 是否全部显示剧情
		/// </summary>
		public static ETypingState ETypingState = ETypingState.ETypingState_NONE;
		public static float fShowTextTimer = 1; //显示时长
		public static string fShowText = ""; //显示内容
		public static bool isShowAllText = false;

		#endregion

		#region UI的LayerID(隐藏和显示)
		public static readonly int UIVisibleLayer = 5; // UI层 layer
		public static readonly int UIUnVisibleLayer = 0; // Default层 layer
		#endregion

		#region 路径相关

		//点击屏幕的特效名称
		public static readonly string DianjiPingMu = "Effect_DianJiPingMu";
		public static readonly string SinglespriteimageResource = "singlespriteimage/ud_";
		public static readonly string US_BigBg_Resource = "ui/bigbgcommon/us_bigbg_";
		public static readonly string Character_Resource = "character/";
		public static readonly string GameConfigName = "Config/GameConfig";

		private static string localPlatformPath;

		public static string LocalPlatformPath
		{
			get
			{
				if (string.IsNullOrEmpty(localPlatformPath))
					localPlatformPath = ResUpdateHelper.ResCachePath + ResUpdateHelper.GetPlatformStr();
				return localPlatformPath;
			}
		}

		#endregion

		#region _globleWaitForEndOfFrame

		public static readonly WaitForEndOfFrame GlobalWaitForEndOfFrame = new WaitForEndOfFrame();

		#endregion

		#region 密钥相关

		public static readonly int Table_PassWord = 158;

		public static readonly string EncryptKey = "PS4->XBOX1@Switch";
		public static readonly bool encryptEnable = true;

		#endregion

		#region 语言相关

		public static readonly string Language = "Language";

		#endregion

		#region 窗口相关

		public static readonly string ScreenType = "ScreenType";

		#endregion

		#region 其它

		//EffectMask固定缩放比
		public static readonly float EffectMaskFactor = 25f;

		#endregion
	}
}