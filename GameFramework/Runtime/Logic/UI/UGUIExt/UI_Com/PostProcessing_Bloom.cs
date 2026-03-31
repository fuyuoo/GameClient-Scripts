using System;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Rendering;
using Sirenix.OdinInspector;
using UnityObject = UnityEngine.Object;
using LoadAction = UnityEngine.Rendering.RenderBufferLoadAction;
using StoreAction = UnityEngine.Rendering.RenderBufferStoreAction;
namespace GameFramework.Logic
{
	[Serializable]
	public class PostProcessingBloomParam
	{
		public Single Intensity = 0f;
		public Single Threshold = 0f;
		[Range(0, 1)]
		public Single SoftKnee = 0f;
		public Int32 Clamp = 0;
		[Range(1, 10)]
		public Single Diffusion = 1f;
		[Range(-1, 1)]
		public Single AnamorphicRatio = 0f;
		public Color Color = Color.white;
		public Boolean FastMode = true;

		[NonSerialized, HideInInspector]
		public Int32 Width;
		[NonSerialized, HideInInspector]
		public Int32 Height;
		[NonSerialized, HideInInspector]
		public Boolean AllowDynamicResolution;
		public void CopyFrom(PostProcessingBloomParam other)
		{
			this.Intensity = other.Intensity;
			this.Threshold = other.Threshold;
			this.SoftKnee = other.SoftKnee;
			this.Clamp = other.Clamp;
			this.Diffusion = other.Diffusion;
			this.AnamorphicRatio = other.AnamorphicRatio;
			this.Color = other.Color;
			this.FastMode = other.FastMode;
		}

		public void SetSomeEffect()
		{
			Intensity = 6.1f;
			Threshold = 0.5f;
			SoftKnee = 0.7f;
			Clamp = 55555;
			Diffusion = 10;
			AnamorphicRatio = -0.4f;
			Color = Color.yellow;
			FastMode = true;
		}
	}
	/// <summary>
	/// 关于Bloom效果的部分
	/// </summary>
	public class PostProcessing_Bloom
	{
		const int k_MaxPyramidSize = 16;
		Level[] m_Pyramid;
		readonly Dictionary<string, PropertySheet> m_Sheets = new Dictionary<string, PropertySheet>();
		const string BloomShaderName = "PostProcessingBloom";
		const string UberShaderName = "PostProcessingUber";
		const string CopyStdShaderName = "PostProcessingCopyStd";
		static class ShaderIDs
		{
			internal static readonly int MainTex = Shader.PropertyToID("_MainTex");

			internal static readonly int Params = Shader.PropertyToID("_Params");

			internal static readonly int BloomTex = Shader.PropertyToID("_BloomTex");
			internal static readonly int SampleScale = Shader.PropertyToID("_SampleScale");
			internal static readonly int Threshold = Shader.PropertyToID("_Threshold");
			internal static readonly int Bloom_Settings = Shader.PropertyToID("_Bloom_Settings");
			internal static readonly int Bloom_Color = Shader.PropertyToID("_Bloom_Color");

			internal static readonly int UVTransform = Shader.PropertyToID("_UVTransform");
		}
		static class Keywords
		{
			internal static readonly string Bloom = "BLOOM";
			internal static readonly string Bloom_Low = "BLOOM_LOW";
		}
		

		public sealed class PropertySheet
		{
			/// <summary>
			/// The actual <see cref="MaterialPropertyBlock"/> to fill.
			/// </summary>
			public MaterialPropertyBlock properties { get; private set; }

			internal Material material { get; private set; }

			internal PropertySheet(Material material)
			{
				this.material = material;
				properties = new MaterialPropertyBlock();
			}

			/// <summary>
			/// Clears all keywords set on the source material.
			/// </summary>
			public void ClearKeywords()
			{
				material.shaderKeywords = null;
			}

			/// <summary>
			/// Enableds a given keyword on the source material.
			/// </summary>
			/// <param name="keyword">The keyword to enable</param>
			public void EnableKeyword(string keyword)
			{
				material.EnableKeyword(keyword);
			}

			/// <summary>
			/// Disables a given keyword on the source material.
			/// </summary>
			/// <param name="keyword">The keyword to disable</param>
			public void DisableKeyword(string keyword)
			{
				material.DisableKeyword(keyword);
			}

