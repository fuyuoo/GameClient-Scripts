using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine.Pool;

namespace GameFramework.Logic
{
    // 1:GameButton
    [Serializable]
    [InlineProperty]
    public class GameButtonData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string btnDes;
#endif
		public GameButton btn;
    }

    // 2:GameImage
    [Serializable]
    [InlineProperty]
    public class GameImageData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string iamgeDes;
#endif
		public GameImage image;
    }

    // 3:GameToggle
    [Serializable]
    [InlineProperty]
    public class GameToggleData
    {
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string toggleDes;
#endif
		public GameToggle toggle;
    }

    // 4:ToggleGroup
    [Serializable]
    [InlineProperty]
    public class ToggleGroupData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string togglegroupDes;
#endif
		public ToggleGroup togglegroup;
    }

    // 5:InputField
    [Serializable]
    [InlineProperty]
    public class GameInputFieldData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string inputFiledDes;
#endif
		public GameInputField inputFiled;
    }

    // 6:Slider
    [Serializable]
    [InlineProperty]
    public class GameSliderData
    {
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string sliderDes;
#endif
		public GameSlider slider;
    }

    // 7:GameText
    [Serializable]
    [InlineProperty]
    public class GameTextData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string textDes;
#endif
		public GameText text;
    }

//     // 7+:HyperText
//     [Serializable]
//     [InlineProperty]
//     public class HyperTextData
//     {
// #if UNITY_EDITOR
//         [GUIColor(0, 1, 0)]
//         [LabelText("注释")]
//         public string textDes;
// #endif
//         public HyperText text;
//     }


    // 8:GameUIAnimationElement
    [Serializable]
    [InlineProperty]
    public class GameUIAnimationElementData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string animationDes;
#endif
		public GameUIAnimationElement animation;
    }

    // 9:GridLayoutGroup
    [Serializable]
    [InlineProperty]
    public class GridLayoutGroupData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string gridLayoutGroupDes;
#endif
		public GridLayoutGroup gridLayoutGroup;
    }

    // 10:EnhancedScroller
    [Serializable]
    [InlineProperty]
    public class EnhancedScrollerData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string enhancedScrollerDes;
#endif
		public EnhancedScroller enhancedScroller;
    }

    // 11:GameObject
    [Serializable]
    [InlineProperty]
    public class GameObjectData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string objDes;
#endif
		public GameObject obj;
    }

    // 12:GameScrollRect
    [Serializable]
    [InlineProperty]
    public class GameScrollRectData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string gsrDes;
#endif
		public GameScrollRect gsr;
    }

    // 13:ProsBar
    [Serializable]
    [InlineProperty]
    public class GameProsBarData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string prosBarDes;
#endif
		public GameProsBar prosBar;
    }

    // 14:Int
    [Serializable]
    [InlineProperty]
    public class IntData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string intDes;
#endif
		public int intValue;
    }
    // 15:Float
    [Serializable]
    [InlineProperty]
    public class FloatData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string floatDes;
#endif
		public float floatValue;
    }
    // 16:String
    [Serializable]
    [InlineProperty]
    public class StringData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string stringDes;
#endif
		public string stringValue;
    }

    // 17:BaseUICom
    [Serializable]
    [InlineProperty]
    public class BaseUIComData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        public string baseUIComDes;
