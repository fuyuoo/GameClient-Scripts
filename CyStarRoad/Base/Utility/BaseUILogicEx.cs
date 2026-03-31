using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;

namespace HotFix_Project
{
    public static class BaseUILogicEx
    {
        #region 通用的自身的协程,一旦unactive就消失了，自己控制好逻辑啊
        public static Coroutine DoEnumerator(this BaseUILogic logic, IEnumerator e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            return GameCoroutine.StartCoroutine(e, logic.uiBinder.gameObject, true);
        }
        public static Coroutine IntervalTimeCallback(this BaseUILogic logic, Single intervalTime, Action callbackAction, Int32 sumCount = -1)
        {
            return GameCoroutine.StartCoroutine(IntervalTimeDo(callbackAction, intervalTime, sumCount), logic.uiBinder.gameObject, true);
        }
        private static IEnumerator IntervalTimeDo(Action callbackAction, Single intervalTime, Int32 sumCount = -1)
        {
            if (intervalTime <= 0)
            {
                intervalTime = 1f;
            }
            var count = sumCount;
            while (count != 0)
            {
                count--;
                yield return new WaitForSeconds(intervalTime);
                if (callbackAction != null)
                {
                    callbackAction.Invoke();
                }
            }
        }
        /// <summary>
        /// p:0=>1
        /// </summary>
        /// <param name="logic"></param>
        /// <param name="time"></param>
        /// <param name="duringAction">p:0=>1</param>
        /// <param name="endCallbackAction"></param>
        /// <returns></returns>
        public static Coroutine DuringTimeCallback(this BaseUILogic logic, Single time, Action<Single> duringAction, Action endCallbackAction)
        {
            return GameCoroutine.StartCoroutine(DuringTimeDo(duringAction, endCallbackAction, time), logic.uiBinder.gameObject, true);
            //return logic.uiBinder.StartCoroutine(DuringTimeDo(duringAction, endCallbackAction, time));
        }
        private static IEnumerator DuringTimeDo(Action<Single> duringAction, Action endCallbackAction, Single time = 2f)
        {
            if (time == 0)
            {
                time = 1f;
            }
            var startTime = Time.time;
            while (Time.time < startTime + time)
            {
                yield return null;
                if (duringAction != null)
                {
                    duringAction.Invoke((Time.time - startTime) / time);
                }
            }
            if (duringAction != null)
            {
                duringAction.Invoke(1f);
            }
            if (endCallbackAction != null)
            {
                endCallbackAction.Invoke();
            }
        }
        public static Coroutine DuringConditionCallback(this BaseUILogic logic, Func<Boolean> cond, Action duringAction, Action endCallbackAction = null)
        {
            return GameCoroutine.StartCoroutine(DuringConditionDo(cond, duringAction, endCallbackAction), logic.uiBinder.gameObject, true);
            //return logic.uiBinder.StartCoroutine(DuringConditionDo(cond, duringAction, endCallbackAction));
        }
        private static IEnumerator DuringConditionDo(Func<Boolean> cond, Action duringAction, Action endCallbackAction)
        {
            if (cond != null)
            {
                while (cond.Invoke())
                {
                    yield return null;
                    if (duringAction != null)
                    {
                        duringAction.Invoke();
                    }
                }
            }
            if (endCallbackAction != null)
            {
                endCallbackAction.Invoke();
            }
        }
        public static Coroutine WaitConditionCallback(this BaseUILogic logic, Func<Boolean> cond, Action action)
        {
            return GameCoroutine.StartCoroutine(WaitConditionDo(action, cond), logic.uiBinder.gameObject, true);
            //return logic.uiBinder.StartCoroutine(WaitConditionDo(action, cond));
        }
        private static IEnumerator WaitConditionDo(Action act, Func<Boolean> cond)
        {
            if (act == null)
            {
                yield break;
            }
            while (!cond.Invoke())
            {
                yield return null;
            }
            act.Invoke();
        }
        public static Coroutine WaitTimeCallback(this BaseUILogic logic, Single time, Action action)
        {
            return GameCoroutine.StartCoroutine(WaitTimeDo(action, time), logic.uiBinder.gameObject, true);
            //return logic.uiBinder.StartCoroutine(WaitTimeDo(action, time));
        }
        private static IEnumerator WaitTimeDo(Action act, Single time = 2f)
        {
            if (act == null)
            {
                yield break;
            }
            yield return new WaitForSeconds(time);
            act.Invoke();
        }
        public static Coroutine WaitFrameEndCallback(this BaseUILogic logic, Action action)
        {
            return GameCoroutine.StartCoroutine(WaitFrameDo(action), logic.uiBinder.gameObject, true);
            //return logic.uiBinder.StartCoroutine(WaitFrameDo(action));
        }
        private static IEnumerator WaitFrameDo(Action act, Int32 fCount = 1)
        {
            if (act == null)
            {
                yield break;
            }
            while (fCount > 0)
            {
                fCount--;
                yield return GlobalFieldDefine.GlobalWaitForEndOfFrame;
            }
            act.Invoke();
        }

