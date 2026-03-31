// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AudioManagerOpenHarmony.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: AudioManagerOpenHarmony 鸿蒙系统实现，暂时未实现
// ========================================================================

using CYAudioTool;
using GameFramework.Base;
using UnityEngine.Events;

namespace GameFramework.Core
{
	public class AudioManagerOpenHarmony : FrameworkManagerBase<AudioManagerOpenHarmony>, IAudioManager
	{
		protected override void OnInit()
		{
			throw new System.NotImplementedException();
		}

		protected override void OnClear()
		{
			throw new System.NotImplementedException();
		}

		public LanguageEnum CurrentLocaleVoice { get; set; }
		public float CurrentMusicVolume { get; }
		public float CurrentVoiceVolume { get; }
		public float CurrentSFXVolume { get; }
		public float CurrentMediaVolume { get; }
		public IAudioService Service { get; }
		public void SetService(IAudioService service)
		{
			throw new System.NotImplementedException();
		}

		public void InitSettingData(bool isGlobal = false)
		{
			throw new System.NotImplementedException();
		}

		public void PauseGroup(string groupName)
		{
			throw new System.NotImplementedException();
		}

		public void ResumeGroup(string groupName)
		{
			throw new System.NotImplementedException();
		}

		public void StopGroup(string groupName)
		{
			throw new System.NotImplementedException();
		}

		public void SetGroupVolume(string exposedParamName, float value)
		{
			throw new System.NotImplementedException();
		}

		public void SetGroupVolume(SoundType soundType, float volume)
		{
			throw new System.NotImplementedException();
		}

		public void PlayLoad(int tableId, UnityAction<CYSoundEvent> callback = null)
		{
			throw new System.NotImplementedException();
		}

		public void PlayEvent(int tableId, UnityAction<CYSoundEvent> callback = null)
		{
			throw new System.NotImplementedException();
		}

		public void PauseEvent(int tableId)
		{
			throw new System.NotImplementedException();
		}

		public void ResumeEvent(int tableId)
		{
			throw new System.NotImplementedException();
		}

		public void StopEvent(int tableId, bool fromOrder = true, int count = 1)
		{
			throw new System.NotImplementedException();
		}

		public void SetMuteState(SoundType soundType, int state)
		{
			throw new System.NotImplementedException();
		}

		public void playAudio(int audioId)
		{
			throw new System.NotImplementedException();
		}

		public void stopAllAudios(bool state = false)
		{
			throw new System.NotImplementedException();
		}

		public void PlayBgmAudio(bool state = false)
		{
			throw new System.NotImplementedException();
		}

		public void ReStartMusicBg()
		{
			throw new System.NotImplementedException();
		}

		public void ClearSaveAudio(BaseGameEvent baseGameEvent = null)
		{
			throw new System.NotImplementedException();
		}

		public void LoadBankAsync(LoadCacheStruct loadCacheStruct)
		{
			throw new System.NotImplementedException();
		}
	}
}