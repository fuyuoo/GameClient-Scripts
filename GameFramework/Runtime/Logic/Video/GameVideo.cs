// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameVideo.cs
// Time:        2025-08-09 16:52:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: GameVideo 对外包装视频接口
// ========================================================================

using UnityEngine;

namespace GameFramework.Core
{
	public class GameVideo
	{
		/// <summary>
		/// 视频管理器。
		/// </summary>
		private static IVideoManager s_Manager;

		/// <summary>
		/// 获取视频管理器。
		/// </summary>
		internal static IVideoManager Manager
		{
			get { return s_Manager ?? (s_Manager = VideoManager.Inst); }
		}

		/// <summary>
		/// 设置视频管理器。
		/// </summary>
		/// <param name="manager">视频管理器实例</param>
		/// <exception cref="System.Exception">重复设置管理器时抛出异常</exception>
		public static void SetManager(IVideoManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameVideo] Don't set video manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 获取视频播放器。
		/// </summary>
		/// <param name="playerGameObject">播放器关联的GameObject</param>
		/// <returns>视频播放器接口</returns>
		public static IVideoPlayer GetVideoPlayer(GameObject playerGameObject)
		{
			return Manager.GetVideoPlayer(playerGameObject);
		}

		/// <summary>
		/// 获取已存在的播放器组件。
		/// </summary>
		/// <param name="gameObject">关联的GameObject</param>
		/// <returns>视频播放器接口</returns>
		public static IVideoPlayer GetExistingPlayerComponent(GameObject gameObject)
		{
			return Manager.GetExistingPlayerComponent(gameObject);
		}

		/// <summary>
		/// 回收视频播放器。
		/// </summary>
		/// <param name="videoPlayer">要回收的视频播放器</param>
		public static void RecycleVideoPlayer(IVideoPlayer videoPlayer)
		{
			Manager.RecycleVideoPlayer(videoPlayer);
		}

		/// <summary>
		/// 获取视频资源管理器。
		/// </summary>
		public static VideoResourceManager VideoResourceManager => Manager.VideoResourceManager;

		/// <summary>
		/// 加载视频资源。
		/// </summary>
		/// <param name="path">资源路径</param>
		/// <param name="callback">加载回调</param>
		/// <param name="userdata">用户数据</param>
		public static void LoadVideoResource(string path, VideoResourceCallback callback, object userdata = null)
		{
			VideoResourceManager.LoadVideoResource(path, callback, userdata);
		}

		/// <summary>
		/// 卸载视频资源。
		/// </summary>
		/// <param name="path">资源路径</param>
		public static void UnloadVideoResource(string path)
		{
			VideoResourceManager.UnloadVideoResource(path);
		}
	}
}