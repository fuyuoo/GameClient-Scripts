
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.EventSystems;
using DG.Tweening;
using TweenerListToDoType = GameFramework.Logic.GameUIAnimator.TweenerListToDoType;
using System;
using GameFramework.Core;

namespace GameFramework.Logic
{
    [AddComponentMenu("游戏UI/GameButton")]
    public class GameButton : GameSelectable, IPointerClickHandler,IPointerDownHandler,IPointerUpHandler
    {
        #region =============== 编辑器 相关属性 以及 操作方法！===============
#if UNITY_EDITOR
        #region 编辑器属性定义
        /// <summary>
        /// 是否导出到cs文件的标记
        /// </summary>
        [Tooltip("是否导出到cs文件中，导出后会自动添加这个属性的定义和获取方法，不在需要手动编写这部分代码！")]
        [HideInInspector]
        public bool ExportToCSharp;
      
        #endregion

        #region 属性变化，和属性检查
        // 组件被重置回默认值后的回调！在这里处理初始化操作！
        protected sealed override void Reset()
        {
            base.Reset();
            if (!Application.isPlaying)
                OnInitOver();
        }

        // 属性发生变化后的回调，用来处理纹理是否正确，各项配置是否合理
        protected sealed override void OnValidate()
        {
            base.OnValidate();
            // 属性发生变化
            if (!Application.isPlaying)
                OnUpdatedValue();
        }
        #endregion

        #region 私有接口 
        // 组件初始化完毕的回调，这里处理需要的操作，以及属性设置！
        private void OnInitOver()
        {
            // GameText 和 GameImage都是继承自Graphic的，而且raycastTarget属性也是Graphic的
            Graphic ph = gameObject.GetComponent<Graphic>();
            if (ph == null)
            {
                GameLog.Info("GameButton需要一个Graphic对象作为raycastTarget对象，可以是GameImage或者GameText等继承自Graphic的对象！");
            }
            else
            {
                if (!ph.raycastTarget)
                    ph.raycastTarget = true;
            }
            transition = Transition.SpriteSwap;
        }

        // 属性发生变化,进行必要的检查
        private void OnUpdatedValue()
        {
            // TODO...
        }

        // 销毁时回调
        private void DoDestroyInEditor()
        {
            // GameText 和 GameImage都是继承自Graphic的，而且raycastTarget属性也是Graphic的
            Graphic ph = gameObject.GetComponent<Graphic>();
            if (ph != null)
            {
                if (ph.raycastTarget)
                    ph.raycastTarget = false;
            }
        }
        #endregion
#endif
        #endregion

        #region =============== 运行时使用的 脚本内容 ===============

        public enum LongPressState
        {
            empty,
            running,
            over,
        }

        private  float BeforClickTime;
        private  float ClickDurationTime;
        #region 运行时属性定义 
        [SerializeField]
        /// <summary>
        /// 按钮置灰根节点
        /// </summary>
        public GameObject GrayRoot = null;
        /// <summary>
        /// 要播放的音效ID
        /// </summary>
        [SerializeField]
        private int m_soundID = 1010002;
        /// <summary>
        /// 音乐/音效 的ID，这个ID在音效表中进行查找
        /// </summary>
        public int soundID { get { return m_soundID; } set { m_soundID = value; } }
        // 按钮点击事件回调代理
        /// <summary>
        /// 双击回掉，双击
        /// </summary>
        public Action onDoubleClick { get; set; }
        /// <summary>
        /// 点击回掉，单击
        /// </summary>
        public Action onClick{get;set;}

        public Action<GameButton> onClick2 { get; set; }
        /// <summary>
        /// 点击前回掉，单击
        /// </summary>
        public Action BeforOnClick { get; set; } 
           
        /// <summary>
        /// 长按事件 回调
        /// </summary>
        public Action<TimeCallbackEvent> onLongPress { get; set; }

        /// <summary>
        /// 按钮按下的事件回调
        /// </summary>
        public Action OnPressDown { get; set; }

        /// <summary>
        /// 按钮抬起的事件回调
        /// </summary>
        public Action OnPressUp { get; set; }


        #region 动画系统相关属性        
        //动画系统相关属性
        private long onClickCoroutine = -1;
        private float doubleClickTime = 0.5f; // 这个时间内两次点击都算双击操作,现在必须等这个时间结束才会触发单击，因为要在这个时间内判断是否有双击操作。 单位秒 
        private float longPressWaitTime = 0.2f; //注意，这个值一定要小于上面的doubleclicktime，否则跟双击事件之间的判断顺序将得不到保证 单位秒  检测时间
        private float longPressEachCallbackTime = 0.01f; //这个值是长按开始后多久回调一次，单位秒 
        private LongPressState longPressState = LongPressState.empty;
        private float clickedTime = -1.0f;//记录上次点击时间，用来计算是否是双击
        public bool allowMultipleClicks = false; //默认允许用户多次连续点击按钮,禁用的话要等待动画播放完毕，可能无法触发双击操作
        public float disableButtonInterval = 0.2f; //如果 allowMultipleClicks 设置为 false,将使用这个值作为默认点击间隔时间！
        
        private float oneButtonLastClickTime = -1.0f;//记录上次按钮点击时间，用来计算不同按钮允许点击的间隔
        private string lastClickButtonName = "";//记录上次点击按钮的名字
        private float diffButtonClickTime = 0.01f; //这个值是不同按钮允许操作的时间间隔，单位秒（避免同时操作两个不同按钮） 
        /// <summary>
        /// 是否使用双击
        /// </summary>
        public bool useDoubleClick = false;
        private long longPressTimeCheckEventGUID; // 长按检测事件回调
        private long longPressTimeCallBackEventGUID; // 长按事件回调
        /// <summary>
        /// 是否使用长按操作
        /// </summary>
        public bool useLongPress = false;
        /// <summary>
        /// 是否开启不规则按钮
        /// </summary>
        public bool usedCollider2DForHitTest = false;

