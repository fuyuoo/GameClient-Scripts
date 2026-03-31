using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using System.Collections;
using GameFramework.Core;
using UnityEngine.EventSystems;

namespace GameFramework.Logic
{
    /// <summary>
    /// 本代码不更新canvas的sortingorder，只更新子节点render上的sortingorder，
    /// canvas继承父canvas的层级，在这个基础上修改子节点的层级
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    [TypeInfoBox("UI特效的Prefab存放路径在：Assets/GameResource/Effect/Prefab，如果下拉菜单中没有出现新增的特效，请刷新一次！\n" +
                "<color='#ff0000ff'>这是V2版本，与GameUIParticalLoader逻辑不一样\n" +
                "在父canvas的层级改变时更新加载的特效renderer的所有的层级" +
                "</color>")]
    public class GameUIParticalLoader_V2 : UIBehaviour
    {
        #region ==== 编辑器代码 开始 ==============
#if UNITY_EDITOR
        string AssetFolder = "Assets/GameResource/Effect/Prefab/";
        List<string> fileNameList = new List<string>();
        private void onRefresh()
        {
            canvas = gameObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
            }
            canvas.overrideSorting = false;
            UnityEngine.Profiling.Profiler.BeginSample("GameUIParticalLoader::onRefresh Editor used.");
            DirectoryInfo info = new DirectoryInfo(AssetFolder);
            FileInfo[] fInfo = info.GetFiles("*.prefab");
            fileNameList.Clear();
            for (int i = 0; i < fInfo.Length; i++)
            {
                fileNameList.Add(Path.GetFileNameWithoutExtension(fInfo[i].Name));
            }
            UnityEngine.Profiling.Profiler.EndSample();
        }

        private void onSelect()
        {
            var obj = GetCurAsset();
            if (obj != null)
                UnityEditor.Selection.activeObject = obj;
        }
        private UnityEngine.Object GetCurAsset()
        {
            string path = AssetFolder + effectName + ".prefab";
            var obj = UnityEditor.AssetDatabase.LoadMainAssetAtPath(path);
			if (obj == null)
			{
				GameLog.LogError("没有找到资源：" + path);
			}
            return obj;
        }

        protected override void Reset()
        {
            onRefresh();
        }

        protected override void OnValidate()
        {
            RefreshSortingOrder();
        }
#endif
        #endregion  ==== 编辑器代码 结束 ==============

        #region ==== 属性定义 ================
        [Required]
        [ReadOnly]
        public Canvas canvas;
        [ValueDropdown("fileNameList")]
        //[InlineButton("onRefresh", label: "刷 新")]
        //[InlineButton("onSelect", label: "查 看")]
        [LabelText("要加载的UI特效：")]
        [LabelWidth(100)]
        [DisableInPlayMode]
        public string effectName = string.Empty;
        [Range(-20, 20)]
        [LabelText("相对于界面的显示层级偏移量:")]
        [LabelWidth(160)]
        public int sortingOrderStep = 1; // 默认比目标高一个渲染深度
        [LabelText("特效的裁切类型")]
        public SpriteMaskInteraction maskInteraction;
        //UI特效预处理脚本
        private UIParticlePretreated m_UIParticlePretreated;
		//每个特效
		private BaseUI baseui;
#if UNITY_EDITOR
		[ButtonGroup]
        [DisableInPlayMode]
        [Button("预览特效")]
        private void ViewPrefab()
        {
            if (transform.childCount > 0)
            {
                UnityEditor.Selection.activeTransform = transform.GetChild(0);
                return;
            }
            var asset = GetCurAsset();
            if (asset != null)
            {
                var obj = GameObject.Instantiate(asset, transform);
                obj.name = "用来预览的特效,请手动删除";
                var trans = (obj as GameObject).transform;
                trans.localPosition = Vector3.zero;
                trans.localEulerAngles = Vector3.zero;
                trans.localScale = Vector3.one;
                UnityEditor.Selection.activeObject = obj;
            }
        }
        [ButtonGroup]
        [DisableInPlayMode]
        [PropertyTooltip("1:刷新下拉菜单，2:刷新Canvas的绑定")]
        [Button("刷新")]
        private void onRefreshBtn()
        {
            onRefresh();
        }
        [ButtonGroup]
        [DisableInPlayMode]
        [Button("查看特效Prefab")]
        private void onSelectBtn()
        {
            onSelect();
        }

#endif
        [NonSerialized]
        private GameObject effectGObj;
        public GameObject EffectGObj
        {
            get
            {
                return effectGObj;
            }
            private set
            {
                effectGObj = value;
				EffectPS = effectGObj == null ? null : effectGObj.GetComponent<ParticleSystem>();
            }
        }
        private List<Action<GameObject>> OnLoadFinishedCallBacks;
        [NonSerialized]
        private ParticleSystem EffectPS = null;
        [NonSerialized]
        private List<ParticleSystem> EffectPSs = new List<ParticleSystem>();
        [NonSerialized]
        private Int32 CacheCanvasSortingOrder = -1;
        #endregion

        #region ==== Unity UIBehaviour 默认接口================
        protected override void Awake()
        {
        }

        protected override void OnDestroy()
        {
            RemoveEffectInstance();
        }

        protected override void Start()
        {
			//HotfixUtils.Inst.AddEventListenerDepend(CE_UI_DEPTHCHANGED.ID, gameObject, RefreshSortingOrder);
			CreateEffectInstanceAsync();
        }
		protected override void OnEnable()
		{
			base.OnEnable();
			RefreshSortingOrder();
		}
        //private void LateUpdate()
        //{
        //    if (canvas.sortingOrder != CacheCanvasSortingOrder)
        //    {
        //        RefreshSortingOrder();
        //    }
        //}
        #endregion