			internal void Release()
			{
				Destroy(material);
				material = null;
			}
			public static void Destroy(UnityObject obj)
			{
				if (obj != null)
				{
#if UNITY_EDITOR
					if (Application.isPlaying)
						UnityObject.Destroy(obj);
					else
						UnityObject.DestroyImmediate(obj);
#else
					UnityObject.Destroy(obj);
#endif
				}
			}
		}
		struct Level
		{
			internal int down;
			internal int up;
		}
		enum Pass
		{
			Prefilter13 = 0,
			Prefilter4,
			Downsample13,
			Downsample4,
			UpsampleTent,
			UpsampleBox,
		}
		static Mesh s_FullscreenTriangle;

		/// <summary>
		/// A fullscreen triangle mesh.
		/// </summary>
		private static Mesh fullscreenTriangle
		{
			get
			{
				if (s_FullscreenTriangle != null)
					return s_FullscreenTriangle;

				s_FullscreenTriangle = new Mesh { name = "ZBSD-Fullscreen-Triangle" };

				// Because we have to support older platforms (GLES2/3, DX9 etc) we can't do all of
				// this directly in the vertex shader using vertex ids :(
				s_FullscreenTriangle.SetVertices(new List<Vector3>
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f,  3f, 0f),
					new Vector3( 3f, -1f, 0f)
				});
				s_FullscreenTriangle.SetIndices(new[] { 0, 1, 2 }, MeshTopology.Triangles, 0, false);
				s_FullscreenTriangle.UploadMeshData(false);

