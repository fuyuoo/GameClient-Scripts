// Copyright (c) 2015 - 2016 Doozy Entertainment / Marlink Trading SRL. All Rights Reserved.
// This code can only be used under the standard Unity Asset Store End User License Agreement
// A Copy of the EULA APPENDIX 1 is available at http://unity3d.com/company/legal/as_terms

using UnityEngine;
using DG.Tweening;
using System;
using System.Collections.Generic;

#if dUI_MasterAudio
using DarkTonic.MasterAudio;
#endif

namespace GameFramework.Logic
{
    public class GameUIAnimator : MonoBehaviour
    {
        public static bool isTimeScaleIndependent = false;           //Should the UI ignore game timescale?
        public static bool isSoundOn = true;                        //Sound state

        #region Enums - MoveDetails, SoundOutput, ButtonAnimationType, ResetType

        // 用来统一处理TweenerList的操作
        public enum TweenerListToDoType
        {
            pauseForPlay,
            pause,
            restart,
            play,
            kill
        }

        public enum MoveDetails
        {
            LocalPosition,
            TopScreenEdge,
            RightScreenEdge,
            BottomScreenEdge,
            LeftScreenEdge,
            TopLeft,
            TopCenter,
            TopRight,
            MiddleLeft,
            MiddleCenter,
            MiddleRight,
            BottomLeft,
            BottomCenter,
            BottomRight
        }

        public enum SoundOutput
        {
            AudioSource,
            MasterAudioPlaySoundAndForget,
            MasterAudioFireCustomEvent
        }


        public enum AnimationTarget
        {
            None,
            UIElement,
            UIButton
        }

        public enum EaseType
        {
            Ease = 0,
            AnimationCurve = 1,
        }

        public enum ResetTypeEnum
        {
            NULL = 0,
            Position = 1,
            Rotation = 2,
            Scale = 4,
            Fade = 8,
            All = 16
        }
        #endregion

        #region Internal Classes - initialData, SoundDetails
        [System.Serializable]
        public struct InitialData
        {
            public Vector3 startAnchoredPosition;
            public Vector3 startRotation;
            public Vector3 startScale;
            public float startFadeAlpha;
            public bool soundOn;
            // 构造函数
            public InitialData(int temp = 0)
            {
                startAnchoredPosition = Vector3.zero;
                startRotation = Vector3.zero;
                startScale = Vector3.one;
                startFadeAlpha = 1f;
                soundOn = true;
            }
            public override string ToString()
            {
                string temp = "startAnchoredPosition = " + startAnchoredPosition;
                temp += "\nstartRotation = " + startRotation;
                temp += "\nstartScale = " + startScale;
                temp += "\nstartFadeAlpha = " + startFadeAlpha;
                temp += "\nsoundOn = " + soundOn;
                return temp;
            }
        }

        #endregion

        #region IN ANIMATION CLASSES

        [System.Serializable]
        public class MoveIn
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            //[Tooltip("Where does the animation begin from?")]
            public MoveDetails moveFrom = MoveDetails.BottomCenter;
            //[Tooltip("Use this if you need to adjust the target position. You add or subtract (if the number is negative) values to the position of the target location")]
            public Vector3 positionAdjustment = Vector3.zero;
            //[Tooltip("This is used when the Move From LocalPosition is selected")]
            public Vector3 positionFrom = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.OutBack;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 是否拥有Tween动画，True表示有Tween动画，False表示没有！
            /// <para>注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代</para>
            /// </summary>
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
            /// <summary>
            /// 伴随图片填充特效
            /// </summary>
            public GameImage imageFullEffect;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float imageFulltime = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float imageFulldelay = 0;
        }

