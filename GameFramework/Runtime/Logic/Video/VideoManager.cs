// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VideoManager.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: VideoManager
// ========================================================================

using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
	public class VideoManager : FrameworkManagerBase<VideoManager>, IVideoManager
	{
		private VideoResourceManager m_VideoResourceManager = new();
		
		public VideoResourceManager VideoResourceManager => m_VideoResourceManager;
		
		protected override void OnInit()
		{
		}

		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			base.OnUpdate(deltaTime, unscaledDeltaTime);
			if (m_VideoResourceManager != null)
			{
				m_VideoResourceManager.Update();
			}
		}

		protected override void OnClear()
		{
			if (m_VideoResourceManager != null)
			{
				m_VideoResourceManager.OnDispose();
			}
		}

		public IVideoPlayer GetVideoPlayer(GameObject playerGameObject)
		{
			// 参数验证
			if (playerGameObject == null)
			{
				Debug.LogError("[VideoSystem] 播放器GameObject不能为null");
				return null;
			}

			// 获取现有播放器组件
			var player = GetExistingPlayerComponent(playerGameObject);
			if (player != null)
			{
				// 已存在组件，直接返回（无需重复初始化）
				return player;
			}

			// 创建新的播放器组件
			player = CreatePlayerComponent(playerGameObject);
            
			if (player == null)
			{
				Debug.LogError($"[VideoSystem] 创建播放器组件失败: {playerGameObject.name}");
				return null;
			}

			// 只在创建新组件时进行初始化
			if (player is BaseVideoPlayerComponent baseComponent)
			{
				baseComponent.Initialize(this);
			}

			Debug.Log($"[VideoSystem] 创建播放器组件: {playerGameObject.name}");
			return player;
		}

		public IVideoPlayer GetExistingPlayerComponent(GameObject gameObject)
		{
			return gameObject.GetComponent<BaseVideoPlayerComponent>();
		}

		public void RecycleVideoPlayer(IVideoPlayer videoPlayer)
		{
			if (videoPlayer == null)
			{
				Debug.LogWarning("[VideoSystem] 尝试回收空的视频播放器");
				return;
			}

			Debug.Log($"[VideoSystem] 回收{videoPlayer.Type}播放器: {videoPlayer.PlayerGameObject.name}");

			// 释放播放器资源
			videoPlayer.Release();

			// 销毁组件
			if (videoPlayer is BaseVideoPlayerComponent component && component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}
		
		/// <summary>
		/// 确定视频播放类型
		/// </summary>
		/// <returns>播放器类型</returns>
		public static VideoType DetermineVideoType()
		{
#if UNITY_WEBGL
            return VideoType.Unity;
#else
			return VideoType.AVPro;
#endif
		}

		private BaseVideoPlayerComponent CreatePlayerComponent(GameObject _gameObject)
		{
			VideoType type = DetermineVideoType();
			switch (type)
			{
				case VideoType.AVPro:
#if AVPRO_COMPILABLE
                    return _gameObject.AddComponent<AVProVideoPlayerComponent>();
#else
					Debug.LogError("[VideoSystem] AVPro播放器在当前平台不支持");
					return null;
#endif

				case VideoType.Unity:
#if UNITY_VIDEO_COMPILABLE
                    return _gameObject.AddComponent<UnityVideoPlayerComponent>();
#else
					Debug.LogError("[VideoSystem] Unity播放器在当前平台不支持");
					return null;
#endif

				default:
					Debug.LogError($"[VideoSystem] 未知的播放器类型: {type}");
					return null;
			}
		}
	}
}