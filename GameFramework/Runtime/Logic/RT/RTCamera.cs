// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    RTBase.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: RTCamera Camera RenderTexture基类。
// ========================================================================

using System;
using UnityEngine;

public class RTCamera : RTBase
{
    public Camera RTCam;

    protected override void Awake()
    {
        base.Awake();
        //常规检查属性是否为空
        if (RTCam == null)
        {
            throw new System.NullReferenceException("RTCam == null");
        }

        InitRT();
    }

    public override void InitRT()
    {
        base.InitRT();
        if (TargetRT != null)
        {
            RTCam.targetTexture = TargetRT;
        }
        else
        {
            Debug.LogError("TargetRT is null in RTCamera.InitRT()");
        }
    }

    public void SetCameraEnable(Boolean isActive)
    {
        RTCam.enabled = isActive;
    }
}