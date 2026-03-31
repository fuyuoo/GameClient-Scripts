using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;
using UnityEngine.Rendering;

namespace GameFramework.Logic
{
	/// <summary>
	/// 这里把模糊算法分步计算了
	/// UI-TextureCom
	/// UI-DualKawaseBlur
	/// </summary>
	[DisallowMultipleComponent]
	public class UIRawImageDualKawaseBlur : UIBehaviour
	{
		[SerializeField, ShowInInspector] public RawImage ImageGraphic;
		[SerializeField, ShowInInspector] private float BlurOffset = 3f;

		[SerializeField, ShowInInspector, MinValue(1), MaxValue(5)]
		private Int32 BlurIteration = 3;

		[NonSerialized, ShowInInspector, ReadOnly]
		private Material BlurMat;

		[NonSerialized, ShowInInspector, ReadOnly]
		private Material ComMat;

		[NonSerialized, ShowInInspector, ReadOnly]
		private RenderTexture RTDisplay;

		[NonSerialized, ShowInInspector, ReadOnly]
		private RenderTexture RTDown;

		[NonSerialized, ShowInInspector, ReadOnly]
		private Texture TextureCached;

		[NonSerialized, ShowInInspector, ReadOnly, LabelText("下采样RT")]
		private List<KeyValuePair<Int32, RenderTargetIdentifier>> DownRTs =
				new List<KeyValuePair<Int32, RenderTargetIdentifier>>();

		[NonSerialized, ShowInInspector, ReadOnly, LabelText("上采样RT")]
		private List<KeyValuePair<Int32, RenderTargetIdentifier>> UpRTs =
				new List<KeyValuePair<Int32, RenderTargetIdentifier>>();

		[NonSerialized] private Action Callback;
		[NonSerialized] private Coroutine BlurCor;
		[ShowInInspector] private const String ComShaderName = "UI-TextureCom";
		[ShowInInspector] private const String ComTexName = "_ComTex";
		private static Int32 ComTexPropertyID = Shader.PropertyToID(ComTexName);
		[ShowInInspector] private const String ComValueName = "_ComValue";
		private static Int32 ComValuePropertyID = Shader.PropertyToID(ComValueName);
		[ShowInInspector] private const String DualKaewaseBlurShaderName = "UI-DualKawaseBlur";
		[ShowInInspector] private const String DKBOffsetName = "_Offset";
		private static Int32 DKBOffsetPropertyID = Shader.PropertyToID(DKBOffsetName);

		protected override void Awake()
		{
			if (ImageGraphic == null)
			{
				ImageGraphic = gameObject.GetComponent<RawImage>();
				if (ImageGraphic == null)
				{
					GameLog.LogError(String.Format("There is no RawImage to Blur.Name:[{0}],Transform Hash:[{1}]",
							gameObject.name, transform.GetHashCode()));
					return;
				}
			}
		}

		protected override void OnEnable()
		{
			TextureCached = ImageGraphic.mainTexture;
		}

		protected override void OnDisable()
		{
			ImageGraphic.texture = TextureCached;
			CheckCallback();
		}

		private void CheckCallback()
		{
			if (Callback != null)
			{
				var act = Callback;
				Callback = null;
				act.Invoke();
			}
		}

		protected override void OnDestroy()
		{
			if (RTDisplay != null)
			{
				RenderTexture.ReleaseTemporary(RTDisplay);
				RTDisplay = null;
			}

			if (RTDown != null)
			{
				RenderTexture.ReleaseTemporary(RTDown);
				RTDown = null;
			}
		}

		private IEnumerator BlurMax(Int32 step = 3)
		{
			BlurMat.SetFloat(DKBOffsetPropertyID, BlurOffset);
			ClearDisplayRT();
			switch (step)
			{
				case 3:
					//高配，一次搞定
				{
					BlitAll();
					yield return null;
				}
					break;
				case 2:
					//中配，2次搞定
				{
					//step 1
					Blit2_1();
					yield return null;
					//step 2
					Blit2_2();
					yield return null;
				}
					break;
				case 1:
					//低配，3次
				{
					//step 1
					yield return null;
					//step 2
					Blit2_1();
					yield return null;
					//step 3
					Blit2_2();
					yield return null;
				}
					break;
			}

			ImageGraphic.material = ComMat;
		}

