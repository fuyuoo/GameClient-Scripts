using GameFramework.Logic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    public class UIVideoPlayer : MonoBehaviour
    {
        public GameObject SkipCutDownTime_PortraitObj;
        public GameObject SkipCutDownTime_LandscapeObj;

        public Button SkipVideo_PortraitBtn;
        public Button SkipVideo_LandscapeBtn;

        public Text cutDownTime_PortraitText;
        public Text cutDownTime_LandscapeText;

        private bool portrait = true;

        [SerializeField] private Camera videoCamera;

        private void Start()
        {
            InitUIState();
            //按钮适配
            AdjustButtonPosition();
        }

        private void InitUIState()
        {
            SkipCutDownTime_PortraitObj.SetActive(false);
            SkipVideo_PortraitBtn.gameObject.SetActive(false);
            SkipVideo_LandscapeBtn.gameObject.SetActive(false);
            SkipCutDownTime_LandscapeObj.gameObject.SetActive(false);
        }

        private void AdjustButtonPosition()
        {
            SkipVideo_PortraitBtn.transform.localPosition -= Vector3.up * ScreenFitUtil.Inst.OffsetBgHeight * 2;
            SkipCutDownTime_PortraitObj.transform.localPosition -= Vector3.up * ScreenFitUtil.Inst.OffsetBgHeight * 2;
        }

        public void InitData(UnityAction SkipEnd, bool Portrait = true)
        {
            this.portrait = Portrait;
            SkipVideo_PortraitBtn.onClick.AddListener(SkipEnd);
            SkipVideo_LandscapeBtn.onClick.AddListener(SkipEnd);
        }

        public void SetCameraSize(float cameraSize)
        {
            videoCamera.orthographicSize = cameraSize;
        }

        public void CutDownTime(int time)
        {
            time = time <= 0 ? 1 : time;
            if (portrait)
            {
                if (SkipCutDownTime_PortraitObj != null) SkipCutDownTime_PortraitObj.SetActive(true);
                if (SkipVideo_PortraitBtn != null) SkipVideo_PortraitBtn.gameObject.SetActive(false);
                if (cutDownTime_PortraitText != null) cutDownTime_PortraitText.text = time.ToString();
            }
            else
            {
                if (SkipCutDownTime_LandscapeObj != null) SkipCutDownTime_LandscapeObj.SetActive(true);
                if (SkipVideo_LandscapeBtn != null) SkipVideo_LandscapeBtn.gameObject.SetActive(false);
                if (cutDownTime_LandscapeText != null) cutDownTime_LandscapeText.text = time.ToString();
            }
        }

        public void EndCutDownTime()
        {
            if (portrait)
            {
                SkipCutDownTime_PortraitObj.SetActive(false);
                SkipVideo_PortraitBtn.gameObject.SetActive(true);
            }
            else
            {
                SkipCutDownTime_LandscapeObj.SetActive(false);
                SkipVideo_LandscapeBtn.gameObject.SetActive(true);
            }
        }

        void OnDestroy()
        {
            this.cutDownTime_PortraitText = null;
            this.cutDownTime_LandscapeText = null;

            this.SkipCutDownTime_PortraitObj = null;
            this.SkipCutDownTime_LandscapeObj = null;

            this.SkipVideo_PortraitBtn = null;
            this.SkipVideo_LandscapeBtn = null;

#if UNITY_EDITOR
            // GameVideo.OnVideoEnded();
#endif
        }
    }
}