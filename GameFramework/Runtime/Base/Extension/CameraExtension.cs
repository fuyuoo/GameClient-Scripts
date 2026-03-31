// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    CameraExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 摄像机组件的扩展实现。
// ========================================================================

using UnityEngine;

public static class CameraExtension
{
    /// <summary>
    /// 关闭所有层渲染。
    /// </summary>
    /// <param name="camera"></param>
    public static void CloseAllCullingMask(this Camera camera)
    {
        camera.cullingMask = 0;
    }

    /// <summary>
    /// 关闭摄像机指定图层的渲染。
    /// </summary>
    /// <param name="camera"></param>
    /// <param name="layers"></param>
    public static void CloseCullingMask(this Camera camera, params int[] layers)
    {
        if (camera == null)
        {
            return;
        }

        int len = layers.Length;
        if (len <= 0)
        {
            return;
        }

        int layerVal = camera.cullingMask;
        for (int i = 0; i < len; i++)
        {
            layerVal &= ~(1 << layers[i]);
        }

        camera.cullingMask = layerVal;
    }

    /// <summary>
    /// 打开摄像机层渲染。
    /// </summary>
    /// <param name="camera"></param>
    /// <param name="layers"></param>
    public static void OpenCullingMask(this Camera camera, params int[] layers)
    {
        if (camera == null)
        {
            return;
        }

        int len = layers.Length;
        if (len <= 0)
        {
            return;
        }

        int mask = camera.cullingMask;
        for (int i = 0; i < len; i++)
        {
            mask |= (1 << layers[i]);
        }

        camera.cullingMask = mask;
    }
}