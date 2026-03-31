// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameSceneParticalLoader.cs
// Tag:			游戏内场景粒子特效加载器
// Time:        2025-08-25 20:36:32
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: GameSceneParticalLoader  
// ========================================================================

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
	[TypeInfoBox("UI特效的Prefab存放路径在：Assets/GameResource/Effect/PrefabDefault，如果下拉菜单中没有出现新增的特效，请刷新一次！\n")]
	public class GameSceneParticalLoader : MonoBehaviour
	{
		#region ==== 编辑器代码 开始 ==============
#if UNITY_EDITOR
        string AssetFolder = "Assets/GameResource/Effect/PrefabDefault/";
        List<string> fileNameList = new List<string>();
        private void onRefresh()
        {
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
            string path = AssetFolder + EffectName + ".prefab";
            var obj = UnityEditor.AssetDatabase.LoadMainAssetAtPath(path);
			if (obj == null)
			{
				GameLog.LogError("没有找到资源：" + path);
			}
            return obj;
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
        public string EffectName = string.Empty;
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
        [PropertyTooltip("1:刷新下拉菜单")]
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
        private GameObject m_effectGObj;
        public GameObject EffectGObj
        {
            get
            {
                return m_effectGObj;
            }
            private set
            {
                m_effectGObj = value;
            }
        }
        #endregion

        #region ==== Unity UIBehaviour 默认接口================
        /// <summary>
        /// 销毁对象
        /// </summary>
        protected void OnDestroy()
        {
            RemoveEffectInstance();
        }

        /// <summary>
        /// 开始异步创建特效实例
        /// </summary>
        protected  void Start()
        {
	        CreateEffectInstanceAsync();
        }

        #endregion

        #region ==== Public ==============================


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


			if (string.IsNullOrEmpty(EffectName))
            {
#if UNITY_EDITOR
				GameLog.LogError("<color=#FFFF00>这是一个编辑器下的日志 特效名称不能为空!</color> :<color=#FF0000>" + GetHierarchy(transform) + "</color>");
#endif
                GameLog.LogError("特效名称不能为空!:" + gameObject.name);
                return;
            }

            if (EffectGObj == null)
            {
	            GameEffect.CreateUIEffectAsync(GetDefaultEffectPath(EffectName), transform, (effectObj) => OnLoadFinished(effectObj));
            }
        }
        
        /// <summary>
        /// todo 路径不应该写死，为了兼容以前的代码, 很容易修改只需要修改为相对GameResource目录的路径即可
        /// </summary>
        /// <param name="effectName"></param>
        /// <returns></returns>
        public static string GetDefaultEffectPath(string effectName)
        {
	        return $"Effect/PrefabDefault/{effectName}.prefab";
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
		protected virtual void OnLoadFinished(UnityEngine.Object effectObj)
        {

        }

        // 删除特效实例
        protected void RemoveEffectInstance()
        {
            if (EffectGObj != null)
            {
                DestroyImmediate(EffectGObj, true);
            }
        }
        #endregion
    }
}
