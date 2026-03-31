using System;
using UnityEngine;

namespace GameFramework.Core
{
	public class AsyncCreateSceneEffectData
	{
		public Transform Parent;
		public int EffectId;
		public string ABName;
		public object Obj;

		public Action<int, GameObject, object> callback;

		public void Init(Transform parent, int effectId, string abName, object obj, System.Action<int, GameObject, object> callback)
		{
			this.Parent = parent;
			this.EffectId = effectId;
			this.ABName = abName;
			this.Obj = obj;
			this.callback = callback;
		}
	}
}