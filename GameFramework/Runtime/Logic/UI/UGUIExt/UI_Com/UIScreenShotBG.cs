using GameFramework.Core;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{

// 屏幕截图背景
	public class UIScreenShotBG : MonoBehaviour
	{
		// 显示截图的界面组件
		public RawImage texture = null;

		public RectTransform rectTransform;

		public GameUIAnimationElement animaion;

		// 截图分辨率缩放比
		public float scale = 0.08f;

		// 模糊材质
		public Material blurMat = null;

		// 单像素模糊范围
		[Range(1f, 15f)] public float blurSize = 1f;

		// 模糊计算次数
		public int iteratorCount = 1;

		private Texture2D m_screenShotTex = null;
		private int m_textureWidth = -1;
		private int m_textureHeight = -1;

		private int shaderTag_BlurSize;
		public Canvas canvas;
		private BaseUI baseUI;

		public CanvasScaler canvasScaler;

		void Awake()
		{
			canvas.worldCamera = Camera.main;
			blurMat = HotfixUtils.Inst.GetUIMaterialByType(6);
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = GameResolutionSystem.Inst.StandardResolutionSize;
			canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
			// canvasScaler.matchWidthOrHeight = ScreenFitUtil.Inst.UIMatchMode;
			canvasScaler.referencePixelsPerUnit = 100.0f;
			//GameLog.LogError(ScreenFitUtil.Inst.UIMainBgScale +"== " + ScreenFitUtil.Inst.UIScale);
			// if (1 == ScreenFitUtil.Inst.UIMatchMode)
			// {
			// 	float scale = GlobalFieldDefine.maxResolutionRatio / (Screen.height* 1.0f / Screen.width);
			// 	rectTransform.sizeDelta = new Vector2(1080 * scale, 1920);
			// }
			// else
			// {
			// 	rectTransform.sizeDelta = new Vector2(1080, 1920 * ScreenFitUtil.Inst.UIScale);
			// }
			shaderTag_BlurSize = Shader.PropertyToID("_BlurSize");
			if (blurMat != null && blurMat.shader != null)
			{
				GameLog.Info("UIScreenShotBG Awake :" + blurMat.shader.name);
			}
			else
			{
				GameLog.Info("UIScreenShotBG Awake shader name 没有加载出来");
			}

			GameEvent.AddEventListenerDepend(CE_UI_DEPTHCHANGED.ID, gameObject, RefreshSortOrder);
		}

		public void ScreenShot(BaseUI baseUI, bool isBlur = true, Camera camera = null)
		{
			HotfixUtils.Inst.UIScreenShotBeforLogic(false);
			if (null == camera)
				camera = canvas.worldCamera;
			UpdateTexture(isBlur);
			GameLog.Info("UIScreenShotBG ScreenShot " + blurMat + ",,," + isBlur);
			if (blurMat != null && isBlur)
			{
				ScreenShotBlur(camera);
			}
			else
			{
				ScreenShotNormal(camera);
			}

			HotfixUtils.Inst.UIScreenShotBeforLogic(true);
			this.baseUI = baseUI;
			canvas.sortingOrder = baseUI.UICanvas.sortingOrder - 5;
			canvas.worldCamera = HotfixUtils.Inst.GetUICamera();
		}

		public void ScreenShot(bool isBlur, int uiOrder, Camera camera = null)
		{
			HotfixUtils.Inst.UIScreenShotBeforLogic(false);
			if (null == camera)
				camera = canvas.worldCamera;
			UpdateTexture(isBlur);
			if (blurMat != null && isBlur)
			{
				ScreenShotBlur(camera);
			}
			else
			{
				ScreenShotNormal(camera);
			}

			HotfixUtils.Inst.UIScreenShotBeforLogic(true);
			canvas.sortingOrder = uiOrder;
			canvas.worldCamera = HotfixUtils.Inst.GetUICamera();
		}

		private void UpdateTexture(bool bulr)
		{
			Vector2Int size = Vector2Int.zero;
			if (bulr)
			{
				size = new Vector2Int((int)(Screen.width * scale), (int)(Screen.height * scale));
			}
			else
			{
				size = ScreenFitUtil.Inst.GetScreenSize();
			}

			int width = (int)size.x;
			int height = (int)size.y;
			if (m_textureWidth != width || m_textureHeight != height)
			{
				if (m_screenShotTex != null)
				{
					if (texture != null)
					{
						texture.texture = null;
					}

					Destroy(m_screenShotTex);
				}

				m_textureWidth = width;
				m_textureHeight = height;
				m_screenShotTex = new Texture2D(width, height, TextureFormat.RGB24, false);

				if (texture != null)
				{
					texture.texture = m_screenShotTex;
					texture.material = blurMat;
				}
			}
		}

		private void ScreenShotNormal(Camera camera)
		{
			if (blurMat == null || m_screenShotTex == null || texture == null)
			{
				return;
			}

			blurMat.SetFloat(shaderTag_BlurSize, 0);
			Vector2Int size = ScreenFitUtil.Inst.GetScreenSize();
			RenderTexture rt = RenderTexture.GetTemporary(size.x, size.y, 24);
			rt.filterMode = FilterMode.Bilinear;
			RenderTexture oldrt = camera.targetTexture;
			camera.targetTexture = rt;
			camera.RenderDontRestore();
			camera.targetTexture = oldrt;
			RenderTexture.active = rt;
			m_screenShotTex.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
			m_screenShotTex.Apply();
			RenderTexture.active = null;
			RenderTexture.ReleaseTemporary(rt);
			texture.material = null;
		}

		private void ScreenShotBlur(Camera camera)
		{
			if (m_screenShotTex == null || m_textureWidth <= 0 || m_textureHeight <= 0 || texture == null)
			{
				return;
			}

			blurMat.SetFloat(shaderTag_BlurSize, blurSize);
			RenderTexture rt1 = RenderTexture.GetTemporary(m_textureWidth, m_textureHeight, 24);
			RenderTexture rt2 = RenderTexture.GetTemporary(m_textureWidth, m_textureHeight, 24);
			rt1.filterMode = FilterMode.Bilinear;
			rt2.filterMode = FilterMode.Bilinear;

			RenderTexture oldrt = camera.targetTexture;
			camera.targetTexture = rt1;
			camera.RenderDontRestore();
			camera.targetTexture = oldrt;

			for (int i = 0; i < iteratorCount; ++i)
			{
				Graphics.Blit(rt1, rt2, blurMat, 0);
				Graphics.Blit(rt2, rt1, blurMat, 1);
			}

			RenderTexture.active = rt1;
			m_screenShotTex.ReadPixels(new Rect(0, 0, m_textureWidth, m_textureHeight), 0, 0);
			m_screenShotTex.Apply();
			RenderTexture.active = null;
			RenderTexture.ReleaseTemporary(rt1);
			RenderTexture.ReleaseTemporary(rt2);
			texture.material = null;
		}

		public void SetShotState(BaseUI baseUI, bool state)
		{
			if (this.baseUI == baseUI)
			{
				gameObject.SetActive(state);
			}
		}

		public BaseUI GetBaseUI()
		{
			return this.baseUI;
		}

		private void RefreshSortOrder(BaseGameEvent gameEvent)
		{
			if (null != this.baseUI)
			{
				this.canvas.sortingOrder = baseUI.UICanvas.sortingOrder - 5;
			}
		}

		private void OnDestroy()
		{
			if (null != m_screenShotTex)
				Destroy(m_screenShotTex);
			if (null != blurMat)
				Destroy(blurMat);
		}
	}
}