        // 是否使用多边形碰撞器进行不规则区域的按钮点击相应
        public bool useOnClickAnimations = false; 
        public bool useNormalStateAnimations = false;
        public bool useHighlightedStateAnimations = false;
        private Vector3 startAnchoredPosition; //保存初始的坐标位置
        private Vector3 startRotation; // 保存初始旋转
        private Vector3 startScale; // 保存缩放
        private RectTransform rectTransform; // 缓存当前对象的rectTransform
        // normal动画参数
        public GameUIAnimationManager.ButtonLoopsAnimations normalAnimationSettings = new GameUIAnimationManager.ButtonLoopsAnimations(true);
        // onclick动画参数
        public GameUIAnimationManager.OnClickAnimations onClickAnimationSettings = new GameUIAnimationManager.OnClickAnimations();
        // highLight动画参数
        public GameUIAnimationManager.ButtonLoopsAnimations highlightedAnimationSettings = new GameUIAnimationManager.ButtonLoopsAnimations(false);
        private GameUIAnimator.InitialData initialData = new GameUIAnimator.InitialData(0);
        private Tweener Tweener_OnClick_Pos = null;
        private Tweener Tweener_OnClick_Rota = null;
        private Tweener Tweener_OnClick_Scale = null;
        private Tweener Tweener_DoMoveLoop_normal = null;
        private Tweener Tweener_DoMoveLoop_normal_sub = null;
        private Tweener Tweener_DoRotationLoop_normal = null;
        private Tweener Tweener_DoRotationLoop_normal_sub = null;
        private Tweener Tweener_DoScaleLoop_normal = null;
        private Tweener Tweener_DoFadeLoop_normal = null;
        private Tweener Tweener_DoMoveLoop_hightLight = null;
        private Tweener Tweener_DoMoveLoop_hightLight_sub = null;
        private Tweener Tweener_DoRotationLoop_hightLight = null;
        private Tweener Tweener_DoRotationLoop_hightLight_sub = null;
        private Tweener Tweener_DoScaleLoop_hightLight = null;
        private Tweener Tweener_DoFadeLoop_hightLight = null;
        private List<Tweener> m_tweenerList_Click ;
        private List<Tweener> m_tweenerList_normal;
        private List<Tweener> m_tweenerList_hightLight;
        private List<Tweener> m_pauseForPlay;
        private CanvasGroup m_canvasGroup;
 

        private CanvasGroup canvasGroup
		{
			get
			{
				if(m_canvasGroup == null)
				{
					m_canvasGroup = GetComponent<CanvasGroup>();
					if (m_canvasGroup == null)
						m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
				}
				return m_canvasGroup;
			}
		}
		#endregion 动画系统相关属性 结束

		#region 颜色置灰
		private bool colorGray;
		public bool ColorGray
		{
			get
			{
				return colorGray;
			}
			set
			{
				if (colorGray == value)	return;
				colorGray = value;
				ButtonColorGray(colorGray);
			}
		}
		#endregion
		#endregion 运行时属性定义 结束

		#region 运行时函数定义
		#region ======运行时函数定义 Public部分
		// 触发所有注册的点击事件！
		public virtual void OnPointerClick(PointerEventData eventData)
        {
            //GameLog.Info("不是报错===========OnPointerClick==============="+ gameObject.name);
            if (eventData.button != PointerEventData.InputButton.Left)
                return;
            if (!IsActive() || !IsInteractable() || !IsCanClick(this.gameObject.name))
                return;
            // 不执行longPress则处理按钮事件，否则在OnPointerDown中继续处理press事件
            if(longPressState == LongPressState.over)
            {
                longPressState = LongPressState.empty; // 下次点击才会执行点击操作，这里只是pressover的抬起事件
            }else if (longPressState == LongPressState.empty)
            {
                // 执行按钮点击操作
                ExecuteButtonClick();
            }
        }

        private bool IsCanClick(string name)
        {
            if (lastClickButtonName != name)
            {
                float passedTime = Time.realtimeSinceStartup - oneButtonLastClickTime;
                if (passedTime < diffButtonClickTime)
                {
                    return false;
                }
            }
            lastClickButtonName = name;
            oneButtonLastClickTime = Time.realtimeSinceStartup;
            return true;
        }

        /// <summary>
        /// 处理按下操作，用来处理长按事件 .
        /// </summary>
        /// <param name="eventData"></param>
        public sealed override void OnPointerDown(PointerEventData eventData)
        {
            //GameLog.LogError("OnPointerDown");
            base.OnPointerDown(eventData);
            if (useLongPress)
            {
                //新手引导期间  不允许长按
                if (GlobalFieldDefine.NewGuiding) return;

                // longPressWaitTime秒后如果抬起了鼠标则触发按钮点击操作，否则继续按着的话执行长按操作。
                GameTimer.RemoveUpdateListener(longPressTimeCheckEventGUID);
                longPressTimeCheckEventGUID = 0;
                longPressTimeCheckEventGUID = GameTimer.AddTimeUpdateListenerDepend(longPressWaitTime, 1, TimeType.scaledTime, gameObject,(e) =>
                {
                    // 时间到，如果还按下则触发长按操作，否则抬起后将触发按钮点击/双击事件
                    if (IsPressed() && useLongPress && onLongPress != null)
                    {
                        eventData.pointerDrag = null;
                        longPressState = LongPressState.running;
                        GameTimer.RemoveUpdateListener(longPressTimeCallBackEventGUID);
                        longPressTimeCallBackEventGUID = GameTimer.AddTimeUpdateListenerDepend(longPressEachCallbackTime, -1, TimeType.scaledTime, gameObject ,onLongPress);
                    }
                    else
                    {
                        longPressState = LongPressState.empty;
                    }
                });
            }
            else
            {
                longPressState = LongPressState.empty;
            }
            // 抛出事件
            if (OnPressDown != null)
                OnPressDown.Invoke();
        }

        /// <summary>
        /// 处理抬起操作，用来处理长按事件 .
        /// </summary>
        /// <param name="eventData"></param>
        public sealed override void OnPointerUp(PointerEventData eventData)
        {
            //GameLog.LogError("OnPointerUp");
            //新手引导期间  不允许长按
            if (GlobalFieldDefine.NewGuiding) return;
            
            base.OnPointerUp(eventData);
            if(longPressTimeCheckEventGUID != 0)
            {
                GameTimer.RemoveUpdateListener(longPressTimeCheckEventGUID);
                longPressTimeCheckEventGUID = 0;
            }
            
            if (!IsPressed() && longPressTimeCallBackEventGUID != 0)
            {
                GameTimer.RemoveUpdateListener(longPressTimeCallBackEventGUID);
                longPressTimeCallBackEventGUID = 0;
                longPressState = LongPressState.over;
            }
            // 抛出事件
            if (OnPressUp != null)
                OnPressUp.Invoke();
        }