				return s_FullscreenTriangle;
			}
		}

		public bool enableOptimize = true;

        private void RenderBloomOptimize(PostProcessingBloomParam BloomParam, CommandBuffer cb, int ct)
        {
            var ct2 = Shader.PropertyToID("TempBufferTTT");
            var sheet = GetSheet(BloomShaderName);
            int w = BloomParam.Width;
            int h = BloomParam.Height;
            bool allowDynamicResolution = BloomParam.AllowDynamicResolution;
            // Do bloom on a half-res buffer, full-res doesn't bring much and kills performances on
            // fillrate limited platforms
            int tw = Mathf.FloorToInt(w / 3);
            int th = Mathf.FloorToInt(h / 3);
            int tw_stereo = tw;

            int s = Mathf.Max(tw, th);
            float logs = Mathf.Log(s, 2f) + Mathf.Min(BloomParam.Diffusion, 10f) - 10f;
            int logs_i = Mathf.FloorToInt(logs);
            int iterations = Mathf.Clamp(logs_i, 1, k_MaxPyramidSize);
            float sampleScale = 0.5f + logs - logs_i;
            sheet.properties.SetFloat(ShaderIDs.SampleScale, sampleScale);

            // Prefiltering parameters
            float lthresh = Mathf.GammaToLinearSpace(BloomParam.Threshold);
            float knee = lthresh * BloomParam.SoftKnee + 1e-5f;
            var threshold = new Vector4(lthresh, lthresh - knee, knee * 2f, 0.25f / knee);
            sheet.properties.SetVector(ShaderIDs.Threshold, threshold);
            float lclamp = Mathf.GammaToLinearSpace(BloomParam.Clamp);
            sheet.properties.SetVector(ShaderIDs.Params, new Vector4(lclamp, 0f, 0f, 0f));

            int qualityOffset = BloomParam.FastMode ? 1 : 0;

            // Downsample
            var lastDown = new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget);
            GetScreenSpaceTemporaryRT(cb, ct, w, h, allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
            var copySheet = GetSheet(CopyStdShaderName);
            BuiltinBlit(cb, lastDown, ct, copySheet.material, /*stopNaNPropagation*/true ? 1 : 0);
            //cb.Blit(lastDown, ct);

            GetScreenSpaceTemporaryRT(cb, ct2, tw, th, allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
            int pass = (int)Pass.Prefilter13 + qualityOffset;
            BlitFullscreenTriangle(cb, lastDown, ct2, sheet, pass);

            var linearColor = BloomParam.Color.linear;
            float intensity = Exp2(BloomParam.Intensity / 10f) - 1f;
            var shaderSettings = new Vector4(sampleScale, intensity, 0, iterations);

            // Shader properties
            var uberSheet = GetSheet(UberShaderName);
            uberSheet.ClearKeywords();
            if (BloomParam.FastMode)
                uberSheet.EnableKeyword(Keywords.Bloom_Low);
            else
                uberSheet.EnableKeyword(Keywords.Bloom);

            uberSheet.properties.SetVector(ShaderIDs.Bloom_Settings, shaderSettings);
            uberSheet.properties.SetColor(ShaderIDs.Bloom_Color, linearColor);
            cb.SetGlobalTexture(ShaderIDs.BloomTex, ct2);
            uberSheet.properties.SetVector(ShaderIDs.UVTransform, SystemInfo.graphicsUVStartsAtTop? new Vector4(1.0f, -1.0f, 0.0f, 1.0f) : new Vector4(1.0f, 1.0f, 0.0f, 0.0f));
            BlitFullscreenTriangle(cb, ct, new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget), uberSheet, 0);
            //cb.Blit( ct, new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget));
            cb.ReleaseTemporaryRT(ct);
            cb.ReleaseTemporaryRT(ct2);
        }

        private void RenderBloom(PostProcessingBloomParam BloomParam, CommandBuffer cb, int ct)
        {
            var sheet = GetSheet(BloomShaderName);


            float ratio = Mathf.Clamp(BloomParam.AnamorphicRatio, -1, 1);
            float rw = ratio < 0 ? -ratio : 0f;
            float rh = ratio > 0 ? ratio : 0f;

            int w = BloomParam.Width;
            int h = BloomParam.Height;
            bool allowDynamicResolution = BloomParam.AllowDynamicResolution;
            // Do bloom on a half-res buffer, full-res doesn't bring much and kills performances on
            // fillrate limited platforms
            int tw = Mathf.FloorToInt(w / (2f - rw));
            int th = Mathf.FloorToInt(h / (2f - rh));
            int tw_stereo = tw;

            int s = Mathf.Max(tw, th);
            float logs = Mathf.Log(s, 2f) + Mathf.Min(BloomParam.Diffusion, 10f) - 10f;
            int logs_i = Mathf.FloorToInt(logs);
            int iterations = Mathf.Clamp(logs_i, 1, k_MaxPyramidSize);
            float sampleScale = 0.5f + logs - logs_i;
            sheet.properties.SetFloat(ShaderIDs.SampleScale, sampleScale);

            // Prefiltering parameters
            float lthresh = Mathf.GammaToLinearSpace(BloomParam.Threshold);
            float knee = lthresh * BloomParam.SoftKnee + 1e-5f;
            var threshold = new Vector4(lthresh, lthresh - knee, knee * 2f, 0.25f / knee);
            sheet.properties.SetVector(ShaderIDs.Threshold, threshold);
            float lclamp = Mathf.GammaToLinearSpace(BloomParam.Clamp);
            sheet.properties.SetVector(ShaderIDs.Params, new Vector4(lclamp, 0f, 0f, 0f));

            int qualityOffset = BloomParam.FastMode ? 1 : 0;

            // Downsample
            var lastDown = new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget);
            GetScreenSpaceTemporaryRT(cb, ct, w, h, allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
            var copySheet = GetSheet(CopyStdShaderName);
            BuiltinBlit(cb, lastDown, ct, copySheet.material, /*stopNaNPropagation*/true ? 1 : 0);
            for (int i = 0; i<iterations; i++)
            {
                int mipDown = m_Pyramid[i].down;
                int mipUp = m_Pyramid[i].up;
                int pass = i == 0
                    ? (int)Pass.Prefilter13 + qualityOffset
                    : (int)Pass.Downsample13 + qualityOffset;

                GetScreenSpaceTemporaryRT(cb, mipDown, tw_stereo, th, allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
                GetScreenSpaceTemporaryRT(cb, mipUp, tw_stereo, th, allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
                BlitFullscreenTriangle(cb, lastDown, mipDown, sheet, pass);

                lastDown = mipDown;
                tw_stereo = tw_stereo / 2;
                tw_stereo = Mathf.Max(tw_stereo, 1);
                th = Mathf.Max(th / 2, 1);
            }

            //Upsample
            int lastUp = m_Pyramid[iterations - 1].down;
            for (int i = iterations - 2; i >= 0; i--)
            {
                int mipDown = m_Pyramid[i].down;
                int mipUp = m_Pyramid[i].up;
                cb.SetGlobalTexture(ShaderIDs.BloomTex, mipDown);
                BlitFullscreenTriangle(cb, lastUp, mipUp, sheet, (int) Pass.UpsampleTent + qualityOffset);
                lastUp = mipUp;
            }

            var linearColor = BloomParam.Color.linear;
            float intensity = Exp2(BloomParam.Intensity / 10f) - 1f;
            var shaderSettings = new Vector4(sampleScale, intensity, 0, iterations);

            // Shader properties
            var uberSheet = GetSheet(UberShaderName);
            uberSheet.ClearKeywords();
            if (BloomParam.FastMode)
                uberSheet.EnableKeyword(Keywords.Bloom_Low);
            else
                uberSheet.EnableKeyword(Keywords.Bloom);
            uberSheet.properties.SetVector(ShaderIDs.Bloom_Settings, shaderSettings);
            uberSheet.properties.SetColor(ShaderIDs.Bloom_Color, linearColor);
            cb.SetGlobalTexture(ShaderIDs.BloomTex, lastUp);
            uberSheet.properties.SetVector(ShaderIDs.UVTransform, SystemInfo.graphicsUVStartsAtTop? new Vector4(1.0f, -1.0f, 0.0f, 1.0f) : new Vector4(1.0f, 1.0f, 0.0f, 0.0f));
            BlitFullscreenTriangle(cb, ct, new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget), uberSheet, 0);
            // Cleanup
            for (int i = 0; i<iterations; i++)
            {
                if (m_Pyramid[i].down != lastUp)
                    cb.ReleaseTemporaryRT(m_Pyramid[i].down);
                if (m_Pyramid[i].up != lastUp)
                    cb.ReleaseTemporaryRT(m_Pyramid[i].up);
            }
            cb.ReleaseTemporaryRT(ct);
        }

		public void Render(PostProcessingBloomParam BloomParam, CommandBuffer cb)
		{
			m_Pyramid = new Level[k_MaxPyramidSize];

			for (int i = 0; i < k_MaxPyramidSize; i++)
			{
				m_Pyramid[i] = new Level
				{
					down = Shader.PropertyToID("ZBSD_BloomMipDown" + i),
					up = Shader.PropertyToID("ZBSD_BloomMipUp" + i)
				};
			}
			var ct = Shader.PropertyToID("ZBSD_BeforeImage");
			{
				cb.BeginSample("ZBSD_Bloom_Frame");
				//var sheet = GetSheet(BloomShaderName);
				if (enableOptimize)
					RenderBloomOptimize(BloomParam, cb, ct);
				else
					RenderBloom(BloomParam, cb, ct);

				//float ratio = Mathf.Clamp(BloomParam.AnamorphicRatio, -1, 1);
				//float rw = ratio < 0 ? -ratio : 0f;
				//float rh = ratio > 0 ? ratio : 0f;

				//int w = BloomParam.Width;
				//int h = BloomParam.Height;
				//bool allowDynamicResolution = BloomParam.AllowDynamicResolution;
				//// Do bloom on a half-res buffer, full-res doesn't bring much and kills performances on
				//// fillrate limited platforms
				//int tw = Mathf.FloorToInt(w / (2f - rw));
				//int th = Mathf.FloorToInt(h / (2f - rh));
				//int tw_stereo = tw;

				//int s = Mathf.Max(tw, th);
				//float logs = Mathf.Log(s, 2f) + Mathf.Min(BloomParam.Diffusion, 10f) - 10f;
				//int logs_i = Mathf.FloorToInt(logs);
				//int iterations = Mathf.Clamp(logs_i, 1, k_MaxPyramidSize);
				//float sampleScale = 0.5f + logs - logs_i;
				//sheet.properties.SetFloat(ShaderIDs.SampleScale, sampleScale);

				//// Prefiltering parameters
				//float lthresh = Mathf.GammaToLinearSpace(BloomParam.Threshold);
				//float knee = lthresh * BloomParam.SoftKnee + 1e-5f;
				//var threshold = new Vector4(lthresh, lthresh - knee, knee * 2f, 0.25f / knee);
				//sheet.properties.SetVector(ShaderIDs.Threshold, threshold);
				//float lclamp = Mathf.GammaToLinearSpace(BloomParam.Clamp);
				//sheet.properties.SetVector(ShaderIDs.Params, new Vector4(lclamp, 0f, 0f, 0f));

				//int qualityOffset = BloomParam.FastMode ? 1 : 0;

				//// Downsample
				//var lastDown = new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget);
				//GetScreenSpaceTemporaryRT(cb, ct,w,h,allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
				//var copySheet = GetSheet(CopyStdShaderName);
				//BuiltinBlit(cb, lastDown, ct, copySheet.material, /*stopNaNPropagation*/true ? 1 : 0);
				//for (int i = 0; i < iterations; i++)
				//{
				//	int mipDown = m_Pyramid[i].down;
				//	int mipUp = m_Pyramid[i].up;
				//	int pass = i == 0
				//		? (int)Pass.Prefilter13 + qualityOffset
				//		: (int)Pass.Downsample13 + qualityOffset;

				//	GetScreenSpaceTemporaryRT(cb, mipDown, tw_stereo, th, allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
				//	GetScreenSpaceTemporaryRT(cb, mipUp, tw_stereo, th, allowDynamicResolution, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, FilterMode.Bilinear);
				//	BlitFullscreenTriangle(cb, lastDown, mipDown, sheet, pass);

				//	lastDown = mipDown;
				//	tw_stereo = tw_stereo / 2;
				//	tw_stereo = Mathf.Max(tw_stereo, 1);
				//	th = Mathf.Max(th / 2, 1);
				//}

				//// Upsample
				//int lastUp = m_Pyramid[iterations - 1].down;
				//for (int i = iterations - 2; i >= 0; i--)
				//{
				//	int mipDown = m_Pyramid[i].down;
				//	int mipUp = m_Pyramid[i].up;
				//	cb.SetGlobalTexture(ShaderIDs.BloomTex, mipDown);
				//	BlitFullscreenTriangle(cb, lastUp, mipUp, sheet, (int)Pass.UpsampleTent + qualityOffset);
				//	lastUp = mipUp;
				//}

				//var linearColor = BloomParam.Color.linear;
				//float intensity = Exp2(BloomParam.Intensity / 10f) - 1f;
				//var shaderSettings = new Vector4(sampleScale, intensity, 0, iterations);

				//// Shader properties
				//var uberSheet = GetSheet(UberShaderName);
				//uberSheet.ClearKeywords();
				//if (BloomParam.FastMode)
				//	uberSheet.EnableKeyword(Keywords.Bloom_Low);
				//else
				//	uberSheet.EnableKeyword(Keywords.Bloom);
				//uberSheet.properties.SetVector(ShaderIDs.Bloom_Settings, shaderSettings);
				//uberSheet.properties.SetColor(ShaderIDs.Bloom_Color, linearColor);
				//cb.SetGlobalTexture(ShaderIDs.BloomTex, lastUp);
				//uberSheet.properties.SetVector(ShaderIDs.UVTransform, SystemInfo.graphicsUVStartsAtTop ? new Vector4(1.0f, -1.0f, 0.0f, 1.0f) : new Vector4(1.0f, 1.0f, 0.0f, 0.0f));
				//BlitFullscreenTriangle(cb, ct, new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget), uberSheet, 0);
				//// Cleanup
				//for (int i = 0; i < iterations; i++)
				//{
				//	if (m_Pyramid[i].down != lastUp)
				//		cb.ReleaseTemporaryRT(m_Pyramid[i].down);
				//	if (m_Pyramid[i].up != lastUp)
				//		cb.ReleaseTemporaryRT(m_Pyramid[i].up);
				//}
				//cb.ReleaseTemporaryRT(ct);
				//cb.EndSample("ZBSD_Bloom_Frame");
				cb.EndSample("ZBSD_Bloom_Frame");
			}
		}
		private PropertySheet GetSheet(String shaderName)
		{
			Shader shader = null;
#if UNITY_EDITOR
			if(Application.isPlaying)
			{
				shader = HotfixUtils.Inst.GetUIShader(shaderName);
			}
			if (shader == null)
			{
				shader = Shader.Find(shaderName);
			}
#else
			shader = HotfixUtils.Inst.GetUIShader(shaderName);
#endif
			PropertySheet sheet;

			if (shader == null)
			{
				GameLog.LogError(string.Format("<color=#FF0000>nor found shader (<color=#FFFF00>{0}</color>)</color>", shaderName));
			}

			if (m_Sheets.TryGetValue(shaderName, out sheet))
				return sheet;

			var material = new Material(shader)
			{
				name = string.Format("ZBSD-PostProcess-{0}", shaderName.Substring(shaderName.LastIndexOf('/') + 1)),
				hideFlags = HideFlags.DontSave
			};

			sheet = new PropertySheet(material);
			m_Sheets.Add(shaderName, sheet);
			return sheet;
		}
		public static float Exp2(float x)
		{
			return Mathf.Exp(x * 0.69314718055994530941723212145818f);
		}
		public void GetScreenSpaceTemporaryRT(CommandBuffer cmd, int nameID, int width, int height,
												bool allowDynamicResolution, int depthBufferBits = 0, 
												RenderTextureFormat colorFormat = RenderTextureFormat.Default, 
												RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default,
												FilterMode filter = FilterMode.Bilinear)
		{
			var desc = GetDescriptor(width, height, depthBufferBits, colorFormat, readWrite);

#if UNITY_2019_1_OR_NEWER
#else
			cmd.GetTemporaryRT(nameID, desc.width, desc.height, desc.depthBufferBits, filter, desc.colorFormat, readWrite, desc.msaaSamples, desc.enableRandomWrite, desc.memoryless, allowDynamicResolution);
#endif
		}
		internal RenderTextureDescriptor GetDescriptor(int width, int height, int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default)
		{
			var modifiedDesc = new RenderTextureDescriptor(width, height, colorFormat, depthBufferBits);

#if UNITY_2019_1_OR_NEWER
			if (Camera.main.allowDynamicResolution)
				modifiedDesc.useDynamicScale = true;
#endif

#if UNITY_2019_1_OR_NEWER
			if (readWrite == RenderTextureReadWrite.sRGB)
				modifiedDesc.sRGB = true;
			else if (readWrite == RenderTextureReadWrite.Linear)
				modifiedDesc.sRGB = false;
			else if (readWrite == RenderTextureReadWrite.Default)
				modifiedDesc.sRGB = QualitySettings.activeColorSpace != ColorSpace.Gamma;
#else
			modifiedDesc.sRGB = readWrite != RenderTextureReadWrite.Linear;
#endif

			return modifiedDesc;
		}
		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, bool clear = false, Rect? viewport = null, bool preserveDepth = false)
		{
			BlitFullscreenTriangle(cmd, source, destination, propertySheet, pass, clear ? LoadAction.Clear : LoadAction.DontCare, viewport, preserveDepth);
		}
		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, RenderBufferLoadAction loadAction, Rect? viewport = null, bool preserveDepth = false)
		{
			cmd.SetGlobalTexture(ShaderIDs.MainTex, source);
			bool clear = (loadAction == LoadAction.Clear);
			if (clear)
				loadAction = LoadAction.DontCare;
			if (viewport != null)
				loadAction = LoadAction.Load;

			SetRenderTargetWithLoadStoreAction(cmd, destination, loadAction, StoreAction.Store, preserveDepth ? LoadAction.Load : loadAction, StoreAction.Store);

			if (viewport != null)
				cmd.SetViewport(viewport.Value);

			if (clear)
				cmd.ClearRenderTarget(true, true, Color.clear);

			cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, propertySheet.material, 0, pass, propertySheet.properties);
		}
		private static void SetRenderTargetWithLoadStoreAction(CommandBuffer cmd, RenderTargetIdentifier rt,
			RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction,
			RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			cmd.SetRenderTarget(rt, loadAction, storeAction, depthLoadAction, depthStoreAction);
		}
		public static void BuiltinBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, 
										Material mat, int pass = 0)
		{
			cmd.SetRenderTarget(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			destination = BuiltinRenderTextureType.CurrentActive;
			cmd.Blit(source, destination, mat, pass);
		}


	}
}
