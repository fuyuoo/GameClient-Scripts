using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Core;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本内容请勿手动修改和添加东西。
/// </summary>
namespace HotFix_Project
{
    public sealed partial class ChooseServerItem_Logic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameButton 控件==========
		/// <summary>
		/// 选择按钮
		/// </summary>
		public GameButton clickBtn_0_btn;
		// ============= GameImage 控件==========
		/// <summary>
		/// 状态图片
		/// </summary>
		public GameImage State_0_img;
		/// <summary>
		/// 红点图片
		/// </summary>
		public GameImage redPoint_1_img;
		// ============= GameText 控件==========
		/// <summary>
		/// 服务器名字
		/// </summary>
		public GameText Name_0_txt;
		/// <summary>
		/// 红点名字
		/// </summary>
		public GameText redPointText_1_txt;
		/// <summary>
		/// 等级
		/// </summary>
		public GameText Level_2_txt;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			clickBtn_0_btn = uiBinder.GameButtonList[0].btn;
			State_0_img = uiBinder.GameImageList[0].image;
			redPoint_1_img = uiBinder.GameImageList[1].image;
			Name_0_txt = uiBinder.GameTextList[0].text;
			redPointText_1_txt = uiBinder.GameTextList[1].text;
			Level_2_txt = uiBinder.GameTextList[2].text;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			clickBtn_0_btn = null;
			State_0_img = null;
			redPoint_1_img = null;
			Name_0_txt = null;
			redPointText_1_txt = null;
			Level_2_txt = null;
		}
        #endregion
    }
}
