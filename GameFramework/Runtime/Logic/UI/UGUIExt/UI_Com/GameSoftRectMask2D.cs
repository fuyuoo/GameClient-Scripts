using System;
using System.Collections.Generic;
using System.Reflection;
using GameFramework.Core;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;

namespace UnityEngine.UI
{
	[AddComponentMenu("UI/Game Soft Rect Mask 2D", 13)]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	/// <summary>
	/// A 2D rectangular mask that allows for soft clipping / masking of areas outside the mask.
	/// </summary>
	/// <remarks>
	/// The GameSoftRectMask2D behaves in a similar way to a standard RectMask2D component. It differs though in some of the restrictions that it has.
	/// A GameSoftRectMask2D:
	/// *Is a RectMask2D
	/// *Soft Clip edge
	/// 基本遵从所有RectMask2D的规则，但是反射获取了“m_ClipTargets”，然后做了一些特殊操作
	/// </remarks>
	public class GameSoftRectMask2D : RectMask2D
	{
		private const String c_ClipSoftKeyword = "UNITY_UI_SoftCLIP_RECT";
		private const String c_ClipSoftXName = "_ClipSoftX";
		private const String c_ClipSoftYName = "_ClipSoftY";
		private const String c_MaterialName = "GameSoftRectMask2D-DefaultUI-9527";
		private static Int32 s_ClipSoftX_ID = Shader.PropertyToID(c_ClipSoftXName);
		private static Int32 s_ClipSoftY_ID = Shader.PropertyToID(c_ClipSoftYName);
		[SerializeField]
		[ShowInInspector]
		[MinValue(0)]
		[PropertyOrder(0)]
		private Vector2 m_ClipSoftSize = new Vector2(15f, 15f);
		[NonSerialized]
		[ShowInInspector]
		[ReadOnly]
		[PropertyOrder(1000)]
		private HashSet<IClippable> m_ReflectClipTargets;
		private HashSet<IClippable> ReflectClipTargets
		{
			get
			{
				if(m_ReflectClipTargets == null)
				{
					var type = typeof(RectMask2D);
					var fi = type.GetField("m_ClipTargets", BindingFlags.NonPublic | BindingFlags.Instance);
					m_ReflectClipTargets = fi.GetValue(this) as HashSet<IClippable>;
				}
				return m_ReflectClipTargets;
			}
		}
		[NonSerialized]
		[ShowInInspector]
		[ReadOnly]
		[PropertyOrder(1050)]
		private Dictionary<Int32, MaskableGraphic> m_CachedLastClipTargets_Cur = new Dictionary<Int32, MaskableGraphic>();
		[NonSerialized]
		private Dictionary<Int32, MaskableGraphic> m_CachedLastClipTargets_Back = new Dictionary<Int32, MaskableGraphic>();
		[NonSerialized]
		[ShowInInspector]
		[ReadOnly]
		[PropertyOrder(950)]
		private Material m_ClipSoftDefaultMaterial = null;
		public Material ClipSoftDefaultMaterial
		{
			get
			{
				if (m_ClipSoftDefaultMaterial == null)
				{
					m_ClipSoftDefaultMaterial = new Material(Canvas.GetDefaultCanvasMaterial()) { name = c_MaterialName };
				}
				return m_ClipSoftDefaultMaterial;
			}
		}
		[NonSerialized]
		private bool m_ForceClip;
	
		public override void PerformClipping()
		{
			base.PerformClipping();

			CheckCacheTargets();
		}
#if UNITY_EDITOR
		protected override void OnValidate()
		{
			base.OnValidate();
			CheckCacheTargets();
			RefreshClipSoft();
		}

#endif
		protected override void OnDestroy()
		{
			ClearSoftMat();
		}
		//protected override void Awake()
		//{
		//	base.Awake();
		//}
		protected override void OnEnable()
		{
			base.OnEnable();
			SetSoftMat();
			RefreshClipSoft();
		}
		protected override void OnDisable()
		{
			base.OnDisable();
			ClearSoftMat();
			DisableClipSoft();
		}
		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
		}
		
		protected override void OnCanvasHierarchyChanged()
		{
			base.OnCanvasHierarchyChanged();
		}

