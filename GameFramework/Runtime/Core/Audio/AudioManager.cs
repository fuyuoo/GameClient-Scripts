// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AudioManager.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: AudioManager 音频模块
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CYAudioTool;
using GameFramework.Base;
using UnityEngine.Events;

namespace GameFramework.Core
{
	public class AudioManager : FrameworkManagerBase<AudioManager>, IAudioManager
	{
		private Dictionary<Func<int, bool>, (string subFolder, bool hasLocale)> s_AudioTypes;
		
		private readonly Dictionary<string, SoundBankData> m_LoadedBankCache = new();

		public float CurrentMusicVolume
		{
			get; private set;
		} = 1;

		public float CurrentVoiceVolume
		{
			get; private set;
		} = 1;

		public float CurrentSFXVolume
		{
			get; private set;
		} = 1;

		public float CurrentMediaVolume
		{
			get; private set;
		} = 1;
		
		public int m_MusicState = 0;
		public int m_SfxState = 0;
		public int m_VoiceState = 0;
		public int m_MediaState = 0;

		//默认的bgmAudioId
		private int m_DefualtBgmAudioID = 13000;
		private int m_NewBgmAudioID = -1;
		
		private IAudioService m_Service;
		public IAudioService Service => m_Service;
		
		/// <summary>
		/// 当前语音多语言 ID
		/// </summary>
		private LanguageEnum _currentLocaleVoice;
		
		protected override void OnInit()
		{
			CYSoundComponent.Instance.SetResourceLoader(new AudioToolResLoader());
			GameEvent.AddEventListenerGlobal(CE_GameClientQuit.ID, ClearSaveAudio);
		}

		protected override void OnClear()
		{
		}

		public LanguageEnum CurrentLocaleVoice
		{
			get { return _currentLocaleVoice; }
			set
			{
				if (_currentLocaleVoice != value)
				{
					_currentLocaleVoice = value;
					OnLocaleVoiceChanged();
				}
			}
		}

		public void SetService(IAudioService service)
		{
			m_Service = service;
			s_AudioTypes = new()
			{
					{ Service.IsBelongMusic,    ("MUSIC",   false) },
					{ Service.IsBelongSFX,      ("SFX",     false) },
					{ Service.IsBelongVoice,    ("VOICE",   true) },
					{ Service.IsBelongMedia,    ("MEDIA",   true) }
			};
		}

		public void InitSettingData(bool isGlobal = false)
		{
			Preferences prefs = isGlobal ? GamePrefs.Global : GamePrefs.Player;
			CurrentMusicVolume = prefs.GetFloat(SoundDefine.soundMusicVolume, 1);
			CurrentSFXVolume = prefs.GetFloat(SoundDefine.soundSoundVolume, 1);
			CurrentVoiceVolume = prefs.GetFloat(SoundDefine.soundVoiceVolume, 1);
			CurrentMediaVolume = prefs.GetFloat(SoundDefine.soundMediaVolume, 1);
			CurrentLocaleVoice = (LanguageEnum)prefs.GetInt(SoundDefine.soundLocale, 1);
            
			m_MusicState = GamePrefs.Global.GetInt("SettingMusic", 0);
			SetGroupVolume(SoundDefine.VOLUME_OF_MUSIC, m_MusicState != 0 ? 0 : CurrentMusicVolume);
			m_SfxState = GamePrefs.Global.GetInt("SettingSFX", 0);
			SetGroupVolume(SoundDefine.VOLUME_OF_SFX, m_SfxState != 0 ? 0 : CurrentSFXVolume);
			m_VoiceState = GamePrefs.Global.GetInt("SettingVoice", 0);
			SetGroupVolume(SoundDefine.VOLUME_OF_VOICE, m_VoiceState != 0 ? 0 : CurrentVoiceVolume);
			m_MediaState = GamePrefs.Global.GetInt("SettingMedia", 0);
			SetGroupVolume(SoundDefine.VOLUME_OF_MEDIA, m_MediaState != 0 ? 0 : CurrentMediaVolume);
		}

