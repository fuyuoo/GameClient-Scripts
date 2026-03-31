// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IAudioManager.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IAudioManager 音频模块
// ========================================================================

using CYAudioTool;
using GameFramework.Base;
using UnityEngine.Events;

namespace GameFramework.Core
{
	public interface IAudioManager
	{
		/// <summary>
		/// 当前语言。
		/// </summary>
		LanguageEnum CurrentLocaleVoice
		{
			get;
			set;
		}
		
		/// <summary>
		/// 音乐音量。
		/// </summary>
		float CurrentMusicVolume
		{
			get;
		}
		
		/// <summary>
		/// 语音音量。
		/// </summary>
		float CurrentVoiceVolume
		{
			get;
		}
		
		/// <summary>
		/// 音效音量。
		/// </summary>
		float CurrentSFXVolume
		{
			get;
		}
		
		/// <summary>
		/// 媒体音量。
		/// </summary>
		float CurrentMediaVolume
		{
			get;
		}

		IAudioService Service
		{
			get;
		}
		
		/// <summary>
		/// 设置服务。
		/// </summary>
		/// <param name="service"></param>
		void SetService(IAudioService service);

		/// <summary>
		/// 初始化设置数据。
		/// </summary>
		/// <param name="isGlobal"></param>
		void InitSettingData(bool isGlobal = false);

		/// <summary>
		/// 暂停组。
		/// </summary>
		/// <param name="groupName"></param>
		void PauseGroup(string groupName);

		/// <summary>
		/// 恢复组。
		/// </summary>
		/// <param name="groupName"></param>
		void ResumeGroup(string groupName);

		/// <summary>
		/// 停止组。
		/// </summary>
		/// <param name="groupName"></param>
		void StopGroup(string groupName);

		/// <summary>
		/// 设置组音量。
		/// </summary>
		/// <param name="exposedParamName"></param>
		/// <param name="value"></param>
		void SetGroupVolume(string exposedParamName, float value);

		/// <summary>
		/// 设置组音量。
		/// </summary>
		/// <param name="soundType"></param>
		/// <param name="volume"></param>
		void SetGroupVolume(SoundType soundType, float volume);

		/// <summary>
		/// 播放加载。
		/// </summary>
		/// <param name="tableId"></param>
		/// <param name="callback"></param>
		void PlayLoad(int tableId, UnityAction<CYSoundEvent> callback = null);

		/// <summary>
		/// 播放事件。
		/// </summary>
		/// <param name="tableId"></param>
		/// <param name="callback"></param>
		void PlayEvent(int tableId, UnityAction<CYSoundEvent> callback = null);

		/// <summary>
		/// 暂停事件。
		/// </summary>
		/// <param name="tableId"></param>
		void PauseEvent(int tableId);

		/// <summary>
		/// 恢复事件。
		/// </summary>
		/// <param name="tableId"></param>
		void ResumeEvent(int tableId);

		/// <summary>
		/// 停止事件。
		/// </summary>
		/// <param name="tableId"></param>
		/// <param name="fromOrder"></param>
		/// <param name="count"></param>
		void StopEvent(int tableId, bool fromOrder = true, int count = 1);

		/// <summary>
		/// 设置静音状态。
		/// </summary>
		/// <param name="soundType"></param>
		/// <param name="state"></param>
		void SetMuteState(SoundType soundType, int state);

		/// <summary>
		/// 播放音频。
		/// </summary>
		/// <param name="audioId"></param>
		void playAudio(int audioId);

		/// <summary>
		/// 停止所有音频。
		/// </summary>
		/// <param name="state"></param>
		void stopAllAudios(bool state = false);

		/// <summary>
		/// 播放背景音乐。
		/// </summary>
		/// <param name="state"></param>
		void PlayBgmAudio(bool state = false);

		/// <summary>
		/// 重新开始背景音乐。
		/// </summary>
		void ReStartMusicBg();

		/// <summary>
		/// 清除保存的音频。
		/// </summary>
		/// <param name="baseGameEvent"></param>
		void ClearSaveAudio(BaseGameEvent baseGameEvent = null);

		/// <summary>
		/// 加载音频。
		/// </summary>
		/// <param name="loadCacheStruct"></param>
		void LoadBankAsync(LoadCacheStruct loadCacheStruct);
	}
}