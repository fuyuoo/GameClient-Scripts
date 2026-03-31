using System;
using GameFramework.Core;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameFramework.Logic
{
    [TypeInfoBox("这个脚本用来控制此GameObject的显示和隐藏（通过操作Active实现）")]
    public class ShowOrHideOnTimer : MonoBehaviour
    {
        // 编辑器相关代码
#if UNITY_EDITOR
        [HideInEditorMode]
        [GUIColor(1, 0.6f, 0.4f)]
        [Button("重新计时", ButtonSizes.Medium)]
        private void ResetTimer_Editor()
        {
            RemoveListener();
            Start();
        }
        protected void Reset()
        {
            if (targetUI == null)
            {
                var trans = transform;
                while (trans != null)
                {
                    BaseUI baseUI = trans.GetComponent<BaseUI>();
                    if (baseUI == null)
                    {
                        trans = trans.parent;
                        continue;
                    }
                    targetUI = baseUI;
                    GameEditor.Core.GameEditorUtility.Inst.SetDirtyAndSaveAssets(gameObject);
                    break;
                }
            }
        }
#endif


        [LabelText("初始显示状态：")]
        public bool IsActiveAtBegining = false;
        [SuffixLabel("ms", Overlay = true)]
        [LabelText("等待时间：")]
        public float time;
        private long timerID;
        public BaseUI targetUI;
        private bool isAddedAnimCallback = false;

        void Start()
        {
            gameObject.SetActive(IsActiveAtBegining);
            if (!isAddedAnimCallback)
            {
                isAddedAnimCallback = true;
                targetUI.AddInAnimCompleteListener(OnInAnimComplete);
            }
            else
            {
                RemoveListener();
            }
        }

        private void RemoveListener()
        {
            if (timerID > 0)
            {
                GameTimer.RemoveUpdateListener(timerID);
                targetUI.RemoveInAnimCompleteListener(OnInAnimComplete);
                isAddedAnimCallback = false;
            }
        }

        private void OnInAnimComplete(string obj)
        {
            GameLog.Info(obj);
            gameObject.SetActive(IsActiveAtBegining);
            timerID = GameTimer.AddTimeUpdateListenerDepend(time, 1, TimeType.scaledTime, gameObject, (e) =>
            {
                gameObject.SetActive(!IsActiveAtBegining);
                timerID = -1;
                e.StopAndRemove();
            });
        }
    }
}
