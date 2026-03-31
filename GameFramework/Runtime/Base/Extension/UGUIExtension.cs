// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UGUIExtension.cs
// Time:        2022-01-08 19:39:51
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: UGUIExtension
// ========================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public static class UGUIExtension
{
    public static IEnumerator FadeToAlpha(this CanvasGroup canvasGroup, float alpha, float duration)
    {
        float time = 0f;
        float originalAlpha = canvasGroup.alpha;
        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(originalAlpha, alpha, time / duration);
            yield return new WaitForEndOfFrame();
        }

        canvasGroup.alpha = alpha;
    }

    public static IEnumerator SmoothValue(this Slider slider, float value, float duration)
    {
        float time = 0f;
        float originalValue = slider.value;
        while (time < duration)
        {
            time += Time.deltaTime;
            slider.value = Mathf.Lerp(originalValue, value, time / duration);
            yield return new WaitForEndOfFrame();
        }

        slider.value = value;
    }
    
    // /// <summary>
    // /// 本质设置国际化通过C#
    // /// </summary>
    // /// <param name="text"></param>
    // /// <param name="id"></param>
    // public static void SetText(this TMP_Text text, int id)
    // {
    //     // text.text = Table
    // }
}
