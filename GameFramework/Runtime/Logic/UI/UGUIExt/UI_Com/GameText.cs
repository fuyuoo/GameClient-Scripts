using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using GameFramework.Core;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GameFramework.Logic
{
    public enum GameTextType
    {
        GENERAL,//常规
        MISSION,//任务
        CONCAT,  //多语言后，拼接自定义内容
        GROUP,  //一组多语言拼接
    }

    public class GameTextParam
    {
        public int languageKeyID = 0;
        public object[] paramArr;

        public GameTextParam(int languageKeyID)
        {
            this.languageKeyID = languageKeyID;
        }

        public GameTextParam(int languageKeyID, params object[] paramArr)
        {
            this.languageKeyID = languageKeyID;
            this.paramArr = paramArr;
        }
    }

    // 添加到AddCompentMenu中
    [AddComponentMenu("游戏UI/GameText")]
    public class GameText : TMPro.TextMeshProUGUI
    {
        #region 编辑器下 使用的脚本内容
#if UNITY_EDITOR
        #region 属性定义
        // 默认字体路径
        public static string fontFilePath = "Assets/GameResource/UIResource/Font/FZY4KGBK.asset";
        public static int DefaultFontSize = 36;
        // 测试用的多语言模拟参数列表
        public string ParamList = "";
        #endregion

        #region 属性变化，和属性检查
        protected sealed override void Reset()
        {
            base.Reset();
            TMP_FontAsset usedFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontFilePath);
			if (usedFont == null)
			{
				GameLog.LogError("没有找到默认字体：" + fontFilePath);
			}
            font = usedFont;
            fontStyle = FontStyles.Normal;
            autoSizeTextContainer = false;
            if (raycastTarget)
            {
                GameButton btn = gameObject.GetComponent<GameButton>();
                if (btn == null)
                {
                    raycastTarget = false;
                    GameLog.Info("没有找到任何Button对象，不可以开启raycastTarget属性！");
                }
            }
            if (alignment != TextAlignmentOptions.Center)
                alignment = TextAlignmentOptions.Center;
            fontSize = DefaultFontSize;
            richText = false;

            if (overflowMode != TextOverflowModes.Truncate)
                overflowMode = TextOverflowModes.Truncate;
            characterSpacing = -3;
        }

        // 属性发生变化后的回调，用来处理纹理是否正确，各项配置是否合理，例如: ImageType这个选项不可以选择Tiled
        protected sealed override void OnValidate()
        {
            base.OnValidate();
        }

        #endregion
#endif
        #endregion

        #region  ======================== 运行时扩展代码 =========================
        // 语言选择
        public LanguageEnum language;
        // 是否支持Mask
        [SerializeField]
        private bool IsMaskAble = false;
#pragma warning disable CS0414
		/// <summary>
		/// 这东西不是完全没有用，编辑器下有点用，所以去掉warning
		/// warning CS0414: The private field `GameFramework.Core.GameText.IsOpenShadow' is assigned but its value is never used
		/// </summary>
        [SerializeField]
        private bool IsOpenShadow = false;
#pragma warning restore CS0414
        /// <summary>
        /// 当前文本使用的多语言字典表的ID
        /// </summary>
        public int languageKeyID = 0;

        /// <summary>
        /// 当前文本使用的多语言资源表的ID，用于切换字体
        /// </summary>
        public int languageFontID = 0;
        /// <summary>
        /// 当前文本使用的字体颜色ID->UIFontColor表
        /// </summary>
        public int FontColorID=0;

        /// <summary>
        /// 通过接口设置的文本参数、文本类型
        /// </summary>
        private object[] paramArr;
        private GameTextType type = GameTextType.GENERAL;


        protected void Start()
        {
            if (Application.isPlaying)
            {
                RefreshLanguageText();
                RefreshColor();
                if (languageFontID > 0)
                {
                    GameLocalization.LoadFont(languageFontID, (font) =>
                    {
                        if (font != this.font)
                        {
                            this.font = font;
                        }
                    });
                }
            }
        }

        protected override void OnDestroy()
        {
            //if(evtLanguageChange != null) GameEventSystem.Inst.RemoveEventListener(evtLanguageChange);
        }

        /// <summary>
        ///使用保存参数刷新显示文本内容
        /// </summary>
        public void RefreshLanguageText()
        {
            int paramCount = paramArr != null ? paramArr.Length : 0;

            switch (type) {
                case GameTextType.MISSION:
                    int needCount = 3;
                    if (paramCount < needCount) {
                        GameLog.LogError("多语言文本附加参数数量不合法,现有:{0},需要:{1}", paramCount, needCount);return;
                    }
                    if (paramArr.Length >= needCount)
                    {
                        text = HotfixUtils.Inst.GetDes((int)paramArr[0], (int)paramArr[1], (int)paramArr[2]);
                    }
                    break;
                case GameTextType.CONCAT:
                    if (paramArr.Length > 0)
                    {
                        text = GameLocalization.GetText(languageKeyID) + paramArr[0];
                    }
                    break;
                case GameTextType.GROUP:
                    string showText="";
                    for (int i=0;i<paramArr.Length;i++)
                    {
                        GameTextParam param = paramArr[i] as GameTextParam;
                        if(param == null || param.languageKeyID <= 0)continue;
                        if (param.paramArr == null || param.paramArr.Length==0)
                        {
                            showText +=  GameLocalization.GetText(param.languageKeyID,new object[0]);
                        }
                        else
                        {
                           showText += GameLocalization.GetText(param.languageKeyID,param.paramArr);
                        }
                    }
                    text = showText;
                    break;
                default:
                    if (languageKeyID <= 0) return;
                    if (paramCount == 0)
                    {
                        text = GameLocalization.GetText(languageKeyID);
                    }
                    else
                    {
                        text = GameLocalization.GetText(languageKeyID, paramArr);
                    }
                    break;
            }
        }

        /// <summary>
        /// 设置多语言文本内容
        /// </summary>
        public void SetLanguageStr(int id,params object[] paramArr)
        {
            SetLanguageStrByType(GameTextType.GENERAL,id,paramArr);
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
            if(FontColorID>0)
            {
                string color=HotfixUtils.Inst.GetUIFontColor(FontColorID);
                if(!string.IsNullOrEmpty(color))
                {
                    string[] colors=color.Split("|");
                    if(colors.Length>1)
                    {
                        Color color1;
                        if (ColorUtility.TryParseHtmlString("#" + colors[0], out color1))
                        {
                            Color color2;
                            if (ColorUtility.TryParseHtmlString("#" + colors[1], out color2))
                            {
                                VertexGradient vertex=new VertexGradient(color1,color1,color2,color2);
                                this.enableVertexGradient=true;
                                this.colorGradient=vertex;
                                this.color=Color.white;
                            }

                        }
                    }else if(colors.Length==1)
                    {
                        Color color1;
                        if (ColorUtility.TryParseHtmlString("#" + colors[0], out color1))
                        {
                            this.color=color1;
                            this.enableVertexGradient=false;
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
        #endregion
    }
}

