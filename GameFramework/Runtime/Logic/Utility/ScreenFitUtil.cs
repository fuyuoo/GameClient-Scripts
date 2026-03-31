using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

namespace GameFramework.Logic
{

	public sealed class ScreenFitUtil
	{
		private static ScreenFitUtil m_Inst;

		//标准尺寸下，黑边的范围（默认竖屏）
		public static Vector2Int MarginSize = new Vector2Int(1080, 2338);

		// 当前设备UI缩放比
		public float UIScale { get; private set; } = 1;

		// 当前设备以宽还是高为基准适配
		public float UIMatchMode { get; private set; } = 1;

		//当前设备是否是齐刘海
		public bool HasNotchInScreen { get; private set; } = false;

		//是否是圆角屏
		public bool IsSphereScreen { get; private set; } = false;

		//通用刘海平偏移像素
		public float OffsetLiuhaiSize { get; private set; } = 80;

		/// <summary>
		/// 屏幕黑边。
		/// 比如竖屏模式下的pad，要在屏幕的两侧留白，让UI不至于那么宽，影响布局。
		/// 或者竖屏模式下，超高的屏幕，上下也要留出黑边，让UI不至于那么高，影响布局。
		/// </summary>
		public Vector2 ScreenMargin = Vector2.zero;

		//区分横竖屏
		public float GetNotchSizeByUnity()
		{
			//Debug.LogError($"====>> GetNotchSizeByUnity, screen, w:{Screen.width}, h:{Screen.height}, safeArea:{Screen.safeArea}");
			if (GameResolutionSystem.Inst.IsPortrait)
			{
				float fullScreenHeight = Screen.height;
				float safeScreenHeight = Screen.safeArea.height;
				float bottomSafeOffset = Screen.safeArea.y;
				float notchHeight = fullScreenHeight - safeScreenHeight - bottomSafeOffset;
				return Mathf.Max(notchHeight, bottomSafeOffset); //竖屏模式下只用上下区域中大的那个，一般是相机的位置，保持UI上下偏移一致
			}
			else
			{
				float fullScreenWidth = Screen.width;
				float safeScreenWidth = Screen.safeArea.width;
				float camSafeOffset = Screen.safeArea.x;
				float exHeight = fullScreenWidth - safeScreenWidth - camSafeOffset;
				return
						Mathf.Max(camSafeOffset,
								exHeight); //横屏模式下只用左右区域中大的那个，一般是相机的位置，保持UI左右偏移一致。上下感应区(一般是上滑操作)不考虑，做UI的时候注意一下。
			}
		}

		//圆角屏偏移像素
		public float OffsetSphereHeight { get; private set; } = 30f;

		public float UINotchSize
		{
			get
			{
				var sizeLiuHai = HasNotchInScreen ? OffsetLiuhaiSize : 0;
				var sizeSphere = IsSphereScreen ? OffsetSphereHeight : 0;
				return Mathf.Max(sizeLiuHai, sizeSphere);
			}
		}

		private float offsetBgHeight = 0;

		//刘海平背景图偏移像素
		public float OffsetBgHeight
		{
			get
			{
				if (this.HasNotchInScreen)
					offsetBgHeight = OffsetLiuhaiSize / 2;
				else
					offsetBgHeight = 0;

				if (this.IsSphereScreen)
					offsetBgHeight -= OffsetSphereHeight / 2;

				return offsetBgHeight;
			}
		}

		//场景图的适配比
		public float UIMainBgScale { get; private set; } = 1f;

		public static ScreenFitUtil Inst
		{
			get
			{
				if (m_Inst == null)
				{
					m_Inst = new ScreenFitUtil();
					m_Inst.CalculateScaler();

				}

				return m_Inst;
			}
		}

		public void SetUIScreenFactor(float UIScale, float UIMatchMode, float UIMainBgScale)
		{
			this.UIScale = UIScale;
			this.UIMatchMode = UIMatchMode;
			this.UIMainBgScale = UIMainBgScale;
		}

