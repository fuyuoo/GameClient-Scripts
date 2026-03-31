// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameUISystem.cs
// Time:        2025-09-12 11:24:24
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: GameUISystem 游戏内UI管理器，包含UI相机、UI层面缓存管理器和背景音效，以及多语言切换
// ========================================================================
using HotFix_Project;
using GameFramework.Core;
using System;
using System.Collections.Generic;
using HotFix_Project;

namespace Game.Core
{
	public sealed partial class GameUISystem
	{
		#region ============ 属性定义 ================
		//全屏界面忽略刷新背景音乐列表
		#endregion
		
		#region ===== 对外公共接口  ========================= 
		public void PlayUIMusic(String uiid, Int32 audioId)
		{
			var uidata = GetUIInitData<BaseUIData>(uiid);
			if (uidata == null)
			{
				return;
			}
			uidata.SetBGM(audioId);
			if (audioId > 0)
			{
				GameAudio.PlayLoad(audioId);
			}
			else
			{
				RefreshUIMusic(uiid);
			}
		}
		#endregion
		#region ===== 私有接口 =============================
		/// <summary>
		/// 界面创建时播放的音效
		/// </summary>
		/// <param name="uiid"></param>
		private void InitUIMusic(String uiid)
		{
			var uidata = GetUIInitData<BaseUIData>(uiid);
			if (uidata == null)
			{
				return;
			}
			uidata.ClearAudioData();
			var tUILM = GetUITableData(uiid);
			if (tUILM == null)
			{
				return;
			}
			if (tUILM.Top_AudioId > 0)
			{
				 uidata.SetBGM(tUILM.Top_AudioId);
			}
		}
		/// <summary>
		/// 尝试刷新背景音乐
		/// </summary>
		private void RefreshUIMusic(String uiid)
		{
			var tUILM = GetUITableData(uiid);
			if (tUILM == null)
			{
				return;
			}
			if ((tUILM.UIType == (int)UITYPE.NOFULL|| tUILM.UIType == (int)UITYPE.BLUR) && tUILM.Top_AudioId <= 0)
			{//非全屏弹窗不刷新背景音乐
				return;
			}
			
			BaseUIData uiData = null;
			var id = -1;
			var top = -1;
			foreach (var item in m_AllAddedUIDic)
			{
				uiData = GetUIInitData<BaseUIData>(item.Key);
				if (uiData == null)
				{
					continue;
				}
				if (uiData.UIBGMAudioId > 0 && item.Value.UICanvas.sortingOrder > top)
				{
					top = item.Value.UICanvas.sortingOrder;
					id = uiData.UIBGMAudioId;
				}
			}

			if (id > 0)
			{
				// 同一帧可能有多个刷新，为了让最后一个生效，而前边的变成无效操作（希望是不做任何处理）
				GameAudio.PlayLoad(id);
			}
		}

		#endregion
	}
}

