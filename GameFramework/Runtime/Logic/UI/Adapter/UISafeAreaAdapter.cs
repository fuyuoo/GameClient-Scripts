// ========================================================================
// Copyright (c) 2021 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UISafeAreaAdapter.cs
// Time:        2022-6-16 16:27:51
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: UISafeAreaAdapter 可以挂在SafeArea全局适配，也可以单独适配，根据项目自身选择
// ========================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
	[RequireComponent(typeof(RectTransform))]
	public class UISafeAreaAdapter : MonoBehaviour
	{
		public const int DesignWidth = 1080;
		public const int DesignHeight = 1920;

		private RectTransform m_RectTransform;
		private Rect m_LastSafeArea;

		[SerializeField] private bool m_IsIgnoreBottom = true;
		[SerializeField] private float m_SafeAreaOffsetTop = 0;
		[SerializeField] private float m_SafeAreaOffsetBottom = 0;
		[SerializeField] private bool m_IsAdapterCapsule = false;

		// 编辑器环境Screen值获取偶尔错误
		private int m_ScreenWidth;
		private int m_ScreenHeight;

		private bool m_IsMatch = true;

		private Vector2 m_OffsetMin;
		private Vector2 m_OffsetMax;

		public static float offY = 0;

		private void Awake()
		{
			m_RectTransform = GetComponent<RectTransform>();
		}

		private void OnEnable()
		{
			if (!m_IsMatch)
			{
				ApplySafeArea();
			}
		}

		private void Start()
		{
			m_OffsetMin = m_RectTransform.offsetMin;
			m_OffsetMax = m_RectTransform.offsetMax;
			ApplySafeArea();
		}

		private void Update()
		{
#if UNITY_EDITOR
			// 检查安全区域是否发生变化
			if (m_LastSafeArea != Screen.safeArea || m_ScreenWidth != Screen.width || m_ScreenHeight != Screen.height)
			{
				ApplySafeArea();
			}
#endif
		}

		private void OnDisable()
		{
			m_IsMatch = false;
		}

		/// <summary>
		/// 应用适配。
		/// </summary>
		public void ApplySafeArea()
		{
			//先禁用功能因为适配在GameResolutionSystem中已处理了 后续应该确定下UI适配的规则 统一去做 现在适配逻辑有些乱
			return;
			m_ScreenWidth = Screen.width;
			m_ScreenHeight = Screen.height;

			// 获取当前设备的安全区域
			Rect safeArea = Screen.safeArea;
			m_LastSafeArea = safeArea;

			m_RectTransform.offsetMin = m_OffsetMin;
			m_RectTransform.offsetMax = m_OffsetMax;

			SetSafeArea();

			offY = CalculateAnchoredOffY(m_RectTransform);
		}

		/// <summary>
		/// 计算Y值的便宜。
		/// </summary>
		/// <param name="rectTransform"></param>
		/// <returns></returns>
		private float CalculateAnchoredOffY(RectTransform rectTransform)
		{
			return rectTransform.rect.height * (1 - rectTransform.anchorMax.y) / 2;
		}

#if UNITY_WEBGL && !UNITY_EDITOR && UNITY_CHANNEL_WEICHAT
	private void SetSafeArea()
	{
		WeChatWASM.DeviceInfo deviceInfo = WeChatWASM.WX.GetDeviceInfo();
		if (deviceInfo == null)
		{
			return;
		}
		if (deviceInfo.platform == "windows" || deviceInfo.platform == "mac")
		{
			return;
		}
		// 获取设备信息
		WeChatWASM.SystemInfo info = WeChatWASM.WX.GetSystemInfoSync();

		// 计算安全区域顶部和底部的比例
		float py = (float)info.safeArea.top / (float)info.windowHeight;
		float by = ((float)info.windowHeight - (float)info.safeArea.bottom) / (float)info.windowHeight;

		// 获取微信胶囊按钮相关信息
		WeChatWASM.ClientRect clientRect = WeChatWASM.WX.GetMenuButtonBoundingClientRect();

		float offsetPy = 0.0f;
		// 计算胶囊区域额外高度的偏移
		if (m_IsAdapterCapsule)
		{
			double capsuleExtHeight = (clientRect.bottom - clientRect.top) + (clientRect.top - info.statusBarHeight);
			offsetPy = (float)(capsuleExtHeight / info.windowHeight) + 0.010416f;	
		}
		// 设置 RectTransform 的顶部和底部偏移量
		float offsetMaxX = m_RectTransform.offsetMax.x;
		float offsetMaxY = (float)(m_RectTransform.offsetMax.y - (py + offsetPy) * DesignHeight);

		float offsetMinX = m_RectTransform.offsetMin.x;
		float offsetMinY = m_IsIgnoreBottom 
				? m_RectTransform.offsetMin.y 
				: (float)(m_RectTransform.offsetMin.y + by * DesignHeight);

		// 应用偏移
		m_RectTransform.offsetMax = new Vector2(offsetMaxX, offsetMaxY);
		m_RectTransform.offsetMin = new Vector2(offsetMinX, offsetMinY);

		// 日志输出，便于调试
		// Log.Info($"WeChatWASM.offsetMax: {JsonUtility.ToJson(m_RectTransform.offsetMax)}");
		// Log.Info($"WeChatWASM.offsetMin: {JsonUtility.ToJson(m_RectTransform.offsetMin)}");
	}
#else
		private void SetSafeArea()
		{
			// 计算锚点
			Vector2 minAnchor = m_LastSafeArea.position;
			Vector2 maxAnchor = minAnchor + m_LastSafeArea.size;

			minAnchor.x /= Screen.width;
			minAnchor.y = m_IsIgnoreBottom ? 0 : minAnchor.y / Screen.height;
			maxAnchor.x /= Screen.width;
			maxAnchor.y /= Screen.height;

			// 应用安全区域
			m_RectTransform.anchorMin = minAnchor;
			m_RectTransform.anchorMax = maxAnchor;

			// 日志输出，便于调试
			// Log.Info($"WeChatWASM.offsetMax: {JsonUtility.ToJson(m_RectTransform.offsetMax)}");
			// Log.Info($"WeChatWASM.offsetMin: {JsonUtility.ToJson(m_RectTransform.offsetMin)}");
		}
#endif
	}
}