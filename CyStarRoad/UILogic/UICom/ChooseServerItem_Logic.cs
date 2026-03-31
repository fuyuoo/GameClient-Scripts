using UnityEngine;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Core;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
    public partial class ChooseServerItem_Logic : GameFramework.Logic.BaseUILogic
    {
        #region ===== 字段，属性 定义 ==================================
        // TODO.....
        #endregion

        #region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。

        public void Start()
        {
            // TODO.....
        }
        public void OnDestroy()
        {
            base.ClearUILogic();//手动释放一下绑定。
            // TODO.....
        }
        #endregion

        #region ===== 公有方法 ================================================
        public void InitData(string text,bool isCur)
        {
            Level_2_txt.gameObject.SetActive(false);
            Name_0_txt.text = text;
            if (isCur)
            {
                GameUISystem.Inst.LoadImgFromDynamicImg("UIResource/UIPrefab/UI_ChooseServer/Img/Img_Login_DangQian.png", redPoint_1_img);
                redPointText_1_txt.SetLanguageStr(8000043);
            }
            else
            {
                GameUISystem.Inst.LoadImgFromDynamicImg("UIResource/UIPrefab/UI_ChooseServer/Img/Img_Common_RedPoint_di02.png", redPoint_1_img);
                redPointText_1_txt.SetLanguageStr(8000044);
            }
            
        }

        public ChooseServerItem_Logic(BaseUICom uicom)
        {
            base.InitUILogic(uicom);
            uicom.PlayUIInAnim();
        }
        #endregion

        #region ===== 私有方法 ================================================

        #endregion
    }
}
