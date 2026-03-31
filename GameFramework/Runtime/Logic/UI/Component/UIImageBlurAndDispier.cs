using GameFramework.Logic;
using System;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameFramework.Logic
{

    [RequireComponent(typeof(UnityEngine.UI.Image))]
    [DisallowMultipleComponent]
    public class UIImageBlurAndDispier : MonoBehaviour
    {
        /// <summary>
        /// 材质球
        /// </summary>
        [FormerlySerializedAs("materialSource")][SerializeField]
        private Material m_materialSource;

        /// <summary>
        /// shader的属性
        /// </summary>
        [SerializeField] private ShaderPropertiesData[] shaderPropertiesDatat;

        /// <summary>
        /// 数据长度
        /// </summary>
        private int len = 0;

        /// <summary>
        /// 流逝的时间
        /// </summary>
        private float curPassTime = 0;

        /// <summary>
        /// 每个数据增加的变量不同
        /// </summary>
        private float[] curPerPassTimes;
        // Start is called before the first frame update

        private Material material;
        private int finishCount = 0;
        private UnityEngine.UI.Image m_image;

        private void Awake()
        {
            if (null == m_image)
            {
                m_image = transform.GetComponent<GameImage>();
            }
        }

        void Start()
        {
            material = new Material(m_materialSource);
            len = shaderPropertiesDatat.Length;
            curPerPassTimes = new float[len];
            RestData();
        }

        void Update()
        {
            if (null == material || finishCount >= len)
            {
                return;
            }

            curPassTime += Time.deltaTime;
            for (var i = 0; i < len; i++)
            {
                UpdateShaderProperty(i);
            }

            if (finishCount >= len)
            {
                m_image.material = null;
            }
        }

        private void UpdateShaderProperty(int index)
        {
            var data = shaderPropertiesDatat[index];
            if (!data.autoStart || curPassTime < data.dalyTime || data.finished) return;

            float newValue;
            if (data.revertPlay)
            {
                if (curPerPassTimes[index] < data.startValue)
                {
                    curPerPassTimes[index] += (Time.deltaTime / data.duringTime * data.perTime);
                    newValue = data.startValue - curPerPassTimes[index] + data.endValue;
                }
                else
                {
                    FinishAnimation(index);
                    return;
                }
            }
            else
            {
                if (curPerPassTimes[index] < data.endValue)
                {
                    curPerPassTimes[index] += (Time.deltaTime / data.duringTime * data.perTime);
                    newValue = curPerPassTimes[index];
                }
                else
                {
                    FinishAnimation(index);
                    return;
                }
            }

            if (material.HasProperty(data.shaderPropertieTag))
            {
                material.SetFloat(data.shaderPropertieTag, newValue);
            }
        }

        private void FinishAnimation(int index)
        {
            finishCount++;
            shaderPropertiesDatat[index].finished = true;
        }

#if UNITY_EDITOR
        private void OnEnable()
        {
            RestData();
        }

        void Reset()
        {
            m_image = transform.GetComponent<UnityEngine.UI.Image>();
            if (null != m_image)
                material = m_image.material;
        }

        private void OnDestroy()
        {
            if (null != material)
            {
                Destroy(material);
                //Resources.UnloadAsset(material);
                material = null;
            }

            m_image.material = null;
        }

#endif

        /// <summary>
        /// 播放完成后如果需要重新再播放的化 可以调用RestData
        /// </summary>
        public void RestData()
        {
            m_image.material = material;
            finishCount = 0;
            curPassTime = 0;
            for (int i = 0; i < len; i++)
            {
                shaderPropertiesDatat[i].shaderPropertieTag =
                        Shader.PropertyToID(shaderPropertiesDatat[i].shaderPropertieName);
                shaderPropertiesDatat[i].revertPlay =
                        shaderPropertiesDatat[i].endValue < shaderPropertiesDatat[i].startValue;
                shaderPropertiesDatat[i].perTime =
                        Math.Abs(shaderPropertiesDatat[i].endValue - shaderPropertiesDatat[i].startValue);
                shaderPropertiesDatat[i].finished = false;
                if (shaderPropertiesDatat[i].revertPlay)
                    curPerPassTimes[i] = shaderPropertiesDatat[i].endValue;
                else
                    curPerPassTimes[i] = shaderPropertiesDatat[i].startValue;
                if (material.HasProperty(shaderPropertiesDatat[i].shaderPropertieTag))
                {
                    material.SetFloat(shaderPropertiesDatat[i].shaderPropertieTag, shaderPropertiesDatat[i].startValue);
                }
            }
        }
    }

    [Serializable]
    struct ShaderPropertiesData
    {
        /// <summary>
        /// haderPropertie
        /// </summary>
        public string shaderPropertieName;

        /// <summary>
        /// 延迟时间
        /// </summary>
        public float dalyTime;

        /// <summary>
        /// 持续时间
        /// </summary>
        public float duringTime;

        /// <summary>
        /// 起始值
        /// </summary>
        public float startValue;

        /// <summary>
        /// 最终值
        /// </summary>
        public float endValue;

        /// <summary>
        /// 是否自动播放
        /// </summary>
        public bool autoStart;

        [HideInInspector] public int shaderPropertieTag;

        [HideInInspector] public bool revertPlay;

        /// <summary>
        /// 每一帧的增量
        /// </summary>
        [HideInInspector] public float perTime;

        /// <summary>
        /// 是否播放完
        /// </summary>
        [HideInInspector] public bool finished;
    }
}