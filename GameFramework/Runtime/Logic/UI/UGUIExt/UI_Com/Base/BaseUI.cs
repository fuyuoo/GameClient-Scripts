
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using Sirenix.OdinInspector;
using System.IO;
using System.Reflection;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine.Pool;

namespace GameFramework.Logic
{
    /// <summary>
    /// UICanvas的标记，用来标记具体操作针对于那个Canvas，例如隐藏操作，和屏蔽事件操作！
    /// </summary>
    public  enum  UICanvasFlag
    {
        Empty = -1,//默认无效值
        Canvas0 = 0,//主界面和建筑场景界面
        Canvas1 = 1,//功能界面
        Canvas2 = 2,//新手和剧情的层级
		Canvas3 = 3,//tips等messagebox的层级
		Canvas4 = 4,//tips等messagebox的层级
		Canvas5 = 5,//tips等messagebox的层级
		Canvas6 = 6,//tips等messagebox的层级
	}



    [RequireComponent(typeof(Canvas))]
    public partial class BaseUI : UIBinder
    {
        #region 字段定义
        // UI所在层级的标记
        private UICanvasFlag m_UICanvasFlag = UICanvasFlag.Canvas1; // 默认值是 Canvas1
        public UICanvasFlag canvasFlag { set { m_UICanvasFlag = value; } get { return m_UICanvasFlag; } }
        private List<Action<Int32>> CanvasRefreshActionList;
		//针对界面信息处理
        public float recycleTime;
        // 帧回调事件
        private long m_frameCallbackGUID = 0;

		//UI当前的LayerID
		private int uiCurLayer = GlobalFieldDefine.UIVisibleLayer;

		private HashSet<GameUIParticalLoader> gameUIParticalLoaders = new HashSet<GameUIParticalLoader>();
		private HashSet<GameUIParticalLoader_V2> gameUIParticalLoaders_V2s = new HashSet<GameUIParticalLoader_V2>();
		public int UICurLayer
		{
			get
			{
				return this.uiCurLayer;
			}
			set
			{
				if (value == GlobalFieldDefine.UIVisibleLayer 
					|| value == GlobalFieldDefine.UIUnVisibleLayer)
				{
					this.uiCurLayer = value;
					gameObject.layer = uiCurLayer;
				}
				else
				{
					GameLog.LogError("请确认当前的Layer设置是否正确 " + value);
				}
			}
		} 

		//UI是否正在正在删除 也就是正在播放退出动画
		public bool IsOpenOrRemoveing { get; set; } = false;
		#endregion

