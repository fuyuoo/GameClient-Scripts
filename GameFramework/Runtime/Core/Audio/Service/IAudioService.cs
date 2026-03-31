// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IAudioService.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: IAudioService 音频模块
// ========================================================================

using GameFramework.Core;

namespace GameFramework.Core
{
	public interface IAudioService
	{
		/// <summary>
		/// 获取音频表数据。
		/// </summary>
		/// <param name="soundType"></param>
		/// <param name="tableId"></param>
		/// <returns></returns>
		(string bankName, string sourcePath, int isLocal) GetAudioData(SoundType soundType, int tableId);

		/// <summary>
		/// 获取多语言Keys列表。
		/// </summary>
		/// <returns></returns>
		string[] GetLocalKeys();

		/// <summary>
		/// 获取多语言Key。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		string GetLocalKey(int tableId);

		/// <summary>
		/// 判断TableId是否属于音乐类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		bool IsBelongMusic(int tableId);

		/// <summary>
		/// 判断TableId是否属于音效类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		bool IsBelongSFX(int tableId);

		/// <summary>
		/// 判断TableId是否属于语音类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		bool IsBelongVoice(int tableId);

		/// <summary>
		/// 判断TableId是否属于媒体类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		bool IsBelongMedia(int tableId);
	}
}