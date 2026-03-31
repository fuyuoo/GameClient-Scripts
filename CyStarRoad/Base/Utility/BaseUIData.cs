using System;
using System.Collections.Generic;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

namespace Game.Core
{
    public class BaseUIData
    {
        private UICanvasFlag canvasFlag = UICanvasFlag.Empty;
        public int UIBGMAudioId = -1; //此处只可以是音效类型 不可以是BGM 类型
        public int AudioEffect = 0;
		private bool ForceVisible = false;
		private List<string> AsyncFinishToCloseUI = new List<string>(2);
		private string AsyncFinishToHideUI = string.Empty;

		public BaseUIData()
        { }

		public UICanvasFlag GetUICanvasFlag()
		{
			return canvasFlag;
		}

		public void SetUICanvasFlag(UICanvasFlag flag)
		{
			canvasFlag = flag;
		}

		public bool GetForceVisible()
		{
			return this.ForceVisible;
		}

		public void SetForceVisible(bool ForceVisible)
        {
			this.ForceVisible = ForceVisible;
			GameLog.Log("当此ui被人盖住的时候，强制设置界面的状态 " + this.ForceVisible);
		}

		public void AddAsyncFinishedCloseUI(string uiid)
		{
			if (string.IsNullOrEmpty(uiid))
				return;
			if (this.AsyncFinishToCloseUI.Contains(uiid))
				return;
			this.AsyncFinishToCloseUI.Add(uiid);
		}

		public List<string> GetAsyncFinishedCloseUI()
		{
			return this.AsyncFinishToCloseUI;
		}


		public void SetAsyncFinishedHideUI(string uiid)
		{
			this.AsyncFinishToHideUI = uiid;
		}

		public string GetAsyncFinishedHideUI()
		{
			return this.AsyncFinishToHideUI;
		}

		public void SetBGM(Int32 audioId)
		{
			UIBGMAudioId = audioId;
		}

		public int GetBGM()
		{
			return UIBGMAudioId;
		}
		

		public void ClearAudioData()
		{
			UIBGMAudioId = -1;
		}

		public void ClearAsyncFinishedCloseUI()
		{
			AsyncFinishToCloseUI.Clear();
		}

		public virtual void Clear()
		{
			canvasFlag = UICanvasFlag.Empty;
			AsyncFinishToCloseUI.Clear();
			UIBGMAudioId = -1;
			ForceVisible = false;
			AsyncFinishToHideUI = string.Empty;
		}
	}
}