        //特殊情况打断长按操作，手动执行
        public void BreakLongPressEvent()
        {
            if (longPressTimeCallBackEventGUID > 0)
            {
                GameTimer.RemoveUpdateListener(longPressTimeCallBackEventGUID);
                longPressTimeCallBackEventGUID = 0;
                longPressState = LongPressState.over;
            }
        }

        /// <summary>
        /// Executes the button click by playing the button sound (if set), starting the OnClick animation (if enabled) and sending the ButtonClick and GameEvents to the UIManager
        /// 触发按钮点击事件，播放音效，开始OnClick动画
        /// </summary>
        /// 
        public void ExecuteButtonClick()
        {
            if (!GlobalFieldDefine.CanClick) {
                GameLog.Info("全局不能点击   ！！！！！！");
                return;
            }
            
            //引导阶段屏蔽 点击到的其他物体
            if (GlobalFieldDefine.NewGuiding)
            {
                // GameLog.Info("<color=#CF59EF>新手引导（状态）  按钮点击  按钮名字: " + this.gameObject.name + "  instanceID: " + this.gameObject.GetInstanceID() + "  time:" + Time.time  + "</color>");
                //bool isIgnore = HotFix_Project.GameGuideManager.Inst.IgnoreOtherObjClick(this.gameObject);
                bool isIgnore = HotfixUtils.Inst.IgnoreOtherObjClick(this.gameObject.GetInstanceID());
                if (isIgnore) return;
            } else {
                // GameLog.Info("<color=#CF59EF>新手引导(非新手状态)  按钮点击  按钮名字: " + this.gameObject.name + "  instanceID: " + this.gameObject.GetInstanceID() + "  time:" + Time.time + "</color>");
            }

            //// 在鼠标或者手指抬起的时候才会触发press，并调用这里的ExecuteButtonClick，此时才回去播放声音和动画，不应该在pressed按下的时候就去播放！
            //PlaySound();
            //StopOnClickAnimations();
            //StartOnClickAnimations();
            if (Time.timeScale < 1) // 这里比较特殊，当timescale == 0的时候我们希望UI动画能够正常播放！并能正常触发事件！
            {
                InvokeOnClickListener();
            }
            else
            {
                if (GetOnClickAnimationsDuration != 0&&ClickDurationTime > Time.time)
                {
                    return;
                }
  
                if (onClickCoroutine > 0)
                {
                    GameTimer.RemoveUpdateListener(onClickCoroutine);
                    onClickCoroutine = -1;
                }

                if (GetOnClickAnimationsDuration == 0)
                {
                    ClickDurationTime = 0;
                    InvokeOnClickListener();
                }                 
                else
                {
                    ClickDurationTime = Time.time + GetOnClickAnimationsDuration;
                    onClickCoroutine = GameTimer.AddTimeUpdateListenerDepend(GetOnClickAnimationsDuration, 1, TimeType.scaledTime, gameObject, (e) =>
                       {
                          
                           e.StopAndRemove();
                           if(BeforOnClick != null)
                           {
                               BeforOnClick.Invoke();
                           }
                           if ((onClick != null || onClick2!=null) && isCanClick())
                           {
                               string strName = this.gameObject.name;
                               // 在鼠标或者手指抬起的时候才会触发press，并调用这里的ExecuteButtonClick，此时才回去播放声音和动画，不应该在pressed按下的时候就去播放！
                               PlaySound();
                               StopOnClickAnimations();
                               StartOnClickAnimations();

                               int instanceID = this.gameObject.GetInstanceID();
                               onClick?.Invoke();
                               onClick2?.Invoke(this);
                               //onClick方法调用之后  this.gameObject可能已经被销毁了 用id来判断
                               if (GlobalFieldDefine.NewGuiding) {
                                   HotfixUtils.Inst.SendGuideBtnEvent(instanceID);
                               }
                              HotfixUtils.Inst.SendWeakGuideBtnEvent(instanceID);
                           }
                       });
                }
            }
        }

        private bool isCanClick()
        {
            if (allowMultipleClicks)
            {
                return true;
            }
            float time = Time.time - BeforClickTime;
            if (time > disableButtonInterval)
            {
                BeforClickTime = Time.time;
                return true;
            }
            else
            {
                return false;
            }      
        }

        /// <summary>
        /// OnClick动画播放完毕后触发UI的按钮点击监听
        /// </summary>
        public void InvokeOnClickListener()
        {
            if (onClickCoroutine > 0)
            {
                GameTimer.RemoveUpdateListener(onClickCoroutine);
                onClickCoroutine = -1;
            }
            // 双击功能没开启直接触发单击
            if (!useDoubleClick)
            {
                string strName = this.gameObject.name;
                if (BeforOnClick != null) BeforOnClick();
                if ((onClick != null || onClick2!=null) && isCanClick())
                {
                    // 在鼠标或者手指抬起的时候才会触发press，并调用这里的ExecuteButtonClick，此时才回去播放声音和动画，不应该在pressed按下的时候就去播放！
                    PlaySound();
                    StopOnClickAnimations();
                    StartOnClickAnimations();

                    int instanceID = this.gameObject.GetInstanceID();

                    onClick?.Invoke();
                    onClick2?.Invoke(this);
                    //onClick方法调用之后  this.gameObject可能已经被销毁了 用id来判断
                    if (GlobalFieldDefine.NewGuiding)
                    {
                        HotfixUtils.Inst.SendGuideBtnEvent(instanceID);
                    }
                    HotfixUtils.Inst.SendWeakGuideBtnEvent(instanceID);
                }
                else
                { 
                     //HotfixUtils.Inst.NoticeMsg("点击过快，请稍候再试");
                }
            }
            else
            {
                IsDoblelClick(); // 判断是否是双击
            }
        }

