using UnityEngine;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
    public partial class UC_MainButton_Logic : BaseUILogic
    {
        #region ===== 字段，属性 定义 ==================================
        // TODO.....
        #endregion

        #region ===== Public 公共接口=======
        public UC_MainButton_Logic(BaseUICom ui)
        {
            base.InitUILogic(ui);
            ui.PlayUIInAnim();
            
            InitBtnClick();
            InitEvent();
            // TODO.....
        }
        #endregion

        #region ===== 公有方法 ================================================
        // TODO.....
        #endregion

        #region ===== 私有方法 ================================================
        private void InitBtnClick()
        {
            // TODO.....
        }

        private void InitEvent()
        {
            // TODO.....
        }
        #endregion
    }
}