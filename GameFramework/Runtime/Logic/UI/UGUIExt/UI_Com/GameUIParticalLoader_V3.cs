using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using System.Collections;
using UnityEngine.EventSystems;

namespace GameFramework.Logic
{
	[TypeInfoBox("UI特效的Prefab存放路径在：Assets/GameResource/Effect/Prefab，如果下拉菜单中没有出现新增的特效，请刷新一次！\n" +
			"<color='#ff0000ff'>这是V3版本，从V2版本衍生而来，逻辑上有一丢丢的区别\n" +
			"</color>")]
	public class GameUIParticalLoader_V3 : GameUIParticalLoader_V2
	{
		#region ==== 编辑器代码 开始 ==============
#if UNITY_EDITOR
#endif
		#endregion  ==== 编辑器代码 结束 ==============

		#region ==== 属性定义 ================
		[NonSerialized]
		private Boolean EffectInLoading;
		[NonSerialized]
		private List<String> WaitLoadList = new List<String>();
		#endregion

		#region ==== Unity UIBehaviour 默认接口================
		#endregion

		#region ==== Public ==============================
		public void PlayEffect(String name)
		{
			if (EffectInLoading)
			{
				WaitLoadList.Add(name);
				return;
			}
			if (name == effectName)
			{
				return;
			}
			RemoveEffectInstance();
			effectName = name;
			CreateEffectInstanceAsync();
		}

		public void ChangeEffecName(string effectName)
		{
			if (EffectInLoading)
			{
				WaitLoadList.Add(effectName);
				return;
			}
			if (this.effectName == effectName)
			{
				return;
			}
			this.effectName = effectName;
			if(null != EffectGObj)
			{
				RemoveEffectInstance();
				CreateEffectInstanceAsync();
			}
		}
		#endregion
		#region ==== 私有接口 ==============================
		protected override void CreateEffectInstanceAsync()
		{
			if (EffectInLoading)
			{
				WaitLoadList.Add(effectName);
				return;
			}
			if (string.IsNullOrEmpty(effectName))
			{
				return;
			}
			if (EffectGObj != null)
			{
				return;
			}
			EffectInLoading = true;
			base.CreateEffectInstanceAsync();
		}
		protected override void OnLoadFinished(UnityEngine.Object effectObj)
		{
			base.OnLoadFinished(effectObj);
			EffectInLoading = false;
			var count = WaitLoadList.Count;
			if (count > 0)
			{
				var name = WaitLoadList[count - 1];
				WaitLoadList.Clear();
				PlayEffect(name);
			}
		}
		#endregion
	}
}