        // 判断是否是双击,现在是双击不在触发单击事件，但是单击事件要等到双击间隔结束后才会被触发，这里是等0.2秒才会触发单击 
        private void IsDoblelClick()
        {
            if (clickedTime <=0)
            {
                clickedTime = Time.realtimeSinceStartup;
                // 0.3秒后如果强制重置回-1.0f ,不管是否触发了双击操作，这样可以保证长时间未点击或者中间穿插单击造成的顺序错乱。
                GameTimer.AddTimeUpdateListenerDepend(doubleClickTime, 1, TimeType.scaledTime,gameObject,(e) =>
                {
                    // 超时，触发单击 , 否则 在下面 else代码段中触发双击
                    if (clickedTime > -1.0f)
                    {
                        if(BeforOnClick != null) BeforOnClick();
                        if ((onClick != null || onClick2!=null) && isCanClick())
                        {
                            // 在鼠标或者手指抬起的时候才会触发press，并调用这里的ExecuteButtonClick，此时才回去播放声音和动画，不应该在pressed按下的时候就去播放！
                            PlaySound();
                            StopOnClickAnimations();
                            StartOnClickAnimations();

                            int instanceID = this.gameObject.GetInstanceID();
                            onClick?.Invoke();
                            onClick2?.Invoke(this);
                            //onClick方法调用之后  this.gameObject可能已经被销毁了 用id来判断
                            if (GlobalFieldDefine.NewGuiding)
                            {
                                HotfixUtils.Inst.SendGuideBtnEvent(instanceID);
                            }
                            HotfixUtils.Inst.SendWeakGuideBtnEvent(instanceID);

                        }
                        clickedTime = -1.0f;
                    }
                    e.StopAndRemove();
                });
            }
            else
            {
                // 距离上次点击的时间
                float passedTime = Time.realtimeSinceStartup - clickedTime;
                if (passedTime <= doubleClickTime)
                    if (onDoubleClick != null)
                        onDoubleClick(); // 触发双击操作
                    else {
                        if (BeforOnClick != null) BeforOnClick();
                        if ((onClick != null || onClick2!=null) && isCanClick())
                        {
                            // 在鼠标或者手指抬起的时候才会触发press，并调用这里的ExecuteButtonClick，此时才回去播放声音和动画，不应该在pressed按下的时候就去播放！
                            PlaySound();
                            StopOnClickAnimations();
                            StartOnClickAnimations();

                            int instanceID = this.gameObject.GetInstanceID();
                            onClick?.Invoke();
                            onClick2?.Invoke(this);
                            //onClick方法调用之后  this.gameObject可能已经被销毁了 用id来判断
                            if (GlobalFieldDefine.NewGuiding)
                            {
                                HotfixUtils.Inst.SendGuideBtnEvent(instanceID);
                            }
                            HotfixUtils.Inst.SendWeakGuideBtnEvent(instanceID);

                        }
                    }
                    
                // 双击结束重置时间
                clickedTime = -1.0f;
            }
        }
        
        /// <summary>
        /// OnClickAnimations 至少有一个动画效果（位移，缩放，旋转）才返回True，否则返回False 
        /// </summary>
        public bool AreOnClickAnimationsEnabled
        {
            get
            {
                if (onClickAnimationSettings.punchPositionEnabled) return true;
                else if (onClickAnimationSettings.punchRotationEnabled) return true;
                else if (onClickAnimationSettings.punchScaleEnabled) return true;
                else return false;
            }
        }
        /// <summary>
        /// HighlightedAnimations 至少有一个动画效果（位移，缩放，旋转）才返回True，否则返回False 
        /// </summary>
        public bool AreHighlightedAnimationsEnabled
        {
            get
            {
                if (highlightedAnimationSettings.moveLoop.enabled) return true;
                else if (highlightedAnimationSettings.rotationLoop.enabled) return true;
                else if (highlightedAnimationSettings.scaleLoop.enabled) return true;
                else if (highlightedAnimationSettings.fadeLoop.enabled) return true;
                else return false;
            }
        }

        /// <summary>
        /// 开始播放onClick动画
        /// </summary>
        public void StartOnClickAnimations()
        {
            if (AreOnClickAnimationsEnabled == false)
                return;
            DoStartOnClickAnimations(rectTransform, initialData, onClickAnimationSettings);
        }
        /// <summary>
        /// 停止播放onClick动画
        /// </summary>
        public void StopOnClickAnimations()
        {
            DoStopOnClickAnimations();
        }
        
        /// <summary>
        /// 开始播放Normal动画
        /// </summary>
        public void StartNormalStateAnimations()
        {
            if (AreNormalAnimationsEnabled == false)
                return;
            DoStartButtonLoopsAnimations(normalAnimationSettings);
        }

        /// <summary>
        /// 停止播放Normal动画
        /// </summary>
        public void StopNormalStateAnimations()
        {
            if (AreNormalAnimationsEnabled == false)
                return;
            DoStopButtonLoopsAnimations(true);
        }
        /// <summary>
        /// 开始播放“选中高亮”动画
        /// </summary>
        public void StartHighlightedStateAnimations()
        {
            if (AreHighlightedAnimationsEnabled == false)
                return;
            DoStartButtonLoopsAnimations(highlightedAnimationSettings);
        }
        /// <summary>
        /// 停止播放“选中高亮”动画
        /// </summary>
        public void StopHighlightedSteateAnimations()
        {
            if (AreHighlightedAnimationsEnabled == false)
                return;
            DoStopButtonLoopsAnimations(false);
        }

        // 暂停或者恢复UI动画,  注意: 暂停动画和停止动画接口是不同的！
        public void PauseAndPlayUIAnim(bool isPause)
        {
            if (isPause)
            {
                if (m_pauseForPlay.Count > 0) return; // 如果隐藏队列不为空，先跳过处理，出现这种情况可能是多次调用了本函数 sispause = true
                GameUIAnimator.TweenerListToDo(m_tweenerList_Click, TweenerListToDoType.pauseForPlay, m_pauseForPlay);
                GameUIAnimator.TweenerListToDo(m_tweenerList_hightLight, TweenerListToDoType.pauseForPlay, m_pauseForPlay);
                GameUIAnimator.TweenerListToDo(m_tweenerList_normal, TweenerListToDoType.pauseForPlay, m_pauseForPlay);
            }
            else
            {
                GameUIAnimator.TweenerListToDo(m_pauseForPlay, TweenerListToDoType.play);
                m_pauseForPlay.Clear(); //清空
            }
        }

