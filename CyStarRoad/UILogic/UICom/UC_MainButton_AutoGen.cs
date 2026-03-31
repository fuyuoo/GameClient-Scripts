using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using GameFramework.Logic;
using HotFix_Project;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本内容请勿手动修改和添加东西。
/// </summary>
namespace HotFix_Project
{
    public sealed partial class UC_MainButton_Logic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameText 控件==========
		/// <summary>
		/// 文本
		/// </summary>
		public GameText BtnText_0_txt;
		// ============= GameObject 控件==========
		/// <summary>
		/// 锁
		/// </summary>
		public GameObject UnLockImage_0_go;
		/// <summary>
		/// 选中
		/// </summary>
		public GameObject Choose_1_go;
		// ============= UIComList 控件==========
		/// <summary>
		/// 红点
		/// </summary>
		public UI_RedDot_Logic redPoint_0_com;
		/// <summary>
		/// UI_RedDot_Logic类型的集合
		/// </summary>
		public UI_RedDot_Logic[]  UI_RedDot_Logic_List= new UI_RedDot_Logic[1];
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			BtnText_0_txt = uiBinder.GameTextList[0].text;
			UnLockImage_0_go = uiBinder.GameObjectList[0].obj;
			Choose_1_go = uiBinder.GameObjectList[1].obj;
			redPoint_0_com = new UI_RedDot_Logic(uiBinder.UIComList[0].baseUICom);
			UI_RedDot_Logic_List[0] = redPoint_0_com;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			BtnText_0_txt = null;
			UnLockImage_0_go = null;
			Choose_1_go = null;
			redPoint_0_com.ClearUILogic();
			redPoint_0_com = null;
			UI_RedDot_Logic_List = null;
		}
        #endregion
    }
}