		/**
		 * 设置异形屏数据(notchHeight = -1,为读取默认高度)
		 */
		public void SetNotchInfo(bool hasNotch, bool isSphere, float notchHeight)
		{
			HasNotchInScreen = hasNotch;
			IsSphereScreen = isSphere;
			OffsetLiuhaiSize = notchHeight > 0 ? notchHeight : OffsetLiuhaiSize;

			//华为屏有特殊偏移？
			string device = SystemInfo.deviceModel;
			if (device.IndexOf("HUAWEI") >= 0)
			{
				OffsetLiuhaiSize += 16;
			}

			//HasNotchInScreen = true;
			//OffsetLiuhaiSize = 288;

			string log =
					string.Format(
							$"SetNotchInfo ----> HasNotch:{HasNotchInScreen}, IsSphere:{IsSphereScreen}, Height:{OffsetLiuhaiSize}");
			GameLog.Info(log);

			CalculateScreenMargin();
		}

		private Vector2Int screenSize;

		/// <summary>
		/// 如果设备的分辨率超出定义的最大尺寸 按照设备分辨率等比缩放，目前用于截图设置RT尺寸。跟UI无关
		/// </summary>
		/// <returns></returns>
		public Vector2Int GetScreenSize()
		{
			if (default == screenSize)
			{
				var sizeMax = GameResolutionSystem.Inst.HighResolutionSize;
				screenSize = new Vector2Int(Screen.width, Screen.height);
				if (screenSize.x > sizeMax.x)
				{
					screenSize.x = sizeMax.x;
					screenSize.y = (int)(screenSize.x * (Screen.height * 1.0f / Screen.width));
				}
				else if (screenSize.y > sizeMax.y)
				{
					screenSize.y = sizeMax.y;
					screenSize.x = (int)(screenSize.y / (Screen.height * 1.0f / Screen.width));
				}
			}

			return screenSize;
		}


		#region 计算分辨率相关信息

		public void CalculateScaler()
		{
			float UIMatchMode = 0;
			float UIScale = 1;
			//当前设备宽高比
			float currentScale = Screen.height * 1.0f / Screen.width;
			var standardResolutionRatio = GameResolutionSystem.Inst.StandardResolutionRatio;
			var maxResolutionRatio = GameResolutionSystem.Inst.MaxResolutionRatio;

			//横竖屏处理
			if (GameResolutionSystem.Inst.IsPortrait)
			{
				//如果当前设备宽高比大于标准设备宽高比采用以宽适配模式，否则采用以高适配模式
				if (currentScale > standardResolutionRatio) //1080x1920
				{
					//当宽高比例大于标准分辨率时，以宽度适配，为了上下不留黑边，特此处理
					UIScale = currentScale / standardResolutionRatio;
					SetUIScreenFactor(UIScale, UIMatchMode, UIScale);
				}
				else
				{
					UIMatchMode = 1;
					//当宽高比例小于Ipad时(比ipad更接近于正方形)为了两边不留黑边，特此处理
					if (currentScale < maxResolutionRatio) //768x1024
						UIScale = maxResolutionRatio / currentScale;
					SetUIScreenFactor(UIScale, UIMatchMode, currentScale / standardResolutionRatio);
				}
			}
			else
			{
				//如果当前设备宽高比大于标准设备宽高比采用以宽适配模式，否则采用以高适配模式
				if (currentScale < standardResolutionRatio)
				{
					//当宽高比例小于标准分辨率时，以宽度适配，为了两边不留黑边，特此处理
					UIScale = standardResolutionRatio / currentScale;
					SetUIScreenFactor(UIScale, UIMatchMode, UIScale);
				}
				else
				{
					UIMatchMode = 1;
					//当宽高比例小于Ipad时(比ipad更接近于正方形)为了两边不留黑边，特此处理
					if (currentScale > maxResolutionRatio)
						UIScale = currentScale / maxResolutionRatio;
					SetUIScreenFactor(UIScale, UIMatchMode, standardResolutionRatio / currentScale);
				}
			}

			GameLog.Info("当前设备分辨率信息 width " + Screen.width + " == height" + Screen.height + " == " + UIScale);
		}