        /// <summary>
        /// 返回当前RectTransfrom的属性，用来作为动画的参考值！
        /// </summary>
        private  void ResetGetInitialData()
        {
                initialData.startAnchoredPosition = startAnchoredPosition;
                initialData.startRotation = startRotation;//这里记录的是local信息
                initialData.startScale = startScale;
                initialData.startFadeAlpha = 1f;
                initialData.soundOn = GameUIAnimator.isSoundOn;
        }

        /// <summary>
        /// 返回点击动画所占用的最大时间 如果点击动画被禁用则，返回0; 最终时间 = 动画时间duration + 延迟时间delay，(平移，缩放，旋转）通用!
        /// </summary>
        public float GetOnClickAnimationsDuration
        {
            get
            {
                // 双击 不需要等待click动画结束，也直接返回0.
                if (AreOnClickAnimationsEnabled == false || useDoubleClick == true)
                    return 0;

                return Mathf.Max(
                    onClickAnimationSettings.punchPositionDuration + onClickAnimationSettings.punchPositionDelay,
                    onClickAnimationSettings.punchRotationDuration + onClickAnimationSettings.punchRotationDelay,
                    onClickAnimationSettings.punchScaleDuration + onClickAnimationSettings.punchScaleDelay);
            }
        }

        /// <summary>
        /// 只要normalAnimationSettings配置中有一个开启就返回true
        /// </summary>
        public bool AreNormalAnimationsEnabled
        {
            get
            {
                if (normalAnimationSettings.moveLoop.enabled) return true;
                else if (normalAnimationSettings.rotationLoop.enabled) return true;
                else if (normalAnimationSettings.scaleLoop.enabled) return true;
                else if (normalAnimationSettings.fadeLoop.enabled) return true;
                else return false;
            }
        }
        #endregion 运行时函数定义 Public部分 结束

        #region ======运行时函数定义 private和protected 部分
        // 初始化函数
        protected sealed override void Awake()
        {
            base.Awake();
            m_tweenerList_Click = new List<Tweener>(4);
            m_tweenerList_normal = new List<Tweener>(4);
            m_tweenerList_hightLight = new List<Tweener>(4);
            m_pauseForPlay = new List<Tweener>(4);
            rectTransform = GetComponent<RectTransform>();
            //disableInterval = new WaitForSeconds(disableButtonInterval);
            // 设置按钮动画所需数据
            startAnchoredPosition = rectTransform.anchoredPosition;
            startRotation = rectTransform.localRotation.eulerAngles;//这里是local信息
            startScale = rectTransform.localScale;
            ResetGetInitialData();
        }

        // 开始
        protected sealed override void Start()
        {
            base.Start();
            StartNormalStateAnimations(); // 初始化完毕，播放Normal动画
        }
        



        /// <summary>
        /// 按钮状态发生变化时的操作，用来播放音效，动画等！
        /// </summary>
        /// <param name="state"></param>
        /// <param name="instant"></param>
        protected sealed override void DoStateTransition(SelectionState state, bool instant)
        {
            //GameLog.Info("DoStateTransition = " + state);
            base.DoStateTransition(state, instant);
            // 编辑器下回触发这些回调，非运行状态下，跳过
            if (!Application.isPlaying )
                return;
            //GameLog.Info("DoStateTransition ..... " + gameObject.name + " , " + state + " instant = " + instant);
            // 判断是否是第一次初始化状态，如果是则跳过！Normal动画在Start最后进行播放！
            if (!instant)
            {
                if (state == SelectionState.Highlighted)
                {
                    StopNormalStateAnimations();
                    //StopOnClickAnimations(); //click动画暂时不stop掉，因为鼠标抬起触发click后直接切换到hightlighted状态了
                    StartHighlightedStateAnimations();
                }
                else if(state == SelectionState.Normal)
                {
                    StopHighlightedSteateAnimations();
                    //StopOnClickAnimations();//click动画暂时不stop掉，因为鼠标抬起触发click后直接切换到hightlighted状态了
                    StartNormalStateAnimations();
                }
                else if(state == SelectionState.Pressed)
                {
                    StopNormalStateAnimations();
                    StopHighlightedSteateAnimations();
                    //StopOnClickAnimations();//click动画暂时不stop掉，因为鼠标抬起触发click后直接切换到hightlighted状态了
                }
                else if(state == SelectionState.Disabled)
                {
                    StopNormalStateAnimations();
                    StopHighlightedSteateAnimations();
                }
            }
        }


        // 删除GameImage的时候回调,判断是否有Button组件在
        protected sealed override void OnDestroy()
        {
            base.OnDestroy();
#if UNITY_EDITOR
            if (!Application.isPlaying)
                DoDestroyInEditor();
            else
#endif
            {
                DoDestroyAtRunTime();
            }
        }

        // 运行时Destory操作
        private void DoDestroyAtRunTime()
        {
            // 清除所有监听事件
            BeforOnClick = null;
            onClick = null;
            onClick2 = null;
            onLongPress = null;
            OnPressDown = null;
            OnPressUp = null;
            
            if (onClickCoroutine > 0)
            {
                GameTimer.RemoveUpdateListener(onClickCoroutine);
                onClickCoroutine = 0;
            }
            if(longPressTimeCallBackEventGUID > 0)
            {
                GameTimer.RemoveUpdateListener(longPressTimeCallBackEventGUID);
                longPressTimeCallBackEventGUID = 0;
            }
            // Kill所有动画
            KillAllAnim();
            // 清理回调列表
            m_tweenerList_Click.Clear();
            m_tweenerList_normal.Clear();
            m_tweenerList_hightLight.Clear();
            m_pauseForPlay.Clear();
        }

        // kill 所有 动画
        private void KillAllAnim()
        {
            GameUIAnimator.TweenerListToDo(m_tweenerList_Click, TweenerListToDoType.kill);
            GameUIAnimator.TweenerListToDo(m_tweenerList_normal, TweenerListToDoType.kill);
            GameUIAnimator.TweenerListToDo(m_tweenerList_hightLight, TweenerListToDoType.kill);

        }

