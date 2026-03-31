// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameAudio.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameAudio 音频模块
// ========================================================================

using System;
using CYAudioTool;
using GameFramework.Base;
using UnityEngine.Events;

namespace GameFramework.Core
{
    public class GameAudio
    {
        /// <summary>
        /// 音频管理器。
        /// </summary>
        private static IAudioManager s_Manager;

        /// <summary>
        /// 获取音频管理器。
        /// </summary>
        internal static IAudioManager Manager
        {
            get { return s_Manager ?? (s_Manager = AudioManager.Inst); }
        }

        /// <summary>
        /// 设置音频管理器。
        /// </summary>
        /// <param name="manager">音频管理器实例</param>
        /// <exception cref="Exception">重复设置管理器时抛出异常</exception>
        public static void SetManager(IAudioManager manager)
        {
            if (s_Manager != null && s_Manager != manager)
                throw new Exception("[GameAudio] Don't set audio manager many times");
            s_Manager = manager;
        }
        
        /// <summary>
        /// 设置服务。
        /// </summary>
        /// <param name="service"></param>
        public static void SetService(IAudioService service)
        {
            Manager.SetService(service);
        }

        /// <summary>
        /// 当前语言。
        /// </summary>
        public static LanguageEnum CurrentLocaleVoice
        {
            get { return Manager.CurrentLocaleVoice; }
            set { Manager.CurrentLocaleVoice = value; }
        }

        /// <summary>
        /// 音频服务。
        /// </summary>
        public static IAudioService Service
        {
            get { return Manager.Service; }
        }

        /// <summary>
        /// 音乐音量。
        /// </summary>
        public static float CurrentMusicVolume => Manager.CurrentMusicVolume;

        /// <summary>
        /// 语音音量。
        /// </summary>
        public static float CurrentVoiceVolume => Manager.CurrentVoiceVolume;

        /// <summary>
        /// 音效音量。
        /// </summary>
        public static float CurrentSFXVolume => Manager.CurrentSFXVolume;

        /// <summary>
        /// 媒体音量。
        /// </summary>
        public static float CurrentMediaVolume => Manager.CurrentMediaVolume;

        /// <summary>
        /// 初始化设置数据。
        /// </summary>
        /// <param name="isGlobal"></param>
        public static void InitSettingData(bool isGlobal = false)
        {
            Manager.InitSettingData(isGlobal);
        }

        /// <summary>
        /// 暂停组。
        /// </summary>
        /// <param name="groupName">组名</param>
        public static void PauseGroup(string groupName)
        {
            Manager.PauseGroup(groupName);
        }

        /// <summary>
        /// 恢复组。
        /// </summary>
        /// <param name="groupName">组名</param>
        public static void ResumeGroup(string groupName)
        {
            Manager.ResumeGroup(groupName);
        }

        /// <summary>
        /// 停止组。
        /// </summary>
        /// <param name="groupName">组名</param>
        public static void StopGroup(string groupName)
        {
            Manager.StopGroup(groupName);
        }

        /// <summary>
        /// 设置组音量。
        /// </summary>
        /// <param name="exposedParamName">参数名</param>
        /// <param name="value">音量值</param>
        public static void SetGroupVolume(string exposedParamName, float value)
        {
            Manager.SetGroupVolume(exposedParamName, value);
        }

        /// <summary>
        /// 设置组音量。
        /// </summary>
        /// <param name="soundType">声音类型</param>
        /// <param name="volume">音量值</param>
        public static void SetGroupVolume(SoundType soundType, float volume)
        {
            Manager.SetGroupVolume(soundType, volume);
        }

        /// <summary>
        /// 播放加载。
        /// </summary>
        /// <param name="tableId">表ID</param>
        /// <param name="callback">回调</param>
        public static void PlayLoad(int tableId, UnityAction<CYSoundEvent> callback = null)
        {
            Manager.PlayLoad(tableId, callback);
        }

        /// <summary>
        /// 播放事件。
        /// </summary>
        /// <param name="tableId">表ID</param>
        /// <param name="callback">回调</param>
        public static void PlayEvent(int tableId, UnityAction<CYSoundEvent> callback = null)
        {
            Manager.PlayEvent(tableId, callback);
        }

        /// <summary>
        /// 暂停事件。
        /// </summary>
        /// <param name="tableId">表ID</param>
        public static void PauseEvent(int tableId)
        {
            Manager.PauseEvent(tableId);
        }

        /// <summary>
        /// 恢复事件。
        /// </summary>
        /// <param name="tableId">表ID</param>
        public static void ResumeEvent(int tableId)
        {
            Manager.ResumeEvent(tableId);
        }

        /// <summary>
        /// 停止事件。
        /// </summary>
        /// <param name="tableId">表ID</param>
        /// <param name="fromOrder">是否来自指令</param>
        /// <param name="count">数量</param>
        public static void StopEvent(int tableId, bool fromOrder = true, int count = 1)
        {
            Manager.StopEvent(tableId, fromOrder, count);
        }

        /// <summary>
        /// 设置静音状态。
        /// </summary>
        /// <param name="soundType">声音类型</param>
        /// <param name="state">状态</param>
        public static void SetMuteState(SoundType soundType, int state)
        {
            Manager.SetMuteState(soundType, state);
        }

        /// <summary>
        /// 播放音频。
        /// </summary>
        /// <param name="audioId"></param>
        public static void playAudio(int audioId)
        {
            Manager.playAudio(audioId);
        }
        
        /// <summary>
        /// 停止所有音频。
        /// </summary>
        /// <param name="state"></param>
        public static void stopAllAudios(bool state = false)
        {
            Manager.stopAllAudios(state);
        }
        
        /// <summary>
        /// 播放背景音乐。
        /// </summary>
        /// <param name="state"></param>
        public static void PlayBgmAudio(bool state = false)
        {
            Manager.PlayBgmAudio(state);
        }

        /// <summary>
        /// 重新开始背景音乐。
        /// </summary>
        public static void ReStartMusicBg()
        {
            Manager.ReStartMusicBg();
        }

        /// <summary>
        /// 清除保存的音频。
        /// </summary>
        /// <param name="baseGameEvent">基础游戏事件</param>
        public static void ClearSaveAudio(BaseGameEvent baseGameEvent = null)
        {
            Manager.ClearSaveAudio(baseGameEvent);
        }

        /// <summary>
        /// 异步加载Bank。
        /// </summary>
        /// <param name="loadCacheStruct">加载缓存结构</param>
        public static void LoadBankAsync(LoadCacheStruct loadCacheStruct)
        {
            Manager.LoadBankAsync(loadCacheStruct);
        }
    }
}