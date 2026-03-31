// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SpriteMaskExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      administrator
// Email:       administrator@cyou-inc.com
// Version:     v1.0.0
// Description: 精灵Mask扩展类。
// ========================================================================

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public static class SpriteMaskExtension
{
    public static TweenerCore<float, float, FloatOptions> DOAlphaCutoff(this SpriteMask target, float endValue, float duration)
    {
        if (endValue > 1)
        {
            endValue = 1;
        }
        else if (endValue < 0)
        {
            endValue = 0;
        }

        TweenerCore<float, float, FloatOptions> t = DOTween.To(() => target.alphaCutoff, x => target.alphaCutoff = x, endValue, duration);
        t.SetTarget(target);

        return t;
    }
}