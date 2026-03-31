#if UNITY_EDITOR && UNITY_STANDALONE_WIN
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace CLRInjection
{
	public class CLRInjectionMaskablGraphic : MaskableGraphic
	{
		public Material materialInjection
		{
			get
			{
				if (maskable)
				{
					var gsm = GetFirstSoftMask(gameObject.transform.parent);
					if (gsm != null)
					{
						return gsm.ClipSoftDefaultMaterial;
					}
				}
				return (m_Material != null) ? m_Material : defaultMaterial;
			}
			set
			{
				if (maskable)
				{
					var gsm = GetFirstSoftMask(gameObject.transform.parent);
					if (gsm != null)
					{
						return ;
					}
				}
				if (m_Material == value)
					return;

				m_Material = value;
				SetMaterialDirty();
			}
		}
		private static GameSoftRectMask2D GetFirstSoftMask(Transform trans)
		{
			if (trans == null)
			{
				return null;
			}
			var mask2D = trans.GetComponent<RectMask2D>();
			if (mask2D != null)
			{
				return mask2D as GameSoftRectMask2D;
			}
			return GetFirstSoftMask(trans.parent);
		}
	}

	public static class CLRInjectionMethodUtil
	{
		private static Dictionary<Type, Type> ReplacedTypes = new Dictionary<Type, Type>();
		public static void ReplacedMaterialGetSet(Type tarType)
		{
			var t = tarType;
			if(!t.IsSubclassOf(typeof(MaskableGraphic)))
			{
				return;
			}
			if(ReplacedTypes.ContainsKey(t))
			{
				return;
			}
			var replaceProperty = t.GetProperty("material", BindingFlags.Public | BindingFlags.Instance);
			var replaceGet = replaceProperty.GetMethod;
			var replaceSet = replaceProperty.SetMethod;

			var injectionProperty = typeof(CLRInjectionMaskablGraphic).GetProperty("materialInjection", BindingFlags.Public | BindingFlags.Instance);
			var injectionGet = injectionProperty.GetMethod;
			var injectionSet = injectionProperty.SetMethod;
			ReplaceMethod(injectionGet, replaceGet);
			ReplaceMethod(injectionSet, replaceSet);
			ReplacedTypes.Add(t, t);
		}
		public static void ReplaceMethod(MethodBase source, MethodBase dest)
		{
			if (!MethodSignaturesEqual(source, dest))
			{
				throw new ArgumentException("The method signatures are not the same.", "source");
			}
			ReplaceMethod(GetMethodAddress(source), dest);
		}
		public static void ReplaceMethod(IntPtr srcAdr, MethodBase dest)
		{
			IntPtr destAdr = GetMethodAddress(dest);
			unsafe
			{
				if (IntPtr.Size == 8)
				{
					ulong* d = (ulong*)destAdr.ToPointer();
					*d = *((ulong*)srcAdr.ToPointer());
				}
				else
				{
					uint* d = (uint*)destAdr.ToPointer();
					*d = *((uint*)srcAdr.ToPointer());
				}
			}
		}
		public static IntPtr GetMethodAddress(MethodBase method)
		{

			// Prepare the method so it gets jited
			RuntimeHelpers.PrepareMethod(method.MethodHandle);

			// If 3.5 sp1 or greater than we have a different layout in memory.
			return GetMethodAddress20SP2(method);
		}
		private static IntPtr GetMethodAddress20SP2(MethodBase method)
		{
			unsafe
			{
				return new IntPtr(((int*)method.MethodHandle.Value.ToPointer() + 1));
			}
		}
		private static bool MethodSignaturesEqual(MethodBase x, MethodBase y)
		{
			if (x.CallingConvention != y.CallingConvention)
			{
				return false;
			}
			Type returnX = GetMethodReturnType(x), returnY = GetMethodReturnType(y);
			if (returnX != returnY)
			{
				return false;
			}
			ParameterInfo[] xParams = x.GetParameters(), yParams = y.GetParameters();
			if (xParams.Length != yParams.Length)
			{
				return false;
			}
			for (int i = 0; i < xParams.Length; i++)
			{
				if (xParams[i].ParameterType != yParams[i].ParameterType)
				{
					return false;
				}
			}
			return true;
		}
		private static Type GetMethodReturnType(MethodBase method)
		{
			MethodInfo methodInfo = method as MethodInfo;
			if (methodInfo == null)
			{
				// Constructor info.
				throw new ArgumentException("Unsupported MethodBase : " + method.GetType().Name, "method");
			}
			return methodInfo.ReturnType;
		}
	}

}
#endif