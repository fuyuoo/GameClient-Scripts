using System;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Rendering;
using Sirenix.OdinInspector;

namespace GameFramework.Logic
{
	/// <summary>
	/// 这个文件主要是弄一些关于Bloom效果的部分
	/// </summary>
	[RequireComponent(typeof(Camera))]
	public partial class CameraCommandBufferExecuter
	{
		
		[NonSerialized,ShowInInspector,
			ShowIf("IsBloom"), CustomValueDrawer("BloomParamCustomDrawer")]
		private PostProcessingBloomParam BloomParam = null;
		[NonSerialized, HideInInspector]
		private PostProcessing_Bloom BloomLogic = null;
		[NonSerialized, HideInInspector]
		private CommandBuffer BloomCB = null;
		[NonSerialized]
		private Boolean IsBloom = false;
		[NonSerialized]
		private Boolean CacheCameraFRT= false;
		public void EnableBloom(PostProcessingBloomParam tarBloomParam = null)
		{
			IsBloom = true;
			if (tarBloomParam != null)
			{
				if (BloomParam == null)
				{
					BloomParam = new PostProcessingBloomParam()
					{
						Width = SelfCamera.pixelWidth,
						Height = SelfCamera.pixelHeight,
						AllowDynamicResolution = SelfCamera.allowDynamicResolution,
					};
				}
				BloomParam.CopyFrom(tarBloomParam);
			}
			if (BloomCB == null)
			{
				BloomCB = new CommandBuffer();
				BloomCB.name = "ZBSD_Bloom";
			}
			RefreshBloom();
			if (SelfCamera != null)
			{
				CacheCameraFRT = SelfCamera.forceIntoRenderTexture;
				SelfCamera.forceIntoRenderTexture = true;
			}
			else
			{
				GameLog.LogError("<color=#FF0000>RefreshBloom but <color=#FFFF00>SelfCamera</color> is NULL</color>");
			}
		}
		public void DisableBloom()
		{
			IsBloom = false;
			RefreshBloom();
			if (SelfCamera != null)
			{
				SelfCamera.forceIntoRenderTexture = CacheCameraFRT;
			}
			else
			{
				GameLog.LogError("<color=#FF0000>RefreshBloom but <color=#FFFF00>SelfCamera</color> is NULL</color>");
			}
		}
		private void OnEnable_Bloom()
		{
			if (BloomCB == null)
			{
				BloomCB = new CommandBuffer();
				BloomCB.name = "ZBSD_Bloom";
			}
			if (SelfCamera == null)
			{
				GameLog.LogError("Something Error: Camera:" + (SelfCamera == null ? "null" : SelfCamera.name));
				return;
			}
			SelfCamera.AddCommandBuffer(CameraEvent.BeforeImageEffects, BloomCB);
		}
		private void OnDisable_Bloom()
		{
			if (BloomCB != null && SelfCamera != null)
			{
				SelfCamera.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, BloomCB);
			}
			else
			{
				GameLog.LogError("Something Error: CB:" + (BloomCB == null ? "null" : BloomCB.name) + ", camera:" + (SelfCamera == null ? "null" : SelfCamera.name));
			}
		}
		private void RefreshBloom()
		{
#if UNITY_EDITOR

			if (SelfCamera == null && !Application.isPlaying)
			{
				SelfCamera = GetComponent<Camera>();
			}
#endif
			if (SelfCamera == null)
			{
				GameLog.LogError("<color=#FF0000>RefreshBloom but <color=#FFFF00>SelfCamera</color> is NULL</color>");
				return;
			}
			if (BloomCB == null)
			{
				BloomCB = new CommandBuffer();
				BloomCB.name = "ZBSD_Bloom";
			}
			if (BloomParam == null)
			{
				BloomParam = new PostProcessingBloomParam()
				{
					Width = SelfCamera.pixelWidth,
					Height = SelfCamera.pixelHeight,
					AllowDynamicResolution = SelfCamera.allowDynamicResolution,
				};
			}
			if (BloomLogic == null)
			{
				BloomLogic = new PostProcessing_Bloom();
			}
			BloomCB.Clear();
			if (!IsBloom)
			{
				return;
			}
			BloomLogic.Render(BloomParam, BloomCB);
		}

#if UNITY_EDITOR
		private static Boolean BloomFoldout = true;
		private PostProcessingBloomParam BloomParamCustomDrawer(PostProcessingBloomParam value, GUIContent label)
		{
			BloomFoldout = UnityEditor.EditorGUILayout.Foldout(BloomFoldout, "BloomEffect");
			var dirty = false;
			if(BloomFoldout)
			{
				var tmpSingle = 0f;
				tmpSingle = UnityEditor.EditorGUILayout.FloatField("Intensity", value.Intensity);
				if(value.Intensity != tmpSingle)
				{
					dirty = true;
					value.Intensity = tmpSingle;
				}
				tmpSingle = UnityEditor.EditorGUILayout.FloatField("Threshold", value.Threshold);
				if (value.Threshold != tmpSingle)
				{
					dirty = true;
					value.Threshold = tmpSingle;
				}
				tmpSingle = UnityEditor.EditorGUILayout.Slider("SoftKnee", value.SoftKnee, 0, 1f);
				if (value.SoftKnee != tmpSingle)
				{
					dirty = true;
					value.SoftKnee = tmpSingle;
				}

				var tmpInt = UnityEditor.EditorGUILayout.IntField("Clamp", value.Clamp);
				if (value.Clamp != tmpInt)
				{
					dirty = true;
					value.Clamp = tmpInt;
				}
				tmpSingle = UnityEditor.EditorGUILayout.Slider("Diffusion", value.Diffusion, 1, 10);
				if (value.Diffusion != tmpSingle)
				{
					dirty = true;
					value.Diffusion = tmpSingle;
				}
				tmpSingle = UnityEditor.EditorGUILayout.Slider("AnamorphicRatio", value.AnamorphicRatio, -1, 1);
				if (value.AnamorphicRatio != tmpSingle)
				{
					dirty = true;
					value.AnamorphicRatio = tmpSingle;
				}
				var tmpColor = UnityEditor.EditorGUILayout.ColorField("Color", value.Color);
				if (value.Color != tmpColor)
				{
					dirty = true;
					value.Color = tmpColor;
				}
				var tmpBoolean= UnityEditor.EditorGUILayout.Toggle("FastMode", value.FastMode);
				if (value.FastMode != tmpBoolean)
				{
					dirty = true;
					value.FastMode = tmpBoolean;
				}
			}
			if (dirty)
			{
				RefreshBloom();
			}
			return value;
		}

		[Button("SwitchBloom", ButtonSizes.Large), ButtonGroup("Bloom")]
		public void SwitchBloom()
		{
			IsBloom = !IsBloom;
			if(IsBloom)
			{
				EnableBloom();
			}
			else
			{
				DisableBloom();
			}
		}
		[Button("SetSomeEffect", ButtonSizes.Large), ButtonGroup("Bloom")]
		public void SetSomeEffect()
		{
			if (BloomParam == null)
			{
				return;
			}
			BloomParam.SetSomeEffect();
			RefreshBloom();
		}
#endif
	}
}