		private void CheckCacheTargets(Boolean forceClip = false)
		{
			var reflectClipTargets = ReflectClipTargets;
			if (ReferenceEquals(reflectClipTargets, null))
			{
				return;
			}
			Int32 hash = 0;
			if (!(forceClip || m_ForceClip))
			{
				if (reflectClipTargets.Count == m_CachedLastClipTargets_Cur.Count)
				{
					Boolean forceRefresh = false;
					foreach (var clipTarget in reflectClipTargets)
					{
						hash = clipTarget.GetHashCode();
						if (!m_CachedLastClipTargets_Cur.ContainsKey(hash))
						{
							forceRefresh = true;
							break;
						}
					}
					if (!forceRefresh)
					{
						//GameLog.LogWarning("CheckCacheTargets Break");
						return;
					}
				}
			}
			m_ForceClip = false;
			MaskableGraphic tmp = null;
			MaskableGraphic tmp2 = null;
			m_CachedLastClipTargets_Back.Clear();
			var curCached = m_CachedLastClipTargets_Cur;
			var backCached = m_CachedLastClipTargets_Back;
			foreach (var clipTarget in reflectClipTargets)
			{
				hash = clipTarget.GetHashCode();
				if (curCached.ContainsKey(hash))
				{
					tmp = curCached[hash];
					curCached.Remove(hash);
				}
				else
				{
					tmp = clipTarget as MaskableGraphic;
				}
				if(tmp != null)
				{
					if (!backCached.TryGetValue(hash, out tmp2))
					{
						backCached.Add(hash, tmp);
					}
					else
					{
						GameLog.LogError($"GameSoftRectMask2D has same key:{hash}:new {tmp.name} -> {tmp2.name}");
						if (tmp.gameObject != null && tmp2.gameObject != null)
						{
							GameLog.LogError($"GameSoftRectMask2D has same key:{hash}:new [{tmp.gameObject.name}:{tmp.gameObject.GetHashCode()}] -> [{tmp2.gameObject.name}:{tmp2.gameObject.GetHashCode()}]");
						}
					}
				}
			}
			Material mat = null;
			Material matDefault = null;
			if (curCached.Count > 0)
			{
				foreach (var v in curCached.Values)
				{
					if (v != null)
					{ 
#if UNITY_EDITOR && UNITY_STANDALONE_WIN
						if (!Application.isPlaying)
						{
							CLRInjection.CLRInjectionMethodUtil.ReplacedMaterialGetSet(v.GetType());
						}
#endif
						mat = v.material;
						matDefault = v.defaultMaterial;
						if (mat == matDefault)
						{
							continue;
						}
						if (mat != null)
						{
							if (c_MaterialName.Equals(mat.name))
							{
								v.material = null;
							}
							else if (mat != ClipSoftDefaultMaterial)
							{
								//这个就是自己带material的，需要设置一下keyword，没有就无效了
								mat.DisableKeyword(c_ClipSoftKeyword);
							}
						}
					}
				}
			}

			foreach (var v in backCached.Values)
			{
#if UNITY_EDITOR && UNITY_STANDALONE_WIN
				if (!Application.isPlaying)
				{
					CLRInjection.CLRInjectionMethodUtil.ReplacedMaterialGetSet(v.GetType());
				}
#endif
				if (v != null && v.maskable)
				{
					mat = v.material;
					matDefault = v.defaultMaterial;
					if (mat == matDefault)
					{
						v.material = ClipSoftDefaultMaterial;
					}
					else if (mat != null && mat != ClipSoftDefaultMaterial && c_MaterialName.Equals(mat.name))
					{
						v.material = ClipSoftDefaultMaterial;
					}
				}
			}

			m_CachedLastClipTargets_Cur = backCached;
			m_CachedLastClipTargets_Back = curCached;
			RefreshClipSoft();
			//GameLog.LogError("CheckCacheTargets Ends");
		}
		protected void SetSoftMat()
		{
			var curCached = m_CachedLastClipTargets_Cur;
			Material mat = null;
			foreach (var v in curCached.Values)
			{
				if (v != null )
				{
					mat = v.material;
					if (mat == null)
					{
						continue;
					}
					if (mat == v.defaultMaterial || c_MaterialName.Equals(mat.name))
					{
						v.material = ClipSoftDefaultMaterial;
					}
				}
			}
		}
		protected void ClearSoftMat()
		{
			var curCached = m_CachedLastClipTargets_Cur;
			Material mat = null;
			foreach (var v in curCached.Values)
			{
				if (v != null)
				{
					mat = v.material;
					if(mat == null)
					{
						continue;
					}
					if (mat == ClipSoftDefaultMaterial || c_MaterialName.Equals(mat.name))
					{
						v.material = null;
					}
				}
			}
		}
		protected void RefreshClipSoft()
		{
			var clipSoftSize = Vector2.Max(m_ClipSoftSize, Vector2.zero);
			if (clipSoftSize == Vector2.zero)
			{
				DisableClipSoft();
				return;
			}
			else
			{
				if (clipSoftSize.x == 0)
				{
					clipSoftSize.x = 1;
				}
				if (clipSoftSize.y == 0)
				{
					clipSoftSize.y = 1;
				}
			}
			ClipSoftDefaultMaterial.EnableKeyword(c_ClipSoftKeyword);
			ClipSoftDefaultMaterial.SetFloat(s_ClipSoftX_ID, clipSoftSize.x);
			ClipSoftDefaultMaterial.SetFloat(s_ClipSoftY_ID, clipSoftSize.y);

			var curCached = m_CachedLastClipTargets_Cur;
			Material mat = null;
			foreach (var v in curCached.Values)
			{
				if (v != null)
				{
					mat = v.material;
					if (mat == null)
					{
						continue;
					}
					if (!(mat == ClipSoftDefaultMaterial || c_MaterialName.Equals(mat.name)))
					{
						mat.EnableKeyword(c_ClipSoftKeyword);
						mat.SetFloat(s_ClipSoftX_ID, clipSoftSize.x);
						mat.SetFloat(s_ClipSoftY_ID, clipSoftSize.y);
					}
				}
			}
		}
		protected void DisableClipSoft()
		{
			ClipSoftDefaultMaterial.DisableKeyword(c_ClipSoftKeyword);

			var curCached = m_CachedLastClipTargets_Cur;
			Material mat = null;
			foreach (var v in curCached.Values)
			{
				if (v != null)
				{
					mat = v.material;
					if (mat == null)
					{
						continue;
					}
					if (!(mat == ClipSoftDefaultMaterial || c_MaterialName.Equals(mat.name)))
					{
						mat.DisableKeyword(c_ClipSoftKeyword);
					}
				}
			}
		}
		public void SetSoftSize(Vector2 size)
		{
			if(m_ClipSoftSize == size)
			{
				return;
			}
			
			if (size.x < 0 || size.y < 0)
			{
				Debug.LogError("SetSoftSize received negative values. Clamping to zero.");
				size = Vector2.Max(size, Vector2.zero);
			}
			
			m_ClipSoftSize = size;
			m_ForceClip = true;
		}
	}

}