		public void PauseGroup(string groupName)
		{
			if (string.IsNullOrEmpty(groupName))
			{
				GameLog.LogError("PauseGroup - groupName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.PauseEventBelongGroup(groupName);
			}
			catch (Exception ex)
			{
				GameLog.LogError($"PauseGroup failed for group '{groupName}': {ex.Message}");
			}
		}

		public void ResumeGroup(string groupName)
		{
			if (string.IsNullOrEmpty(groupName))
			{
				GameLog.LogError("ResumeGroup - groupName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.ResumeEventBelongGroup(groupName);
			}
			catch (Exception ex)
			{
				GameLog.LogError($"ResumeGroup failed for group '{groupName}': {ex.Message}");
			}
		}

		public void StopGroup(string groupName)
		{
			if (string.IsNullOrEmpty(groupName))
			{
				GameLog.LogError("StopGroup - groupName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.StopEventBelongGroup(groupName);
			}
			catch (Exception ex)
			{
				GameLog.LogError($"StopGroup failed for group '{groupName}': {ex.Message}");
			}
		}

		public void SetGroupVolume(string exposedParamName, float value)
		{
			if (string.IsNullOrEmpty(exposedParamName))
			{
				GameLog.LogError("SetGroupVolume - exposedParamName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.SetMixerGroupVolume(exposedParamName, value);
			}
			catch (Exception ex)
			{
				GameLog.LogError($"SetGroupVolume failed for volume param '{exposedParamName}': {ex.Message}");
			}
		}

		public void SetGroupVolume(SoundType soundType, float volume)
		{
			if (soundType == SoundType.Music)
			{
				CurrentMusicVolume = volume;
				SetGroupVolume(SoundDefine.VOLUME_OF_MUSIC, volume);
			}
			else if (soundType == SoundType.Voice)
			{
				CurrentVoiceVolume = volume;
				SetGroupVolume(SoundDefine.VOLUME_OF_VOICE, volume);
			}
			else if (soundType == SoundType.SFX)
			{
				CurrentSFXVolume = volume;
				SetGroupVolume(SoundDefine.VOLUME_OF_SFX, volume);
			}
			else if (soundType == SoundType.Media)
			{
				CurrentMediaVolume = volume;
				SetGroupVolume(SoundDefine.VOLUME_OF_MEDIA, volume);
			}
			else
			{
				GameLog.LogError($"Invalid sound type: {soundType}");
			}
		}

		public void PlayLoad(int tableId, UnityAction<CYSoundEvent> callback = null)
		{
			if (Service == null)
			{
				throw new FrameworkException("Not set IAudioService instance.");
			}
			if (Service.IsBelongMusic(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Music, tableId);
				PlayLoad_Internal(tableId, audioInfo.bankName, audioInfo.sourcePath, 0, callback);
			}
			else if (Service.IsBelongSFX(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.SFX, tableId);
				PlayLoad_Internal(tableId, audioInfo.bankName, audioInfo.sourcePath, 0, callback);
			}
			else if (Service.IsBelongVoice(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Voice, tableId);
				PlayLoad_Internal(tableId, audioInfo.bankName, audioInfo.sourcePath, audioInfo.isLocal, callback);
			}
			else if (Service.IsBelongMedia(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Media, tableId);
				PlayLoad_Internal(tableId, audioInfo.bankName, audioInfo.sourcePath, audioInfo.isLocal, callback);
			}
		}
		
		private void PlayLoad_Internal(int tableId, string bankName, string eventName, int isLocale, UnityAction<CYSoundEvent> callback)
		{ 
			if (string.IsNullOrEmpty(bankName))
			{
				GameLog.LogError("PlayLoad_Internal - bankName is null or empty");
				return;
			}
			if (string.IsNullOrEmpty(eventName))
			{ 
				GameLog.LogError("PlayLoad_Internal - eventName is null or empty");
				return;
			}

			if (m_LoadedBankCache.ContainsKey(bankName)) 
			{
				PlayEvent(tableId, callback);
			}
			else
			{
				LoadCacheStruct loadCacheStruct = new LoadCacheStruct()
				{
						TableId = tableId,
						EventName = eventName,
						BankDataName = bankName,
						IsLocaleAsset = isLocale,
						FinishCallback = callback
				};
				LoadBankAsync(loadCacheStruct);
			}
		}

		public void PlayEvent(int tableId, UnityAction<CYSoundEvent> callback = null)
		{
			if (Service == null)
			{
				throw new FrameworkException("Not set IAudioService instance.");
			}
			if (Service.IsBelongMusic(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Music, tableId);
				PlayEvent_Internal(audioInfo.sourcePath, callback);
			}
			else if (Service.IsBelongSFX(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.SFX, tableId);
				PlayEvent_Internal(audioInfo.sourcePath, callback);
			}
			else if (Service.IsBelongVoice(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Voice, tableId);
				PlayEvent_Internal(audioInfo.sourcePath, callback);
			}
			else if (Service.IsBelongMedia(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Media, tableId);
				PlayEvent_Internal(audioInfo.sourcePath, callback);
			}
		}
		
		private void PlayEvent_Internal(string eventName, UnityAction<CYSoundEvent> callback)
		{
			if (string.IsNullOrEmpty(eventName))
			{ 
				GameLog.LogError("PlayEvent_Internal - eventName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.PostEvent(eventName, callback);
			}
			catch (Exception ex)
			{ 
				GameLog.LogError($"PlayEvent_Internal failed for event '{eventName}': {ex.Message}");
			}
		}

		public void PauseEvent(int tableId)
		{
			if (Service.IsBelongMusic(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Music, tableId);
				PauseEvent_Internal(audioInfo.sourcePath);
			}
			else if (Service.IsBelongSFX(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.SFX, tableId);
				PauseEvent_Internal(audioInfo.sourcePath);
			}
			else if (Service.IsBelongVoice(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Voice, tableId);
				PauseEvent_Internal(audioInfo.sourcePath);
			}
			else if (Service.IsBelongMedia(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Media, tableId);
				PauseEvent_Internal(audioInfo.sourcePath);
			}
		}
		
		private void PauseEvent_Internal(string eventName)
		{ 
			if (string.IsNullOrEmpty(eventName))
			{ 
				GameLog.LogError("PauseEvent_Internal - eventName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.PauseEvent(eventName);
			}
			catch (Exception ex)
			{ 
				GameLog.LogError($"PauseEvent_Internal failed for event '{eventName}': {ex.Message}");
			}
		}

		public void ResumeEvent(int tableId)
		{
			if (Service == null)
			{
				throw new FrameworkException("Not set IAudioService instance.");
			}
			if (Service.IsBelongMusic(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Music, tableId);
				ResumeEvent_Internal(audioInfo.sourcePath);
			}
			else if (Service.IsBelongSFX(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.SFX, tableId);
				ResumeEvent_Internal(audioInfo.sourcePath);
			}
			else if (Service.IsBelongVoice(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Voice, tableId);
				ResumeEvent_Internal(audioInfo.sourcePath);
			}
			else if (Service.IsBelongMedia(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Media, tableId);
				ResumeEvent_Internal(audioInfo.sourcePath);
			}
		}
		
		private void ResumeEvent_Internal(string eventName)
		{ 
			if (string.IsNullOrEmpty(eventName))
			{ 
				GameLog.LogError("ResumeEvent_Internal - eventName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.ResumeEvent(eventName);
			}
			catch (Exception ex)
			{ 
				GameLog.LogError($"ResumeEvent_Internal failed for event '{eventName}': {ex.Message}");
			}
		}

		public void StopEvent(int tableId, bool fromOrder = true, int count = 1)
		{
			if (Service == null)
			{
				throw new FrameworkException("Not set IAudioService instance.");
			}
			if (Service.IsBelongMusic(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Music, tableId);
				StopEvent_Internal(audioInfo.sourcePath, fromOrder, count);
			}
			else if (Service.IsBelongSFX(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.SFX, tableId);
				StopEvent_Internal(audioInfo.sourcePath, fromOrder, count);
			}
			else if (Service.IsBelongVoice(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Voice, tableId);
				StopEvent_Internal(audioInfo.sourcePath, fromOrder, count);
			}
			else if (Service.IsBelongMedia(tableId))
			{
				var audioInfo = Service.GetAudioData(SoundType.Media, tableId);
				StopEvent_Internal(audioInfo.sourcePath, fromOrder, count);
			}
		}
		
		private void StopEvent_Internal(string eventName, bool fromOrder, int count)
		{ 
			if (string.IsNullOrEmpty(eventName))
			{ 
				GameLog.LogError("StopEvent_Internal - eventName is null or empty");
				return;
			}
			try
			{
				CYSoundComponent.Instance.StopEvent(eventName, fromOrder, count);
			}
			catch (Exception ex)
			{ 
				GameLog.LogError($"StopEvent_Internal failed for event '{eventName}': {ex.Message}");
			}
		}

		public void SetMuteState(SoundType soundType, int state)
		{
			switch (soundType)
			{
				case SoundType.SFX:
					m_SfxState = state;
					SetGroupVolume(SoundDefine.VOLUME_OF_SFX, m_SfxState == 0 ? CurrentSFXVolume : 0);
					break;
				case SoundType.Music:
					m_MusicState = state;
					SetGroupVolume(SoundDefine.VOLUME_OF_MUSIC, m_MusicState == 0 ? CurrentMusicVolume : 0);
					break;
				case SoundType.Voice:
					m_VoiceState = state;
					SetGroupVolume(SoundDefine.VOLUME_OF_VOICE, m_VoiceState == 0 ? CurrentVoiceVolume : 0);
					break;
				case SoundType.Media:
					m_MediaState = state;
					SetGroupVolume(SoundDefine.VOLUME_OF_MEDIA, m_MediaState == 0 ? CurrentMediaVolume : 0);
					break;
				default:
					break;
			}
		}

		public void playAudio(int audioId)
		{
			PlayLoad(audioId, null);
		}

		public void stopAllAudios(bool state = false)
		{
			if (state)
			{
				PauseGroup(SoundDefine.GROUP_MASTER);
			}
			else
			{
				ResumeGroup(SoundDefine.GROUP_MASTER);
			}
		}

		public void PlayBgmAudio(bool state = false)
		{
			// GameLog.LogWarning("之前就没有实现");
		}

		public void ReStartMusicBg()
		{
			if (m_SfxState == 0)
			{
				ResumeGroup(SoundDefine.GROUP_SFX);
			}
		}

		public void ClearSaveAudio(BaseGameEvent baseGameEvent = null)
		{
			GamePrefs.Global.SetFloat(SoundDefine.soundMusicVolume, CurrentMusicVolume);
			GamePrefs.Global.SetFloat(SoundDefine.soundVoiceVolume, CurrentVoiceVolume);
			GamePrefs.Global.SetFloat(SoundDefine.soundSoundVolume, CurrentSFXVolume);
			GamePrefs.Global.SetFloat(SoundDefine.soundMediaVolume, CurrentMediaVolume);
		}

		public void LoadBankAsync(LoadCacheStruct loadCacheStruct)
		{
			var typeInfo = s_AudioTypes.FirstOrDefault(x => x.Key(loadCacheStruct.TableId)).Value;
			string basePath = Path.Combine("Sound", typeInfo.subFolder);
			if (typeInfo.hasLocale && loadCacheStruct.IsLocaleAsset == 1)
			{
				basePath = Path.Combine(basePath, "LocaleLanguage", Service.GetLocalKey((int)CurrentLocaleVoice));
			}
			string bankDataPath = Path.Combine(basePath, $"{loadCacheStruct.BankDataName}.asset");
			GameRes.LoadAssetAsync(bankDataPath, (result) =>
			{
				SoundBankData bankData = result.GetAsset<SoundBankData>();
				if (bankData == null) {
					GameLog.LogError($"bankData 没有找到, bank:{bankDataPath}, table Id:{loadCacheStruct.TableId}, event name:{loadCacheStruct.EventName}");
					return;
				}
				OnDynamicLoadFinished(bankData, bankDataPath, loadCacheStruct.BankDataName, loadCacheStruct);
			});
		}
		
		private void OnDynamicLoadFinished(UnityEngine.Object obj, string bankDataPath, string assetName, System.Object param)
		{
			if (null == obj)
			{
				GameLog.LogError("bankDataPath obj is null ==> " + bankDataPath);
				return;
			}
			LoadCacheStruct dynamicAsyncLoad = param as LoadCacheStruct;
			if (null == dynamicAsyncLoad)
			{
				GameLog.LogError("bankDataPath param is null ==> " + bankDataPath);
				return;
			}
			SoundBankData bankData = obj as SoundBankData;
			if (m_LoadedBankCache.ContainsKey(dynamicAsyncLoad.BankDataName)) 
			{
				PlayLoad(dynamicAsyncLoad.TableId, dynamicAsyncLoad.FinishCallback);
			}
			else
			{
				if (bankData != null)
				{
					m_LoadedBankCache.Add(dynamicAsyncLoad.BankDataName, bankData);
					CYSoundComponent.Instance.LoadSoundBank(bankData);
					PlayLoad(dynamicAsyncLoad.TableId, dynamicAsyncLoad.FinishCallback);
				}
				else
				{
					GameLog.LogWarning("AudioSystemWaring  table id:" + dynamicAsyncLoad.TableId);
				}
			}
		}
		
		private void OnLocaleVoiceChanged()
		{
			GamePrefs.Global.SetInt(SoundDefine.soundLocale, (int)_currentLocaleVoice);
		}
	}
}