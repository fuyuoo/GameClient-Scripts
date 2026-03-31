using GameFramework.Logic;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    public class UIParticlePretreated : MonoBehaviour
    {
        public List<Canvas> SubCanvas { get; } = new();

        private List<RawImage> SubRawImages { get; } = new();

        public List<ParticleSystemRenderer> SubRenderers { get; } = new();

        public List<ParticleSystem> ParticleSystems { get; } = new();

        [InfoBox("大多数情况下，只有全屏特效有适配的需求，当然特殊情况下特效也要跟着适配\n" +
                 "，比如说某个界面大背景等比拉伸了，这个特效需要跟着背景适配防止穿帮")]
        [LabelText("特效的RawImage等比拉伸")]
        [DisableIf("IsAdaptByScale")]
        public bool IsAdapt = true;

        [LabelText("整个特效的Scale等比缩放")][DisableIf("IsAdapt")]
        public bool IsAdaptByScale = false;

        private GameSortingElement m_GameSortingElement;

        [LabelText("特效按item进行适配")] public bool IsAdaptByItem = false;

        //特效总时长
        private float particleDurationTime = -1;

        // Start is called before the first frame update
        void Start()
        {
            //当以宽度进行适配时，因为UI整体被缩小
            if (ScreenFitUtil.Inst != null && ScreenFitUtil.Inst.UIMatchMode == 0)
            {
                if (IsAdaptByScale)
                    transform.localScale *= ScreenFitUtil.Inst.UIScale;
                else
                {
                    //RawImage进行等比拉伸
                    if (IsAdapt)
                    {
                        int len = SubRawImages.Count;
                        for (int i = 0; i < len; i++)
                        {
                            if (SubRawImages[i] != null)
                            {
                                SubRawImages[i].rectTransform.localScale *= ScreenFitUtil.Inst.UIScale;
                            }
                        }
                    }
                }
            }
            else
            {
                if (IsAdaptByItem)
                {
                    float factor = transform.localScale.y / ScreenFitUtil.Inst.UIMainBgScale;
                    transform.localScale = new Vector3(transform.localScale.x * factor, transform.localScale.y,
                            transform.localScale.z);
                }
            }
        }

        public float GetParticleDurationTime()
        {
            if (particleDurationTime == -1)
            {
                for (int i = 0; i < ParticleSystems.Count; i++)
                {
                    if (null != ParticleSystems[i])
                    {
                        if (particleDurationTime < ParticleSystems[i].main.duration)
                            particleDurationTime = ParticleSystems[i].main.duration;
                    }
                }
            }

            return particleDurationTime;
        }

        /// <summary>
        /// 这个主要是针对动态加载的特效 需要调一下特效的层级
        /// </summary>
        /// <param name="orderStep"></param>
        /// <param name="maskInteraction"></param>
        public void SetLayerAndOrder(int orderStep = 1,
                SpriteMaskInteraction maskInteraction = SpriteMaskInteraction.None)
        {
            if (null == m_GameSortingElement)
                m_GameSortingElement = gameObject.AddComponent<GameSortingElement>();
            m_GameSortingElement.UpdateOrderStepMaskPretreated(orderStep, maskInteraction, this);
        }
    }
}