        #region ==== Public ==============================
        public void PlayParticleSystem()
        {
            if (EffectPS != null)
            {
                EffectPS.Stop(true);
                EffectPS.Play(true);
            }
            else if (EffectPSs.Count > 0)
            {
                foreach (var ps in EffectPSs)
                {
                    ps.Stop(false);
                    ps.Play(false);
                }
            }
        }
        public void AddLoadFinishedCallBack(Action<GameObject> callBack)
        {
            if (null != callBack)
            {
                if (null == OnLoadFinishedCallBacks)
                    OnLoadFinishedCallBacks = new List<Action<GameObject>>();
                if (!OnLoadFinishedCallBacks.Contains(callBack))
                    OnLoadFinishedCallBacks.Add(callBack);
            }
        }
        public void RefreshSortingOrder()
        {
            if (null == m_UIParticlePretreated)
            {
                if (transform.childCount > 0)
                {
                    var child = transform.GetChild(0);
                    if (child != null)
                    {
                        m_UIParticlePretreated = child.GetComponent<UIParticlePretreated>();
                    }
                }
            }
            if (null != m_UIParticlePretreated)
            {
                EffectPSs = m_UIParticlePretreated.ParticleSystems;
                foreach (var renderer in m_UIParticlePretreated.SubRenderers)
                {
                    if (renderer != null)
                    {
                        renderer.sortingOrder = canvas.sortingOrder + sortingOrderStep;
                        renderer.maskInteraction = maskInteraction;
                    }
                }
                CacheCanvasSortingOrder = canvas.sortingOrder;
            }
        }

		/// <summary>
		/// 获取这个特效的总时长
		/// </summary>
		/// <returns></returns>
		public float GetParticleDurationTime()
		{
			return m_UIParticlePretreated.GetParticleDurationTime();
		}

        #endregion
        #region ==== 私有接口 ==============================
        // 创建特效实例
        protected virtual void CreateEffectInstanceAsync()
        {
#if UNITY_EDITOR
			UnityEngine.Profiling.Profiler.BeginSample("GameUIParticalLoader::Awake Editor used.");
			// Editor下检查子节点是否是空的，保证不要有嵌套的特效资源，发布版本不检查。
			if (transform.childCount > 0)
			{
				string path = GameEditor.Core.GameEditorUtility.Inst.GetPathFromParentToSelf(null, transform);
				string nameList = "";
				for (int i = 0; i < transform.childCount; i++)
				{
					nameList += transform.GetChild(i).name + ",";
				}
				GameLog.LogError("UI特效节点下发现非法内容，请删除所有子节点。路径：" + path + "\n非法内容：" + nameList);
			}
			UnityEngine.Profiling.Profiler.EndSample();
#endif


			if (string.IsNullOrEmpty(effectName))
            {
#if UNITY_EDITOR
				GameLog.LogError("<color=#FFFF00>这是一个编辑器下的日志 特效名称不能为空!</color> :<color=#FF0000>" + GetHierarchy(transform) + "</color>");
#endif
                GameLog.LogError("特效名称不能为空!:" + gameObject.name);
                return;
            }

			if (EffectGObj == null)
            {
                GameEffect.CreateUIEffectAsync(GetEffectPath(effectName), transform, (effectObj) => OnLoadFinished(effectObj));
            }
        }
        
        /// <summary>
        /// todo 名字为了兼容之前暂时，这么写，名字不能写死。
        /// </summary>
        /// <param name="effectName"></param>
        /// <returns></returns>
        public static string GetEffectPath(string effectName)
        {
	        return $"Effect/Prefab/{effectName}.prefab";
        }
        
#if UNITY_EDITOR
		private static String GetHierarchy(Transform transform)
		{
			var ret = transform.name;
			var tmp = transform;
			while(tmp.parent != null)
			{
				tmp = tmp.parent;
				ret = tmp.name + "/" + ret;
			}
			return ret;
		}
#endif
		private void InitBaseUI()
		{
			if (null == baseui)
			{
				var trans = transform;
				baseui = trans.GetComponent<BaseUI>();
				while (trans != null && baseui == null)
				{
					trans = trans.parent;
					if (trans != null)
						baseui = trans.GetComponent<BaseUI>();
				}
				if (null != baseui)
					baseui.RegisterParticleLoader_V2(this);
			}
		}

		protected virtual void OnLoadFinished(UnityEngine.Object effectObj)
        {
			InitBaseUI();
			RefreshSortingOrder();
            EffectGObj = (GameObject)effectObj;
            if (null != OnLoadFinishedCallBacks)
            {
                for (int i = 0; i < OnLoadFinishedCallBacks.Count; i++)
                {
                    if (null != OnLoadFinishedCallBacks[i])
                        OnLoadFinishedCallBacks[i](EffectGObj);
                }
            }
        }

        // 删除特效实例
        protected void RemoveEffectInstance()
        {
            if (EffectGObj != null)
            {
                DestroyImmediate(EffectGObj, true);
                //HotfixUtils.Inst.GetHotFixData<int>(
                //      "GameFramework.Core.AssetBundlePoolSystem"
                //      , "UnLoadAssetByBundleName"
                //      , new object[2] { GameAssetType.Effect, effectName });
                //AssetBundlePoolSystem.Inst.UnLoadAssetByBundleName(GameAssetType.Effect, effectName);
            }
        }

        #endregion
    }
}