        // 播放音效操作
        private void PlaySound()
        {
            //GameLog.Info("PlaySound");
            GameAudio.playAudio(soundID);
        }
		#region 这里针对启用禁用按钮做了些特殊操作
        /// <summary>
        /// 设置置灰色按钮信息
        /// </summary>
        /// <param name="gray"></param>
		private void ButtonColorGray(bool gray = true)
		{
            if (GrayRoot!=null)
            {
                GrayRoot.SetActive(gray);
                //组件后面改动
                //if (gray)
                //{
                //    GetComponent<GameImage>().color = new Color(255, 255, 255, 0);
                //}
                //else 
                //{
                //    GetComponent<GameImage>().color = new Color(255, 255, 255, 255);
                //}
            }
        }
        #endregion
		#region BUTTON ANIMATIONS

		#region OnClick Animations
		/// <summary>
		/// 开始播放GameButton的点击动画
		/// </summary>
		/// <param name="rectTransform"></param>
		/// <param name="initialData"></param>
		/// <param name="onClickAnimSettings"></param>
		private  void DoStartOnClickAnimations(RectTransform rectTransform, GameUIAnimator.InitialData initialData, GameUIAnimationManager.OnClickAnimations onClickAnimSettings)
        {
            // 如果已经初始化过了则直接播放动画
            if(m_tweenerList_Click.Count>0)
            {
                GameUIAnimator.TweenerListToDo(m_tweenerList_Click, TweenerListToDoType.restart);
                return;
            }

            // 第一次初始化
            if (onClickAnimSettings.punchPositionEnabled)
            {
                Tweener_OnClick_Pos = rectTransform.DOPunchAnchorPos(onClickAnimSettings.punchPositionPunch, onClickAnimSettings.punchPositionDuration, onClickAnimSettings.punchPositionVibrato, onClickAnimSettings.punchPositionElasticity, onClickAnimSettings.punchPositionSnapping)
                    .SetDelay(onClickAnimSettings.punchPositionDelay)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    .OnComplete(() =>
                    {
                        rectTransform.DOAnchorPos3D(initialData.startAnchoredPosition, 0.1f).Play();
                    })
                    .SetAutoKill(false)
                    .Play();
                m_tweenerList_Click.Add(Tweener_OnClick_Pos);
            }

            if (onClickAnimSettings.punchRotationEnabled)
            {
                Tweener_OnClick_Rota = rectTransform.DOPunchRotation(onClickAnimSettings.punchRotationPunch, onClickAnimSettings.punchRotationDuration, onClickAnimSettings.punchRotationVibrato, onClickAnimSettings.punchPositionElasticity)
                        .SetDelay(onClickAnimSettings.punchRotationDelay)
                        .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                        .OnComplete(() =>
                        {
                            //rectTransform.DORotate(initialData.startRotation, 0.1f).Play();//这里是世界坐标的旋转，这与startRotation保存的local信息是不对应的
							rectTransform.DOLocalRotate(initialData.startRotation, 0.1f).Play();//这是local信息
                        })
                        .SetAutoKill(false)
                        .Play();
                m_tweenerList_Click.Add(Tweener_OnClick_Rota);
            }

            if (onClickAnimSettings.punchScaleEnabled)
            {
                Tweener_OnClick_Scale = rectTransform.DOPunchScale(onClickAnimSettings.punchScalePunch, onClickAnimSettings.punchScaleDuration, onClickAnimSettings.punchScaleVibrato, onClickAnimSettings.punchScaleElasticity)
                        .SetDelay(onClickAnimSettings.punchScaleDelay)
                        .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                        .OnComplete(() =>
                        {
                            rectTransform.DOScale(initialData.startScale, 0.1f).Play();
                        })
                        .SetAutoKill(false)
                        .Play();
                m_tweenerList_Click.Add(Tweener_OnClick_Scale);
            }
        }

        /// <summary>
        /// 停止播放GameButton的点击动画
        /// </summary>
        /// <param name="rectTransform"></param>
        /// <param name="initialData"></param>
        /// <param name="onClickAnimSettings"></param>
        private void DoStopOnClickAnimations()
        {
            // 停止掉OnClick动画，不可以kill，准备下次点击重用这些动画！
            GameUIAnimator.TweenerListToDo(m_tweenerList_Click, TweenerListToDoType.pause);
        }
        #endregion

        #region Normal and Highlighted Animations
        /// <summary>
        /// Starts button loop animations for an UIButton
        /// </summary>
        /// <param name="rectTransform">the target rect transform of the button</param>
        /// <param name="initialData">the initial rect transfrom data (used for reset and calibration)</param>
        /// <param name="animationSettings">the animation settings variable (normal or highlighted)</param>
        private  void DoStartButtonLoopsAnimations(GameUIAnimationManager.ButtonLoopsAnimations animationSettings)
        {
            if (animationSettings.moveLoop.enabled)
            {
                DoMoveLoop(animationSettings);
            }
            if (animationSettings.rotationLoop.enabled)
            {
                DoRotationLoop(animationSettings);
            }

            if (animationSettings.scaleLoop.enabled)
            {
                DoScaleLoop(animationSettings);
            }

            if (animationSettings.fadeLoop.enabled)
            {
                DoFadeLoop(animationSettings);
            }
        }

