using GameFramework.Logic;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameFramework.Logic
{

    [ExecuteInEditMode]
//[RequireComponent(typeof(Camera))]
    public class RipplingShader : MonoBehaviour
    {
        [FormerlySerializedAs("Img")][SerializeField]
        private GameImage m_Img;

        private Material m_Material;
        [Range(0, 5)] float BloomStrength = 0;
        [Range(0, 1)] float Alpha = 1;
        [Range(0, 1)] float WaveAmplitude = 0;
        [Range(0, 50)] float WaveSpeed = 0;
        [Range(0, 5)] float VortexStrength = 0;
        [Range(0, 1)] float VortexRadius = 0;
        [Range(0, 1)] float AlplhaTexAlpha = 0;

        [Range(0, 0.2f)][Tooltip("波纹显示强度")][SerializeField]
        private float Peak = 0.035f;

        [Range(0.0f, 1.0f)][Tooltip("波峰数量")][SerializeField]
        private float WaveScaleNumber = 0.035f;

        float WaveScale;

        [Range(3, 10f)][Tooltip("渐隐速度")][SerializeField]
        private float VanishingSpeed = 3.0f;

        public bool play;

        float time;


        int _AlplhaTexAlpha;
        int _BloomStrength;
        int _WaveAmplitude;
        int _MainTexFxAlpha;
        int _VortexStrength;
        int _VortexRadius;
        int _WaveSpeed;
        int _customtime;
        int _WaveScale;

        private void Awake()
        {
            if (ScreenFitUtil.Inst.UIScale > 1)
            {
                m_Img.rectTransform.sizeDelta *= ScreenFitUtil.Inst.UIScale;
            }
        }

        private void Start()
        {
            time = 0;
            m_Material = HotfixUtils.Inst.GetUIMaterialByType(7);
            if (m_Material == null)
            {
                Debug.LogError("Failed to get UI material from HotfixUtils.");
                return;
            }

            m_Img.material = m_Material;
            _AlplhaTexAlpha = Shader.PropertyToID("_AlplhaTexAlpha");
            _BloomStrength = Shader.PropertyToID("_BloomStrength");
            _WaveAmplitude = Shader.PropertyToID("_WaveAmplitude");
            _MainTexFxAlpha = Shader.PropertyToID("_MainTexFxAlpha");
            _VortexStrength = Shader.PropertyToID("_VortexStrength");
            _VortexRadius = Shader.PropertyToID("_VortexRadius");
            _WaveSpeed = Shader.PropertyToID("_WaveSpeed");
            _customtime = Shader.PropertyToID("_customtime");
            _WaveScale = Shader.PropertyToID("_WaveScale");
            m_Material.EnableKeyword("ENABLE_EFFECT");
        }

        public void Init(float Peak = 0.1124f, float WaveScaleNumber = 0.603f, float VanishingSpeed = 3f)
        {
            this.play = true;
            this.Peak = Peak;
            this.WaveScaleNumber = WaveScaleNumber;
            this.VanishingSpeed = VanishingSpeed;
        }

        private void Update()
        {
            WaveScale = Mathf.Lerp(1, 0, WaveScaleNumber);
            m_Material.SetFloat(_AlplhaTexAlpha, AlplhaTexAlpha);
            m_Material.SetFloat(_BloomStrength, BloomStrength);
            m_Material.SetFloat(_WaveAmplitude, WaveAmplitude);
            m_Material.SetFloat(_MainTexFxAlpha, Alpha);
            m_Material.SetFloat(_VortexStrength, VortexStrength);
            m_Material.SetFloat(_VortexRadius, VortexRadius);
            m_Material.SetFloat(_WaveSpeed, WaveSpeed);
            m_Material.SetFloat(_customtime, time);
            m_Material.SetFloat(_WaveScale, WaveScale);
            if (play == true)
            {
                time += Time.deltaTime;
                if (time < 0.8f)
                {
                    Alpha = 1;
                    BloomStrength = Mathf.Lerp(0, 1, time);
                    AlplhaTexAlpha = Mathf.Lerp(0, 1, time);
                }
                else
                {
                    BloomStrength = Mathf.Lerp(1, 0, time / 3);
                    Alpha = Mathf.Lerp(1.2f, 0, time / VanishingSpeed);
                    AlplhaTexAlpha = Mathf.Lerp(1.2f, 0, time / VanishingSpeed);
                    if (BloomStrength <= 0 && Alpha <= 0 && AlplhaTexAlpha <= 0 &&
                        m_Material.IsKeywordEnabled("ENABLE_EFFECT"))
                    {
                        m_Material.DisableKeyword("ENABLE_EFFECT");
                    }
                }

                WaveAmplitude = Mathf.Lerp(0, Peak, time * 2);
                VortexRadius = Mathf.Lerp(0, 0.8f, time * 5);
                VortexStrength = Mathf.Lerp(0, 2, time * 5);
                WaveSpeed = Mathf.Lerp(0, 8, time);
            }
            else
            {
                time = 0;
                BloomStrength = 0;
                Alpha = 1;
                WaveAmplitude = 0;
                VortexRadius = 0;
                VortexStrength = 0;
                WaveSpeed = 0;
                AlplhaTexAlpha = 0;
                if (!m_Material.IsKeywordEnabled("ENABLE_EFFECT"))
                    m_Material.EnableKeyword("ENABLE_EFFECT");
            }
        }

        private void OnDestroy()
        {
        }
    }
}