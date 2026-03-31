using GameFramework.Core;
using System;
using System.Collections.Generic;
using GameFramework.Logic;
using UnityEngine;

namespace GameFramework.Logic
{
    public abstract class BaseUILogic : IEnhancedScrollerDelegate
    {
        public GameObject gameObject { get; set; }
        public Transform transform = null;
        public UIBinder uiBinder;
        private bool isInit = false;


		protected abstract void InitUIComBind();
		protected abstract void ClearComBind();

        public void InitUILogic(UIBinder uiInst)
        {
            if (isInit) return;
            gameObject = uiInst.gameObject;
            transform = uiInst.transform;
            uiBinder = uiInst;
            // 临时 处理一下 这里 需要加宏 来区分 LrunTIme 还是 其他
            uiInst.UILogicInst = this;
            InitUIComBind();
        }

        public void ClearUILogic()
        {
            gameObject = null;
            transform = null;
            uiBinder = null;
            ClearComBind();
            isInit = false;
        }

        public virtual void OnAsyncCompleted(string assetName, System.Object param)
        {
            GameLog.Info(string.Format("<color=green>我是异步加载出来的{0}加载完成后会回掉此函数，如果需要请重在子类写这个函数</color>", assetName));
        }
        
		/// <summary>
		/// 打开的时候调用
		/// </summary>
        public virtual void OnOpenUIInitData()
        {
	        GameLog.Info("OnOpenUIInitData");
        }
		/// <summary>
		/// 界面移除 的时候调用
		/// </summary>
        public virtual void OnRemoveUIReSetData()
        {
	        GameLog.Info("OnRemoveUIReSetData");
	        GameCoroutine.StopCoroutine(gameObject);
        }

        public virtual int GetNumberOfCells(EnhancedScroller scroller)
        {
            throw new NotImplementedException("需要子类继承");
        }

        public virtual float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            throw new NotImplementedException("需要子类继承");
        }

        public virtual EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex, out int lineCount)
        {
            throw new NotImplementedException("需要子类继承");
        }

        public virtual void RefreshCellView(EnhancedScroller enhancedScroller, SmallList<EnhancedScrollerCellView> activeCellViews, int cellIndex)
        {
            throw new NotImplementedException("需要子类继承");
        }

        public virtual void OpenUIByLayerCallBack()
        {
            
        }
        public virtual void HideUIByLayerCallBack()
        {
            
        }

        public void RegisterCanvasRefreshAction(Action<Int32> action)
		{
			if (action == null)
			{
				return;
			}
			var baseUI = uiBinder as BaseUI;
			if(baseUI == null)
			{
				GameLog.LogError(String.Format("Type [{0}] is Not BaseUI, does not have Canvas Refresh callback", this.GetType().FullName));
				return;
			}
			baseUI.RegisterCanvasRefreshAction(action);
		}
		public void UnregisterCanvasRefreshAction(Action<Int32> action)
		{
			if (action == null)
			{
				return;
			}
			var baseUI = uiBinder as BaseUI;
			if (baseUI == null)
			{
				GameLog.LogError(String.Format("Type [{0}] is Not BaseUI, does not have Canvas Refresh callback", this.GetType().FullName));
				return;
			}
			baseUI.UnregisterCanvasRefreshAction(action);
		}
		public Int32 GetCanvasSortingOrder()
		{
			var baseUI = uiBinder as BaseUI;
			if (baseUI == null)
			{
				GameLog.LogError(String.Format("Type [{0}] is Not BaseUI, maybe not have Canvas", this.GetType().FullName));
				return -1;
			}
			return baseUI.UICanvas.sortingOrder;
		}
	}
}
