using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Logic
{
    /**
 *      190705, dyj, 动画控制器
 * */
    public class GameUIAnimationController : MonoBehaviour
    {
        public void Play()
        {
            PlayAll(this.transform);
        }
        private void PlayAll(Transform transParent)
        {
            GameUIAnimationElement tweenParent = transParent.GetComponent<GameUIAnimationElement>();
            if(tweenParent != null)
            {
                tweenParent.ReseAllAnimTween();
                tweenParent.PlayUIInAnim();
            }
            for (int i = 0; i < transParent.childCount; i++)
            {
                Transform transChild = transParent.GetChild(i);
                GameUIAnimationElement tweenChild = transChild.GetComponent<GameUIAnimationElement>();
                if (tweenChild != null)
                {
                    tweenChild.ReseAllAnimTween();
                    tweenChild.PlayUIInAnim();
                }
                if (tweenChild != null && transChild.childCount > 0)
                    PlayAll(tweenChild.transform);
            }
        }
    }
}
