using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    [DisallowMultipleComponent]
#if UNITY_2017_1_OR_NEWER
    [DefaultExecutionOrder(-20)]
#endif
    public class ScreenFullAdaptive : MonoBehaviour
    {
        [SerializeField] private bool OpenAdaptive = true;

        [SerializeField] private bool OpenLiuhaiSphere = true;

        //true 按sizeDelta适配
        //false 按localScale缩放
        [SerializeField] private bool isFullBg = true;

        private Vector3 offsetBgHeight;

        private void Awake()
        {
            RectTransform rectTransform = transform as RectTransform;

            if (OpenLiuhaiSphere)
            {
                //处理刘海平和圆角屏
                if (ScreenFitUtil.Inst.HasNotchInScreen || ScreenFitUtil.Inst.IsSphereScreen)
                {
                    offsetBgHeight = Vector3.up * ScreenFitUtil.Inst.UINotchSize * rectTransform.pivot.y;
                    GameUIAnimationElement gameUIAnimationElement = transform.GetComponent<GameUIAnimationElement>();
                    if (null != gameUIAnimationElement)
                    {
                        if (gameUIAnimationElement.moveIn != null)
                        {
                            gameUIAnimationElement.initialData.startAnchoredPosition += offsetBgHeight;
                        }

                        if (gameUIAnimationElement.moveOut != null)
                        {
                            gameUIAnimationElement.moveOut.positionTo += offsetBgHeight;
                        }

                        gameUIAnimationElement.rectTransform.anchoredPosition3D += offsetBgHeight;
                    }
                    else
                    {
                        rectTransform.anchoredPosition3D += offsetBgHeight;
                    }
                }
            }

            if (OpenAdaptive)
            {
                if (isFullBg)
                {
                    //处理缩放
                    if (ScreenFitUtil.Inst.UIScale > 1)
                    {
                        Image image = transform.GetComponent<Image>();
                        if (null != image)
                            image.preserveAspect = false;
                        //当比ipda还宽（趋于正方行）为了左右不留黑边，特此处理
                        rectTransform.sizeDelta *= ScreenFitUtil.Inst.UIScale; //0.5625 0.461538
                    }
                }
                else
                {
                    //处理缩放
                    if (ScreenFitUtil.Inst.UIScale > 1)
                    {
                        //当比ipda还宽（趋于正方行）为了左右不留黑边，特此处理
                        transform.localScale *= ScreenFitUtil.Inst.UIScale; //0.5625 0.461538
                    }
                }
            }
        }
    }
}