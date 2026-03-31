// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    RTDynamicScene.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: RTDynamicScene Camera 动态 RenderTexture基类。
// ========================================================================

using System;
using UnityEngine;

public class RTDynamicScene : RTCamera
{
    public Transform SceneRoot = null;
    [NonSerialized] private GameObject m_SceneGo = null;

    public void InitDynamicScene(RectTransform dySceneRectT)
    {
        if (dySceneRectT == null || SceneRoot == null)
        {
            return;
        }

        dySceneRectT.SetParent(SceneRoot);
        dySceneRectT.anchoredPosition3D = Vector3.zero;
        dySceneRectT.localScale = Vector3.one;
        dySceneRectT.localEulerAngles = Vector3.zero;
        if (m_SceneGo != null)
        {
            m_SceneGo.SetActive(false);
            GameObject.Destroy(m_SceneGo);
        }

        m_SceneGo = dySceneRectT.gameObject;
    }
}