using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using System.Collections.Generic;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
	public class ServerListToggle_Logic : GameFramework.Logic.BaseUILogic
	{
		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= GameImage 控件==========
		/// <summary>
		/// 服务器状态
		/// </summary>
		public GameImage GameImage_0_img;
		// ============= GameToggle 控件==========
		/// <summary>
		/// Game Toggle 【单选/多选按钮控件】_0
		/// </summary>
		public GameToggle ServerListToggle_0_tgl;
		// ============= GameText 控件==========
		/// <summary>
		/// Game Text 【文本控件】_0
		/// </summary>
		public GameText GameText_0_txt;
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			GameImage_0_img = uiBinder.GameImageList[0].image;
			ServerListToggle_0_tgl = uiBinder.GameToggleList[0].toggle;
			GameText_0_txt = uiBinder.GameTextList[0].text;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			GameImage_0_img = null;
			ServerListToggle_0_tgl = null;
			GameText_0_txt = null;
		}
		#endregion

		#region ===== 属性，字段 定义=======
		// TODO.....
		#endregion

		#region ===== Public 公共接口=======
		// 构造函数
		public ServerListToggle_Logic(BaseUICom uicom)
		{
			base.InitUILogic(uicom);
            uicom.PlayUIInAnim();
        }

        public void SetServerItemData(string serverName)
        {
            GameText_0_txt.text = serverName;
        }

        public void SetServerStatus(ServerStatus status)
        {
	        switch (status)
	        {
		        case ServerStatus.Fluent:
			        GameImage_0_img.color = Color.green;
			        break;
		        case ServerStatus.Crowded:
			        GameImage_0_img.color = Color.yellow;
			        break;
		        case ServerStatus.Full:
			        GameImage_0_img.color = Color.red;
			        break;
		        case ServerStatus.Offline:
			        GameImage_0_img.color = Color.gray;
			        break;
		        case ServerStatus.Maintenance:
			        GameImage_0_img.color = Color.gray;
			        break;
	        }
        }
		#endregion

		#region ===== Private 私有接口=======
		// TODO.....
		#endregion

	}
}
