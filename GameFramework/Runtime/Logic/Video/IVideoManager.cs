// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IVideoManager.cs
// Time:        2025-08-09 16:52:34
// Author:      jiaochunyu
// Email:       jiaochunyu@cyou-inc.com
// Version:     v2022.0.1
// Description: IVideoManager
// ========================================================================

using UnityEngine;

namespace GameFramework.Core
{
	public interface IVideoManager
	{
		/// <summary>
		/// 视频资源管理器。
		/// </summary>
		VideoResourceManager VideoResourceManager
		{
			get;
		}

		/// <summary>
		/// 获取视频播放器。
		/// </summary>
		/// <param name="playerGameObject"></param>
		/// <returns></returns>
		IVideoPlayer GetVideoPlayer(GameObject playerGameObject);

		/// <summary>
		/// 获取已存在的播放器组件。
		/// </summary>
		/// <param name="gameObject"></param>
		/// <returns></returns>
		IVideoPlayer GetExistingPlayerComponent(GameObject gameObject);

		/// <summary>
		/// 回收视频播放器。
		/// </summary>
		/// <param name="videoPlayer"></param>
		void RecycleVideoPlayer(IVideoPlayer videoPlayer);
	}
}