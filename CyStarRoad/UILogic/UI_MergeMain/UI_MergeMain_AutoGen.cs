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
    public sealed partial class UI_MergeMain_Logic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GridLayoutGroup 控件==========
		/// <summary>
		/// 棋盘Grid
		/// </summary>
		public GridLayoutGroup Grid_0_glg;
		// ============= GameObject 控件==========
		/// <summary>
		/// 子物体
		/// </summary>
		public GameObject Item_0_go;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			Grid_0_glg = uiBinder.GridLayoutGroupList[0].gridLayoutGroup;
			Item_0_go = uiBinder.GameObjectList[0].obj;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			Grid_0_glg = null;
			Item_0_go = null;
		}
        #endregion
    }
}
