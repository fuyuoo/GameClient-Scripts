using System;

using Sirenix.OdinInspector;
#if UNITY_EDITOR
#endif

namespace GameFramework.Logic
{
	/// <summary>
	/// 动画组件打个补丁，修复点明显BUG
	/// </summary>
	public class GameUIAnimationElement_Patched : GameUIAnimationElement
	{
		[NonSerialized]
		protected Boolean IsInit = false;
		public override void InitUIAnim()
		{
			if(IsInit)
			{
				return;
			}
			base.InitUIAnim();
			IsInit = true;
		}
	}
}
