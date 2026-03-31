using UnityEngine;
using Game.Core;
using GameFramework.Core;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
    // 踢人与断线用的通用提示框，与普通messagebox的区别是不能被其他信息替换且需要在最顶层显示
	public class UI_Disconnect_Logic : GameFramework.Logic.BaseUILogic
	{
		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
		// ============= UIComList 控件==========
		/// <summary>
		/// textTypeOneBtn
		/// </summary>
		public TextType_One_Btn_Logic TextType_OneBtn_0_com;
		/// <summary>
		/// TextType_One_Btn_Logic类型的集合
		/// </summary>
		public TextType_One_Btn_Logic[]  TextType_One_Btn_Logic_List= new TextType_One_Btn_Logic[1];
		// 控件初始化接口
		protected sealed override void InitUIComBind()
		{
			TextType_OneBtn_0_com = new TextType_One_Btn_Logic(uiBinder.UIComList[0].baseUICom);
			TextType_One_Btn_Logic_List[0] = TextType_OneBtn_0_com;
		}
		// 控件清理接口
		protected sealed override void ClearComBind()
		{
			TextType_OneBtn_0_com.ClearUILogic();
			TextType_OneBtn_0_com = null;
			TextType_One_Btn_Logic_List = null;
		}
		#endregion

		#region ===== 字段，属性 定义 ==================================
		// TODO.....
		#endregion

		#region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。
		public void Awake(BaseUI ui)
		{
            base.InitUILogic(ui);
            ui.PlayUIInAnim();
        }
		public void Start()
		{
            MessageBoxData param = GameUISystem.Inst.GetUIInitData<MessageBoxData>(UIID.UI_Disconnect);         
            if (param != null)
            {
                ShowBox(param);
            }          
        }
		public void OnDestroy()
		{
			base.ClearUILogic();//手动释放一下绑定。
			// TODO.....
		}
        #endregion

        #region ===== 公有方法 ================================================
        public static void ShowMessageBox(MessageBoxData messageBoxData)
        {
            GameLog.Log("_-断线日志 找BUG----ShowDisconnectMessageBox----");
            GameUISystem.Inst.CreateUIAsync(UIID.UI_Disconnect, messageBoxData);
        }
        public void ShowBox(MessageBoxData messageBoxData)
        {
            if (messageBoxData == null) return;
            if (messageBoxData.boxType == BoxType.BOX_TYPE_TEXT_ONE_BTN)
            {
                MessageBoxTextType boxText = messageBoxData as MessageBoxTextType;
                if (boxText != null)
                {
                    TextType_OneBtn_0_com.InitUIData(boxText);
                }
            }
        }
		#endregion

		#region ===== 私有方法 ================================================
		private void Event_Register()
		{
			#region ===== 按钮点击事件监听注册 ==================================
			// TODO.....
			#endregion
			#region ===== 事件监听注册 ==========================================
			// TODO.....
			#endregion
			#region ===== 网络回包事件监听注册 ==================================
			// TODO.....
			#endregion
		}
		#endregion

	}
}
