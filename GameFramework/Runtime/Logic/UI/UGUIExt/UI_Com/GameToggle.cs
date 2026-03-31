using System;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using GameFramework.Core;

namespace GameFramework.Logic
{
    // 添加到AddCompentMenu中
    [AddComponentMenu("游戏UI/GameToggle")]
    public class GameToggle : Toggle
    {
        #region 编辑器代码 开始
#if UNITY_EDITOR
        protected sealed override void Reset()
        {
            base.Reset();
            transition = Selectable.Transition.SpriteSwap;
            Navigation temp = new Navigation();
            temp.mode = Navigation.Mode.None;
            navigation = temp;
            toggleTransition = Toggle.ToggleTransition.None;
        }
#endif
        #endregion 编辑器代码 结束

        private bool isSelected = false;
        private bool isOnClicked = false;
        private int animatinRestFrame = 5;
        //private bool isFirstClicked = true;
        //private Vector3 oldRectTransformScale = Vector3.one;
        private RectTransform rectTransform;
        /// <summary>
        /// 重复触发同一个Toggle的选中状态，不会触发这个回调事件，默认的onValueChanged会重复触发
        /// <para>如果选中的状态为true，再次点击还是true，默认的onValueChanged会重复触发事件，现在这个onValueChangedDiff只有在不同的状态切换时才会被触发一次</para>
        /// </summary>
        public Action<bool> onValueChangedDiff;

        [SerializeField]
        public int soundID = 1010002;
        protected override void Awake()
        {
            base.Awake();
            rectTransform = transform as RectTransform;
            if (onValueChanged.GetPersistentEventCount() > 0)
            {
                GameLog.LogError("Error: 请使用onValueChangedDiff注册事件，不要使用onValueChanged");
                onValueChanged.RemoveAllListeners();
            }
            onValueChanged.AddListener((ischeck) =>
            {
                SelectListenerAction(ischeck);
            });
        }

        public void SelectListenerAction(bool ischeck)
        {
            if (isSelected != ischeck)
            {
                if (ischeck)
                {
                    // 播放音效
                    if (isOnClicked)
                    {
                        PlaySound();
                    }
                    isOnClicked = false;
                    this.graphic.gameObject.SetActive(true);
                    this.targetGraphic.gameObject.SetActive(false);
                }
                else
                {
                    this.graphic.gameObject.SetActive(false);
                    this.targetGraphic.gameObject.SetActive(true);
                }
                if (onValueChangedDiff != null)
                {
                    onValueChangedDiff.Invoke(ischeck);
                }
            }
            isSelected = ischeck;
        }

        public void SelectListenerAction2(bool ischeck)
        {
            if (isSelected != ischeck)
            {
                if (ischeck)
                {
                    // 播放音效
                    if (isOnClicked)
                    {
                        PlaySound();
                    }
                    isOnClicked = false;
                    this.graphic.gameObject.SetActive(true);
                    this.targetGraphic.gameObject.SetActive(false);
                }
                else
                {
                    this.graphic.gameObject.SetActive(false);
                    this.targetGraphic.gameObject.SetActive(true);
                }
            }
            isSelected = ischeck;
        }

        private IEnumerator PlayUIToggleAnimaion()
        {
            for (int i = 0; i < animatinRestFrame; i++)
            {
                rectTransform.localScale = new Vector3(rectTransform.localScale.x + 0.025f, rectTransform.localScale.y + 0.025f, 1.0f);
                yield return null;
            }
            
            for (int i = 0; i < animatinRestFrame; i++)
            {
                yield return null;
                rectTransform.localScale = new Vector3(rectTransform.localScale.x - 0.025f, rectTransform.localScale.y - 0.025f, 1.0f);
            }
        }
        protected sealed override void Start()
        {
            //base.Start();
            isSelected = isOn;
            isOnClicked = false;
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (!GlobalFieldDefine.CanClick) {
                 GameLog.Info("全局不能点击   ！！！！！！");
                 return;
            }
            //引导阶段屏蔽其他事件
            if (GlobalFieldDefine.NewGuiding)
            {
                bool isIgnore = HotfixUtils.Inst.IgnoreOtherObjClick(this.gameObject.GetInstanceID());
                if (isIgnore) return;
            }

            isOnClicked = true;

            base.OnPointerClick(eventData);

            if (GlobalFieldDefine.NewGuiding)
            {
                HotfixUtils.Inst.SendGuideBtnEvent(this.gameObject.GetInstanceID());
            }
            HotfixUtils.Inst.SendWeakGuideBtnEvent(this.gameObject.GetInstanceID());
        }


        // 播放音效操作
        private void PlaySound()
        {
            GameLog.Info("PlaySound");
            GameAudio.playAudio(soundID);
            // TODO....抛事件进行播放声音！
        }

        //改变Toggle的图片
        public void ResetImgToggle(string Normal_img, string Selected_img)
        {
            //正常图片
            HotfixUtils.Inst.LoadImgFromDynamicImg(Normal_img, (GameImage)this.targetGraphic);
            //选中图片
            HotfixUtils.Inst.LoadImgFromDynamicImg(Selected_img, (GameImage)this.graphic);
        }

        public void SetToggleVisible(bool bShow)
        {
            StartCoroutine(DelaySetToggle());
        }

        /// <summary>
        ///   延后一帧设置toggle
        /// </summary>
        IEnumerator DelaySetToggle()
        {
            yield return GlobalFieldDefine.GlobalWaitForEndOfFrame;

            isOn = true;
        }
    }
}
