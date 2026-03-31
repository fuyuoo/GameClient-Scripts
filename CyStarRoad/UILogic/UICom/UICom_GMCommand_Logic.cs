using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using System.Collections.Generic;
using System;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
	public sealed class UICom_GMCommand_Logic : GameFramework.Logic.BaseUILogic
	{
		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameButton 控件==========
		/// <summary>
		/// btn
		/// </summary>
		public GameButton btn_command_0_btn;
		// ============= GameText 控件==========
		/// <summary>
		/// info
		/// </summary>
		public GameText txt_commandInfo_0_txt;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			btn_command_0_btn = uiBinder.GameButtonList[0].btn;
			txt_commandInfo_0_txt = uiBinder.GameTextList[0].text;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			btn_command_0_btn = null;
			txt_commandInfo_0_txt = null;
		}
		#endregion

		#region ===== 属性，字段 定义=======
		// TODO.....
		#endregion

		#region ===== Public 公共接口=======
		// 构造函数
		public UICom_GMCommand_Logic(BaseUICom uicom)
		{
			base.InitUILogic(uicom);
			uicom.PlayUIInAnim();
		}

		public void InitData(GMCommand item, Action<GMCommand> retAction)
		{

			txt_commandInfo_0_txt.text = item.key;
			string value = item.value;

			btn_command_0_btn.onClick = () => {

				retAction?.Invoke(item);
			};

		}
		#endregion

		#region ===== Private 私有接口=======
		// TODO.....
		#endregion

		public class GMCommand
		{
			public string key { get; set; }
			public string value { get; set; }
		}

	}
}
