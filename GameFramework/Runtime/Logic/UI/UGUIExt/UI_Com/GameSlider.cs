using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    // 添加到AddCompentMenu中
    [AddComponentMenu("游戏UI/GameSlider")]
    public class GameSlider : Slider, IBeginDragHandler, IEndDragHandler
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

        #region 添加滑动监听

        public Action BeginDrag { get; set; }
        public Action EndDrag { get; set; }

        public void OnBeginDrag(PointerEventData eventData)
        {
            BeginDrag?.Invoke();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            EndDrag?.Invoke();
        }

        #endregion
        
        #endregion
    }
}
