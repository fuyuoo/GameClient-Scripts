using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using System.Collections;
using GameFramework.Core;

namespace GameFramework.Logic
{
    [RequireComponent(typeof(GameSortingElement))]
    [TypeInfoBox("UI特效的Prefab存放路径在：Assets/GameResource/Effect/Prefab，如果下拉菜单中没有出现新增的特效，请刷新一次！")]
    public class GameUIParticalLoader : MonoBehaviour
    {
        #region ==== 编辑器代码 开始 ==============
#if UNITY_EDITOR
        string AssetFolder = "Assets/GameResource/Effect/Prefab/";
        List<string> fileNameList = new List<string>();
        private void OnRefresh()
        {
            if (null == gameSortingElement)
                gameSortingElement = GetComponent<GameSortingElement>();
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

        private void OnSelect()
        {
            var obj = GetCurrentAsset();
            if (obj != null)
                UnityEditor.Selection.activeObject = obj;
        }
        private UnityEngine.Object GetCurrentAsset()
        {
            string path = AssetFolder + effectName + ".prefab";
            var obj = UnityEditor.AssetDatabase.LoadMainAssetAtPath(path);
			if (obj == null)
			{
				GameLog.LogError("没有找到资源：" + path);
			}
            return obj;
        }

        private void Reset()
        {
            OnRefresh();
        }
#endif
        #endregion  ==== 编辑器代码 结束 ==============

        #region ==== 属性定义 ================
        [ValueDropdown("fileNameList")]
        //[InlineButton("onRefresh", label: "刷 新")]
        //[InlineButton("onSelect", label: "查 看")]
        [LabelText("要加载的UI特效：")]
        [LabelWidth(100)]
        [DisableInPlayMode]
        public string effectName = string.Empty;
        [LabelText("GameSortingElement组件")]
        [LabelWidth(150)]
        [DisableInPlayMode]
        [ReadOnly]
        public GameSortingElement gameSortingElement;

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
            var asset = GetCurrentAsset();
            if (asset != null)
            {
                var obj = GameObject.Instantiate(asset, transform);
                obj.name = "用来预览的特效,请手动删除";
                UnityEditor.Selection.activeObject = obj;
            }
        }
        [ButtonGroup]
        [DisableInPlayMode]
        [PropertyTooltip("1:刷新下拉菜单，2:刷新Canvas的绑定")]
        [Button("刷新")]
        private void OnRefreshButtonClicked()
        {
            OnRefresh();
        }
        [ButtonGroup]
        [DisableInPlayMode]
        [Button("查看特效Prefab")]
        private void OnSelectButtonClicked()
        {
            OnSelect();
        }

#endif
        public GameObject EffectGObj { get; private set; }
        private List<Action<GameObject>> OnLoadFinishedCallBacks;
        #endregion

        #region ==== Unity 默认接口================
        private void Awake()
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
        }

        private void OnEnable()
        {

        }
        private void OnDestroy()
        {
            RemoveEffectInstance();
        }

        void Start()
        {
            //if (loadType == 0)
            //    CreateEffectInstance();
            //else
            CreateEffectInstanceAsync();
        }

        private void InitSortingOrders()
        {
            if (EffectGObj != null)
            {
                if (null == gameSortingElement)
                    gameSortingElement = GetComponent<GameSortingElement>();
				if (null != gameSortingElement)
				{
					gameSortingElement.UpdateSubCanvasSorting();
					gameSortingElement.RegisterParticleLoader(this);
				}
            }
        }
        #endregion

        #region ==== 私有接口 ==============================
        // 创建特效实例
        //private void CreateEffectInstance()
        //{
        //    //GameLog.LogError("特效==》，我是同步加载的 " + effectName);
        //    if (string.IsNullOrEmpty(effectName))
        //    {
        //        GameLog.LogError("特效名称不能为空!");
        //        return;
        //    }
        //    if (EffectGObj == null)
        //        EffectGObj = GameEffectSystem.Inst.InstantiateUIEffect(effectName, transform);
        //    InitSortingOrders();
        //}

        // 创建特效实例
        private void CreateEffectInstanceAsync()
        {
            //GameLog.LogError("特效==》，我是异步加载的 " + effectName);
            if (string.IsNullOrEmpty(effectName))
            {
                GameLog.LogError("特效名称不能为空!");
                return;
            }
            if (EffectGObj == null)
            {
				GameEffect.CreateUIEffectAsync(effectName, transform, (effectObj) => OnLoadFinished(effectObj));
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

        private void OnLoadFinished(UnityEngine.Object effect)
        {
            EffectGObj = effect as GameObject;
            InitSortingOrders();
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
        private void RemoveEffectInstance()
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
