// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    CoroutineBehaviour.cs
// Time:        2022-05-12 16:57:52
// Author:      chenyuhang
// Email:       chenyuhang@cyou-inc.com
// Version:     V1.0.0
// Description: CoroutineBehaviour
// ========================================================================

namespace UnityEngine
{
	public class CoroutineComponent : MonoBehaviour
	{
		private static CoroutineComponent s_Inst;

		private void Awake()
		{
			DontDestroyOnLoad(this);
		}

		public static CoroutineComponent Inst
		{
			get
			{
				if (s_Inst == null)
				{
					s_Inst = new GameObject("_CoroutineBehaviour").AddComponent<CoroutineComponent>();
				}
				return s_Inst;
			}
		}

		private void OnDestroy()
		{
			StopAllCoroutines();
			s_Inst = null;
		}
	}
}