        /// <summary>
        /// Stops the button loops animations for a UIButton
        /// </summary>
        /// <param name="rectTransform"></param>
        /// <param name="initialData"></param>
        private  void DoStopButtonLoopsAnimations(bool isNormal)
        {
            // 先停止掉动画
            if(isNormal)
                GameUIAnimator.TweenerListToDo(m_tweenerList_normal, TweenerListToDoType.pause);
            else
                GameUIAnimator.TweenerListToDo(m_tweenerList_hightLight, TweenerListToDoType.pause);
        }
        #endregion Normal and Highlighted Animations 结束
        #region MoveLOOP
        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Move Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="moveLoop">Move loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="startAnchoredPosition">Start anchored position.</param>
        public void DoMoveLoop(GameUIAnimationManager.ButtonLoopsAnimations animationSettings)
        {
            GameUIAnimator.MoveLoop moveLoop = animationSettings.moveLoop;
            if (!moveLoop.enabled)
                return;

            // 先获取当前的Tweener
            Tweener tempTweener = null;
            Tweener tempTweener_sub = null;
            if (animationSettings.isNormal)
            {
                if(Tweener_DoMoveLoop_normal != null)
                    tempTweener = Tweener_DoMoveLoop_normal;
                if(Tweener_DoMoveLoop_normal_sub != null)
                    tempTweener_sub = Tweener_DoMoveLoop_normal_sub;
            }
            else
            {
                if(Tweener_DoMoveLoop_hightLight!=null)
                    tempTweener = Tweener_DoMoveLoop_hightLight;
                if(Tweener_DoMoveLoop_hightLight_sub != null)
                    tempTweener_sub = Tweener_DoMoveLoop_hightLight_sub;
            }
            
            // 判断是否已经初始化过了！
            if(tempTweener_sub != null)
            {
                if(tempTweener_sub.IsPlaying())
                {
                    tempTweener_sub.Pause();
                }
            }
            if(tempTweener != null)
            {
                tempTweener.Restart();
                // todo.... 触发start事件，包括播放音效等等！
                return;
            }

            // 初始化
            Vector3 animBeginPosition = new Vector3(initialData.startAnchoredPosition.x - moveLoop.movement.x,
                                        initialData.startAnchoredPosition.y - moveLoop.movement.y,
                                        initialData.startAnchoredPosition.z - moveLoop.movement.z);

            Vector3 animEndPosition = new Vector3(initialData.startAnchoredPosition.x + moveLoop.movement.x,
                                                   initialData.startAnchoredPosition.y + moveLoop.movement.y,
                                                   initialData.startAnchoredPosition.z + moveLoop.movement.z);

            if (moveLoop.loopType == LoopType.Yoyo)
            {
                tempTweener = rectTransform
                .DOAnchorPos(animBeginPosition, moveLoop.time / 2f, false)
                    .SetDelay(moveLoop.delay)
                    .SetEase(moveLoop.easeType)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    //.OnStart(() =>
                    //{
                    //    //GameLog.Info(this.name + "  DoMoveLoop.OnStart()");
                    //})
                    .OnComplete(() =>
                    {
                        // 判断是否初始化过了
                        if (tempTweener_sub != null)
                        {
                            tempTweener_sub.Restart();
                            return;
                        }
                        // 初始化
                        tempTweener_sub = rectTransform
                        .DOAnchorPos(animEndPosition, moveLoop.time, false)
                            .SetEase(moveLoop.easeType)
                            .SetLoops(moveLoop.loops, moveLoop.loopType)
                            .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                            //.OnComplete(() =>
                            //{
                            //    if (initialData.soundOn)
                            //        UIAnimator.PlaySound(moveLoop.soundAtFinishReference.soundName, initialData.soundOn);
                            //})
                            .SetAutoKill(false)
                            .Play();
                        // 缓存
                        if (animationSettings.isNormal)
                        {
                            Tweener_DoMoveLoop_normal_sub = tempTweener_sub;
                            m_tweenerList_normal.Add(Tweener_DoMoveLoop_normal_sub);
                        }
                        else
                        {
                            Tweener_DoMoveLoop_hightLight_sub = tempTweener_sub;
                            m_tweenerList_hightLight.Add(Tweener_DoMoveLoop_hightLight_sub);
                        }
                    })
                    .SetAutoKill(false)
                    .Play();
            }
            else
            {
                tempTweener = rectTransform
                .DOAnchorPos(moveLoop.movement, moveLoop.time, false)
                    .SetRelative(true)
                    .SetDelay(moveLoop.delay)
                    .SetLoops(moveLoop.loops, moveLoop.loopType)
                    .SetEase(moveLoop.easeType)
                    .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                    //.OnStart(() =>
                    //{
                    //    if (initialData.soundOn)
                    //        UIAnimator.PlaySound(moveLoop.soundAtStartReference.soundName, initialData.soundOn);
                    //})
                    //.OnComplete(() =>
                    //{
                    //    if (initialData.soundOn)
                    //        UIAnimator.PlaySound(moveLoop.soundAtFinishReference.soundName, initialData.soundOn);
                    //})
                    .SetAutoKill(false)
                    .Play();
            }
            // 初始化完毕后缓存tweener
            if (animationSettings.isNormal)
            {
                Tweener_DoMoveLoop_normal = tempTweener;
                m_tweenerList_normal.Add(Tweener_DoMoveLoop_normal);
            }
            else
            {
                Tweener_DoMoveLoop_hightLight = tempTweener;
                m_tweenerList_hightLight.Add(Tweener_DoMoveLoop_hightLight);
            }
            // 释放临时变量
            tempTweener = null;
            tempTweener_sub = null;
        }
        #endregion

