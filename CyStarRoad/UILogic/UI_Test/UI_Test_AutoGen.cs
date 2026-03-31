using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本内容请勿手动修改和添加东西。
/// </summary>
namespace HotFix_Project
{
    public sealed partial class UI_Test_Logic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameButton 控件==========
		/// <summary>
		/// 引导开关
		/// </summary>
		public GameButton GuideSwitch_0_btn;
		/// <summary>
		/// 打开RuntimeInspector
		/// </summary>
		public GameButton ShowInsp_1_btn;
		/// <summary>
		/// 关闭RuntimeInspector
		/// </summary>
		public GameButton CloseInsp_2_btn;
		/// <summary>
		/// 打开Edog
		/// </summary>
		public GameButton ShowEdog_3_btn;
		/// <summary>
		/// gmIn
		/// </summary>
		public GameButton gmInButton_4_btn;
		/// <summary>
		/// exit
		/// </summary>
		public GameButton btn_exit_5_btn;
		/// <summary>
		/// 执行
		/// </summary>
		public GameButton btn_runCommand_6_btn;
		// ============= GameInputField 控件==========
		/// <summary>
		/// 输入
		/// </summary>
		public GameInputField input_gm_0_inpt;
		// ============= GameSlider 控件==========
		/// <summary>
		/// RunrtimeInspector透明度条
		/// </summary>
		public GameSlider Slider_RuntimeInspector_0_sld;
		/// <summary>
		/// Log透明度
		/// </summary>
		public GameSlider Slider_LogTransparent_1_sld;
		// ============= GameText 控件==========
		/// <summary>
		/// temp text filed for count cell view size height
		/// </summary>
		public GameText TempText_0_txt;
		/// <summary>
		/// guide_txt
		/// </summary>
		public GameText guide_txt_1_txt;
		/// <summary>
		/// time
		/// </summary>
		public GameText txt_2_txt;
		// ============= GameObject 控件==========
		/// <summary>
		/// time
		/// </summary>
		public GameObject time_0_go;
		/// <summary>
		/// GM
		/// </summary>
		public GameObject GM_1_go;
		// ============= CustomList 控件==========
		/// <summary>
		/// 左侧栏
		/// </summary>
		public GameFramework.Logic.GameScrollRect_V2 ScrollView_Left_GameScrollRect_V20;
		/// <summary>
		/// 右侧栏
		/// </summary>
		public GameFramework.Logic.GameScrollRect_V2 ScrollView_Right_GameScrollRect_V21;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			GuideSwitch_0_btn = uiBinder.GameButtonList[0].btn;
			ShowInsp_1_btn = uiBinder.GameButtonList[1].btn;
			CloseInsp_2_btn = uiBinder.GameButtonList[2].btn;
			ShowEdog_3_btn = uiBinder.GameButtonList[3].btn;
			gmInButton_4_btn = uiBinder.GameButtonList[4].btn;
			btn_exit_5_btn = uiBinder.GameButtonList[5].btn;
			btn_runCommand_6_btn = uiBinder.GameButtonList[6].btn;
			input_gm_0_inpt = uiBinder.GameInputFieldList[0].inputFiled;
			Slider_RuntimeInspector_0_sld = uiBinder.GameSliderList[0].slider;
			Slider_LogTransparent_1_sld = uiBinder.GameSliderList[1].slider;
			TempText_0_txt = uiBinder.GameTextList[0].text;
			guide_txt_1_txt = uiBinder.GameTextList[1].text;
			txt_2_txt = uiBinder.GameTextList[2].text;
			time_0_go = uiBinder.GameObjectList[0].obj;
			GM_1_go = uiBinder.GameObjectList[1].obj;
			ScrollView_Left_GameScrollRect_V20 = uiBinder.CustomList[0].CustomCom as GameFramework.Logic.GameScrollRect_V2;
			ScrollView_Right_GameScrollRect_V21 = uiBinder.CustomList[1].CustomCom as GameFramework.Logic.GameScrollRect_V2;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			GuideSwitch_0_btn = null;
			ShowInsp_1_btn = null;
			CloseInsp_2_btn = null;
			ShowEdog_3_btn = null;
			gmInButton_4_btn = null;
			btn_exit_5_btn = null;
			btn_runCommand_6_btn = null;
			input_gm_0_inpt = null;
			Slider_RuntimeInspector_0_sld = null;
			Slider_LogTransparent_1_sld = null;
			TempText_0_txt = null;
			guide_txt_1_txt = null;
			txt_2_txt = null;
			time_0_go = null;
			GM_1_go = null;
			ScrollView_Left_GameScrollRect_V20 = null;
			ScrollView_Right_GameScrollRect_V21 = null;
		}
        #endregion
    }
}