        [System.Serializable]
        public class RotationIn
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            public Vector3 rotateFrom = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.OutBack;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 是否拥有Tween动画，True表示有Tween动画，False表示没有！
            /// <para>注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代</para>
            /// </summary>
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
        }

        [System.Serializable]
        public class ScaleIn
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            //[Tooltip("From what scale factor does the animation begin? (default: 0)")]
            public Vector3 scaleBegin = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.OutBack;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 是否拥有Tween动画，True表示有Tween动画，False表示没有！
            /// <para>注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代</para>
            /// </summary>
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
        }

        [System.Serializable]
        public class FadeIn
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.Linear;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 是否拥有Tween动画，True表示有Tween动画，False表示没有！
            /// <para>注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代</para>
            /// </summary>
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
        }
        #endregion

        #region LOOP ANIMATION CLASSES

        [System.Serializable]
        public class MoveLoop
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            [Tooltip("开启autoStart的话会在UI动画一开始就去播放动画，关闭的话会等到In动画完毕后才会播放Loop循环动画！")]
            public bool autoStart = false;
            //[Tooltip("This movement is calculated startAnchoredPosition-movement for min and startAnchoredPosition+movment for max")]
            public Vector3 movement = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.InOutSine;
            //[Tooltip("Number of loops (-1 = infinite loops)")]
            public int loops = -1;
            //[Tooltip("Types of loop")]
            public LoopType loopType = LoopType.Yoyo;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
        }

        [System.Serializable]
        public class RotationLoop
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            [Tooltip("开启autoStart的话会在UI动画一开始就去播放动画，关闭的话会等到In动画完毕后才会播放Loop循环动画！")]
            public bool autoStart = false;
            //[Tooltip("This rotation is calculated startRotation-rotation for min and startRotation+rotation for max")]
            public Vector3 rotation = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.InOutSine;
            //[Tooltip("Number of loops (-1 = infinite loops)")]
            public int loops = -1;
            //[Tooltip("Types of loop")]
            public LoopType loopType = LoopType.Yoyo;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
        }

        [System.Serializable]
        public class ScaleLoop
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            [Tooltip("开启autoStart的话会在UI动画一开始就去播放动画，关闭的话会等到In动画完毕后才会播放Loop循环动画！")]
            public bool autoStart = false;
            //[Tooltip("The minimum values for the scale factor of the scale loop animation (default: 1)")]
            public Vector3 min = new Vector3(1, 1, 1);
            //[Tooltip("The maximum values for the scale factor of the scale loop animation (default: 1.05)")]
            public Vector3 max = new Vector3(1.05f, 1.05f, 1.05f);
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.Linear;
            //[Tooltip("Number of loops (-1 = infinite loops)")]
            public int loops = -1;
            //[Tooltip("Types of loop")]
            public LoopType loopType = LoopType.Yoyo;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
        }

        [System.Serializable]
        public class FadeLoop
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            [Tooltip("开启autoStart的话会在UI动画一开始就去播放动画，关闭的话会等到In动画完毕后才会播放Loop循环动画！")]
            public bool autoStart = false;
            //[Tooltip("The minimum alpha value for the fade animation loop")]
            public float min = 0;
            //[Tooltip("The maximum alpha value for the fade animation loop")]
            public float max = 1;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.Linear;
            //[Tooltip("Number of loops (-1 = infinite loops)")]
            public int loops = -1;
            //[Tooltip("Types of loop")]
            public LoopType loopType = LoopType.Yoyo;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
        }
        #endregion

        #region OUT ANIMATION CLASSES
        [System.Serializable]
        public class MoveOut
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            //[Tooltip("Where does the animation end?")]
            public MoveDetails moveTo = MoveDetails.BottomCenter;
            //[Tooltip("Use this if you need to adjust the target position. You add or substract (if the number is negative) values to the position of the target location")]
            public Vector3 positionAdjustment = Vector3.zero;
            //[Tooltip("This is used when the Move From LocalPosition is selected")]
            public Vector3 positionTo = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.InBack;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 是否拥有Tween动画，True表示有Tween动画，False表示没有！
            /// <para>注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代</para>
            /// </summary>
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
        }

        [System.Serializable]
        public class RotationOut
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            public Vector3 rotateTo = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.InBack;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 是否拥有Tween动画，True表示有Tween动画，False表示没有！
            /// <para>注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代</para>
            /// </summary>
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
        }

        [System.Serializable]
        public class ScaleOut
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            //[Tooltip("This is the scale factor at which the animation ends at")]
            public Vector3 scaleEnd = Vector3.zero;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.InBack;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            // 是否拥有Tween动画，True表示有Tween动画，False表示没有！ 
            // 注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
        }

        [System.Serializable]
        public class FadeOut
        {
            //[Tooltip("Is the animation enabled?")]
            public bool enabled = false;
            //[Tooltip("Easing is the rate of change of animation over time")]
            public Ease easeType = Ease.Linear;
            //[Tooltip("Time is amount (seconds) that the animation will take to complete")]
            public float time = 0.5f;
            //[Tooltip("Delay is amount (seconds) that the animation will wait before beginning")]
            public float delay = 0;
            // start 回调函数
            public Action OnStartAction;
            // complet 回调函数
            public Action OnCompletAction;
            // 动画缓动类型，是默认缓动还是自定义曲线
            public EaseType curEase;
            // 动画曲线
            public AnimationCurve curve;
            /// <summary>
            /// 是否拥有Tween动画，True表示有Tween动画，False表示没有！
            /// <para>注意:这里是拥有的关系，并不是Tween的播放状态(播放中/结束/暂停)，因为动画可能会有延迟播放或者暂停状态，所以不可通过isPlaying替代</para>
            /// </summary>
            public bool hasTweening = false;
            /// <summary>
            /// 开始特效
            /// </summary>
            public GameObject startEffect;
            /// <summary>
            /// 结束特效
            /// </summary>
            public GameObject endEffect;
        }

        #endregion

        #region Reset Rect Transfrom
        /// <summary>
        /// Resets the rect transform to it's initial states.
        /// </summary>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="initialData">Rect transform data.</param>
        public static void ResetRectTransform(RectTransform rectTransform, InitialData initialData, CanvasGroup UICanvasGroup, ResetTypeEnum resetType = ResetTypeEnum.NULL)
        {
            if ((resetType & ResetTypeEnum.All) == ResetTypeEnum.All)
            {
                rectTransform.anchoredPosition = initialData.startAnchoredPosition;
                //rectTransform.rotation = Quaternion.Euler(initialData.startRotation);//这里是世界坐标的旋转，这与startRotation保存的local信息是不对应的
                rectTransform.localRotation = Quaternion.Euler(initialData.startRotation);//这是local信息
                rectTransform.localScale = initialData.startScale;
                ApplyCanvasGroupSettings(UICanvasGroup);
            }
            else
            {
                if ((resetType & ResetTypeEnum.Position) == ResetTypeEnum.Position)
                {
                    rectTransform.anchoredPosition = initialData.startAnchoredPosition;
                }
                if ((resetType & ResetTypeEnum.Rotation) == ResetTypeEnum.Rotation)
                {
                    //rectTransform.rotation = Quaternion.Euler(initialData.startRotation);//这里是世界坐标的旋转，这与startRotation保存的local信息是不对应的
                    rectTransform.localRotation = Quaternion.Euler(initialData.startRotation);//这是local信息
                }
                if ((resetType & ResetTypeEnum.Scale) == ResetTypeEnum.Scale)
                {
                    rectTransform.localScale = initialData.startScale;
                }
                if ((resetType & ResetTypeEnum.Fade) == ResetTypeEnum.Fade)
                {
                    ApplyCanvasGroupSettings(UICanvasGroup);
                }
            }
        }
        
        private static void ApplyCanvasGroupSettings(CanvasGroup group)
        {
            if (group != null)
            {
                group.interactable = true;
                group.blocksRaycasts = true;
                group.alpha = 1f;
            }
        }
        
        #endregion

        #region Tweener 队列操作 帮助接口
        // 针对Tweener队列执行的具体操作！
        public static void TweenerListToDo(List<Tweener> tweenerList, TweenerListToDoType type, List<Tweener> m_pauseForPlay = null)
        {
            if (tweenerList == null) return;
            int len = tweenerList.Count;
            for (int i = 0; i < len; ++i)
            {
                switch (type)
                {
                    case TweenerListToDoType.kill:
                        tweenerList[i].Kill();
                        break;
                    case TweenerListToDoType.pause:
                        tweenerList[i].Pause();
                        break;
                    case TweenerListToDoType.play:
                        tweenerList[i].Play();
                        break;
                    case TweenerListToDoType.restart:
                        tweenerList[i].Restart();
                        break;
                    case TweenerListToDoType.pauseForPlay:
                        // 只保存当前正在播放的Tweener
                        if (tweenerList[i].IsPlaying())
                        {
                            m_pauseForPlay.Add(tweenerList[i]);
                            tweenerList[i].Pause();
                        }
                        break;
                }
            }
        }

        public static void TweenerListToPosition(List<Tweener> tweenerList, Single position)
        {
            if (tweenerList == null) return;
            int len = tweenerList.Count;
            for (int i = 0; i < len; ++i)
            {
                 tweenerList[i].Goto(position);
            }
        }
        #endregion

    }
}