		private IEnumerator PlayBlur(Single time, Int32 step = 3, Boolean blurOnce = false)
		{
			var startTime = Time.time;
			var endTime = startTime + time;
			var p = 1f;
			switch (step)
			{
				case 3:
				{
					p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
					UpdateMaterialProperties(p);
					BlitAll();
				}
					break;
				case 2:
				{
					p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
					UpdateMaterialProperties(p);
					Blit2_1();
					yield return null;

					p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
					UpdateMaterialProperties(p);
					Blit2_2();
				}
					break;
				case 1:
				{
					yield return null;

					p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
					UpdateMaterialProperties(p);
					Blit2_1();
					yield return null;

					p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
					UpdateMaterialProperties(p);
					Blit2_2();
				}
					break;
			}

			yield return null;
			ImageGraphic.material = ComMat;
			ImageGraphic.enabled = true;
			while (Time.time <= endTime)
			{
				if (blurOnce)
				{
					p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
					ComMat.SetFloat(ComValuePropertyID, Mathf.Pow(p, 0.5f));
					yield return null;
				}
				else
				{
					switch (step)
					{
						case 3:
						{
							p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
							UpdateMaterialProperties(p);
							BlitAll();
						}
							break;
						case 2:
						{
							p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
							UpdateMaterialProperties(p);
							Blit2_1();
							yield return null;

							p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
							UpdateMaterialProperties(p);
							Blit2_2();
						}
							break;
						case 1:
						{
							yield return null;

							p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
							UpdateMaterialProperties(p);
							Blit2_1();
							yield return null;

							p = Mathf.Max(0f, 1 - (Time.time - startTime) / time);
							UpdateMaterialProperties(p);
							Blit2_2();
						}
							break;
					}

					yield return null;
				}
			}

			ImageGraphic.texture = TextureCached;
			CheckCallback();
			BlurCor = null;
			yield return null;
		}

		private void UpdateMaterialProperties(float p)
		{
			ComMat.SetFloat(ComValuePropertyID, p);
			BlurMat.SetFloat(DKBOffsetPropertyID, BlurOffset * p);
		}

		private void PlayBlur(Single time, Action callback = null, Boolean blurOnce = false)
		{
			Int32 w = 0, h = 0;
			if (TextureCached != null)
			{
				w = TextureCached.width;
				h = TextureCached.height;
			}

			InitRT(w, h);
			ClearDisplayRT();
			if (BlurCor != null)
			{
				StopCoroutine(BlurCor);
				BlurCor = null;
			}

			Callback = callback;
			ImageGraphic.enabled = false;
			BlurCor = StartCoroutine(PlayBlur(time, GlobalFieldDefine.MobileLevel));
		}

		public void PlayBlur(Single time, Texture tex = null, Action callback = null)
		{
			if (tex != null)
			{
				TextureCached = tex;
			}

			PlayBlur(time, callback: callback, false);
			//等ImageGraphic已经GetComponent后再干下边这个
			if (tex != null && ImageGraphic != null)
			{
				ImageGraphic.texture = TextureCached;
			}
		}

		public void ClearCallback()
		{
			Callback = null;
		}

		public Boolean IsBluring()
		{
			return BlurCor != null;
		}

		public RenderTexture GetMaxBlurRT(Texture tex)
		{
			TextureCached = tex;
			InitRT(tex.width, tex.height);
			BlurMat.SetFloat(DKBOffsetPropertyID, BlurOffset);
			BlitAll();
			return RTDisplay;
		}

		#region 分步模糊中的各个步骤

		private void ClearDisplayRT()
		{
			HotfixUtils.Inst.ExecuteCommandBuffer(
					(cb) =>
					{
						cb.Clear();
						cb.SetRenderTarget(RTDisplay);
						cb.ClearRenderTarget(true, true, Color.clear);
						return UnityEngine.Rendering.CameraEvent.BeforeForwardOpaque;
					},
					dependedGO: gameObject);
		}