		#region 常用属性定义 getter
		// UICanvas
		private Canvas m_uicanvas;
        public Canvas UICanvas
        {
            get
            {
                if (m_uicanvas == null)
                {
                    m_uicanvas = GetComponent<Canvas>();
                    if (m_uicanvas == null)
                        m_uicanvas = gameObject.AddComponent<Canvas>();
                }
                return m_uicanvas;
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
        // UI RectTransform
        private RectTransform m_rectTransform;
        public RectTransform rectTransform
        {
            get
            {
                if (m_rectTransform == null)
                {
                    m_rectTransform = GetComponent<RectTransform>();
                }
                return m_rectTransform;
            }
        }
        // GraphicRayCast
        private GraphicRaycaster m_graphicRaycaster;
        public GraphicRaycaster graphicRaycaster
        {
            get
            {
                if(m_graphicRaycaster == null)
                {
                    m_graphicRaycaster = GetComponent<GraphicRaycaster>();
                    if (m_graphicRaycaster == null)
                        m_graphicRaycaster = gameObject.AddComponent<GraphicRaycaster>();
                }
                return m_graphicRaycaster;
            }
        }
        #endregion
        
        //----------------------------------------------
        /// <summary>
        ///  初始化数据/状态
        /// </summary>
        void Awake()
        {
            // 放到Awake下初始化是为了避免在编辑器下频繁的从Pool中Get
            //InAnimList = ListPool<GameUIAnimationElemet>.Get();
            //LoopAnimList = ListPool<GameUIAnimationElemet>.Get();
            //OutAnimList = ListPool<GameUIAnimationElemet>.Get();       
            if (UIName == "")
            {
                UIName = gameObject.name;
            }
            CanvasRefreshActionList = ListPool<Action<Int32>>.Get();
            //useGUILayout = false;
            graphicRaycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None; // 参见博客：http://www.login166.com/2016/09/21/ugui-2/
            // 初始化UI逻辑类
            CallLogicAwake();
            // 设置IphoneX适配
            //ApplySafeArea();
            // 注册帧更新回调
            if (UILogicType != null)
            {
                if (UpdateMethod != null)
                {
                    m_frameCallbackGUID = GameTimer.AddFrameUpdateListenerDepend(1, -1, gameObject, OnGameUpdate);
                }
            }
        }
        void ApplySafeArea()
        {
            var area = SafeAreaUtility.Get();
            var anchorMin = area.position;
            var anchorMax = area.position + area.size;
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
        }

		/// <summary>
		///  初始化显示
		/// </summary>
		void Start()
        {
            // 调用逻辑类
            CallLogicStart();
        }

        // 使用全局统一的Update管理器进行更新，不在单独使用Monobehavier的Update
        public void OnGameUpdate(FrameCallbackEvent e)
        {
            CallLogicUpdate();
        }

        // 删除操作！
        void OnDestroy()
        {
            GameTimer.RemoveUpdateListener(m_frameCallbackGUID);
            m_frameCallbackGUID = 0;
			gameUIParticalLoaders.Clear();
			gameUIParticalLoaders_V2s.Clear();
			CallLogicDestroy();
            // 清理回调列表
            //ListPool<GameUIAnimationElemet>.pushBack(InAnimList);
            //ListPool<GameUIAnimationElemet>.pushBack(LoopAnimList);
            //ListPool<GameUIAnimationElemet>.pushBack(OutAnimList);
            ListPool<Action<Int32>>.Release(CanvasRefreshActionList);
        }
        
        /// <summary>
        /// 3: UI是否可以交互（响应点击操作），不同于blocksRaycasts，这里总是拦截点击事件，只是响应与不响应的区别（按钮可以点击/不可以点击的区别）注：暂时没加设置操作的计数器!
        /// </summary>
        /// <param name="enable">是否可以交互</param>
        public virtual void UIEnableClick(bool enable)
        {
            UICanvasGroup.interactable = enable;
        }
        /// <summary>
        /// 通知回调更新sortingorder
        /// </summary>
        public void InvokeCanvasRefreshAction()
		{
			for (int i = 0; i < CanvasRefreshActionList.Count; ++i)
			{
				CanvasRefreshActionList[i].Invoke(UICanvas.sortingOrder);
			}
		}
		public void RegisterCanvasRefreshAction(Action<Int32> action)
		{
			if(action != null && !CanvasRefreshActionList.Contains(action))
			{
				CanvasRefreshActionList.Add(action);
			}
		}
		public void UnregisterCanvasRefreshAction(Action<Int32> action)
		{
			if(CanvasRefreshActionList.Contains(action))
			{
				CanvasRefreshActionList.Remove(action);
			}
		}

		/// <summary>
		/// 通知回调更新sortingorder
		/// </summary>
		public void UpdateGameSortingElement_Canvas()
		{
			if (gameObject != null)
			{
				GameSortingElement_Canvas[] gameSortingElementCanvasArray = gameObject.GetComponentsInChildren<GameSortingElement_Canvas>();
				if (gameSortingElementCanvasArray != null || gameSortingElementCanvasArray.Length > 0)
				{
					foreach (var VARIABLE in gameSortingElementCanvasArray)
					{
						if (VARIABLE != null)
						{
							VARIABLE.UpdateSubCanvasSorting();
						}
					}
				}

				GameSortingElement[] gameSortingElementArray = gameObject.GetComponentsInChildren<GameSortingElement>();
				if (gameSortingElementArray != null || gameSortingElementArray.Length > 0)
				{
					foreach (var VARIABLE in gameSortingElementArray)
					{
						if (VARIABLE != null)
						{
							VARIABLE.UpdateSubCanvasSorting();
						}
					}
				}

				GameUIParticalLoader_V2[] gameUIParticalLoaderV2s = gameObject.GetComponentsInChildren<GameUIParticalLoader_V2>();
				if (gameUIParticalLoaderV2s != null || gameUIParticalLoaderV2s.Length > 0)
				{
					foreach (var VARIABLE in gameUIParticalLoaderV2s)
					{
						if (VARIABLE != null)
						{
							VARIABLE.RefreshSortingOrder();
						}
					}
				}
			}
		}

		public void RegisterParticleLoader(GameUIParticalLoader gameUIParticalLoader)
		{
			gameUIParticalLoaders.Add(gameUIParticalLoader);
		}

		public void RegisterParticleLoader_V2(GameUIParticalLoader_V2 gameUIParticalLoader_V2)
		{
			gameUIParticalLoaders_V2s.Add(gameUIParticalLoader_V2);
		}

		public void GameUIParticalLoaders_V2RefreshSortingOrder()
		{
			foreach (var item in gameUIParticalLoaders_V2s)
			{
				if (null != item)
					item.RefreshSortingOrder();
			}
		}

		public void HideParticles()
		{
			foreach (var item in gameUIParticalLoaders)
			{
				if (null != item)
					item.gameObject.SetActive(false);
			}
			foreach (var item in gameUIParticalLoaders_V2s)
			{
				if (null != item)
					item.gameObject.SetActive(false);
			}
			gameUIParticalLoaders.Clear();
			gameUIParticalLoaders_V2s.Clear();
		}

#if UNITY_EDITOR
		static Vector3[] fourCorners = new Vector3[4];
        private void OnDrawGizmos()
        {
            foreach (UnityEngine.UI.MaskableGraphic g in GetComponentsInChildren<UnityEngine.UI.MaskableGraphic>())
            {
                if (g.raycastTarget)
                {
                    RectTransform rectTransform = g.transform as RectTransform;
                    rectTransform.GetWorldCorners(fourCorners);
                    Gizmos.color = Color.red;
                    for (int i = 0; i < 4; i++)
                    {
                        Gizmos.DrawLine(fourCorners[i], fourCorners[(i + 1) % 4]);
                    }
                }
            }
        }
#endif
	}
}

