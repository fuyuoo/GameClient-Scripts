// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    LoadCacheStruct.cs
// Tag:         音频模块
// Time:        2025-08-07 11:31:07
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: LoadCacheStruct 音频模块
// ========================================================================

using CYAudioTool;
using UnityEngine.Events;

namespace GameFramework.Core
{
	public class LoadCacheStruct
	{
		//bankdata名，全小写后同时也是bankdata资源的ab名
		public string BankDataName;
		//TableAudio表Id
		public int TableId;
		//音频名，全小写后同时也是audio资源的ab名
		public string EventName;
		//是否为多语言资产
		public int IsLocaleAsset;
		//音频播放完成后回调
		public UnityAction<CYSoundEvent> FinishCallback;
	}
}