        #region RotateLOOP
        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Rotation Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="rotationLoop">Rotation loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="initialData">Rect transform data.</param>
        public  void DoRotationLoop(GameUIAnimationManager.ButtonLoopsAnimations animationSettings)
        {
            GameUIAnimator.RotationLoop rotationLoop = animationSettings.rotationLoop;
            if (!rotationLoop.enabled)
                return;

            // 先获取当前的Tweener
            Tweener tempTweener = null;
            Tweener tempTweener_sub = null;
            if (animationSettings.isNormal)
            {
                if(Tweener_DoRotationLoop_normal != null)
                    tempTweener = Tweener_DoRotationLoop_normal;
                if(Tweener_DoRotationLoop_normal_sub != null)
                    tempTweener_sub = Tweener_DoRotationLoop_normal_sub;
            }
            else
            {
                if(Tweener_DoRotationLoop_hightLight != null)
                    tempTweener = Tweener_DoRotationLoop_hightLight;
                if(Tweener_DoRotationLoop_hightLight_sub != null)
                    tempTweener_sub = Tweener_DoRotationLoop_hightLight_sub;
            }

            // 判断是否已经初始化过了！
            if (tempTweener_sub != null)
            {
                if (tempTweener_sub.IsPlaying())
                {
                    tempTweener_sub.Pause();
                }
            }
            if (tempTweener != null)
            {
                tempTweener.Restart();
                // todo.... 触发start事件，包括播放音效等等！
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
                //tempTweener = rectTransform.DORotate(animBeginRotation, rotationLoop.time / 2f, RotateMode.Fast)////这里是世界坐标的旋转，这不可能得出正确的结果不对的
				tempTweener = rectTransform.DOLocalRotate(animBeginRotation, rotationLoop.time / 2f, RotateMode.Fast)//这是local信息
                   .SetDelay(rotationLoop.delay)
                   .SetEase(rotationLoop.easeType)
                   .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                   //.OnStart(() =>
                   //{
                   //    if (initialData.soundOn)
                   //        UIAnimator.PlaySound(rotationLoop.soundAtStartReference.soundName, initialData.soundOn);
                   //})
                   .OnComplete(() =>
                   {
                       // 判断是否初始化过了
                       if (tempTweener_sub != null)
                       {
                           tempTweener_sub.Restart();
                           return;
                       }
                       // 初始化
                       tempTweener_sub = rectTransform.DORotate(animEndRotation, rotationLoop.time, RotateMode.Fast)
                               .SetEase(rotationLoop.easeType)
                               .SetLoops(rotationLoop.loops, rotationLoop.loopType)
                               .SetUpdate(UpdateType.Normal, GameUIAnimator.isTimeScaleIndependent)
                               //.OnComplete(() =>
                               //{
                               //    if (initialData.soundOn)
                               //        UIAnimator.PlaySound(rotationLoop.soundAtFinishReference.soundName, initialData.soundOn);
                               //})
                               .SetAutoKill(false)
                               .Play();
                       // 缓存
                       if (animationSettings.isNormal)
                       {
                           Tweener_DoRotationLoop_normal_sub = tempTweener_sub;
                           m_tweenerList_normal.Add(Tweener_DoRotationLoop_normal_sub);
                       }
                       else
                       {
                           Tweener_DoRotationLoop_hightLight_sub = tempTweener_sub;
                           m_tweenerList_hightLight.Add(Tweener_DoRotationLoop_hightLight_sub);
                       }
                   })
                   .SetAutoKill(false)
                   .Play();
            }
            else
            {
                tempTweener = rectTransform.DORotate(rotationLoop.rotation, rotationLoop.time, RotateMode.FastBeyond360)
                  .SetRelative(true)
                  .SetDelay(rotationLoop.delay)
                  .SetLoops(rotationLoop.loops, rotationLoop.loopType)
                  .SetEase(rotationLoop.easeType)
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
                  .Play();
            }
            // 缓存
            if (animationSettings.isNormal)
            {
                Tweener_DoRotationLoop_normal = tempTweener;
                m_tweenerList_normal.Add(Tweener_DoRotationLoop_normal);
            }
            else
            {
                Tweener_DoRotationLoop_hightLight = tempTweener;
                m_tweenerList_hightLight.Add(Tweener_DoRotationLoop_hightLight);
            }
            // 清理临时变量
            tempTweener = null;
            tempTweener_sub = null;
        }
        #endregion

        #region ScaleLOOP
        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Scale Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="scaleLoop">Scale loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="initialData">Rect transform data.</param>
        public void DoScaleLoop(GameUIAnimationManager.ButtonLoopsAnimations animationSettings)
        {
            GameUIAnimator.ScaleLoop scaleLoop = animationSettings.scaleLoop;
            if (!scaleLoop.enabled)
                return;
            
            rectTransform.localScale = scaleLoop.min;

            // 先获取当前的Tweener
            Tweener tempTweener = null;
            if (animationSettings.isNormal)
            {
                if(Tweener_DoScaleLoop_normal != null)
                    tempTweener = Tweener_DoScaleLoop_normal;
            }
            else
            {
                if (Tweener_DoScaleLoop_hightLight != null)
                    tempTweener = Tweener_DoScaleLoop_hightLight;
            }

            // 判断是否已经初始化过了！
            if (tempTweener != null)
            {
                tempTweener.Restart();
                // todo.... 触发start事件，包括播放音效等等！
                return;
            }

            // 初始化
            tempTweener = rectTransform
                .DOScale(scaleLoop.max, scaleLoop.time)
                .SetDelay(scaleLoop.delay)
                .SetEase(scaleLoop.easeType)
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
               .Play();
            // 缓存
            if (animationSettings.isNormal)
            {
                Tweener_DoScaleLoop_normal = tempTweener;
                m_tweenerList_normal.Add(Tweener_DoScaleLoop_normal);
            }
            else
            {
                Tweener_DoScaleLoop_hightLight = tempTweener;
                m_tweenerList_hightLight.Add(Tweener_DoScaleLoop_hightLight);
            }
            // 清理
            tempTweener = null;
        }
        #endregion

        #region FadeLOOP
        /// <summary>
        /// This initialises and plays (if set to autoStart) the idle animation Fade Loop for a RectTransform with a PanelController component added to it.
        /// </summary>
        /// <param name="fadeLoop">Fade loop.</param>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="initialData">Rect transform data.</param>
        public void DoFadeLoop(GameUIAnimationManager.ButtonLoopsAnimations animationSettings)
        {
            GameUIAnimator.FadeLoop fadeLoop = animationSettings.fadeLoop;
            if (!fadeLoop.enabled)
                return;

            // 初始化
            canvasGroup.alpha = fadeLoop.max;
            canvasGroup.blocksRaycasts = true; //we do this so that we can click on the button
            
            // 先获取当前的Tweener
            Tweener tempTweener = null;
            if (animationSettings.isNormal)
            {
                if(Tweener_DoFadeLoop_normal != null)
                    tempTweener = Tweener_DoFadeLoop_normal;
            }
            else
            {
                if (Tweener_DoFadeLoop_hightLight != null)
                    tempTweener = Tweener_DoFadeLoop_hightLight;
            }

            // 判断是否已经初始化过了！
            if (tempTweener != null)
            {
                tempTweener.Restart();
                // todo.... 触发start事件，包括播放音效等等！
                return;
            }
            
            tempTweener = canvasGroup
                .DOFade(fadeLoop.min, fadeLoop.time)
                    .SetDelay(fadeLoop.delay)
                    .SetEase(fadeLoop.easeType)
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
                    .Play();
            // 缓存
            if (animationSettings.isNormal)
            {
                Tweener_DoFadeLoop_normal = tempTweener;
                m_tweenerList_normal.Add(Tweener_DoFadeLoop_normal);
            }
            else
            {
                Tweener_DoFadeLoop_hightLight = tempTweener;
                m_tweenerList_hightLight.Add(Tweener_DoFadeLoop_hightLight);
            }
            // 清理
            tempTweener = null;
        }
        #endregion
        #endregion BUTTON ANIMATIONS 结束
        #endregion ======运行时函数定义 private和protected 部分  结束


            #endregion 运行时函数定义 结束
            #endregion  运行时使用的 脚本内容 结束
        }
}

