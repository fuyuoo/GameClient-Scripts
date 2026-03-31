// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    RTBase.cs
// Tag:         游戏RenderTexture基类
// Time:        2022-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: RTBase RenderTexture基类
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Logic;
using UnityEngine;
using Sirenix.OdinInspector;

public class RTBase : MonoBehaviour
{
	[ShowInInspector]
	[SerializeField]
	private Vector2 RTSize;
	[System.NonSerialized]
	protected RenderTexture TargetRT = null;
	protected virtual void Awake()
	{
		//场景的RT这里没做适配 pad下会糊一些 但是没人说糊这个事 暂时先这样 只是临界值改了下
		//RTSize = RTSize * GlobalFieldDefine.maxResolutionRatio;
		// if (RTSize.x <= 0 || RTSize.y <= 0)
		// {
		// 	RTSize = GlobalFieldDefine.sceneResolutionSize;
		// }
		// else if (RTSize.x > GlobalFieldDefine.maxResolutionSize.x)
		// {
		// 	RTSize.x = GlobalFieldDefine.maxResolutionSize.x;
		// 	RTSize.y = (int)(RTSize.x * GlobalFieldDefine.maxResolutionRatio);
		// }
		// else if (RTSize.y > GlobalFieldDefine.maxResolutionSize.y)
		// {
		// 	RTSize.y = GlobalFieldDefine.maxResolutionSize.y;
		// 	RTSize.x = (int)(RTSize.y / GlobalFieldDefine.maxResolutionRatio);
		// }
		// else
		// {
		// 	RTSize.x = (int)(RTSize.y / GlobalFieldDefine.maxResolutionRatio);
		// }
		InitRT();
	}
	protected virtual void OnDestroy()
	{
		UnInitRT();
	}
	public virtual void UnInitRT()
	{
		if (TargetRT != null)
		{
			RenderTexture.ReleaseTemporary(TargetRT);
			TargetRT = null;
		}
	}
	public virtual void InitRT()
	{
		if (TargetRT != null)
		{
			RenderTexture.ReleaseTemporary(TargetRT);
			TargetRT = null;
		}

		var config = new RenderTextureDescriptor((int)RTSize.x, (int)RTSize.y, GlobalFieldDefine.RTFormat, 0)
		{
			useMipMap = false,
			autoGenerateMips = false,
			dimension = UnityEngine.Rendering.TextureDimension.Tex2D,
		};
		TargetRT = RenderTexture.GetTemporary(config);
		TargetRT.name = "RTBase-" + TargetRT.width + "x" + TargetRT.height + "-" + Time.time.ToString("F6");
		TargetRT.wrapMode = TextureWrapMode.Clamp;
		TargetRT.filterMode = FilterMode.Bilinear;

	}
	public virtual RenderTexture GetRT()
	{
		return TargetRT;
	}
}
