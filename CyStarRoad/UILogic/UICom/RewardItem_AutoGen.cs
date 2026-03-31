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
    public sealed partial class RewardItem_Logic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameButton 控件==========
		/// <summary>
		/// 领取
		/// </summary>
		public GameButton btn_0_btn;
		// ============= GameImage 控件==========
		/// <summary>
		/// 品质
		/// </summary>
		public GameImage quality_0_img;
		/// <summary>
		/// icon
		/// </summary>
		public GameImage icon_1_img;
		// ============= GameText 控件==========
		/// <summary>
		/// 数量
		/// </summary>
		public GameText itemNum_0_txt;
		// ============= GameObject 控件==========
		/// <summary>
		/// lock
		/// </summary>
		public GameObject lock_0_go;
		/// <summary>
		/// 可以领取
		/// </summary>
		public GameObject canreceive_1_go;
		/// <summary>
		/// 已领取
		/// </summary>
		public GameObject received_2_go;
		/// <summary>
		/// red
		/// </summary>
		public GameObject red_3_go;
		/// <summary>
		/// 特效
		/// </summary>
		public GameObject UIeffect_Activity_FruitMachine_Cheng_4_go;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			btn_0_btn = uiBinder.GameButtonList[0].btn;
			quality_0_img = uiBinder.GameImageList[0].image;
			icon_1_img = uiBinder.GameImageList[1].image;
			itemNum_0_txt = uiBinder.GameTextList[0].text;
			lock_0_go = uiBinder.GameObjectList[0].obj;
			canreceive_1_go = uiBinder.GameObjectList[1].obj;
			received_2_go = uiBinder.GameObjectList[2].obj;
			red_3_go = uiBinder.GameObjectList[3].obj;
			UIeffect_Activity_FruitMachine_Cheng_4_go = uiBinder.GameObjectList[4].obj;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			btn_0_btn = null;
			quality_0_img = null;
			icon_1_img = null;
			itemNum_0_txt = null;
			lock_0_go = null;
			canreceive_1_go = null;
			received_2_go = null;
			red_3_go = null;
			UIeffect_Activity_FruitMachine_Cheng_4_go = null;
		}
        #endregion
    }
}
