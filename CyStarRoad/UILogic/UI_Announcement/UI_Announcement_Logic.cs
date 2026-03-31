using UnityEngine;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine.UI;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
	public sealed class UI_Announcement_Logic : GameFramework.Logic.BaseUILogic
	{
		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======

		// ============= GameButton 控件==========
		/// <summary>
		/// 关闭按钮
		/// </summary>
		public GameButton closeBtn_0_btn;

		// ============= GameText 控件==========
		/// <summary>
		/// 标题
		/// </summary>
		public GameText Text_0_txt;

		/// <summary>
		/// 内容描述
		/// </summary>
		public GameText Content_1_txt;
		
		public GridLayoutGroup GameToggleGroup_0_glg;
		
		public GameScrollRect ScrollView_0_gsr;

		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			closeBtn_0_btn = uiBinder.GameButtonList[0].btn;
			Text_0_txt = uiBinder.GameTextList[0].text;
			Content_1_txt = uiBinder.GameTextList[1].text;
			GameToggleGroup_0_glg = uiBinder.GridLayoutGroupList[0].gridLayoutGroup;
			ScrollView_0_gsr = uiBinder.GameScrollRectList[0].gsr;
		}

		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			closeBtn_0_btn = null;
			Text_0_txt = null;
			Content_1_txt = null;
			GameToggleGroup_0_glg = null;
			ScrollView_0_gsr = null;
		}

		#endregion

		#region ===== 字段，属性 定义 ==================================

		// TODO.....

		#endregion

		#region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。

		public void Awake(BaseUI ui)
		{
			base.InitUILogic(ui);

			var rtFrame = transform.Find("Frame_M").GetComponent<RectTransform>();
			var sizeDelta = rtFrame.sizeDelta;
            sizeDelta.y = GameResolutionSystem.Inst.IsPortrait ? sizeDelta.y : 960;
            rtFrame.sizeDelta = sizeDelta;

            ui.PlayUIInAnim();
			Event_Register(); //事件注册（按钮事件，网络回包，事件监听等）
			// TODO.....
		}

		public void Start()
		{
			Init();
		}

		public void OnDestroy()
		{
			base.ClearUILogic(); //手动释放一下绑定。
			// TODO.....
		}

		#endregion

		#region ===== 公有方法 ================================================

		public  void Init()
		{
			if (ResUpdateHelper.announceInfoList.Count <= 0)
			{
				return;
			}
			
			GameToggleGroup_0_glg.gameObject.SetActive(true);
			for (int i = 0; i < ResUpdateHelper.announceInfoList.Count; i++)
			{
				string name = ResUpdateHelper.announceInfoList[i].Title;
				var announceToggleItem = ScrollView_0_gsr.CreateChildItem<BaseUICom>(GameToggleGroup_0_glg.transform);
				var item = new AnnouncementToggle_Logic(announceToggleItem);
				item.gameObject.SetActive(true);
				item.SetData(i, name, i1 =>
				{
					ChangeAnnounceContent(i1);
				});
				if (i == 0)
				{
					item.AnnouncementToggle_0_tgl.isOn = true;
				}
			}
		}
		
		public void ChangeAnnounceContent(int index)
		{
			if (index < 0 || index >= ResUpdateHelper.announceInfoList.Count)
			{
				GameLog.LogError("切换公告内容失败，index不合法:{0}", index);
				return;
			}
			
			AnnounceInfo uiData = ResUpdateHelper.announceInfoList[index];
			Text_0_txt.text = uiData.Title;
			Content_1_txt.text = uiData.Context1;
		}


		#endregion

		#region ===== 私有方法 ================================================

		private void Event_Register()
		{
			#region ===== 按钮点击事件监听注册 ==================================

			closeBtn_0_btn.onClick = CloseBtnClick;

			#endregion

			#region ===== 事件监听注册 ==========================================

			// TODO.....

			#endregion

			#region ===== 网络回包事件监听注册 ==================================

			// TODO.....

			#endregion
		}

		private void CloseBtnClick()
		{
			GameUISystem.Inst.RemoveUIImmediate(UIID.UI_Announcement);
		}
		#endregion
	}
}