		private void BlitAll()
		{
			HotfixUtils.Inst.ExecuteCommandBuffer(
					(cb) =>
					{
						cb.Clear();
						var idx = 0;
						RenderTargetIdentifier last = new RenderTargetIdentifier(TextureCached);
						KeyValuePair<Int32, RenderTargetIdentifier> tmp;
						var minWH = Mathf.FloorToInt(Mathf.Min(TextureCached.width, TextureCached.height));
						var tw = Mathf.NextPowerOfTwo(minWH) / 2;
						var th = tw; // TextureCached.width / 2;
						for (idx = 0; idx < BlurIteration; idx++)
						{
							tmp = DownRTs[idx];
							if (idx != BlurIteration - 1)
							{
								cb.GetTemporaryRT(tmp.Key, tw, th, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
							}

							cb.Blit(last, tmp.Value, BlurMat, 0);
							last = tmp.Value;
							tw = Mathf.Max(tw / 2, 1);
							th = Mathf.Max(th / 2, 1);
						}

						for (idx = 0; idx < BlurIteration; idx++)
						{
							tw = tw * 2;
							th = th * 2;
							tmp = UpRTs[idx];
							if (idx != BlurIteration - 1)
							{
								cb.GetTemporaryRT(UpRTs[idx].Key, tw, th, 0, FilterMode.Bilinear,
										RenderTextureFormat.ARGB32);
							}

							cb.Blit(last, tmp.Value, BlurMat, 1);
							last = tmp.Value;
						}

						for (idx = BlurIteration - 2; idx >= 0; idx--)
						{
							cb.ReleaseTemporaryRT(DownRTs[idx].Key);
							cb.ReleaseTemporaryRT(UpRTs[idx].Key);
						}

						return UnityEngine.Rendering.CameraEvent.AfterEverything;
					},
					dependedGO: gameObject);
		}

		private void Blit2_1()
		{
			HotfixUtils.Inst.ExecuteCommandBuffer(
					(cb) =>
					{
						cb.Clear();
						var idx = 0;
						RenderTargetIdentifier last = new RenderTargetIdentifier(TextureCached);
						KeyValuePair<Int32, RenderTargetIdentifier> tmp;
						var minWH = Mathf.FloorToInt(Mathf.Min(TextureCached.width, TextureCached.height));
						var tw = Mathf.NextPowerOfTwo(minWH) / 2;
						var th = tw; // TextureCached.width / 2;
						for (idx = 0; idx < BlurIteration; idx++)
						{
							tmp = DownRTs[idx];
							if (idx != BlurIteration - 1)
							{
								cb.GetTemporaryRT(tmp.Key, tw, th, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
							}

							cb.Blit(last, tmp.Value, BlurMat, 0);
							last = tmp.Value;
							tw = Mathf.Max(tw / 2, 1);
							th = Mathf.Max(th / 2, 1);
						}

						for (idx = BlurIteration - 2; idx >= 0; idx--)
						{
							cb.ReleaseTemporaryRT(DownRTs[idx].Key);
						}

						return UnityEngine.Rendering.CameraEvent.AfterEverything;
					},
					dependedGO: gameObject);
		}

		private void Blit2_2()
		{
			HotfixUtils.Inst.ExecuteCommandBuffer(
					(cb) =>
					{
						cb.Clear();
						var idx = 0;
						RenderTargetIdentifier last = DownRTs[DownRTs.Count - 1].Value;
						KeyValuePair<Int32, RenderTargetIdentifier> tmp;
						var minWH = Mathf.FloorToInt(Mathf.Min(TextureCached.width, TextureCached.height));
						var tw = Mathf.NextPowerOfTwo(minWH) / (2 * (Int32)Mathf.Pow(2, BlurIteration));
						var th = tw; // TextureCached.width / 2;
						for (idx = 0; idx < BlurIteration; idx++)
						{
							tw = tw * 2;
							th = th * 2;
							tmp = UpRTs[idx];
							if (idx != BlurIteration - 1)
							{
								cb.GetTemporaryRT(UpRTs[idx].Key, tw, th, 0, FilterMode.Bilinear,
										RenderTextureFormat.ARGB32);
							}

							cb.Blit(last, tmp.Value, BlurMat, 1);
							last = tmp.Value;
						}

						for (idx = BlurIteration - 2; idx >= 0; idx--)
						{
							cb.ReleaseTemporaryRT(UpRTs[idx].Key);
						}

						return UnityEngine.Rendering.CameraEvent.AfterEverything;
					},
					dependedGO: gameObject);
		}

		private void InitRT(Int32 w, Int32 h)
		{
			if (ImageGraphic == null)
			{
				ImageGraphic = gameObject.GetComponent<RawImage>();
				if (ImageGraphic == null)
				{
					GameLog.LogError(String.Format("There is no RawImage to Blur.Name:[{0}],Transform Hash:[{1}]",
							gameObject.name, transform.GetHashCode()));
					return;
				}

				var tex = ImageGraphic.texture;
				if (tex != null)
				{
					w = tex.width;
					h = tex.height;
				}
			}

			if (w <= 0 || h <= 0)
			{
				GameLog.LogError(String.Format("KawaseBlur Error RT width[{0}] or height[{1}]", w, h));
				return;
			}

			BlurMat = BlurMat ?? new Material(HotfixUtils.Inst.GetUIShader(DualKaewaseBlurShaderName));
			ComMat = ComMat ?? new Material(HotfixUtils.Inst.GetUIShader(ComShaderName));
			if (RTDisplay != null)
			{
				return;
			}

			#region RT init

			{
				var timeStr = Time.time.ToString("F6");
				var desc = new RenderTextureDescriptor(w, h, RenderTextureFormat.ARGB32, 0)
				{
						useMipMap = false,
						autoGenerateMips = false,
						dimension = UnityEngine.Rendering.TextureDimension.Tex2D,
				};
				RTDisplay = RenderTexture.GetTemporary(desc);
				RTDisplay.filterMode = FilterMode.Bilinear;
				RTDisplay.name = "StepwiseKawaseBlurRTDisplay-" + RTDisplay.width + "x" + RTDisplay.height + "-" +
				                 timeStr;
				var idx = 0;
				String tmpName = null;
				for (idx = 0; idx < BlurIteration - 1; idx++)
				{
					tmpName = "KawaseBlurUpRT- " + (idx + 1);
					UpRTs.Add(new KeyValuePair<Int32, RenderTargetIdentifier>(Shader.PropertyToID(tmpName),
							new RenderTargetIdentifier(tmpName)));
				}

				UpRTs.Add(new KeyValuePair<Int32, RenderTargetIdentifier>(Shader.PropertyToID(RTDisplay.name),
						new RenderTargetIdentifier(RTDisplay)));

				var minWH = Mathf.FloorToInt(Mathf.Min(w, h));
				var size = Mathf.NextPowerOfTwo(minWH);

				desc.height = desc.width = size / (Int32)Mathf.Pow(2, BlurIteration);
				RTDown = RenderTexture.GetTemporary(desc);
				RTDown.filterMode = FilterMode.Bilinear;
				RTDown.name = "StepwiseKawaseBlurRTDown-" + RTDown.width + "x" + RTDown.height + "-" + timeStr;
				for (idx = 0; idx < BlurIteration - 1; idx++)
				{
					tmpName = "KawaseBlurDownRT- " + (idx + 1);
					DownRTs.Add(new KeyValuePair<Int32, RenderTargetIdentifier>(Shader.PropertyToID(tmpName),
							new RenderTargetIdentifier(tmpName)));
				}

				DownRTs.Add(new KeyValuePair<Int32, RenderTargetIdentifier>(Shader.PropertyToID(RTDown.name),
						new RenderTargetIdentifier(RTDown)));
			}

			#endregion

			ComMat.SetTexture(ComTexPropertyID, RTDisplay);
		}

		#endregion

#if UNITY_EDITOR
		[NonSerialized, ShowInInspector, ProgressBar(0, 1f), OnValueChanged("SetBlurEditor")]
		private Single EditorBlurValue = 1f;

		[NonSerialized, ShowInInspector, ProgressBar(0, 2f), OnValueChanged("SetBlurEditor")]
		private Single EditorBlurSize = 0f;

		[NonSerialized, ShowInInspector, EnumToggleButtons, OnValueChanged("SetBlurEditor")]
		private MobileLevel EditorMobileLevel = MobileLevel.Advanced;

		private enum MobileLevel
		{
			Primary,
			Medium,
			Advanced
		}

		private void SetBlurEditor()
		{
			if (BlurCor == null)
			{
				InitRT(Screen.width, Screen.height);
				this.StopAllCoroutines();
				BlurMat.SetFloat(DKBOffsetPropertyID, EditorBlurSize);
				ComMat.SetFloat(ComValuePropertyID, EditorBlurValue);
				StopAllCoroutines();
				ImageGraphic.material = ComMat;
				StartCoroutine(EditorBlitAll());
			}
		}

		private IEnumerator EditorBlitAll()
		{
			while (true)
			{
				switch (EditorMobileLevel)
				{
					case MobileLevel.Advanced:
						BlitAll();
						yield return null;
						break;
					case MobileLevel.Primary:
					case MobileLevel.Medium:
						Blit2_1();
						//yield return null;
						Blit2_2();
						yield return null;
						break;
					default:
						yield return null;
						break;
				}
			}
		}
#endif
	}
}