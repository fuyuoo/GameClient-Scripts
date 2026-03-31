using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;

namespace GameFramework.Logic
{
    public partial class GameSortingElement : UIBehaviour
    {
        #region 编辑器相关脚本
#if UNITY_EDITOR
        protected sealed override void Reset()
        {
            Init();
        }

        [HideInPlayMode]
        [GUIColor(0, 1, 0)]
        [Button("刷新UI深度", ButtonSizes.Medium)]
        private void RefreshSortingOrder()
        {
            var trans = transform;
            baseui = trans.GetComponent<BaseUI>();
            while (trans != null && baseui == null)
            {
                trans = trans.parent;
                if (trans != null)
                {
	                baseui = trans.GetComponent<BaseUI>();
                }
            }
        }

        [HideInPlayMode]
        [GUIColor(1f, 0, 0)]
        [Button("删除此组件(连同Canvas组件一起删除)", ButtonSizes.Medium)]
        private void RemoveThisCom()
        {
            selfcanvas = gameObject.GetComponent<Canvas>();
            if (selfcanvas)
                GameObject.DestroyImmediate(selfcanvas);
            GameObject.DestroyImmediate(this);
        }
#endif
		#endregion

		public List<Canvas> subCanvas = new List<Canvas>();
        public List<ParticleSystemRenderer> subRenderers = new List<ParticleSystemRenderer>(); // 特效render的sorting由GameUIparticalloader去负责初始化了
        [LabelText("使用的Canvas：")]
        [ReadOnly]
        [Required("必须要有一个Canvas组件，请执行一次“刷新UI深度”操作！")]
        public Canvas selfcanvas;
        [ReadOnly]
        [LabelText("UI的Canvas")]
        public Canvas UICanvas;
        // 相对位置关系的枚举值
        [Range(-20, 20)]
        [LabelText("相对于界面的显示层级偏移量:")]
        [LabelWidth(160)]
        public int sortingOrderStep = 1; // 默认比目标高一个渲染深度

		//特效的裁切类型
		[LabelText("特效的裁切类型")]
		public SpriteMaskInteraction maskInteraction;

        //UI特效预处理脚本
        private UIParticlePretreated m_UIParticlePretreated;

        [ReadOnly]
        [SerializeField]
        private BaseUI baseui;
        protected override void Awake()
        {
	        GameEvent.AddEventListenerDepend(CE_UI_DEPTHCHANGED.ID, gameObject, UpdateSubCanvasSorting);
		}

        protected override void Start()
        {
			UpdateSubCanvasSorting();
		}

        private void Init()
        {
            if (selfcanvas == null)
            {
                selfcanvas = gameObject.GetComponent<Canvas>();
                if (null == selfcanvas)
                    selfcanvas = gameObject.AddComponent<Canvas>();
                selfcanvas.overrideSorting = true;
            }
            if (UICanvas == null || null == baseui)
            {
                var trans = transform;
                baseui = trans.GetComponent<BaseUI>();
                while (trans != null && baseui == null)
                {
                    trans = trans.parent;
                    if (trans != null)
                    {
                        baseui = trans.GetComponent<BaseUI>();
                    }
                }
                if (baseui != null)
                    UICanvas = baseui.UICanvas;
            }
        }

		private void InitCanvas()
		{
			if (selfcanvas == null)
			{
				selfcanvas = gameObject.GetComponent<Canvas>();
				if (null == selfcanvas)
					selfcanvas = gameObject.AddComponent<Canvas>();
				selfcanvas.overrideSorting = true;
			}
			var trans = transform;
			while (UICanvas == null && trans != null)
			{
				trans = trans.parent;
				if (null == trans)
					break;
				UICanvas = trans.GetComponent<Canvas>();
			}
		}

		public void UpdateSubCanvasSorting(BaseGameEvent gameEvent = null)
        {
            if (null == UICanvas || null == selfcanvas || null == baseui) Init();
            if (null != UICanvas)
            {
				selfcanvas.overrideSorting = true;
				selfcanvas.sortingLayerID = UICanvas.sortingLayerID;
                selfcanvas.sortingOrder = UICanvas.sortingOrder + sortingOrderStep;
            }
            else
            {
				InitCanvas();
				if (null == UICanvas || null == selfcanvas)
					GameLog.LogError(" GameSortingElement uiCavans or baseui is null ==>> " + gameObject.name);
				else
				{
					selfcanvas.overrideSorting = true;
					selfcanvas.sortingLayerID = UICanvas.sortingLayerID;
					selfcanvas.sortingOrder = UICanvas.sortingOrder + sortingOrderStep;
				}
            }
            if (null == m_UIParticlePretreated)
            {
                if (transform.childCount > 0)
                {
                    m_UIParticlePretreated = transform.GetChild(0).GetComponent<UIParticlePretreated>();
                }
            }
            if (null == m_UIParticlePretreated) return;
            subCanvas = m_UIParticlePretreated.SubCanvas;
            subRenderers = m_UIParticlePretreated.SubRenderers;
            // subCanvas 赋值
            if (subCanvas != null)
            {
                for (int i = 0; i < subCanvas.Count; ++i)
                {
                    subCanvas[i].overrideSorting = true;
                    subCanvas[i].sortingLayerName = UICanvas.sortingLayerName;
                    subCanvas[i].sortingLayerID = UICanvas.sortingLayerID;
                    subCanvas[i].sortingOrder = UICanvas.sortingOrder + sortingOrderStep;
#if UNITY_EDITOR
                    if (GUI.changed)
                    {
                        UnityEditor.EditorUtility.SetDirty(subCanvas[i]); //编辑器下一定要加这一句
                    }
#endif
                }
            }
            // 特效render的sorting由GameUIparticalloader去负责初始化了
            // renderer 赋值
            if (subRenderers != null)
            {
                for (int i = 0; i < subRenderers.Count; ++i)
                {
                    if (string.IsNullOrEmpty(subRenderers[i].sortingLayerName))
                    {
                        subRenderers[i].sortingLayerName = UICanvas.sortingLayerName;
                        subRenderers[i].sortingLayerID = UICanvas.sortingLayerID;
                    }
                    subRenderers[i].sortingOrder = UICanvas.sortingOrder + sortingOrderStep;
                    subRenderers[i].maskInteraction = maskInteraction;
                    //GameLog.LogError(transform.name +" == "+ subRenderers[i].sortingLayerID +" == "+ subRenderers[i].sortingLayerName);
#if UNITY_EDITOR
                    if (GUI.changed)
                    {
                        UnityEditor.EditorUtility.SetDirty(subRenderers[i]); //编辑器下一定要加这一句
                    }
#endif
                }
            }
        }
		public void UpdateOrderStepMaskPretreated(int stepOrder = -1, SpriteMaskInteraction maskInteraction = SpriteMaskInteraction.VisibleOutsideMask, UIParticlePretreated uiParticlePretreated = null)
		{
			if (null != uiParticlePretreated)
				this.m_UIParticlePretreated = uiParticlePretreated;
			if (maskInteraction != SpriteMaskInteraction.VisibleOutsideMask)
				this.maskInteraction = maskInteraction;
			if (stepOrder != -1)
				this.sortingOrderStep = stepOrder;
		}

		public void RegisterParticleLoader(GameUIParticalLoader gameUIParticalLoader)
		{
			if (null != gameUIParticalLoader && null != baseui)
				baseui.RegisterParticleLoader(gameUIParticalLoader);
		}
	}
}
