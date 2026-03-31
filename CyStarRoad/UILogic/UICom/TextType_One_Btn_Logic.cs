
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
    public class TextType_One_Btn_Logic : GameFramework.Logic.BaseUILogic
	{
		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameButton 控件==========
		/// <summary>
		/// 确认按钮
		/// </summary>
		public GameButton Btn_Sure_0_btn;
		/// <summary>
		/// closeBtn
		/// </summary>
		public GameButton closebg_1_btn;
		// ============= GameText 控件==========
		/// <summary>
		/// 标题
		/// </summary>
		public GameText Title_0_txt;
		/// <summary>
		/// 内容
		/// </summary>
		public GameText Content_1_txt;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			Btn_Sure_0_btn = uiBinder.GameButtonList[0].btn;
			closebg_1_btn = uiBinder.GameButtonList[1].btn;
			Title_0_txt = uiBinder.GameTextList[0].text;
			Content_1_txt = uiBinder.GameTextList[1].text;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			Btn_Sure_0_btn = null;
			closebg_1_btn = null;
			Title_0_txt = null;
			Content_1_txt = null;
		}
		#endregion

		#region ===== 属性，字段 定义=======
		// TODO.....
		#endregion

		#region ===== Public 公共接口=======
		// 构造函数
		public TextType_One_Btn_Logic(BaseUICom uicom)
		{
			base.InitUILogic(uicom);
            uicom.PlayUIInAnim();
        }

        public void InitUIData(MessageBoxTextType boxText)
        {
            if (boxText == null) return;
            Title_0_txt.text = boxText.title;
            Content_1_txt.text = boxText.text;
            if (boxText.m_OnOkClicked != null)
            {
                Btn_Sure_0_btn.onClick = boxText.m_OnOkClicked;
            }
            else
            {
                Btn_Sure_0_btn.onClick = CloseUI;
            }

            if (boxText.m_OnCancelClicked != null)
            {
	            closebg_1_btn.onClick = boxText.m_OnCancelClicked;
            }
            else
            {
	            closebg_1_btn.onClick = CloseUI;
            }
            this.gameObject.SetActive(true);
        }
        #endregion

        #region ===== Private 私有接口=======
        private void CloseUI()
        {
            GameUISystem.Inst.RemoveUIImmediate(UIID.UI_MessageBox);
        }
        #endregion

    }
}
