using UnityEngine;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEditor;
using System.IO;
using System.Text;
using GameFramework.Logic;
using LitJson;
using UnityEngine.Networking;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
	public class UI_Loading_Logic : GameFramework.Logic.BaseUILogic
	{
		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameImage 控件==========
		/// <summary>
		/// Loading Image
		/// </summary>
		public GameImage CardImg_0_img;
		/// <summary>
		/// 默认底图
		/// </summary>
		public GameImage GameImage_1_img;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			CardImg_0_img = uiBinder.GameImageList[0].image;
			GameImage_1_img = uiBinder.GameImageList[1].image;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			CardImg_0_img = null;
			GameImage_1_img = null;
		}
		#endregion

		#region ===== 字段，属性 定义 ==================================
		#endregion

		#region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。
		public void Awake(BaseUI ui)
		{
			base.InitUILogic(ui);
			ui.PlayUIInAnim();
		}
		public void Start()
		{
		}
		public void OnDestroy()
		{
			base.ClearUILogic();//手动释放一下绑定。
		}
		#endregion

		#region ===== 公有方法 ================================================

		public override void OnAsyncCompleted(string abName, System.Object param)
		{
            //为啥打开Loading要关UI_LoginGame？
            //固定用法？
            //作为通用的的话，应该有负责打开的逻辑去关闭
            //下面注掉

            #region 注掉
            //if (param != null)
            //{
            //	if (param is UI_LoadingData data)
            //	{
            //		if (data.fromType != 1)
            //		{
            //			//移除LoginGame
            //			GameUISystem.Inst.RemoveUIPlayOutAnim(UIID.UI_LoginGame);
            //		}
            //	}
            //	else
            //	{
            //		//移除LoginGame
            //		GameUISystem.Inst.RemoveUIPlayOutAnim(UIID.UI_LoginGame);
            //	}
            //}
            //else
            //{
            //	GameUISystem.Inst.RemoveUIPlayOutAnim(UIID.UI_LoginGame);
            //}
            #endregion
        }
        #endregion
        
        public static void ShowProcess(float progress, string text = "")
        {
	        var loadingLogic = GameUISystem.Inst.TryGetUI<UI_Loading_Logic>(UIID.UI_Loading);
	        if (loadingLogic != null)
	        {
		        // loadingLogic.SetProgress(progress, text);
	        }
        }

        public static void ShowProcess(float progress, int lanId)
        {
	        var text = GameLocalization.GetText(lanId);
	        ShowProcess(progress, text);
        }

        public static void AsyncCreateLoading(int lanId,Action<BaseUILogic> callBack = null)
        {
	        GameUISystem.Inst.CreateUIAsync(UIID.UI_Loading, (logic) =>
	        {
		        ShowProcess(0f, lanId);
		        callBack?.Invoke(logic);
	        });
        }

        public static void WaitFrameForRemoveLoading(int frame)
        {
	        var loadingLogic = GameUISystem.Inst.TryGetUI<UI_Loading_Logic>(UIID.UI_Loading);
	        if (loadingLogic != null)
	        {
		        loadingLogic.WaitFrameForRemove(frame);
	        }
        }

        public static void RemoveLoading()
        {
	        GameUISystem.Inst.RemoveUIImmediate(UIID.UI_Loading);
        }
        
        #region Loading处理

        private long m_RemoveLoadingTimer = -1;
        
        public void WaitFrameForRemove(int frame)
        {
	        var loadingLogic = GameUISystem.Inst.TryGetUI<UI_Loading_Logic>(UIID.UI_Loading);
	        if (loadingLogic != null)
	        {
		        m_RemoveLoadingTimer = GameTimer.AddFrameUpdateListenerGlobal(frame, 1, OnWaitDestroy);
	        }
        }

        public void StopWaitRemoveLoading()
        {
	        GameTimer.RemoveUpdateListener(m_RemoveLoadingTimer);
	        m_RemoveLoadingTimer = -1;
        }

        public bool IsWaitingRemoveLoading()
        {
	        return m_RemoveLoadingTimer > 0;
        }

        void OnWaitDestroy(FrameCallbackEvent obj)
        {
	        GameUISystem.Inst.RemoveUIImmediate(UIID.UI_Loading);
	        m_RemoveLoadingTimer = -1;
        }

        #endregion

        
        #region ===== 私有方法 ================================================
        #endregion
    }
}
