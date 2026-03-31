using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
	// 添加到AddCompentMenu中
	[AddComponentMenu("游戏UI/GameImage_CircleRemap")]
	public partial class GameImage_RemapRect : GameImage, UI_RemapRect
	{
		[NonSerialized]
		private UI_RemapData RemapData = new UI_RemapData();
		[NonSerialized]
		private Boolean IsRemapValue = false;
		[NonSerialized]
		private Vector3 LastPos = Vector3.zero;
		/// <summary>
		/// 目标这两个参数都是world space的
		/// </summary>
		/// <param name="cmCorners"></param>
		/// <param name="sfrCorners"></param>
		public void SetRemap(Vector3[] cmCorners, Vector3[] sfrCorners, Boolean isCull)
		{
			if (cmCorners == null || sfrCorners == null)
				return;
			IsRemapValue = true;
			RemapData.SetRemap(cmCorners, sfrCorners);
			SetAllDirty();
			this.canvasRenderer.cull = isCull;
		}
		private void LateUpdate()
		{
			if(!LastPos.Equals(transform.position))
			{
				LastPos = transform.position;
				SetAllDirty();
			}
		}
		protected sealed override void OnPopulateMesh(VertexHelper vh)
		{
			base.OnPopulateMesh(vh);
			if (IsRemap())
			{
				var ltwMat = transform.localToWorldMatrix;
				var wtlMat = transform.worldToLocalMatrix;

				UIVertex vert = new UIVertex();
				for (int i = 0; i < vh.currentVertCount; i++)
				{
					var p = vert.position;
					vh.PopulateUIVertex(ref vert, i);
					vert.position = RemapData.CalcPointPosition(vert.position, ltwMat, wtlMat);
					vh.SetUIVertex(vert, i);
				}
			}
		}

		public Boolean IsRemap()
		{
			return IsRemapValue;
		}

		public void ResetRemap()
		{
			IsRemapValue = false;
		}
		/// <summary>
		/// 增加了变成圆形后是否点中的判断
		/// </summary>
		/// <param name="screenPoint"></param>
		/// <param name="eventCamera"></param>
		/// <returns></returns>
		// 		public sealed override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		// 		{
		// 			var ret = base.IsRaycastLocationValid(screenPoint, eventCamera);
		// 			if(ret)
		// 			{
		// 
		// 			}
		// 			GameLog.LogError(gameObject.name +"," + ret);
		// 			return ret;
		// 		}
	}
}
