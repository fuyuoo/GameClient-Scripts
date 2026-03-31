using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using System.Collections.Generic;
using System;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
	public sealed class UICom_GMType_Logic : GameFramework.Logic.BaseUILogic
	{
		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameButton 控件==========
		/// <summary>
		/// btn
		/// </summary>
		public GameButton btn_type_0_btn;
		// ============= GameText 控件==========
		/// <summary>
		/// info
		/// </summary>
		public GameText txt_typeInfo_0_txt;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
            if (uiBinder.GameButtonList.Length > 0)
                btn_type_0_btn = uiBinder.GameButtonList[0].btn;
                
            if (uiBinder.GameTextList.Length > 0)
                txt_typeInfo_0_txt = uiBinder.GameTextList[0].text;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			btn_type_0_btn = null;
			txt_typeInfo_0_txt = null;
		}
		#endregion

		#region ===== 属性，字段 定义=======
		// TODO.....
		#endregion

		#region ===== Public 公共接口=======
		// 构造函数
		public UICom_GMType_Logic(BaseUICom uicom)
		{
			base.InitUILogic(uicom);
			uicom.PlayUIInAnim();
		}

		public void InitData(string item, Action<string> retAction)
		{
			txt_typeInfo_0_txt.text = item;

			btn_type_0_btn.onClick = () => {
				retAction?.Invoke(item);
			};

		}
		#endregion

		#region ===== Private 私有接口=======
		// TODO.....
		#endregion

	}
}
