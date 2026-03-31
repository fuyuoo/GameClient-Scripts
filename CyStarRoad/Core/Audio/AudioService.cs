// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AudioService.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AudioService 音频模块
// ========================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
	public class AudioService : IAudioService
	{
		/// <summary>
		/// 音频数据默认值。
		/// </summary>
		private static readonly (string bankName, string sourcePath, int isLocal) s_DefaultAudioData = (string.Empty, string.Empty, 0);
		
		/// <summary>
		/// 获取音频数据。
		/// </summary>
		/// <param name="soundType"></param>
		/// <param name="tableId"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public (string bankName, string sourcePath, int isLocal) GetAudioData(SoundType soundType, int tableId)
		{
			switch (soundType)
			{
				case SoundType.Music:
					TableSoundMusic musicData = TableSoundMusic.GetDataByID(tableId, false);
					if (musicData == null)
					{
						GameLog.LogError("Not found SoundMusic id: {0}", tableId);
						return s_DefaultAudioData;
					}
					return (musicData.BankName, musicData.SourcePath, 0);
				case SoundType.SFX:
					TableSoundSFX sfxData = TableSoundSFX.GetDataByID(tableId, false);
					if (sfxData == null)
					{
						GameLog.LogError("Not found SoundSFX id: {0}", tableId);
						return s_DefaultAudioData;
					}
					return (sfxData.BankName, sfxData.SourcePath, 0);
				case SoundType.Voice: 
					TableSoundVoice voiceData = TableSoundVoice.GetDataByID(tableId, false);
					if (voiceData == null)
					{
						GameLog.LogError("Not found SoundVoice id: {0}", tableId);
						return s_DefaultAudioData;
					}
					return (voiceData.BankName, voiceData.SourcePath, voiceData.IsLocal);
				case SoundType.Media:
					TableSoundMedia mediaData = TableSoundMedia.GetDataByID(tableId, false);
					if (mediaData == null)
					{
						GameLog.LogError("Not found SoundMedia id: {0}", tableId);
						return s_DefaultAudioData;
					}
					return (mediaData.BankName, mediaData.SourcePath, mediaData.IsLocal);
			}

			throw new Exception(string.Format("Not found soundType: {0}", soundType));
		}

		/// <summary>
		/// 获取本地化语言列表。
		/// </summary>
		/// <returns></returns>
		public string[] GetLocalKeys()
		{
			List<TableSoundLocale> tableSoundLocale = TableSoundLocale.GetAllData();
			if (tableSoundLocale != null && tableSoundLocale.Count > 0)
			{
				return tableSoundLocale.Select(x => x.Local).ToArray();
			}
			GameLog.LogError("GetLocalizations - TableSoundLocale data is empty.");
			return Array.Empty<string>();
		}

		/// <summary>
		/// 获取本地化语言Key。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		public string GetLocalKey(int tableId)
		{
			var localeKey = TableLocaleKeys.GetDataByID(tableId);
			if (localeKey == null)
			{
				GameLog.LogError("Not found LocaleKeys id: {0}", tableId);
				return string.Empty;
			}
			return localeKey.Local;
		}

		/// <summary>
		/// 判断TableId是否属于音乐类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		public bool IsBelongMusic(int tableId)
		{
			return tableId >= SoundDefine.MUSIC_START_ID && tableId < SoundDefine.MUSIC_START_ID + SoundDefine.TYPE_MAX_AMOUNT - 1;
		}

		/// <summary>
		/// 判断TableId是否属于音效类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		public bool IsBelongSFX(int tableId)
		{
			return tableId >= SoundDefine.SFX_START_ID && tableId < SoundDefine.SFX_START_ID + SoundDefine.TYPE_MAX_AMOUNT - 1;
		}

		/// <summary>
		/// 判断TableId是否属于语音类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		public bool IsBelongVoice(int tableId)
		{
			return tableId >= SoundDefine.VOICE_START_ID && tableId < SoundDefine.VOICE_START_ID + SoundDefine.TYPE_MAX_AMOUNT - 1;
		}

		/// <summary>
		/// 判断TableId是否属于媒体类型。
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		public bool IsBelongMedia(int tableId)
		{
			return tableId >= SoundDefine.MEDIA_START_ID && tableId < SoundDefine.MEDIA_START_ID + SoundDefine.TYPE_MAX_AMOUNT - 1;
		}
	}
}