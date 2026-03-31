using UnityEngine;
using UnityEngine.UI;
using GameFramework.Core;
using System;
using GameFramework.Base;
using GameFramework.Logic;

[RequireComponent(typeof(Text))]
public class TextFader : MonoBehaviour
{
    //字间距
    public float TextSpacing = 2f;

    //辅助偏移量
    public float TextAscentOffset = 1f;
    
    public bool IgnoreWhiteSpaces = true;
    public bool StartOnEnable = true;
    public float CharFadeDuration = 0.1f;

    /// <summary>
    /// 回调信息
    /// </summary>
    public Action CallBackAction { get; set; }

    private Color m_textColor;

    public CharLimiter CharLimiter;
    CharFader CharFader;
    Text text;

    int currentLetterIndex;
    float currentCharFadeTime;
    bool isSpecialCharStart = false; //判断颜色字符开始结束的标志

    void OnEnable()
    {
        if (CharLimiter == null)
            CharLimiter = gameObject.AddComponent<CharLimiter>();

        if (CharFader == null)
            CharFader = gameObject.AddComponent<CharFader>();

        CharLimiter.enabled = true;
        CharFader.enabled = true;

        text = GetComponent<Text>();
        m_textColor = new Color(text.color.r, text.color.g, text.color.b);

        if (StartOnEnable)
        {
            PerformAnimation();
        }
    }

    void OnDisable()
    {
        CharLimiter.enabled = false;
        CharFader.enabled = false;
    }

    public void PerformAnimation()
    {
        currentLetterIndex = 0;
        currentCharFadeTime = 0.0f;
    }

    void Update()
    {
        if (IgnoreWhiteSpaces)
        {
            var str = text.text;
            text.color = m_textColor;
            if (currentLetterIndex >= str.Length)
            {
                if (CallBackAction != null)
                {
                    CallBackAction();
                }

                GlobalFieldDefine.ETypingState = ETypingState.ETypingState_END;
                return;
            }

            var currentChar = str[currentLetterIndex];
            if (currentChar == '<')
            {
                isSpecialCharStart = true;
            }

            if (currentChar == '>')
            {
                isSpecialCharStart = false;
                currentLetterIndex++;
                return;
            }

            if (currentChar == ' ' || isSpecialCharStart == true)
            {
                currentLetterIndex++;
                return;
            }

            if (GlobalFieldDefine.isShowAllText == true)
            {
                enabled = false;
                GlobalFieldDefine.ETypingState = ETypingState.ETypingState_END;
                return;
            }

            CharFadeDuration = (float)GlobalFieldDefine.fShowTextTimer / str.Length;
        }

        GlobalFieldDefine.ETypingState = ETypingState.ETypingState_TYPING;
        CharLimiter.NumberOfLetters = currentLetterIndex + 1;

        currentCharFadeTime += Time.deltaTime;
        float progress = currentCharFadeTime / CharFadeDuration;
        if (progress >= 1.0f)
        {
            CharFader.SetCharAlpha(currentLetterIndex, 255);

            currentLetterIndex++;
            currentCharFadeTime = 0.0f;

            if (currentLetterIndex >= text.text.Length)
            {
                enabled = false;
                //BaseUICom a = gameObject.transform.parent.parent.GetComponent<BaseUICom>();
                if (CallBackAction != null)
                {
                    //a.GetUILogic<Dialog_Logic>().OnFinished();
                    CallBackAction();
                }

                GlobalFieldDefine.ETypingState = ETypingState.ETypingState_END;
            }
        }
        else
        {
            byte alpha = (byte)(progress * 255);
            CharFader.SetCharAlpha(currentLetterIndex, alpha);
        }
    }
}