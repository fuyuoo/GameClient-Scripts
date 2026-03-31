/****************************************************************
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ E-MAIL: zhaochaofan@cyou-inc.com
 * @ CREATE TIME: 2025年12月17日 17:08:46
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年12月17日 17:41:44
 * @ DESCRIPTION:
 ****************************************************************/

using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;

namespace GameFramework.Logic.Localizations
{
    public abstract class AsyncLocalizationBase<TTarget, TResult> : MonoBehaviour where TResult : Object
    {
        [SerializeField]
        private int languageAssetID = 0;
        public int LanguageAssetID { get { return languageAssetID; } }

        [SerializeField]
        protected TTarget target;
        private ResAssetResult handle;

        protected void Start()
        {
            GameEvent.AddEventListenerDepend(CE_LanguageChange.ID, this.gameObject, evt => OnLanguageChanged());
            OnLanguageChanged();
        }

        protected void OnDestroy()
        {
            if (handle != null)
                handle.Release();
        }

        protected virtual void OnLanguageChanged()
        {
            if (languageAssetID <= 0)
                return;

            GameLocalization.LoadAsset<Sprite>(languageAssetID, result =>
            {
                if (!result.isValid)
                {
                    GameLog.LogError("Load localization asset failed, asset id:{0}, current language:{1}", languageAssetID, GameLocalization.CurrentLanguage);
                    return;
                }

                handle?.Release();
                handle = result;

                if (target == null)
                    target = GetComponent<TTarget>();

                if (target != null)
                {
                    SetTarget(target, handle.GetAsset<TResult>());
                } 
            });
        }

        protected abstract void SetTarget(TTarget target, TResult result);
    }
}