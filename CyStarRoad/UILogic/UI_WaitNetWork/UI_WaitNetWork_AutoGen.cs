using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本内容请勿手动修改和添加东西。
/// </summary>
namespace HotFix_Project
{
    public sealed partial class UI_WaitNetWork_Logic
    {
        #region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameImage 控件==========
		/// <summary>
		/// bg
		/// </summary>
		public GameImage BackImg_0_img;
		// ============= GameObject 控件==========
		/// <summary>
		/// 重连背景
		/// </summary>
		public GameObject load_0_go;
		/// <summary>
		/// 重连文字
		/// </summary>
		public GameObject text_1_go;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			BackImg_0_img = uiBinder.GameImageList[0].image;
			load_0_go = uiBinder.GameObjectList[0].obj;
			text_1_go = uiBinder.GameObjectList[1].obj;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			BackImg_0_img = null;
			load_0_go = null;
			text_1_go = null;
		}
        #endregion
    }
}