		#endregion

		/// <summary>
		/// 计算黑边范围
		/// 竖屏下，如果超高屏幕，会有上下黑边。宽屏幕会有两边黑边
		/// </summary>
		private void CalculateScreenMargin()
		{
			ScreenMargin = Vector2Int.zero;
			var canvasSize = GameResolutionSystem.Inst.UICanvasSize;
			if (GameResolutionSystem.Inst.IsPortrait)
			{
				//下面有点问题，没有考虑高性能高分屏。比如canvasSize变成4K，前提是gameConfig_HML里高配把分辨率扩大

				//竖屏下
				//超高屏才有上下黑边
				var delta = canvasSize.y - 2338; //
				ScreenMargin.y = delta > 0 ? delta : 0;

				//两边只考虑黑边即可
				delta = canvasSize.x - 1080;
				ScreenMargin.x = delta > 0 ? delta : 0;
			}
			else
			{
				//下面有点问题，没有考虑高性能高分屏。

				//横屏下
				//上下考虑黑边
				var delta = canvasSize.y - 1080;
				ScreenMargin.y = delta > 0 ? delta : 0;

				//超宽屏才有两边黑边
				delta = canvasSize.x - 2338; //
				ScreenMargin.x = delta > 0 ? delta : 0;
			}
		}

		/// <summary>
		/// 调整UI的刘海偏移+黑边偏移
		/// 竖屏：刘海是上下偏移（如果不需要对称的话，只考虑上方偏移）、黑边是两边偏移（对称）
		/// 恒鹏：刘海是左右偏移（如果不需要对称的话，只考虑左边偏移）、黑边是上下便宜（对称）
		/// </summary>
		/// <param name="uid"></param>
		/// <param name="canvasRectTrans"></param>
		public void AdjustSuperHeightCanvas(RectTransform canvasRectTrans)
		{
			//if (!checkNeedAdaptIndentWidth(uid))
			//{
			//    return;
			//}
			float offsetLiuHai = HasNotchInScreen ? OffsetLiuhaiSize : 0;
			float offsetSphere = IsSphereScreen ? OffsetSphereHeight : 0;
			Func<float, float, float> compareBig = (float a, float b) => { return Mathf.Max(a, b); };
			//竖屏模式
			if (GameResolutionSystem.Inst.IsPortrait)
			{
				//canvasRectTrans.sizeDelta = -ScreenMargin * 2;
				var marginHalfX = ScreenMargin.x / 2;
				var marginHalfY = ScreenMargin.y / 2;

				//左下偏移
				float offsetMinY = compareBig(marginHalfY, offsetSphere);
				canvasRectTrans.offsetMin = new Vector2(marginHalfX, offsetMinY);
				//右上偏移
				float offsetMaxY = compareBig(marginHalfY, offsetLiuHai);
				canvasRectTrans.offsetMax = new Vector2(-marginHalfX, -offsetMaxY);
			}
			else
			{
				var marginHalfX = ScreenMargin.x / 2;
				var marginHalfY = ScreenMargin.y / 2;
				float offsetMinX = compareBig(marginHalfX, offsetSphere);
				//左下偏移
				canvasRectTrans.offsetMin = new Vector2(offsetMinX, marginHalfY);
				//右上偏移
				float offsetMaxX = compareBig(marginHalfX, offsetLiuHai);
				canvasRectTrans.offsetMax = new Vector2(-offsetMaxX, -marginHalfY);
			}
		}

		public bool checkNeedAdaptIndentWidth(string uid)
		{
			return true;
		}

		public void uiAdaptationUpdate()
		{
			//@region UI 适配
			GameObject go = GameObject.Find("GameHotfix");
			Transform UI_Root = go.transform.Find("UI_ResUpdateLoading");
			if (go == null || UI_Root == null)
			{
				return;
			}

			var rectTransform = UI_Root.transform.GetComponent<RectTransform>();
			if (rectTransform == null)
			{
				return;
			}

			AdjustSuperHeightCanvas(rectTransform);
		}
	}
}