#endif
		public BaseUICom baseUICom;
    }

    // 18:CustomCom
    [Serializable]
    [InlineProperty]
    public class CustomComData
	{
#if UNITY_EDITOR
		[GUIColor(0, 1, 0)]
        [LabelText("注释")]
        //[DisableInEditorMode]
        [DisableInPlayMode]
        public string customComDes;
#endif

        [ValueDropdown("ComList")]
        public UnityEngine.Object CustomCom;

#if UNITY_EDITOR
		public GameObject obj;

		private UnityEngine.Object[] comList;
        private UnityEngine.Object[] ComList
        {
            get
            {
                if (null != obj)
                {
                    Component[] cs = obj.GetComponents<Component>();
                    int len = cs.Length;
                    comList = new UnityEngine.Object[len];
                    for (int i = 0; i < len; i++)
                    {
                        comList[i] = cs[i];
                    }
                    if (null != CustomCom)
                    {
                        string typeName = CustomCom.GetType().ToString();
                        int lastindex = typeName.LastIndexOf('.');
                        string shortTypeName = typeName.Remove(0, lastindex + 1);
                        //customComDes = obj.name + "_" + shortTypeName;
                    }
                    else
                    {
                        //customComDes = "请选择类型";
                    }
                }
                else
                {
                    CustomCom = null;
                    comList = new UnityEngine.Object[1] { null };
                    //customComDes = "";
                }
                return comList;
            }
        }
#endif
	}


	[DisallowMultipleComponent]
	public partial class UIBinder : MonoBehaviour
    {
        #region ============ 运行时脚本 =========================
        [FoldoutGroup("UI动画绑定", order: 1)]
        [LabelText("In动画结束后是否自动播放Out动画")]
        [LabelWidth(200)]
        public bool isAutoPlayOutAnim;
        [FoldoutGroup("UI动画绑定", order: 1)]
        [LabelText("In动画结束等待多久播放Out动画/秒")]
        [SuffixLabel("s", Overlay = true)]
        [LabelWidth(200)]
        public float autoPlayOutAnimWaitTime;
        //[LabelText("UI：")]
        //[LabelWidth(55)]
        //[PropertyOrder(-2)]
        //public string UIName;
        // UI的名称
        [HideInInspector]
        public string UIName { get; set; }
        [LabelText("逻辑脚本：")]
        [LabelWidth(55)]
        [PropertyOrder(-2)]
        public string LogicFileName;
        #region UI动画相关
        // UI下的IN动画组件 , 用来统计UI当前所有的In动画是否都播放完毕了！以便进行后续回调操作！
        [FoldoutGroup("UI动画绑定", false)]
        //[HideInPlayMode]
        //[ReadOnly]
        [SerializeField]
        private List<GameUIAnimationElement> InAnimList;
        // UI下的Loop动画组件, 现在只用在了暂停UI动画功能上！
        [FoldoutGroup("UI动画绑定", false)]
        [HideInPlayMode]
        //[ReadOnly]
        [SerializeField]
        private List<GameUIAnimationElement> LoopAnimList;
        // UI下的Out动画组件，用来统计UI当前所有的Out动画是否都播放完毕了！以便进行后续回调操作！
        [FoldoutGroup("UI动画绑定", false)]
        //[HideInPlayMode]
        //[ReadOnly]
        [SerializeField]
        private List<GameUIAnimationElement> OutAnimList;
        // 子系统动画播放完毕，引用计数
        private int subInAnimCount = 0;
        private int subOutAnimCount = 0;
        // 退出动画播放完毕后的回调通知
        private List<Action<string>> m_OnOutAnimCompleteCallBackList;
        // 进入动画播放完毕后的回调通知
        private List<Action<string>> m_OnInAnimCompleteCallBackList;
        // 子动画，进入动画，播放完毕的回调
        private Action subInAnimCompletCallback;
        private Action subOutAnimCompletCallback;
        // UI 下的 Button动画 , 现在只用在了暂停UI动画功能上！
        private List<GameButton> gameBtnList;
        private long waitToAutoPlayOutAnimTimerGUID = 0;
        #endregion

        #region === UI 热更逻辑相关定义 =====

        protected Type UILogicType;
        System.Reflection.MethodInfo AwakeMethod;
        System.Reflection.MethodInfo StartMethod;
        protected System.Reflection.MethodInfo UpdateMethod;
        System.Reflection.MethodInfo DestroyMethod;

        public object UILogicInst;

        #endregion
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game Button 【按钮控件】")]
        public GameButtonData[] GameButtonList = new GameButtonData[0]; // GameButton 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game Image  【图片控件】")]
        public GameImageData[] GameImageList = new GameImageData[0]; // GameImage 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game Toggle 【单选/多选按钮控件】")]
        public GameToggleData[] GameToggleList = new GameToggleData[0]; // GameToggle 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Toggle Group 【单选/多选按钮组控件】")]
        public ToggleGroupData[] ToggleGroupList = new ToggleGroupData[0]; // ToggleGroup 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game Input Field【文本输入控件】")]
        public GameInputFieldData[] GameInputFieldList = new GameInputFieldData[0]; // GameInputField 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game Slider【进度条组件】")]
        public GameSliderData[] GameSliderList = new GameSliderData[0]; // GameSlider 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game Text 【文本控件】")]
        public GameTextData[] GameTextList = new GameTextData[0]; // GameText 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        // [LabelText("Hyper Text 【带有图标和链接的富文本控件】")]
        // public HyperTextData[] HyperTextList = new HyperTextData[0]; // HyperText 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game UI Animation Element 【UI动画组件】")]
        public GameUIAnimationElementData[] GameUIAnimElementList = new GameUIAnimationElementData[0]; // UI Animation 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Grid Layout Group 【Grid 布局 组件】")]
        public GridLayoutGroupData[] GridLayoutGroupList = new GridLayoutGroupData[0];// GridLayoutGroup 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("EnhancedScroller 【滑动列表对象】")]
        public EnhancedScrollerData[] EnhancedScrollerList = new EnhancedScrollerData[0];// EnhancedScroller 组
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("GameObject 【游戏Obj对象】")]
        public GameObjectData[] GameObjectList = new GameObjectData[0];// GameObject 组       
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("GameScrollRect 【游戏ScrollView对象】")]
        public GameScrollRectData[] GameScrollRectList = new GameScrollRectData[0];// GameScrollRect 组   

        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Game ProsBar【滑动条组件】")]
        public GameProsBarData[] GameProsBarList = new GameProsBarData[0]; // GameProsBar 组

        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Int【整形】")]
        public IntData[] IntList = new IntData[0]; // int 组

        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("Float【浮点型】")]
        public FloatData[] FloatList = new FloatData[0]; // float 组

        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("string【字符串】")]
        public StringData[] StringList = new StringData[0]; // string 组

        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("CustomCom【自定义组件】")]
        public CustomComData[] CustomList = new CustomComData[0]; // custom 组

        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("CustomComArray【自定义组件数组(仅会自动生成列表，仅限于遍历，慎用)】")]
        public CustomComData[] CustomListArray = new CustomComData[0]; // customArray 组

        // BaseUICom组件定义放放到最后一个。
        [FoldoutGroup("UI控件绑定", false)]
        [ListDrawerSettings(DraggableItems = false, ShowPaging = false)]
        [LabelText("BaseUICom 【UI子组件】")]
        [Tooltip("这里用来绑定需要动态创建或者复杂结构的Prefab，例如邮件列表中的邮件单元格，背包中的物品格，商城中的物品格")]
        public BaseUIComData[] UIComList = new BaseUIComData[0];// UICom 组

        /// <summary>
        /// 获取UI的逻辑脚本对象 例如：UI_xxx_Logic
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetUILogic<T>() where T : BaseUILogic
        {
            if (UILogicInst == null)
            {
                var fullName = typeof(T).FullName;
                //StringBuilderEx builder = new StringBuilderEx();
                throw new NullReferenceException("请使用new操作创建一个T类型的对象。" + fullName + " 例如：" + fullName + " item =  " + fullName + "(BaseUIComInstance);");
            }
            return (T)UILogicInst;
        }
        #region 动画系统相关接口

        // 子动画，进入动画，播放完毕的回调
        public void SubInAnimCompletCallback()
        {
            // 所有子动画播放完毕，则触发回调事件通知外部，这个UI的进入动画已经全部播放完毕了！
            if (--subInAnimCount <= 0)
                InvokeAllInAnimCompletCallback();
        }
        public void SubOutAnimCompletCallback()
        {
            // 所有子动画播放完毕，则触发回调事件通知外部，这个UI的退出动画已经全部播放完毕了！
            if (--subOutAnimCount == 0)
                InvokeAllOutAnimCompletCallback();
        }

        // 尝试触发所有Complete回调事件
        public void InvokeOutAnimCompleteCallBackImmediate()
        {
            for (int i = 0; i < OutAnimList.Count; ++i)
            {
                OutAnimList[i].InvokeOutAnimCompleteCallBackImmediate();
            }
        }

        // 播放退出动画，并删除UI
        public void PlayUIOutAnimAndRemoveUI()
        {

            //播放退出动画 ，关闭页面。暂时不用
           
            // 这里必须等进入动画播放完毕！如果在播放进入动画则添加一个删除事件，等进入动画播放完毕后自行删除！这样是为了保证其他In监听器也能被正确触发！
            if (hasAnyOutTween())
            {
                //暂时注释
                //AddInAnimCompleteListener(UIDelegateDefine.RemoveUIPlayOutAnimDelegate);
            }
            else
            {
                if (OutAnimList.Count > 0)
                {
                    PlayUIOutAnim();
                    AddOutAnimCompleteListener(UIDelegateDefine.RemoveUIImmediateDelegate); // 退出动画播放完毕需要删除UI
                }
                else
                {
					UIDelegateDefine.RemoveUIImmediateDelegate(UIName);
				}
            }
        }

        /// <summary>
        /// 添加一个 "进入动画"监听器，进入动画播放完毕后进行的回调。注意：一定要放到Start()方法中也就是InitUIView()中进行监听操作，否则回调方法会被立即触发！
        /// </summary>
        /// <param name="callback">回调方法,string参数数据是UIName</param>
        public void AddInAnimCompleteListener(Action<string> callback)
        {
            if (InAnimList.Count == 0)
                callback(UIName);
            else
            {
                if (!m_OnInAnimCompleteCallBackList.Contains(callback))
                    m_OnInAnimCompleteCallBackList.Add(callback);
            }
        }

        // 删除一个 "进入动画"监听器，进入动画播放完毕后进行的回调，string参数数据是UIName
        public void RemoveInAnimCompleteListener(Action<string> callback)
        {
            if (m_OnInAnimCompleteCallBackList.Contains(callback))
            {
                m_OnInAnimCompleteCallBackList.Remove(callback);
            }
        }


        // 添加一个"退出动画"监听器 ，退出动画播放完毕后进行的回调！ string参数数据是UIName
        public void AddOutAnimCompleteListener(Action<string> callback)
        {
            if (OutAnimList.Count == 0)
                callback(UIName);
            else
            {
                if (!m_OnOutAnimCompleteCallBackList.Contains(callback))
                {
                    m_OnOutAnimCompleteCallBackList.Add(callback);
                }
            }
        }
        // 移除一个"退出动画"监听器 ，退出动画播放完毕后进行的回调！ string参数数据是UIName
        public void RemoveOutAnimCompleteListener(Action<string> callback)
        {
            if (m_OnOutAnimCompleteCallBackList.Contains(callback))
            {
                m_OnOutAnimCompleteCallBackList.Remove(callback);
            }
        }


        // 是否拥有任何OutTween动画
        private bool hasAnyOutTween()
        {
            for (int i = 0; i < OutAnimList.Count; ++i)
            {
                if (OutAnimList[i].hasAnyOutTween())
                    return true;
            }
            return false;
        }

        // 是否拥有任何InTweene动画
        private bool hasAnyInTween()
        {
            for (int i = 0; i < InAnimList.Count; ++i)
            {
                if (InAnimList[i].hasAnyInTween())
                    return true;
            }
            return false;
        }

        // 进入动画 - In
        public void PlayUIInAnim()
        {
            if (!gameObject.activeSelf)
            {
                //GameLog.LogError(gameObject.name + " 状态为隐藏，进入动画不播放");
                return;
            }
            for (int i = 0; i < InAnimList.Count; ++i)
            {
                InAnimList[i].PlayUIInAnim();
            }
        }

        // 退出动画  - Out
        public int PlayUIOutAnim()
        {
            if (!gameObject.activeSelf)
            {
                //GameLog.LogError(gameObject.name + " 状态为隐藏，退出动画不播放");
                return 0;
            }
            for (int i = 0; i < OutAnimList.Count; ++i)
            {
                OutAnimList[i].PlayUIOutAnim();
            }
            return OutAnimList.Count;
        }

        //循环动画 Loop
        public void PlayUILoopAnim()
        {
            for (int i = 0; i < LoopAnimList.Count; ++i)
            {
                LoopAnimList[i].PlayUILoopAnim();
            }
        }

        public void ReseAllAnimTween()
        {
            for (int i = 0; i < LoopAnimList.Count; ++i)
            {
                LoopAnimList[i].ReseAllAnimTween();
            }
        }

        public void InitUIAnim()
        {
            for (int i = 0; i < LoopAnimList.Count; ++i)
            {
                LoopAnimList[i].InitUIAnim();
            }
        }

        // 暂停所有动画
        public void PauseOrPlayAllUIAnim(bool isPause)
        {
            for (int i = 0; i < InAnimList.Count; ++i)
            {
                InAnimList[i].PauseAndPlayUIAnim(isPause);
            }
            for (int i = 0; i < LoopAnimList.Count; ++i)
            {
                LoopAnimList[i].PauseAndPlayUIAnim(isPause);
            }
            for (int i = 0; i < OutAnimList.Count; ++i)
            {
                OutAnimList[i].PauseAndPlayUIAnim(isPause);
            }
            for (int i = 0; i < gameBtnList.Count; ++i)
            {
                gameBtnList[i].PauseAndPlayUIAnim(isPause);
            }
        }
        private void InvokeAllInAnimCompletCallback()
        {
            //GameLog.Info(UIName + "所有In动画播放完毕，触发外部监听器 ");
            for (int i = 0; i < m_OnInAnimCompleteCallBackList.Count; ++i)
            {
                m_OnInAnimCompleteCallBackList[i].Invoke(UIName);
            }
            // 如果自动播放out动画开启，则播放Out动画
            if (isAutoPlayOutAnim)
            {
                if (autoPlayOutAnimWaitTime <= 0)
                {
                    PlayUIOutAnim();
                }
                else
                {
                    GameTimer.RemoveUpdateListener(waitToAutoPlayOutAnimTimerGUID);
                    waitToAutoPlayOutAnimTimerGUID = GameTimer.AddTimeUpdateListenerDepend(
                        autoPlayOutAnimWaitTime, 1, TimeType.scaledTime, gameObject, (e) =>
                           {
                               PlayUIOutAnim();
                           });
                }
            }
        }

        private void InvokeAllOutAnimCompletCallback()
        {
            for (int i = 0; i < m_OnOutAnimCompleteCallBackList.Count; ++i)
            {
                m_OnOutAnimCompleteCallBackList[i].Invoke(UIName);
            }
        }
        #endregion
        public void CallLogicAwake()
        {
            gameBtnList = ListPool<GameButton>.Get();
            m_OnInAnimCompleteCallBackList = ListPool<Action<string>>.Get();
            m_OnOutAnimCompleteCallBackList = ListPool<Action<string>>.Get();
            subInAnimCompletCallback = new Action(SubInAnimCompletCallback);
            subOutAnimCompletCallback = new Action(SubOutAnimCompletCallback);

            #region UI动画相关
            // 从后向前删除无效数据
            InAnimList.RemoveNullValue();
            LoopAnimList.RemoveNullValue();
            OutAnimList.RemoveNullValue();

            // 获取所有按钮组件
            //List<[] allButton = this.GameButtonList;//GetComponentsInChildren<GameButton>();
            int len = GameButtonList.Length;
            for (int i = 0; i < len; ++i)
            {
                if (GameButtonList[i].btn.AreHighlightedAnimationsEnabled || GameButtonList[i].btn.AreNormalAnimationsEnabled || GameButtonList[i].btn.AreOnClickAnimationsEnabled)
                    gameBtnList.Add(GameButtonList[i].btn);
            }
            // 初始化 动画组件列表
            for (int i = 0; i < InAnimList.Count; ++i)
            {
                InAnimList[i].AddInAnimCompleteListener(subInAnimCompletCallback);
            }
            for (int i = 0; i < OutAnimList.Count; ++i)
            {
                OutAnimList[i].AddOutAnimCompleteListener(subOutAnimCompletCallback);
            }
            subInAnimCount = InAnimList.Count;
            subOutAnimCount = OutAnimList.Count;
            #endregion


            string typeName = "HotFix_Project." + LogicFileName;
            UILogicType = PreloaderCoder.LoadedTypes(typeName);
			if (UILogicType == null)
			{
				GameLog.LogError("UI逻辑类在热更dll中没有找到：" + LogicFileName);
			}
			else
			{
				UILogicInst = Activator.CreateInstance(UILogicType);
				AwakeMethod = UILogicType.GetMethod("Awake");
				StartMethod = UILogicType.GetMethod("Start");
				UpdateMethod = UILogicType.GetMethod("Update");
				DestroyMethod = UILogicType.GetMethod("OnDestroy");
				if (AwakeMethod != null)
					AwakeMethod.Invoke(UILogicInst, new object[] { this });
			}
        }

        // 
        public void CallLogicStart()
        {
            // 调用DLL中的接口 ,要保证最后调用DLL接口
            if (UILogicType != null)
            {
				if (StartMethod != null)
                {
                    StartMethod.Invoke(UILogicInst, null);
                }
                else
                {
                    GameLog.LogError("热更dll中没有找到方法： Start  类型：" + UILogicType);
                }
            }
        }

        public void CallLogicUpdate()
        {
            // 调用DLL中的接口 ,要保证最后调用DLL接口
            if (UILogicType != null)
            {
                if (UpdateMethod != null)
                {
                    UpdateMethod.Invoke(UILogicInst, null);
                }
                //else
                //{
                //    GameLog.LogError("热更dll中没有找到方法： Update  类型：" + UILogicType);
                //}
            }
        }

        public void CallLogicDestroy()
        {
            // 调用DLL中的接口
            if (UILogicType != null)
            {
                if (DestroyMethod != null)
                {
                    DestroyMethod.Invoke(UILogicInst, null);
                }
                else
                {
                    GameLog.LogError("热更dll中没有找到方法： OnDestroy  类型：" + UILogicType);
                }
            }
            // 手动释放掉热更新脚本
            UILogicInst = null;
            ListPool<GameButton>.Release(gameBtnList);
            ListPool<Action<string>>.Release(m_OnInAnimCompleteCallBackList);
            ListPool<Action<string>>.Release(m_OnOutAnimCompleteCallBackList);
        }

    }
    #endregion

}
