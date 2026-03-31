using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    // 添加到AddCompentMenu中
    [AddComponentMenu("游戏UI/GameProsBar")]
    public class GameProsBar : Scrollbar
    {
        #region ======= 编辑器Editor下的脚本 =========
#if UNITY_EDITOR
        protected sealed override void Reset()
        {
            base.Reset();
            if (!Application.isPlaying)
                OnInitOver();
        }

        // 组件初始化完毕的回调，这里处理需要的操作，以及属性设置！
        private void OnInitOver()
        {
            transition = Transition.None;
            Navigation temp = new Navigation();
            temp.mode = Navigation.Mode.None;
            navigation = temp;
        }
#endif

        #endregion
    }
}
