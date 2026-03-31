using System.Collections.Generic;
using UnityEngine;
using GameFramework.Logic;
using Game.Core;
using GameFramework.Base;
using GameFramework.Core;

/// <summary>
/// 合成棋盘主界面逻辑
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
    public partial class UI_MergeMain_Logic : BaseUILogic
    {
        #region ===== 字段，属性 定义 ==================================

        /// <summary>
        /// 格子对象缓存列表
        /// </summary>
        private List<GameObject> _cellObjList = new List<GameObject>();

        /// <summary>
        /// 格子逻辑组件缓存
        /// </summary>

        #endregion

        #region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。

        public void Awake(BaseUI ui)
        {
            base.InitUILogic(ui);
            ui.PlayUIInAnim();
            Event_Register();
        }

        public void Start()
        {
            // 初始化棋盘数据并刷新
        }

        public void OnDestroy()
        {
            base.ClearUILogic();
        }

        #endregion

        #region ===== 公有方法 ================================================



        #endregion

        #region ===== 私有方法 ================================================

        private void Event_Register()
        {
            #region ===== 按钮点击事件监听注册 ==================================
            // TODO.....
            #endregion

            #region ===== 事件监听注册 ==========================================
            // 监听棋盘数据更新事件
            #endregion

            #region ===== 网络回包事件监听注册 ==================================
            // TODO.....
            #endregion
        }

        

       

        #endregion
    }
}
