using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;

namespace GameFramework.Logic
{
    public class InputManager : MonoBehaviour
    {
        private Canvas m_Canvas0 = null;
        private Transform m_ParticleTran = null;
        public static ParticleSystem onClickParticle { get; private set; }

        #region ===== Unity MonoBehaviour 接口 =====

        void Update()
        {
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                //
            }

            #region

#if UNITY_STANDALONE_WIN
            if (Input.GetKey(KeyCode.F11))
            {
                Screen.fullScreen = true;
                Screen.SetResolution(1920, 1080, true);
            }

            if (Input.GetKey(KeyCode.Escape))
            {
                Application.Quit();
            }
#endif

            #endregion
        }

        private void GetEffect()
        {
            m_Canvas0 = HotfixUtils.Inst.GetUIRootCanva(0);
            if (null == m_Canvas0)
            {
                GameLog.LogError("canvas0 is null");
                return;
            }

            GameEffect.CreateUIEffectAsync(GlobalFieldDefine.DianjiPingMu, transform, (effectObj) =>
            {
                m_ParticleTran = (effectObj as GameObject).transform;
                m_ParticleTran.rotation = Quaternion.identity;
                onClickParticle = m_ParticleTran.GetComponent<ParticleSystem>();
                PlayEffect();
            });
        }

        private void PlayEffect()
        {
            if (null == m_ParticleTran || null == onClickParticle) return;
            Vector3 vecMousePos = m_Canvas0.worldCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x,
                    Input.mousePosition.y, m_Canvas0.transform.position.z));
            m_ParticleTran.position = vecMousePos;
            onClickParticle.gameObject.SetActive(true);
            onClickParticle.Play();
        }

        #endregion
    }
}