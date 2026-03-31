#if UNITY_EDITOR
using GameEditor.Core;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.IO;
using GameFramework.Core;
using UnityEditor;
using UnityEngine;

namespace GameFramework.Logic
{
    public partial class UIBinder : MonoBehaviour
    {
		[LabelText("逻辑脚本对象")]
		[LabelWidth(70)]
		[ReadOnly]
		[PropertyOrder(-1)]
		[NonSerialized]
		[ShowInInspector]
		private MonoScript LogicFileObj;

		private static Dictionary<String, List<String>> CacheAllMonoScriptNames = new Dictionary<string, List<String>>();

		[OnInspectorGUI(PrependMethodName = "CheckLogicFileObj")]
		private void CheckLogicFileObj()
		{
			if (LogicFileObj != null)
			{
				if (String.IsNullOrEmpty(LogicFileName))
				{
					LogicFileObj = null;
					return;
				}
				var oldPath = AssetDatabase.GetAssetPath(LogicFileObj);
				if (oldPath.EndsWith(LogicFileName + ".cs"))
				{
					return;
				}
				else
				{
					LogicFileObj = null;
				}
			}
			if (LogicFileObj == null)
			{
				if (String.IsNullOrEmpty(LogicFileName))
				{
					LogicFileObj = null;
					return;
				}
				var sw = System.Diagnostics.Stopwatch.StartNew();
				LogicFileObj = null;
				var key = LogicFileName + ".cs";
				if (!CacheAllMonoScriptNames.ContainsKey(key))
				{
					CacheAllMonoScriptNames.Add(key, new List<String>());
					foreach (var s in AssetDatabase.FindAssets(LogicFileName + " t:MonoScript"))
					{
						var filePath = AssetDatabase.GUIDToAssetPath(s);
						var tmpName = Path.GetFileName(filePath);
						if (tmpName.Equals(key))
						{
							CacheAllMonoScriptNames[key].Add(filePath);
						}
					}
				}
				List<String> Value;
				if(CacheAllMonoScriptNames.TryGetValue(key, out Value))
				{
					if(Value.Count == 1)
					{
						LogicFileObj = AssetDatabase.LoadAssetAtPath<MonoScript>(Value[0]);
						sw.Stop();
						GameLog.LogWarning("Find MonoScript " + (LogicFileName ?? "") + " time:" + sw.ElapsedMilliseconds.ToString("F6") + "ms", gameObject);
					}
					else if (Value.Count > 1)
					{
						foreach(var item in Value)
						{
							GameLog.LogWarning("Same Name Script Found:" + item);
						}
						LogicFileObj = AssetDatabase.LoadAssetAtPath<MonoScript>(Value[0]);
						sw.Stop();
						GameLog.LogWarning("Find MonoScript " + (LogicFileName ?? "") + " time:" + sw.ElapsedMilliseconds.ToString("F6") + "ms", gameObject);
					}
				}
				sw.Stop();
			}
		}
        
        private void FindAndInitAnimList(UIBinder uibinder)
        {
            if (uibinder.InAnimList == null) uibinder.InAnimList = new List<GameUIAnimationElement>();
            if (uibinder.LoopAnimList == null) uibinder.LoopAnimList = new List<GameUIAnimationElement>();
            if (uibinder.OutAnimList == null) uibinder.OutAnimList = new List<GameUIAnimationElement>();
            uibinder.InAnimList.Clear();
            uibinder.LoopAnimList.Clear();
            uibinder.OutAnimList.Clear();
            DoFindSelf(uibinder);
            DoFindSub(uibinder, uibinder.transform);
        }

        private void DoFindSelf(UIBinder uibinder)
        {
            GameUIAnimationElement selfAnim = uibinder.GetComponent<GameUIAnimationElement>();
            if (selfAnim != null)
            {
                TrayAddAnim(uibinder, selfAnim);
            }
        }

        private void DoFindSub(UIBinder uibinder,Transform transform)
        {
            int childCount = transform.childCount;
            for (int i = 0; i < childCount; i++)
            {
                Transform child = transform.GetChild(i);
                UIBinder subUIbinder = child.GetComponent<UIBinder>();
                if (subUIbinder != null)
                {
                    FindAndInitAnimList(subUIbinder);
                    continue;
                }
                GameUIAnimationElement childAnim = child.GetComponent<GameUIAnimationElement>();
                if (childAnim != null)
                    TrayAddAnim(uibinder, childAnim);
                 if(child.childCount > 0)
                        DoFindSub(uibinder, child);
            }
        }

        private void TrayAddAnim(UIBinder uibinder, GameUIAnimationElement selfAnim)
        {
            if (!selfAnim.isUIAnimation)
            {
                return;
            }
            if (selfAnim.AreInAnimationsEnabled)
            {
                uibinder.InAnimList.Add(selfAnim);
            }
            if (selfAnim.AreLoopAnimationsEnabled)
            {
                uibinder.LoopAnimList.Add(selfAnim);
            }
            if (selfAnim.AreOutAnimationsEnabled)
            {
                uibinder.OutAnimList.Add(selfAnim);
            }
        }

        [FoldoutGroup("UI动画绑定")]
        [HideInEditorMode]
        [GUIColor(1, 0.6f, 0.4f)]
        [Button("播放进入动画", ButtonSizes.Medium)]
        private void PlayInAnim_Editor()
        {
            for (int i = 0; i < InAnimList.Count; ++i)
            {
                GameUIAnimationElement GetUIElement = InAnimList[i];
                //if (GetUIElement.gameObject.activeInHierarchy == false)
                //    GameLog.Info(GetUIElement.ToString() + "处于隐藏状态，无法播放动画！");
                if (GetUIElement.AreInAnimationsEnabled)
                {
                    GetUIElement.ReseAllAnimTween();
                    GetUIElement.PlayUIInAnim();
                }
            }
        }

        [FoldoutGroup("UI动画绑定")]
        [HideInEditorMode]
        [GUIColor(1, 0.6f, 0.4f)]
        [Button("播放退出动画", ButtonSizes.Medium)]
        private void PlayOutAnim_Editor()
        {
            for (int i = 0; i < OutAnimList.Count; ++i)
            {
                GameUIAnimationElement GetUIElement = OutAnimList[i];
                //if (GetUIElement.gameObject.activeInHierarchy == false)
                //    GameLog.Info(GetUIElement.ToString() + "处于隐藏状态，无法播放动画！");
                if (GetUIElement.AreOutAnimationsEnabled)
                {
                    GetUIElement.ReseAllAnimTween();
                    GetUIElement.PlayUIOutAnim();
                }
            }
        }

        void Reset()
        {
            UIName = name;
            LogicFileName = name + UIEditorUtility.LogicFileEx.Replace(".cs", "");
        }
    }
}
#endif
