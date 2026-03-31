using System;
using UnityEngine;

namespace GameFramework.Core
{
	public class AsyncCreateEffectData
	{
		public Transform Parent;
		public Action<UnityEngine.Object> Callback;

		public void Init(Transform parent, Action<UnityEngine.Object> callback)
		{
			this.Parent = parent;
			this.Callback = callback;
		}
	}
}