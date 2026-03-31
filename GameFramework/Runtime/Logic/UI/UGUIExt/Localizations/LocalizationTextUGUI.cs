/****************************************************************
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ E-MAIL: zhaochaofan@cyou-inc.com
 * @ CREATE TIME: 2025年12月17日 13:57:57
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年12月17日 18:01:00
 * @ DESCRIPTION:
 ****************************************************************/

using GameFramework.Core;
using TMPro;
using UnityEngine;

namespace GameFramework.Logic.Localizations
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class LocalizationTextUGUI : AsyncLocalizationBase<TextMeshProUGUI, TMP_FontAsset>
    {
        /// <summary>
        /// 当前文本使用的多语言字典表的ID
        /// </summary>
        [SerializeField]
        private int languageKeyID = 0;
        /// <summary>
        /// 当前文本使用的字体颜色ID->UIFontColor表
        /// </summary>
        [SerializeField]
        private int FontColorID = 0;

        private object[] paramArr;
        private GameTextType type = GameTextType.GENERAL;


        protected override void SetTarget(TextMeshProUGUI target, TMP_FontAsset result)
        {
            target.font = result;
            target.enabled = true;
        }

        protected override void OnLanguageChanged()
        {
            base.OnLanguageChanged();
            RefreshLanguageText();
            RefreshColor();
        }

        /// <summary>
        ///使用保存参数刷新显示文本内容
        /// </summary>
        public void RefreshLanguageText()
        {
            int paramCount = paramArr != null ? paramArr.Length : 0;

            switch (type)
            {
                case GameTextType.MISSION:
                    int needCount = 3;
                    if (paramCount < needCount)
                    {
                        GameLog.LogError("多语言文本附加参数数量不合法,现有:{0},需要:{1}", paramCount, needCount); return;
                    }
                    if (paramArr.Length >= needCount)
                    {
                        target.text = HotfixUtils.Inst.GetDes((int)paramArr[0], (int)paramArr[1], (int)paramArr[2]);
                    }
                    break;
                case GameTextType.CONCAT:
                    if (paramArr.Length > 0)
                    {
                        target.text = GameLocalization.GetText(languageKeyID) + paramArr[0];
                    }
                    break;
                case GameTextType.GROUP:
                    string showText = "";
                    for (int i = 0; i < paramArr.Length; i++)
                    {
                        GameTextParam param = paramArr[i] as GameTextParam;
                        if (param == null || param.languageKeyID <= 0) continue;
                        if (param.paramArr == null || param.paramArr.Length == 0)
                        {
                            showText += GameLocalization.GetText(param.languageKeyID, new object[0]);
                        }
                        else
                        {
                            showText += GameLocalization.GetText(param.languageKeyID, param.paramArr);
                        }
                    }
                    target.text = showText;
                    break;
                default:
                    if (languageKeyID <= 0) return;
                    if (paramCount == 0)
                    {
                        target.text = GameLocalization.GetText(languageKeyID);
                    }
                    else
                    {
                        target.text = GameLocalization.GetText(languageKeyID, paramArr);
                    }
                    break;
            }
        }

        /// <summary>
        /// 设置多语言文本内容
        /// </summary>
        public void SetLanguageStr(int id, params object[] paramArr)
        {
            SetLanguageStrByType(GameTextType.GENERAL, id, paramArr);
        }

        /// <summary>
        /// 通过文本类型设置多语言文本内容(有复杂处理文本逻辑的需调用此函数)
        /// </summary>
        public void SetLanguageStrByType(GameTextType type, int id, params object[] paramArr)
        {
            this.type = type;
            this.languageKeyID = id;
            this.paramArr = paramArr;
            RefreshLanguageText();
        }

        #region  字色
        /// <summary>
        /// 刷新字体颜色
        /// </summary>
        public void RefreshColor()
        {
            if (FontColorID > 0)
            {
                string color = HotfixUtils.Inst.GetUIFontColor(FontColorID);
                if (!string.IsNullOrEmpty(color))
                {
                    string[] colors = color.Split("|");
                    if (colors.Length > 1)
                    {
                        Color color1;
                        if (ColorUtility.TryParseHtmlString("#" + colors[0], out color1))
                        {
                            Color color2;
                            if (ColorUtility.TryParseHtmlString("#" + colors[1], out color2))
                            {
                                VertexGradient vertex = new VertexGradient(color1, color1, color2, color2);
                                target.enableVertexGradient = true;
                                target.colorGradient = vertex;
                                target.color = Color.white;
                            }

                        }
                    }
                    else if (colors.Length == 1)
                    {
                        Color color1;
                        if (ColorUtility.TryParseHtmlString("#" + colors[0], out color1))
                        {
                            target.color = color1;
                            target.enableVertexGradient = false;
                        }
                    }
                }
            }

        }
        /// <summary>
        /// 设置字体颜色ID
        /// </summary>
        /// <param name="colorID"></param>
        public void SetColor(int colorID)
        {
            FontColorID = colorID;
            RefreshColor();
        }
        #endregion
    }
}