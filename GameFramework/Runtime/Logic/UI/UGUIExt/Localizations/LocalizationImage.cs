/****************************************************************
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ E-MAIL: zhaochaofan@cyou-inc.com
 * @ CREATE TIME: 2025年12月17日 13:57:46
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年12月17日 17:34:36
 * @ DESCRIPTION:
 ****************************************************************/

using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic.Localizations
{
    [RequireComponent(typeof(Image))]
    public class LocalizationImage : AsyncLocalizationBase<Image, Sprite>
    {
        protected override void SetTarget(Image target, Sprite result)
        {
            target.sprite = result;
            target.enabled = true;
        }
    }
}