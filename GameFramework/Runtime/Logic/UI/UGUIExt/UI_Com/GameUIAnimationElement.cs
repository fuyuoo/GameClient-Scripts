using UnityEngine;
using System.Collections.Generic;
using System;
using DG.Tweening;
using GameFramework.Core;
using GameFramework.Logic;
using TweenerListToDoType = GameFramework.Logic.GameUIAnimator.TweenerListToDoType;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
#endif

namespace GameFramework.Logic
{
	[DisallowMultipleComponent]
	public class GameUIAnimationElement : MonoBehaviour
    {
        #region 动画系统，字段
        public bool isUIAnimation = false;
        public bool startHidden = false;
        public bool animateAtStart = false;
        public bool disableWhenHidden = false;
        public bool useInAnimations = false;
        public bool useLoopAnimations = false;
        public bool useOutAnimations = false;
        public bool useCustomStartAnchoredPosition = false;
        public Vector3 customStartAnchoredPosition = Vector3.zero;
        public GameUIAnimator.InitialData initialData = new GameUIAnimator.InitialData(0);

        //In Animations
        public int activeInAnimationsPresetIndex = 0;
        public int activeInAnimationsMusicId = 0;
        public GameUIAnimator.MoveIn moveIn = new GameUIAnimator.MoveIn();
        public GameUIAnimator.RotationIn rotationIn = new GameUIAnimator.RotationIn();
        public GameUIAnimator.ScaleIn scaleIn = new GameUIAnimator.ScaleIn();
        public GameUIAnimator.FadeIn fadeIn = new GameUIAnimator.FadeIn();

        //Loop Animations
        public int activeLoopAnimationsPresetIndex = 0;
        public GameUIAnimator.MoveLoop moveLoop = new GameUIAnimator.MoveLoop();
        public GameUIAnimator.RotationLoop rotationLoop = new GameUIAnimator.RotationLoop();
        public GameUIAnimator.ScaleLoop scaleLoop = new GameUIAnimator.ScaleLoop();
        public GameUIAnimator.FadeLoop fadeLoop = new GameUIAnimator.FadeLoop();

        //Out Animations
        public int activeOutAnimationsPresetIndex = 0;
        public int activeOutAnimationsMusicId = 0;
        public GameUIAnimator.MoveOut moveOut = new GameUIAnimator.MoveOut();
        public GameUIAnimator.RotationOut rotationOut = new GameUIAnimator.RotationOut();
        public GameUIAnimator.ScaleOut scaleOut = new GameUIAnimator.ScaleOut();
        public GameUIAnimator.FadeOut fadeOut = new GameUIAnimator.FadeOut();

        // 退出动画播放完毕后的回调通知
		private List<Action> OnOutAnimCompleteCallBackList;
		private List<Action> m_OnOutAnimCompleteCallBackList
		{
			get
			{
				if(OnOutAnimCompleteCallBackList == null)
				{
					OnOutAnimCompleteCallBackList = new List<Action>();
				}
				return OnOutAnimCompleteCallBackList;
			}
		}
		// 进入动画播放完毕后的回调通知
		private List<Action> OnInAnimCompleteCallBackList;
		private List<Action> m_OnInAnimCompleteCallBackList
		{
			get
			{
				if (OnInAnimCompleteCallBackList == null)
				{
					OnInAnimCompleteCallBackList = new List<Action>();
				}
				return OnInAnimCompleteCallBackList;
			}
		}



        #region 所有 In 动画回调事件定义 包括 MoveIn RotationIn ScaleIn FadeIn
        #region MoveIn 动画 回调事件
        public virtual void OnMoveInStart()
        {
            //GameLog.Info("OnMoveInStart : " + name);
        }

        public virtual void OnMoveInComplete()
        {
            //GameLog.Info("OnMoveInComplete: " + name);
            TryToInvokeInAnimCompleteCallBack();
        }
        #endregion RotationOut 动画 回调事件

        #region FadeIn 动画 回调事件
        public virtual void OnFadeInStart()
        {
            //GameLog.Info("OnFadeInStart: " + name);
        }

        public virtual void OnFadeInComplete()
        {
            //GameLog.Info("OnFadeInComplete: " + name);
            TryToInvokeInAnimCompleteCallBack();
        }
        #endregion  FadeIn 动画 回调事件

        #region ScaleIn 动画 回调事件
        public virtual void OnScaleInStart()
        {
            //GameLog.Info("OnScaleInStart: " + name);
        }

        public virtual void OnScaleInComplete()
        {
            //GameLog.Info("OnScaleInComplete: " + name);
            TryToInvokeInAnimCompleteCallBack();
        }
        #endregion  ScaleIn 动画 回调事件

        #region RotationIn 动画 回调事件
        public virtual void OnRotationInStart()
        {
            //GameLog.Info("OnRotationInStart: " + name);
        }

        public virtual void OnRotationInComplete()
        {
            //GameLog.Info("OnRotationInComplete: " + name);
            TryToInvokeInAnimCompleteCallBack();
        }
        #endregion  RotationIn 动画 回调事件
        #endregion 所有 Loop动画回调事件定义 包括 moveLoop rotationLoop scaleLoop fadeLoop

        #region 所有 Out动画回调事件定义 包括 FadeOut ScaleOut RotationOut MoveOut
        #region FadeOut 动画 回调事件
        public virtual void OnFadOutStart()
        {
            //GameLog.Info("OnFadOutStart: " + name);
        }

        public virtual void OnFadOUtComplete()
        {
            //GameLog.Info("OnFadOUtComplet: " + name);
            TryToInvokeOutAnimCompleteCallBack();
        }
        #endregion  FadeOut 动画 回调事件

        #region ScaleOut 动画 回调事件
        public virtual void OnScaleOutStart()
        {
            //GameLog.Info("OnScaleOutStart: " + name);
        }
        public virtual void OnScaleOutComplete()
        {
            //GameLog.Info("OnScaleOutComplete: " + name);
            TryToInvokeOutAnimCompleteCallBack();
        }
        #endregion ScaleOut 动画 回调事件

        #region RotationOut 动画 回调事件
        public virtual void OnRotationOutStart()
        {
            //GameLog.Info("OnRotationOutStart: " + name);
        }

        public virtual void OnRotationOutComplete()
        {
            //GameLog.Info("OnRotationOutComplete: " + name);
            TryToInvokeOutAnimCompleteCallBack();
        }
        #endregion  FadeOut 动画 回调事件

        #region MoveOut 动画 回调事件
        public virtual void OnMoveOutStart()
        {
            //GameLog.Info("OnMoveOutStart: " + name);
        }

        public virtual void OnMoveOutComplete()
        {
            //GameLog.Info("OnMoveOutComplete: " + name);
            TryToInvokeOutAnimCompleteCallBack();
        }
        #endregion RotationOut 动画 回调事件
        #endregion 所有 Out动画回调事件定义 包括 FadeOut ScaleOut RotationOut MoveOut

        // 尝试触发所有Start回调事件
        private void TryToInvokeInAnimCompleteCallBack()
        {
            if (!hasAnyInTween())
            {
                //GameLog.Info("Invoke all In callBack : " + name);
				var onInAnimCompleteCallBackList = m_OnInAnimCompleteCallBackList;
				for (int i = 0; i < onInAnimCompleteCallBackList.Count; ++i)
                {
					onInAnimCompleteCallBackList[i].Invoke();
                }
            }
        }

        // 尝试触发所有Complete回调事件
        public void TryToInvokeOutAnimCompleteCallBack()
        {
            if (!hasAnyOutTween())
            {
                //GameLog.Info("TryToInvokeOutAnimCompleteCallBack : " + name);
				var onOutAnimCompleteCallBackList = m_OnOutAnimCompleteCallBackList;
				for (int i = 0; i < onOutAnimCompleteCallBackList.Count; ++i)
                {
					onOutAnimCompleteCallBackList[i].Invoke();
                }
            }
        }

        // 立刻触发所有OutAnim的事件，在删除UI的时候需要使用到这个接口
        public void InvokeOutAnimCompleteCallBackImmediate()
        {
            //GameLog.Info("InvokeOutAnimCompleteCallBackImmediate: " + name);
			var onOutAnimCompleteCallBackList = m_OnOutAnimCompleteCallBackList;
			for (int i = 0; i < onOutAnimCompleteCallBackList.Count; ++i)
            {
				onOutAnimCompleteCallBackList[i].Invoke();
            }
        }