        public static void StopCoroutine(this BaseUILogic logic, Coroutine tar)
        {
            GameCoroutine.StopCoroutine(tar);
        }
        #endregion
        #region GameUIAnimationElement相关
        public static Single PlayAnimationIn(this BaseUILogic logic, IList<GameUIAnimationElement> list)
        {
            var count = list.Count;
            var time = 0f;
            GameUIAnimationElement tmp = null;
            for (var i = 0; i < count; i++)
            {
                tmp = list[i];
                //tmp.PlayUIInAnim();
                //这里因为PlayUIInAnim有点问题，拒绝使用它
                {
                    tmp.StopAndResetAllUIAnim(); // 停止掉所有动画
                    tmp.DoMoveIn();
                    tmp.DoRotationIn();
                    tmp.DoScaleIn();
                    tmp.DoFadeIn();
                    tmp.DoMusicIn();
                }
                if (tmp.fadeIn.enabled) time = Mathf.Max(time, tmp.fadeIn.time + tmp.fadeIn.delay);
                if (tmp.moveIn.enabled) time = Mathf.Max(time, tmp.moveIn.time + tmp.moveIn.delay);
                if (tmp.scaleIn.enabled) time = Mathf.Max(time, tmp.scaleIn.time + tmp.scaleIn.delay);
                if (tmp.rotationIn.enabled) time = Mathf.Max(time, tmp.rotationIn.time + tmp.rotationIn.delay);
            }
            return time;
        }
        public static Single PlayAnimationOut(this BaseUILogic logic, IList<GameUIAnimationElement> list)
        {
            var count = list.Count;
            var time = 0f;
            GameUIAnimationElement tmp = null;
            for (var i = 0; i < count; i++)
            {
                tmp = list[i];
                tmp.PlayUIOutAnim();
                if (tmp.fadeOut.enabled) time = Mathf.Max(time, tmp.fadeOut.time + tmp.fadeOut.delay);
                if (tmp.moveOut.enabled) time = Mathf.Max(time, tmp.moveOut.time + tmp.moveOut.delay);
                if (tmp.scaleOut.enabled) time = Mathf.Max(time, tmp.scaleOut.time + tmp.scaleOut.delay);
                if (tmp.rotationOut.enabled) time = Mathf.Max(time, tmp.rotationOut.time + tmp.rotationOut.delay);
            }
            return time;
        }
        #endregion
        #region 与GameUIParticalLoader 相关
        public static void PlayParticleSystem(this BaseUILogic logic, GameUIParticalLoader_V2 tar)
        {
            tar.gameObject.SetActive(true);
            if (tar.EffectGObj != null)
            {
                tar.PlayParticleSystem();
            }
            else
            {
                Coroutine tmp = null;
                tmp = logic.WaitConditionCallback(() => tar.EffectGObj != null, () =>
                {
                    logic.StopCoroutine(tmp);
                    tar.PlayParticleSystem();
                });
            }
        }
        #endregion
        #region 编辑器下某些逻辑里禁止UIBinder上自动的动画
#if UNITY_EDITOR
        public static void ForbidUIBinderAnimation(this UIBinder uibinder)
        {

            var type = typeof(UIBinder);
            var inAni = type.GetField("InAnimList", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var inList = inAni.GetValue(uibinder) as List<GameUIAnimationElement>;
            if (inList != null && inList.Count > 0)
            {
                UnityEditor.EditorUtility.DisplayDialog("发现不允许出现的GameUIAnimationElement",
                    "由于本逻辑脚本<" + uibinder.LogicFileName +
                    ">不允许使用自动播放动画的功能，所以弹出本对话框\n" +
                    "请删对应GameObject下的所有“UI动画绑定”\n" +
                    "更详细信息请看错误日志" +
                    uibinder.name + ",Hash:" + uibinder.GetHashCode(),
                    "确定");
                GameLog.LogError(uibinder.LogicFileName + " forbid Animation:InAnimList's Count Not Zero(0)", uibinder);
                throw new System.Exception(uibinder.LogicFileName + " forbid Animation:InAnimList's Count Not Zero(0)");
            }
            var loopAni = type.GetField("LoopAnimList", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var loopList = loopAni.GetValue(uibinder) as List<GameUIAnimationElement>;
            if (loopList != null && loopList.Count > 0)
            {
                UnityEditor.EditorUtility.DisplayDialog("发现不允许出现的GameUIAnimationElement",
                    "由于本逻辑脚本<" + uibinder.LogicFileName +
                    ">不允许使用自动播放动画的功能，所以弹出本对话框\n" +
                    "请删对应GameObject下的所有“UI动画绑定”\n" +
                    "更详细信息请看错误日志" +
                    uibinder.name + ",Hash:" + uibinder.GetHashCode(),
                    "确定");
                GameLog.LogError(uibinder.LogicFileName + " forbid Animation:LoopAnimList's Count Not Zero(0)", uibinder);
                throw new System.Exception(uibinder.LogicFileName + " forbid Animation:LoopAnimList's Count Not Zero(0)");
            }
            var outAni = type.GetField("OutAnimList", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var outist = outAni.GetValue(uibinder) as List<GameUIAnimationElement>;
            if (outist != null && outist.Count > 0)
            {
                UnityEditor.EditorUtility.DisplayDialog("发现不允许出现的GameUIAnimationElement",
                    "由于本逻辑脚本<" + uibinder.LogicFileName +
                    ">不允许使用自动播放动画的功能，所以弹出本对话框\n" +
                    "请删对应GameObject下的所有“UI动画绑定”\n" +
                    "更详细信息请看错误日志" +
                    uibinder.name + ",Hash:" + uibinder.GetHashCode(),
                    "确定");
                GameLog.LogError(uibinder.LogicFileName + " forbid Animation:OutAnimList's Count Not Zero(0)", uibinder);
                throw new System.Exception(uibinder.LogicFileName + " forbid Animation:OutcAnimList's Count Not Zero(0)");
            }
        }
#endif
        #endregion
    }
}