        //complete

        public bool hasAnyOutTween()
        {
            //string xx = "";
            //xx += "hasAnyOutTween : \n" ;
            //xx += "fadeOut.hasTweening =  "+ fadeOut.hasTweening +": \n";
            //xx += "scaleOut.hasTweening =  " + scaleOut.hasTweening + ": \n";
            //xx += "moveOut.hasTweening =  " + moveOut.hasTweening + ": \n";
            //xx += "rotationOut.hasTweening =  " + rotationOut.hasTweening + ": \n";
            //GameLog.Info(xx);
            if (fadeOut.hasTweening || scaleOut.hasTweening || moveOut.hasTweening || rotationOut.hasTweening)
                return true;
            return false;
        }

        public bool hasAnyInTween()
        {
            if (fadeIn.hasTweening || scaleIn.hasTweening || moveIn.hasTweening || rotationIn.hasTweening)
                return true;
            return false;
        }


        public GameUIAnimator.InitialData GetInitialData
        {
            get
            {
                return initialData;
            }
        }



        //private float disableTimeBuffer = 0.1f;
        //用来记录初始位置的变量
        private Vector3 startAnchoredPosition;
        private Vector3 startRotation;
        private Vector3 startScale;
        private Tweener tweener_DoMoveIn;
        private Tweener tweener_DoRotationIn;
        private Tweener tweener_DoScaleIn;
        private Tweener tweener_DoFadeIn;
        private Tweener tweener_DoMoveLoop;
        private Tweener tweener_DoMoveLoop_sub;
        private Tweener tweener_DoRotationLoop;
        private Tweener tweener_DoRotationLoop_sub;
        private Tweener tweener_DoScaleLoop;
        private Tweener tweener_DoFadeLoop;
        private Tweener tweener_DoMoveOut;
        private Tweener tweener_DoRotationOut;
        private Tweener tweener_DoScaleOut;
        private Tweener tweener_DoFadeOut;

		private List<Tweener> tweenerList_In;
		private List<Tweener> tweenerList_Loop;
		private List<Tweener> tweenerList_Out;
		private List<Tweener> pauseForPlay;
		private List<Tweener> m_tweenerList_In
		{
			get
			{
				if(tweenerList_In == null)
				{
					tweenerList_In = new List<Tweener>();
				}
				return tweenerList_In;
			}
		}
        private List<Tweener> m_tweenerList_Loop
		{
			get
			{
				if (tweenerList_Loop == null)
				{
					tweenerList_Loop = new List<Tweener>();
				}
				return tweenerList_Loop;
			}
		}
		private List<Tweener> m_tweenerList_Out
		{
			get
			{
				if (tweenerList_Out == null)
				{
					tweenerList_Out = new List<Tweener>();
				}
				return tweenerList_Out;
			}
		}
		private List<Tweener> m_pauseForPlay
		{
			get
			{
				if (pauseForPlay == null)
				{
					pauseForPlay = new List<Tweener>();
				}
				return pauseForPlay;
			}
		}
        private long imageFullTimerGUID = -1;
        private long imageFullDelayGUID = -1;

        #endregion 动画系统，字段

        #region 动画系统相关属性
        /// <summary>
        /// 获取是否有任何类型的 InAnimation （位移，旋转，缩放，渐变，任意一种）
        /// </summary>
        public bool AreInAnimationsEnabled
        {
            get
            {
                if (activeInAnimationsMusicId > 0) return true;
                else if (moveIn.enabled) return true;
                else if (rotationIn.enabled) return true;
                else if (scaleIn.enabled) return true;
                else if (fadeIn.enabled) return true;
                else return false;
            }
        }
        /// <summary>
        /// 获取是否有任何类型的 LoopAnimation （位移，旋转，缩放，渐变，任意一种）
        /// </summary>
        public bool AreLoopAnimationsEnabled
        {
            get
            {
                if (moveLoop.enabled) return true;
                else if (rotationLoop.enabled) return true;
                else if (scaleLoop.enabled) return true;
                else if (fadeLoop.enabled) return true;
                else return false;
            }
        }

        /// <summary>
        /// 获取是否有任何类型的 AreOutAnimationsEnabled （位移，旋转，缩放，渐变，任意一种）
        /// </summary>
        public bool AreOutAnimationsEnabled
        {
            get
            {
                if (activeOutAnimationsMusicId > 0) return true;
                else if (moveOut.enabled) return true;
                else if (rotationOut.enabled) return true;
                else if (scaleOut.enabled) return true;
                else if (fadeOut.enabled) return true;
                else return false;
            }
        }
        #endregion

        #region 常用属性 getter
        // UI RectTransform
        private RectTransform m_RectTransform;
        public RectTransform rectTransform
        {
            get
            {
                if (m_RectTransform == null)
                {
                    m_RectTransform = GetComponent<RectTransform>();
                }
                return m_RectTransform;
            }
        }
        // UICanavasGroup
        private CanvasGroup m_CanvasGroup;
        public CanvasGroup UICanvasGroup
        {
            get
            {
                if (m_CanvasGroup == null)
                {
                    m_CanvasGroup = GetComponent<CanvasGroup>();
                    if (m_CanvasGroup == null)
                        m_CanvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
                return m_CanvasGroup;
            }
        }

        Vector2 uiRootCanvasSize;
        #endregion
		private void ReleaseTweenerList()
		{
			OnOutAnimCompleteCallBackList = null;
			OnInAnimCompleteCallBackList = null;
			tweenerList_In = null;
			tweenerList_Loop = null;
			tweenerList_Out = null;
			pauseForPlay = null;
		}
        public void Awake()
        {
            InitUIAnim();

        }

        public void Start()
        {
            //PlayUIInAnim(); // 播放进入动画，进入动画播放完毕后会自动播放Loop动画
            uiRootCanvasSize = HotfixUtils.Inst.GetUIRootCanvasSize();
        }
        public void OnDestroy()
        {
            StopAndResetAllUIAnim(false);
            // 停止掉所有UI动画,按钮动画在GameButton中进行了处理
            KillAllAnim();
            // 清理回调列表
			ReleaseTweenerList();
        }

        //初始化UI动画系统
        public virtual void InitUIAnim()
        {
            // 初始化位置信息
            if (useCustomStartAnchoredPosition)
            {
                rectTransform.anchoredPosition3D = customStartAnchoredPosition;
            }
            startAnchoredPosition = rectTransform.anchoredPosition;
            startRotation = rectTransform.localRotation.eulerAngles;//这里记录的是local信息
            startScale = rectTransform.localScale;
            // 初始化动画参数
            initialData.startAnchoredPosition = startAnchoredPosition;
            initialData.startRotation = startRotation;//这里记录的是local信息
            initialData.startScale = startScale;
            initialData.startFadeAlpha = 1f;
            initialData.soundOn = GameUIAnimator.isSoundOn;

            //=====================
            #region 初始化所有动画回调事件 In  Out  Loop
            #region In 动画 回调事件 注册
            if (fadeIn.enabled)
            {
                fadeIn.OnStartAction = new Action(OnFadeInStart);
                fadeIn.OnCompletAction = new Action(OnFadeInComplete);
            }
            if (scaleIn.enabled)
            {
                scaleIn.OnStartAction = new Action(OnScaleInStart);
                scaleIn.OnCompletAction = new Action(OnScaleInComplete);
            }
            if (rotationIn.enabled)
            {
                rotationIn.OnStartAction = new Action(OnRotationInStart);
                rotationIn.OnCompletAction = new Action(OnRotationInComplete);
            }
            if (moveIn.enabled)
            {
                moveIn.OnStartAction = new Action(OnMoveInStart);
                moveIn.OnCompletAction = new Action(OnMoveInComplete);
            }
            # endregion In 动画 回调事件 注册

            #region Out 动画 回调事件 注册
            if (fadeOut.enabled)
            {
                fadeOut.OnStartAction = new Action(OnFadOutStart);
                fadeOut.OnCompletAction = new Action(OnFadOUtComplete);
            }
            if (scaleOut.enabled)
            {
                scaleOut.OnStartAction = new Action(OnScaleOutStart);
                scaleOut.OnCompletAction = new Action(OnScaleOutComplete);
            }
            if (rotationOut.enabled)
            {
                rotationOut.OnStartAction = new Action(OnRotationOutStart);
                rotationOut.OnCompletAction = new Action(OnRotationOutComplete);
            }
            if (moveOut.enabled)
            {
                moveOut.OnStartAction = new Action(OnMoveOutStart);
                moveOut.OnCompletAction = new Action(OnMoveOutComplete);
            }
            # endregion Out 动画 回调事件
            #endregion 初始化所有动画回调事件 In  Out  Loop
        }

        //停止动画
        public void StopAllUIAnim()
        {
            StopAndResetAllUIAnim();
        }

        // 进入动画 - In
        public void PlayUIInAnim()
        {
            StopAndResetAllUIAnim(); // 停止掉所有动画
            // 播放动画
            DoMoveIn();
            DoRotationIn();
            DoScaleIn();
            DoFadeIn();
            DoMusicIn();
			/*todo 这个地方有问题，StartLoopAnimations第一次执行的时候不会播放loop动画第二次调用才播放Loop;
			 * 当第二次执行In动画时就出现了同时播放In和Loop的问题
			*/
            // IN动画后紧接着播放Loop动画
            StartLoopAnimations(); // 播放Loop动画
        }

        // 退出动画  - Out
        public void PlayUIOutAnim()
        {
            StopAndResetAllUIAnim(); // 停止掉所有动画
            // 开始退出动画
            DoMoveOut();
            DoRotationOut();
            DoScaleOut();
            DoFadeOut();
            DoMusicOut();
        }
        // 循环动画  - Loop
        public void PlayUILoopAnim()
        {
            StopAndResetAllUIAnim(); // 停止掉所有动画
            StartLoopAnimations();
        }

        [ExecuteInEditMode]
        public void ReseAllAnimTween()
        {
            KillAllAnim();
            tweener_DoMoveIn = null;
            tweener_DoRotationIn = null;
            tweener_DoScaleIn = null;
            tweener_DoFadeIn = null;
            tweener_DoMoveLoop = null;
            tweener_DoMoveLoop_sub = null;
            tweener_DoRotationLoop = null;
            tweener_DoRotationLoop_sub = null;
            tweener_DoScaleLoop = null;
            tweener_DoFadeLoop = null;
            tweener_DoMoveOut = null;
            tweener_DoRotationOut = null;
            tweener_DoScaleOut = null;
            tweener_DoFadeOut = null;
            m_tweenerList_In.Clear();
            m_tweenerList_Loop.Clear();
            m_tweenerList_Out.Clear();
        }

        // 停止掉所有动画,并重置Transforme
        public void StopAndResetAllUIAnim(bool isResetTransform = true)
        {
            // 停止掉所有In动画
            GameUIAnimator.TweenerListToDo(m_tweenerList_In, TweenerListToDoType.pause);
            GameUIAnimator.TweenerListToDo(m_tweenerList_Loop, TweenerListToDoType.pause);
            GameUIAnimator.TweenerListToDo(m_tweenerList_Out, TweenerListToDoType.pause);
            // 重置
            if (isResetTransform)
            {
                GameUIAnimator.ResetTypeEnum type = GameUIAnimator.ResetTypeEnum.NULL;
                if (moveIn.enabled || moveLoop.enabled || moveOut.enabled)
                {
                    type |= GameUIAnimator.ResetTypeEnum.Position;
                }
                if (rotationIn.enabled || rotationLoop.enabled || rotationOut.enabled)
                {
                    type |= GameUIAnimator.ResetTypeEnum.Rotation;
                }
                if (scaleIn.enabled || scaleLoop.enabled || scaleOut.enabled)
                {
                    type |= GameUIAnimator.ResetTypeEnum.Scale;
                }
                if (fadeIn.enabled || fadeLoop.enabled || fadeOut.enabled)
                {
                    type |= GameUIAnimator.ResetTypeEnum.Fade;
                }
                GameUIAnimator.ResetRectTransform(rectTransform, initialData, UICanvasGroup, type);
            };
        }
		public void SetInPosition(Single position)
		{
			GameUIAnimator.TweenerListToPosition(m_tweenerList_In, position);
		}

        // 暂停或者恢复UI动画,  注意: 暂停动画和停止动画接口是不同的！
        public void PauseAndPlayUIAnim(bool isPause)
        {
            if (isPause)
            {
                if (m_pauseForPlay.Count > 0) return; // 如果隐藏队列不为空，先跳过处理，出现这种情况可能是多次调用了本函数 sispause = true
                GameUIAnimator.TweenerListToDo(m_tweenerList_In, TweenerListToDoType.pauseForPlay, m_pauseForPlay);
                GameUIAnimator.TweenerListToDo(m_tweenerList_Loop, TweenerListToDoType.pauseForPlay, m_pauseForPlay);
                GameUIAnimator.TweenerListToDo(m_tweenerList_Out, TweenerListToDoType.pauseForPlay, m_pauseForPlay);
            }
            else
            {
                if (m_pauseForPlay.Count <= 0) return; // 避免重复调用
                GameUIAnimator.TweenerListToDo(m_pauseForPlay, TweenerListToDoType.play);
                m_pauseForPlay.Clear(); //清空
            }
        }

        // kill 所有 动画
        private void KillAllAnim()
        {
            GameUIAnimator.TweenerListToDo(m_tweenerList_In, TweenerListToDoType.kill);
            GameUIAnimator.TweenerListToDo(m_tweenerList_Loop, TweenerListToDoType.kill);
            GameUIAnimator.TweenerListToDo(m_tweenerList_Out, TweenerListToDoType.kill);
        }


        #region 事件监听器注册/删除 
        // 添加一个 "进入动画"监听器，进入动画播放完毕后进行的回调
        public void AddInAnimCompleteListener(Action callback)
        {
            if (m_OnInAnimCompleteCallBackList.Contains(callback))
            {
                return;
            }
            else
            {
                if (!AreInAnimationsEnabled)
                    callback.Invoke();
                else
                    m_OnInAnimCompleteCallBackList.Add(callback);
            }
        }
        // 删除一个 "进入动画"监听器，进入动画播放完毕后进行的回调
        public void RemoveInAnimCompleteListener(Action callback)
        {
            if (m_OnInAnimCompleteCallBackList.Contains(callback))
            {
                m_OnInAnimCompleteCallBackList.Remove(callback);
            }
        }

        // 添加一个"退出动画"监听器 ，退出动画播放完毕后进行的回调！
        public void AddOutAnimCompleteListener(Action callback)
        {
            if (!AreOutAnimationsEnabled)
                callback();
            else
            {
                if (!m_OnOutAnimCompleteCallBackList.Contains(callback))
                {
                    m_OnOutAnimCompleteCallBackList.Add(callback);
                }
            }
        }
        // 移除一个"退出动画"监听器 ，退出动画播放完毕后进行的回调！
        public void RemoveOutAnimCompleteListener(Action callback)
        {
            if (m_OnOutAnimCompleteCallBackList.Contains(callback))
            {
                m_OnOutAnimCompleteCallBackList.Remove(callback);
            }
        }
        #endregion 事件监听器注册/删除  结束

        #region IN ANIMATIONS

        #region MoveIN
        /// <summary>
        /// Plays the Move In view animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="moveIn">Move in.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="startAnchoredPosition">Start anchored position.</param>
        public void DoMoveIn()
        {
            if (!moveIn.enabled)
                return;

            Vector3 targetPosition = initialData.startAnchoredPosition;
            //RectTransform parentTrans = rectTransform.parent.GetComponent<RectTransform>();

            switch (moveIn.moveFrom)
            {
                case GameUIAnimator.MoveDetails.LocalPosition:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x + moveIn.positionAdjustment.x, initialData.startAnchoredPosition.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x + moveIn.positionAdjustment.x, initialData.startAnchoredPosition.y + uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.RightScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x + uiRootCanvasSize.x + moveIn.positionAdjustment.x, initialData.startAnchoredPosition.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x + moveIn.positionAdjustment.x, initialData.startAnchoredPosition.y - uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.LeftScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x - uiRootCanvasSize.x + moveIn.positionAdjustment.x, initialData.startAnchoredPosition.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopLeft:
                    targetPosition = new Vector2(-uiRootCanvasSize.x + moveIn.positionAdjustment.x, uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopCenter:
                    targetPosition = new Vector2(0 + moveIn.positionAdjustment.x, uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopRight:
                    targetPosition = new Vector2(uiRootCanvasSize.x + moveIn.positionAdjustment.x, uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.MiddleLeft:
                    targetPosition = new Vector2(-uiRootCanvasSize.x + moveIn.positionAdjustment.x, 0 + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.MiddleCenter:
                    targetPosition = new Vector2(0 + moveIn.positionAdjustment.x, 0 + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.MiddleRight:
                    targetPosition = new Vector2(uiRootCanvasSize.x + moveIn.positionAdjustment.x, 0 + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomLeft:
                    targetPosition = new Vector2(-uiRootCanvasSize.x + moveIn.positionAdjustment.x, -uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomCenter:
                    targetPosition = new Vector2(0 + moveIn.positionAdjustment.x, -uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomRight:
                    targetPosition = new Vector2(uiRootCanvasSize.x + moveIn.positionAdjustment.x, -uiRootCanvasSize.y + moveIn.positionAdjustment.y);
                    break;

                default:
                    GameLog.LogWarning("[DoozyUI] This should not happen! DoMoveIn in UIAnimator went to the default setting!");
                    return;
            }

            DoMoveInAnimation(targetPosition);
        }

        private void TryPlayMoveInImageFullEffect()
        {
            // 控制图片填充特效的显示
            if (moveIn.imageFullEffect != null)
            {
                GameTimer.RemoveUpdateListener(imageFullDelayGUID);
                imageFullDelayGUID = GameTimer.AddTimeUpdateListenerDepend(moveIn.imageFulldelay, -1, TimeType.scaledTime, gameObject, (e) =>
                {
                    doImageFullAnim();
                    GameTimer.RemoveUpdateListener(imageFullDelayGUID);
                    imageFullDelayGUID = -1;
                });
                
            }
        }

        private void doImageFullAnim()
        {
            float rate = 0.05f;
            float speed = (float)1 / (moveIn.imageFulltime / rate);
            moveIn.imageFullEffect.fillAmount = 0f;
            GameTimer.RemoveUpdateListener(imageFullTimerGUID);
            imageFullTimerGUID = GameTimer.AddTimeUpdateListenerDepend(rate, -1, TimeType.scaledTime, gameObject, (e) =>
            {
                if (moveIn.imageFullEffect.fillAmount < 1)
                {
                    moveIn.imageFullEffect.fillAmount += speed;
                }
                else
                {
                    GameTimer.RemoveUpdateListener(imageFullTimerGUID);
                    imageFullTimerGUID = -1;
                }
            });
        }

        private void TryPlayMoveInStartEffect()
        {
            // 控制特效的显示
            if (moveIn.startEffect != null)
            {
                if (moveIn.startEffect.activeSelf)
                    moveIn.startEffect.SetActive(false);
                moveIn.startEffect.SetActive(true);
            }
            if (moveIn.endEffect != null)
                moveIn.endEffect.SetActive(false);
        }

        private void TryPlayMoveInEndEffect()
        {
            if (moveIn.endEffect != null)
                moveIn.endEffect.SetActive(true);
        }

        /// <summary>
        /// This is a helper method for the DoMoveIn. It simplifies a lot the switch case for each MoveDetails
        /// </summary>
        /// <param name="position"></param>
        /// <param name="moveIn"></param>
        /// <param name="time"></param>
        /// <param name="delay"></param>
        /// <param name="rectTransform"></param>
        /// <param name="initialData"></param>
        /// <param name="instantAction"></param>
        public void DoMoveInAnimation(Vector3 position)
        {
            if (!moveIn.enabled)
                return;

            // 标记是否有动画播放
            moveIn.hasTweening = true;
            // 如果已经初始化则重新播放动画
            if (tweener_DoMoveIn != null)
            {
                // 这个判断一定要加
                if (moveIn.OnStartAction != null)
                    moveIn.OnStartAction();
                tweener_DoMoveIn.Restart();
                // 控制特效的显示
                TryPlayMoveInStartEffect();
                // 伴随图片填充特效的显示
                TryPlayMoveInImageFullEffect();
                return;
            }
            // 初始化特效状态
            if (moveIn.startEffect != null)
                moveIn.startEffect.SetActive(false);
            if (moveIn.endEffect != null)
                moveIn.endEffect.SetActive(false);
            // 初始化动画
            tweener_DoMoveIn = rectTransform.DOAnchorPos3D(position, moveIn.time, false);
            if (moveIn.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoMoveIn.SetEase(moveIn.curve);
            else
                tweener_DoMoveIn.SetEase(moveIn.easeType);
            tweener_DoMoveIn.SetDelay(moveIn.delay)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnStart(() =>
                    {
                        // 这个判断一定要加
                        if (moveIn.OnStartAction != null)
                            moveIn.OnStartAction();
                        // 控制特效的显示
                        TryPlayMoveInStartEffect();
                        // 伴随图片填充特效的显示
                        TryPlayMoveInImageFullEffect();
                    })
                    .OnComplete(() =>
                    {
                        //GameLog.Info(name + " tweener_DoMoveIn  OnComplete    IsPlaying= " + tweener_DoMoveIn.IsPlaying()); //false
                        StartLoopAnimations();
                        // 这个判断一定要加
                        moveIn.hasTweening = false;
                        if (moveIn.OnCompletAction != null)
                            moveIn.OnCompletAction();
                        // 播放end特效
                        TryPlayMoveInEndEffect();
                    })
                    .From()
                    .SetAutoKill(false)
                    .Play();
            m_tweenerList_In.Add(tweener_DoMoveIn);
        }
        #endregion

        #region RotateIN
        private void TryPlayRotateInStartEffect()
        {
            // 控制特效的显示
            if (rotationIn.startEffect != null)
            {
                if (rotationIn.startEffect.activeSelf)
                    rotationIn.startEffect.SetActive(false);
                rotationIn.startEffect.SetActive(true);
            }
            if (rotationIn.endEffect != null)
                rotationIn.endEffect.SetActive(false);
        }

        private void TryPlayRotateEndEffect()
        {
            if (rotationIn.endEffect != null)
                rotationIn.endEffect.SetActive(true);
        }
        /// <summary>
        /// Plays the Rotate In animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="rotationIn">Rotation in.</param>
        /// <param name="rectTransform">Rect transform.</param>
        public void DoRotationIn()
        {
            if (!rotationIn.enabled)
                return;

            // 标记是否有动画播放
            rotationIn.hasTweening = true;
            // 如果已经初始化则重新播放动画
            if (tweener_DoRotationIn != null)
            {
                // 这个判断一定要加
                if (rotationIn.OnStartAction != null)
                    rotationIn.OnStartAction();
                tweener_DoRotationIn.Restart();
                // 控制特效的显示
                TryPlayRotateInStartEffect();
                return;
            }
            // 初始化特效状态
            if (rotationIn.startEffect != null)
                rotationIn.startEffect.SetActive(false);
            if (rotationIn.endEffect != null)
                rotationIn.endEffect.SetActive(false);
            // 初始化动画
            //rectTransform.rotation = Quaternion.Euler(initialData.startRotation);//这里变成了world信息，这是不对的（而且用世界坐标下的角度去做动画逻辑上也说不通）
			rectTransform.localRotation = Quaternion.Euler(initialData.startRotation);//这里还得用local的
            tweener_DoRotationIn = rectTransform.DORotate(rotationIn.rotateFrom, rotationIn.time, RotateMode.FastBeyond360);
            if (rotationIn.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoRotationIn.SetEase(rotationIn.curve);
            else
                tweener_DoRotationIn.SetEase(rotationIn.easeType);
            tweener_DoRotationIn.SetDelay(rotationIn.delay)
                                .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                                .OnStart(() =>
                                {
                                    // 这个判断一定要加
                                    if (rotationIn.OnStartAction != null)
                                        rotationIn.OnStartAction();
                                    // 控制特效的显示
                                    TryPlayRotateInStartEffect();
                                })
                                .OnComplete(() =>
                                {
                                    //GameLog.Info(name + " tweener_DoRotationIn  OnComplete    IsPlaying= " + tweener_DoRotationIn.IsPlaying());// false
                                    StartLoopAnimations();

                                    rotationIn.hasTweening = false;
                                    // 这个判断一定要加
                                    if (rotationIn.OnCompletAction != null)
                                        rotationIn.OnCompletAction();
                                    // 播放end特效
                                    TryPlayRotateEndEffect();
                                })
                                .From()
                                .SetAutoKill(false)
                                .Play();
            m_tweenerList_In.Add(tweener_DoRotationIn);
        }
        #endregion

        #region ScaleIN
        private void TryPlayScaleInStartEffect()
        {
            // 控制特效的显示
            if (scaleIn.startEffect != null)
            {
                if (scaleIn.startEffect.activeSelf)
                    scaleIn.startEffect.SetActive(false);
                scaleIn.startEffect.SetActive(true);
            }
            if (scaleIn.endEffect != null)
                scaleIn.endEffect.SetActive(false);
        }

        private void TryPlayScaleInEndEffect()
        {
            if (scaleIn.endEffect != null)
                scaleIn.endEffect.SetActive(true);
        }
        /// <summary>
        /// Plays the Scale In animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="scaleIn">Scale in.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="startScale">Start scale.</param>
        public void DoScaleIn()
        {
            if (!scaleIn.enabled)
                return;

            // 标记是否有动画播放
            scaleIn.hasTweening = true;
            // 如果已经初始化则重新播放动画
            if (tweener_DoScaleIn != null)
            {
                // 这个判断一定要加
                if (scaleIn.OnStartAction != null)
                    scaleIn.OnStartAction();
                tweener_DoScaleIn.Restart();
                // 控制特效的显示
                TryPlayScaleInStartEffect();
                return;
            }

            // 初始化特效状态
            if (scaleIn.startEffect != null)
                scaleIn.startEffect.SetActive(false);
            if (scaleIn.endEffect != null)
                scaleIn.endEffect.SetActive(false);
            // 初始化动画
            tweener_DoScaleIn = rectTransform
            .DOScale(scaleIn.scaleBegin, scaleIn.time);
            if (scaleIn.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoScaleIn.SetEase(scaleIn.curve);
            else
                tweener_DoScaleIn.SetEase(scaleIn.easeType);
            tweener_DoScaleIn.SetDelay(scaleIn.delay)
                .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                .OnStart(() =>
                {
                    // 这个判断一定要加
                    if (scaleIn.OnStartAction != null)
                        scaleIn.OnStartAction();
                    // 控制特效的显示
                    TryPlayScaleInStartEffect();
                }).OnUpdate(() =>
                {
                    //GameLog.LogError(this.transform.localScale.ToString("F7"), gameObject);
                })
                .OnComplete(() =>
                {
                    //GameLog.Info(name + " tweener_DoScaleIn  OnComplete    IsPlaying= " + tweener_DoScaleIn.IsPlaying()); //false
                    StartLoopAnimations();

                    scaleIn.hasTweening = false;
                    // 这个判断一定要加
                    if (scaleIn.OnCompletAction != null)
                        scaleIn.OnCompletAction();
                    // 播放end特效
                    TryPlayScaleInEndEffect();
                })
                .From()
                .SetAutoKill(false)
                .Play();
            m_tweenerList_In.Add(tweener_DoScaleIn);
        }
        #endregion

        #region FadeIN
        private void TryPlayFadeInStartEffect()
        {
            // 控制特效的显示
            if (fadeIn.startEffect != null)
            {
                if (fadeIn.startEffect.activeSelf)
                    fadeIn.startEffect.SetActive(false);
                fadeIn.startEffect.SetActive(true);
            }
            if (fadeIn.endEffect != null)
                fadeIn.endEffect.SetActive(false);
        }

        private void TryPlayFadeInEndEffect()
        {
            if (fadeIn.endEffect != null)
                fadeIn.endEffect.SetActive(true);
        }
        /// <summary>
        /// Plays the Fade In animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="fadeIn">Fade in.</param>
        /// <param name="rectTransform">Rect transform.</param>
        public void DoFadeIn()
        {
            if (!fadeIn.enabled)
                return;

            // 如果已经初始化则重新播放动画
            if (tweener_DoFadeIn != null)
            {
                fadeIn.hasTweening = true;
                // 这个判断一定要加
                if (fadeIn.OnStartAction != null)
                    fadeIn.OnStartAction();
				UICanvasGroup.alpha = 0f;//照搬第一次启动时的逻辑，因为有delay的原因，这个alpha不能直接被设置，手动设置
                tweener_DoFadeIn.Restart();
                // 控制特效的显示
                TryPlayFadeInStartEffect();
                return;
            }

            // 初始化特效状态
            if (fadeIn.startEffect != null)
                fadeIn.startEffect.SetActive(false);
            if (fadeIn.endEffect != null)
                fadeIn.endEffect.SetActive(false);
            // 初始化动画
            UICanvasGroup.alpha = 0f;
            tweener_DoFadeIn = UICanvasGroup
            .DOFade(1f, fadeIn.time);
			tweener_DoFadeIn.ChangeStartValue(0f);
            if (fadeIn.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoFadeIn.SetEase(fadeIn.curve);
            else
                tweener_DoFadeIn.SetEase(fadeIn.easeType);
            tweener_DoFadeIn.SetDelay(fadeIn.delay)
                .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                .OnStart(() =>
                {
                    // 这个判断一定要加
                    if (fadeIn.OnStartAction != null)
                        fadeIn.OnStartAction();
                    // 控制特效的显示
                    TryPlayFadeInStartEffect();
                })
                .OnComplete(() =>
                {
                    //GameLog.Info(name + "  tweener_DoFadeIn  OnComplete    IsPlaying= " + tweener_DoFadeIn.IsPlaying()); // false
                    StartLoopAnimations();
                    UICanvasGroup.interactable = true;
                    UICanvasGroup.blocksRaycasts = true;
                    //UICanvasGroup.alpha = 1f;

                    fadeIn.hasTweening = false;
                    // 这个判断一定要加
                    if (fadeIn.OnCompletAction != null)
                        fadeIn.OnCompletAction();
                    // 控制特效的显示
                    TryPlayFadeInEndEffect();
                })
                .SetAutoKill(false)
                .Play();
            fadeIn.hasTweening = true;
            m_tweenerList_In.Add(tweener_DoFadeIn);
        }
        #endregion

        #region FadeIN
        /// <summary>
        /// Plays the Fade In animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="fadeIn">Fade in.</param>
        /// <param name="rectTransform">Rect transform.</param>
        public void DoMusicIn()
        {
            if (activeInAnimationsMusicId <= 0)
                return;
            //GameAudio.playAudio(activeInAnimationsMusicId);
            // HotfixUtils.Inst.PlayAudio(activeInAnimationsMusicId);
        }
        #endregion


        #endregion

        #region LOOP ANIMATIONS

        #region MoveLOOP
        private void TryPlayMoveLoopStartEffect()
        {
            // 控制特效的显示
            if (moveLoop.startEffect != null)
            {
                if (moveLoop.startEffect.activeSelf)
                    moveLoop.startEffect.SetActive(false);
                moveLoop.startEffect.SetActive(true);
            }
        }

        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Move Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="moveLoop">Move loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="startAnchoredPosition">Start anchored position.</param>
        public void DoMoveLoop()
        {
            if (!moveLoop.enabled)
                return;

            // 如果初始化过了则直接返回
            if (tweener_DoMoveLoop_sub != null)
            {
                tweener_DoMoveLoop_sub.Pause();
            }
            if (tweener_DoMoveLoop != null)
            {
                tweener_DoMoveLoop.Restart();
                return;
            }

            // 初始化特效
            if (moveLoop.startEffect != null)
                moveLoop.startEffect.SetActive(false);

            // 初始化
            Vector3 animBeginPosition = new Vector3(initialData.startAnchoredPosition.x - moveLoop.movement.x,
                                                initialData.startAnchoredPosition.y - moveLoop.movement.y,
                                                initialData.startAnchoredPosition.z - moveLoop.movement.z);
            Vector3 animEndPosition = new Vector3(initialData.startAnchoredPosition.x + moveLoop.movement.x,
                                                   initialData.startAnchoredPosition.y + moveLoop.movement.y,
                                                   initialData.startAnchoredPosition.z + moveLoop.movement.z);

            if (moveLoop.loopType == LoopType.Yoyo)
            {
                tweener_DoMoveLoop = rectTransform
                .DOAnchorPos(animBeginPosition, moveLoop.time / 2f, false);
                if (moveLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                    tweener_DoMoveLoop.SetEase(moveLoop.curve);
                else
                    tweener_DoMoveLoop.SetEase(moveLoop.easeType);
                tweener_DoMoveLoop.SetDelay(moveLoop.delay)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnStart(() =>
                    {
                        // 播放特效
                        TryPlayMoveLoopStartEffect();
                    })
                    .OnComplete(() =>
                    {
                        // 如果初始化过了则直接启用
                        if (tweener_DoMoveLoop_sub != null)
                        {
                            tweener_DoMoveLoop_sub.Restart();
                            return;
                        }
                        // 初始化
                        tweener_DoMoveLoop_sub = rectTransform
                        .DOAnchorPos(animEndPosition, moveLoop.time, false);
                        if (moveLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                            tweener_DoMoveLoop_sub.SetEase(moveLoop.curve);
                        else
                            tweener_DoMoveLoop_sub.SetEase(moveLoop.easeType);
                        tweener_DoMoveLoop_sub.SetLoops(moveLoop.loops, moveLoop.loopType)
                            .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                            //.OnComplete(() =>
                            //{
                            //    if (initialData.soundOn)
                            //        UIAnimator.PlaySound(moveLoop.soundAtFinishReference.soundName, initialData.soundOn);
                            //})
                            .SetAutoKill(false)
                            .Play();
                        m_tweenerList_Loop.Add(tweener_DoMoveLoop_sub);
                    })
                    .SetAutoKill(false)
                    .Pause();
                m_tweenerList_Loop.Add(tweener_DoMoveLoop);
            }
            else
            {
                tweener_DoMoveLoop = rectTransform
                .DOAnchorPos(moveLoop.movement, moveLoop.time, false);
                if (moveLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                    tweener_DoMoveLoop.SetEase(moveLoop.curve);
                else
                    tweener_DoMoveLoop.SetEase(moveLoop.easeType);
                tweener_DoMoveLoop.SetRelative(true)
                    .SetDelay(moveLoop.delay)
                    .SetLoops(moveLoop.loops, moveLoop.loopType)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnStart(() =>
                    {
                        // 播放特效
                        TryPlayMoveLoopStartEffect();
                    })
                    .SetAutoKill(false)
                    .Pause();
                m_tweenerList_Loop.Add(tweener_DoMoveLoop);
            }
            if (moveLoop.autoStart)
                tweener_DoMoveLoop.Play();
        }
        #endregion

        #region RotateLOOP
        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Rotation Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="rotationLoop">Rotation loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="initialData">Rect transform data.</param>
        public void DoRotationLoop()
        {
            if (!rotationLoop.enabled)
                return;

            // 如果初始化过了则直接返回
            if (tweener_DoRotationLoop_sub != null)
                tweener_DoRotationLoop_sub.Pause();
            if (tweener_DoRotationLoop != null)
            {
                tweener_DoRotationLoop.Restart();
                return;
            }



            // 初始化
            Vector3 animBeginRotation = new Vector3(initialData.startRotation.x - rotationLoop.rotation.x,
                                                     initialData.startRotation.y - rotationLoop.rotation.y,
                                                     initialData.startRotation.z - rotationLoop.rotation.z - rotationLoop.rotation.z / 4f);

            Vector3 animEndRotation = new Vector3(initialData.startRotation.x + rotationLoop.rotation.x,
                                                   initialData.startRotation.y + rotationLoop.rotation.y,
                                                   initialData.startRotation.z + rotationLoop.rotation.z);

            if (rotationLoop.loopType == LoopType.Yoyo)
            {
                //tweener_DoRotationLoop = rectTransform.DORotate(animBeginRotation, rotationLoop.time / 2f, RotateMode.Fast);//这里是世界坐标的旋转，这不可能得出正确的结果不对的
				tweener_DoRotationLoop = rectTransform.DOLocalRotate(animBeginRotation, rotationLoop.time / 2f, RotateMode.Fast);//这是local信息
                if (rotationLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                    tweener_DoRotationLoop.SetEase(rotationLoop.curve);
                else
                    tweener_DoRotationLoop.SetEase(rotationLoop.easeType);
                tweener_DoRotationLoop.SetDelay(rotationLoop.delay)
                   .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                   //.OnStart(() =>
                   //{
                   //    if (initialData.soundOn)
                   //        UIAnimator.PlaySound(rotationLoop.soundAtStartReference.soundName, initialData.soundOn);
                   //})
                   .OnComplete(() =>
                   {
                       if (tweener_DoRotationLoop_sub != null)
                       {
                           tweener_DoRotationLoop_sub.Restart();
                           return;
                       }
                       // 初始化
                       tweener_DoRotationLoop_sub = rectTransform.DORotate(animEndRotation, rotationLoop.time, RotateMode.Fast);
                       if (rotationLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                           tweener_DoRotationLoop_sub.SetEase(rotationLoop.curve);
                       else
                           tweener_DoRotationLoop_sub.SetEase(rotationLoop.easeType);
                       tweener_DoRotationLoop_sub.SetLoops(rotationLoop.loops, rotationLoop.loopType)
                               .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                                //.OnComplete(() =>
                                //{
                                //    if (initialData.soundOn)
                                //        UIAnimator.PlaySound(rotationLoop.soundAtFinishReference.soundName, initialData.soundOn);
                                //})
                                .SetAutoKill(false)
                               .Play();
                       m_tweenerList_Loop.Add(tweener_DoRotationLoop_sub);
                   })
                    .SetAutoKill(false)
                   .Pause();
                m_tweenerList_Loop.Add(tweener_DoRotationLoop);
            }
            else
            {
                tweener_DoRotationLoop = rectTransform.DORotate(rotationLoop.rotation, rotationLoop.time, RotateMode.FastBeyond360);
                if (rotationLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                    tweener_DoRotationLoop.SetEase(rotationLoop.curve);
                else
                    tweener_DoRotationLoop.SetEase(rotationLoop.easeType);
                tweener_DoRotationLoop.SetRelative(true)
                  .SetDelay(rotationLoop.delay)
                  .SetLoops(rotationLoop.loops, rotationLoop.loopType)
                  .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                   //.OnStart(() =>
                   //{
                   //    if (initialData.soundOn)
                   //        UIAnimator.PlaySound(rotationLoop.soundAtStartReference.soundName, initialData.soundOn);
                   //})
                   //.OnComplete(() =>
                   //{
                   //    if (initialData.soundOn)
                   //        UIAnimator.PlaySound(rotationLoop.soundAtFinishReference.soundName, initialData.soundOn);
                   //})
                   .SetAutoKill(false)
                  .Pause();
                m_tweenerList_Loop.Add(tweener_DoRotationLoop);
            }
            if (rotationLoop.autoStart)
                tweener_DoRotationLoop.Play();
        }
        #endregion

        #region ScaleLOOP
        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Scale Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="scaleLoop">Scale loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="initialData">Rect transform data.</param>
        public void DoScaleLoop()
        {
            if (!scaleLoop.enabled)
                return;

            // 如果初始化过了则直接返回
            if (tweener_DoScaleLoop != null)
            {
                tweener_DoScaleLoop.Restart();
                return;
            }

            // 初始化
            rectTransform.localScale = scaleLoop.min;
            tweener_DoScaleLoop = rectTransform
                .DOScale(scaleLoop.max, scaleLoop.time);
            if (scaleLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoScaleLoop.SetEase(scaleLoop.curve);
            else
                tweener_DoScaleLoop.SetEase(scaleLoop.easeType);
            tweener_DoScaleLoop.SetDelay(scaleLoop.delay)
                .SetLoops(scaleLoop.loops, scaleLoop.loopType)
                .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                //.OnStart(() =>
                //{
                //    if (initialData.soundOn)
                //        UIAnimator.PlaySound(scaleLoop.soundAtStartReference.soundName, initialData.soundOn);
                //})
                //.OnComplete(() =>
                //{
                //    if (initialData.soundOn)
                //        UIAnimator.PlaySound(scaleLoop.soundAtFinishReference.soundName, initialData.soundOn);
                //})
                .SetAutoKill(false)
               .Pause();
            m_tweenerList_Loop.Add(tweener_DoScaleLoop);
            if (scaleLoop.autoStart)
                tweener_DoScaleLoop.Play();
        }
        #endregion

        #region FadeLOOP
        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Fade Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="fadeLoop">Fade loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="initialData">Rect transform data.</param>
        public void DoFadeLoop()
        {
            if (!fadeLoop.enabled)
                return;

            // 如果初始化过了则直接返回
            if (tweener_DoFadeLoop != null)
            {
                tweener_DoFadeLoop.Restart();
                return;
            }


            UICanvasGroup.alpha = fadeLoop.max;
            UICanvasGroup.blocksRaycasts = false; //we do this so that the UIElement ignores the clicks

            tweener_DoFadeLoop = UICanvasGroup
                .DOFade(fadeLoop.min, fadeLoop.time);
            if (fadeLoop.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoFadeLoop.SetEase(fadeLoop.curve);
            else
                tweener_DoFadeLoop.SetEase(fadeLoop.easeType);
            tweener_DoFadeLoop.SetDelay(fadeLoop.delay)
                    .SetLoops(fadeLoop.loops, fadeLoop.loopType)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                     //.OnStart(() =>
                     //{
                     //    if (initialData.soundOn)
                     //        UIAnimator.PlaySound(fadeLoop.soundAtStartReference.soundName, initialData.soundOn);
                     //})
                     //.OnComplete(() =>
                     //{
                     //    if (initialData.soundOn)
                     //        UIAnimator.PlaySound(fadeLoop.soundAtFinishReference.soundName, initialData.soundOn);
                     //})
                     .SetAutoKill(false)
                     .Pause();
            m_tweenerList_Loop.Add(tweener_DoFadeLoop);
            if (fadeLoop.autoStart)
                tweener_DoFadeLoop.Play();
        }
        #endregion

        #region LOOP ANIMATIONS - Start and Stop methods
        /// <summary>
        /// Starts the idle animations set up on a rectTransform.
        /// </summary>
        /// <param name="rectTransform">Rect transform.</param>
        private void StartLoopAnimations()
        {
            DoMoveLoop();
            DoRotationLoop();
            DoScaleLoop();
            DoFadeLoop();
        }

        public bool IsPlayingInAnim()
        {
            bool flag = false;
            if (tweener_DoMoveIn != null && tweener_DoMoveIn.IsPlaying())
                flag = true;
            if (tweener_DoRotationIn != null && tweener_DoRotationIn.IsPlaying())
                flag = true;
            if (tweener_DoScaleIn != null && tweener_DoScaleIn.IsPlaying())
                flag = true;
            if (tweener_DoFadeIn != null && tweener_DoFadeIn.IsPlaying())
                flag = true;
            return flag;
        }

        #endregion

        #endregion

        #region OUT ANIMATIONS

        #region MoveOUT
        private void TryPlayMoveOUTStartEffect()
        {
            // 控制特效的显示
            if (moveOut.startEffect != null)
            {
                if (moveOut.startEffect.activeSelf)
                    moveOut.startEffect.SetActive(false);
                moveOut.startEffect.SetActive(true);
            }
            if (moveOut.endEffect != null)
                moveOut.endEffect.SetActive(false);
        }

        private void TryPlayMoveOUTEndEffect()
        {
            if (moveOut.endEffect != null)
                moveOut.endEffect.SetActive(true);
        }
        /// <summary>
        /// Plays the Move Out of view animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="moveOut">Move out.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="startAnchoredPosition">Start anchored position.</param>
        public void DoMoveOut()
        {
            if (!moveOut.enabled)
                return;

            //RectTransform parent = null; // GameUI 系统中暂时不支持UI的嵌套使用，如果以后有需求再改！

            Vector2 targetPosition = Vector2.zero;

            switch (moveOut.moveTo)
            {
                case GameUIAnimator.MoveDetails.LocalPosition:
                    //GameLog.LogError("错误：Out退出动画暂不支持[LocalPosition] : " + name);
                    //if (parent == null)
                    //    return;

                    targetPosition = new Vector2(moveOut.positionTo.x + moveOut.positionAdjustment.x, moveOut.positionTo.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x + moveOut.positionAdjustment.x, initialData.startAnchoredPosition.y + uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.RightScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x + uiRootCanvasSize.x + moveOut.positionAdjustment.x, initialData.startAnchoredPosition.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x + moveOut.positionAdjustment.x, initialData.startAnchoredPosition.y - uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.LeftScreenEdge:
                    targetPosition = new Vector2(initialData.startAnchoredPosition.x - uiRootCanvasSize.x + moveOut.positionAdjustment.x, initialData.startAnchoredPosition.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopLeft:
                    targetPosition = new Vector2(-uiRootCanvasSize.x + moveOut.positionAdjustment.x, uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopCenter:
                    targetPosition = new Vector2(0 + moveOut.positionAdjustment.x, uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.TopRight:
                    targetPosition = new Vector2(uiRootCanvasSize.x + moveOut.positionAdjustment.x, uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.MiddleLeft:
                    targetPosition = new Vector2(-uiRootCanvasSize.x + moveOut.positionAdjustment.x, 0 + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.MiddleCenter:
                    targetPosition = new Vector2(0 + moveOut.positionAdjustment.x, 0 + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.MiddleRight:
                    targetPosition = new Vector2(uiRootCanvasSize.x + moveOut.positionAdjustment.x, 0 + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomLeft:
                    targetPosition = new Vector2(-uiRootCanvasSize.x + moveOut.positionAdjustment.x, -uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomCenter:
                    targetPosition = new Vector2(0 + moveOut.positionAdjustment.x, -uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                case GameUIAnimator.MoveDetails.BottomRight:
                    targetPosition = new Vector2(uiRootCanvasSize.x + moveOut.positionAdjustment.x, -uiRootCanvasSize.y + moveOut.positionAdjustment.y);
                    break;

                default:
                    GameLog.LogWarning("[GameUI] This should not happen! DoMoveOut in UIAnimator went to the default setting!");
                    return;
            }

            DoMoveOutAnimation(targetPosition); //, moveOut, moveOut.time, moveOut.delay, rectTransform, initialData
        }

        /// <summary>
        /// This is a helper method for the DoMoveOut. It simplifies a lot the switch case for each MoveDetails
        /// </summary>
        /// <param name="position"></param>
        /// <param name="moveOut"></param>
        /// <param name="time"></param>
        /// <param name="delay"></param>
        /// <param name="rectTransform"></param>
        /// <param name="initialData"></param>
        /// <param name="instantAction"></param>
        public void DoMoveOutAnimation(Vector2 position)
        {
            if (!moveOut.enabled)
                return;

            // 判断是否初始化过了
            if (tweener_DoMoveOut != null)
            {
                moveOut.hasTweening = true;
                // 这个判断一定要加
                if (moveOut.OnStartAction != null)
                    moveOut.OnStartAction();
                tweener_DoMoveOut.Restart();
                // 控制特效的显示
                TryPlayMoveOUTStartEffect();
                return;
            }
            // 初始化特效
            if (moveOut.startEffect != null)
                moveOut.startEffect.SetActive(false);
            if (moveOut.endEffect != null)
                moveOut.endEffect.SetActive(false);
            // 初始化动画
            tweener_DoMoveOut = rectTransform.DOAnchorPos(position, moveOut.time, false);
            if (moveOut.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoMoveOut.SetEase(moveOut.curve);
            else
                tweener_DoMoveOut.SetEase(moveOut.easeType);
            tweener_DoMoveOut.SetDelay(moveOut.delay)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnStart(() =>
                    {
                        // 这个判断一定要加
                        if (moveOut.OnStartAction != null)
                            moveOut.OnStartAction();
                        // 控制特效的显示
                        TryPlayMoveOUTStartEffect();
                    })
                    .OnComplete(() =>
                    {
                        moveOut.hasTweening = false;
                        // 这个判断一定要加
                        if (moveOut.OnCompletAction != null)
                            moveOut.OnCompletAction();
                        // 控制特效的显示
                        TryPlayMoveOUTEndEffect();
                    })
                    .SetAutoKill(false)
                    .Play();
            moveOut.hasTweening = true;
            m_tweenerList_Out.Add(tweener_DoMoveOut);
        }
        #endregion

        #region RotateOUT
        private void TryPlayRotateOUTStartEffect()
        {
            // 控制特效的显示
            if (rotationOut.startEffect != null)
            {
                if (rotationOut.startEffect.activeSelf)
                    rotationOut.startEffect.SetActive(false);
                rotationOut.startEffect.SetActive(true);
            }
            if (rotationOut.endEffect != null)
                rotationOut.endEffect.SetActive(false);
        }

        private void TryPlayRotateOUTEndEffect()
        {
            if (rotationOut.endEffect != null)
                rotationOut.endEffect.SetActive(true);
        }
        /// <summary>
        /// Plays the Rotate Out animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="rotationOut">Rotation out.</param>
        /// <param name="rectTransform">Rect transform.</param>
        public void DoRotationOut()
        {
            if (!rotationOut.enabled)
                return;

            if (tweener_DoRotationOut != null)
            {
                rotationOut.hasTweening = true;
                // 这个判断一定要加
                if (rotationOut.OnStartAction != null)
                    rotationOut.OnStartAction();
                tweener_DoRotationOut.Restart();
                // 特效
                TryPlayRotateOUTStartEffect();
                return;
            }

            // 初始化特效
            if (rotationOut.startEffect != null)
                rotationOut.startEffect.SetActive(false);
            if (rotationOut.endEffect != null)
                rotationOut.endEffect.SetActive(false);
            // 初始化动画
            tweener_DoRotationOut = rectTransform
                .DORotate(rotationOut.rotateTo, rotationOut.time, RotateMode.FastBeyond360);
            if (rotationOut.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoRotationOut.SetEase(rotationOut.curve);
            else
                tweener_DoRotationOut.SetEase(rotationOut.easeType);
            tweener_DoRotationOut.SetDelay(rotationOut.delay)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnStart(() =>
                    {
                        // 这个判断一定要加
                        if (rotationOut.OnStartAction != null)
                            rotationOut.OnStartAction();
                        // 特效
                        TryPlayRotateOUTStartEffect();
                    })
                    .OnComplete(() =>
                    {
                        rotationOut.hasTweening = false;
                        // 这个判断一定要加
                        if (rotationOut.OnCompletAction != null)
                            rotationOut.OnCompletAction();
                        // 特效
                        TryPlayRotateOUTEndEffect();
                    })
                    .SetAutoKill(false)
                    .Play();
            rotationOut.hasTweening = true;
            m_tweenerList_Out.Add(tweener_DoRotationOut);
        }
        #endregion

        #region ScaleOUT
        private void TryPlayScaleOUTStartEffect()
        {
            // 控制特效的显示
            if (scaleOut.startEffect != null)
            {
                if (scaleOut.startEffect.activeSelf)
                    scaleOut.startEffect.SetActive(false);
                scaleOut.startEffect.SetActive(true);
            }
            if (scaleOut.endEffect != null)
                scaleOut.endEffect.SetActive(false);
        }

        private void TryPlayScaleOUTEndEffect()
        {
            if (scaleOut.endEffect != null)
                scaleOut.endEffect.SetActive(true);
        }
        /// <summary>
        /// Plays the Scale Out animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="scaleOut">Scale out.</param>
        /// <param name="rectTransform">Rect transform.</param>
        public void DoScaleOut()
        {
            if (!scaleOut.enabled)
                return;

            if (tweener_DoScaleOut != null)
            {
                scaleOut.hasTweening = true;
                // 这个判断一定要加
                if (scaleOut.OnStartAction != null)
                    scaleOut.OnStartAction();
                tweener_DoScaleOut.Restart();
                //特效
                TryPlayScaleOUTStartEffect();
                return;
            }
            // 初始化特效
            if (scaleOut.startEffect != null)
                scaleOut.startEffect.SetActive(false);
            if (scaleOut.endEffect != null)
                scaleOut.endEffect.SetActive(false);
            // 初始化动画
            tweener_DoScaleOut = rectTransform.DOScale(scaleOut.scaleEnd, scaleOut.time);
            if (scaleOut.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoScaleOut.SetEase(scaleOut.curve);
            else
                tweener_DoScaleOut.SetEase(scaleOut.easeType);
            tweener_DoScaleOut.SetDelay(scaleOut.delay)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnStart(() =>
                    {
                        // 这个判断一定要加
                        if (scaleOut.OnStartAction != null)
                            scaleOut.OnStartAction();
                        //特效
                        TryPlayScaleOUTStartEffect();
                    })
                    .OnComplete(() =>
                    {
                        if (rectTransform.localScale != scaleOut.scaleEnd)
                        {
                            GameLog.LogError(String.Format("rectTransform.localScale != scaleOut.scaleEnd,{0}!={1}", rectTransform.localScale.ToString("F10"), scaleOut.scaleEnd.ToString("F10")), rectTransform);
                            // 屏蔽掉了之前的操作，只打印log，遇到这个问题再进行处理！
                            //rectTransform.DOScale(scaleOut.scaleEnd, 0).Play();
                        }
                        scaleOut.hasTweening = false;
                        // 这个判断一定要加
                        if (scaleOut.OnCompletAction != null)
                            scaleOut.OnCompletAction();
                        //特效
                        TryPlayScaleOUTEndEffect();
                    })
                    .SetAutoKill(false)
                    .Play();
            scaleOut.hasTweening = true;
            m_tweenerList_Out.Add(tweener_DoScaleOut);
        }
        #endregion

        #region FadeOUT
        private void TryPlayFadeOUTStartEffect()
        {
            // 控制特效的显示
            if (fadeOut.startEffect != null)
            {
                if (fadeOut.startEffect.activeSelf)
                    fadeOut.startEffect.SetActive(false);
                fadeOut.startEffect.SetActive(true);
            }
            if (fadeOut.endEffect != null)
                fadeOut.endEffect.SetActive(false);
        }

        private void TryPlayFadeOUTEndEffect()
        {
            if (fadeOut.endEffect != null)
                fadeOut.endEffect.SetActive(true);
        }
        /// <summary>
        /// Plays the Fade Out animation for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="fadeOut">Fade out.</param>
        /// <param name="rectTransform">Rect transform.</param>
        public void DoFadeOut()
        {
            if (!fadeOut.enabled)
                return;

            if (tweener_DoFadeOut != null)
            {
                fadeOut.hasTweening = true;
                // 这个判断一定要加
                if (fadeOut.OnStartAction != null)
                    fadeOut.OnStartAction();
                tweener_DoFadeOut.Restart();
                //特效
                TryPlayFadeOUTStartEffect();
                return;
            }
            // 初始化特效
            if (fadeOut.startEffect != null)
                fadeOut.startEffect.SetActive(false);
            if (fadeOut.endEffect != null)
                fadeOut.endEffect.SetActive(false);
            // 初始化动画
            tweener_DoFadeOut = UICanvasGroup.DOFade(0f, fadeOut.time);
            if (fadeOut.curEase == GameUIAnimator.EaseType.AnimationCurve)
                tweener_DoFadeOut.SetEase(fadeOut.curve);
            else
                tweener_DoFadeOut.SetEase(fadeOut.easeType);
            tweener_DoFadeOut.SetDelay(fadeOut.delay)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnStart(() =>
                    {
                        // 这个判断一定要加
                        if (fadeOut.OnStartAction != null)
                            fadeOut.OnStartAction();
                        //特效
                        TryPlayFadeOUTStartEffect();
                    })
                    .OnComplete(() =>
                    {
                        fadeOut.hasTweening = false;
                        // 这个判断一定要加
                        if (fadeOut.OnCompletAction != null)
                            fadeOut.OnCompletAction();
                        //特效
                        TryPlayFadeOUTEndEffect();
                    })
                    .SetAutoKill(false)
                    .Play();
            fadeOut.hasTweening = true;
            m_tweenerList_Out.Add(tweener_DoFadeOut);
        }
        #endregion

        public void DoMusicOut()
        {
            if (activeInAnimationsMusicId <= 0)
                return;
            //GameAudio.playAudio(activeOutAnimationsMusicId);
            // HotfixUtils.Inst.PlayAudio(activeOutAnimationsMusicId);
        }


        #endregion


        //// 针对Tweener队列执行的具体操作！
        //private void TweenerListToDo(List<Tweener> tweenerList, TweenerListToDoType type)
        //{
        //    int len = tweenerList.Count;
        //    for (int i = 0; i < len; ++i)
        //    {
        //        switch (type)
        //        {
        //            case TweenerListToDoType.kill:
        //                tweenerList[i].Kill();
        //                break;
        //            case TweenerListToDoType.pause:
        //                    tweenerList[i].Pause();
        //                break;
        //            case TweenerListToDoType.play:
        //                    tweenerList[i].Play();
        //                break;
        //            case TweenerListToDoType.restart:
        //                    tweenerList[i].Restart();
        //                break;
        //            case TweenerListToDoType.pauseForPlay:
        //                    // 只保存当前正在播放的Tweener
        //                    if (tweenerList[i].IsPlaying())
        //                    {
        //                        m_pauseForPlay.Add(tweenerList[i]);
        //                        tweenerList[i].Pause();
        //                    }
        //                break;
        //        }
        //    }
        //}

    }
}
