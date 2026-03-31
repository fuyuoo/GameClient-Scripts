using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEditor;
using GameEditor.Core;
#endif

namespace GameFramework.Logic
{
	// 添加到AddCompentMenu中
	[AddComponentMenu("游戏UI/GameText_CircleRemap")]
	public class GameText_RemapRect : GameText, UI_RemapRect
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
			IsRemapValue = true;
			RemapData.SetRemap(cmCorners, sfrCorners);
			SetAllDirty();
			this.canvasRenderer.cull = isCull;
			//GameLog.Info("SetCircleMap");
		}
		private void LateUpdate()
		{
			if (!LastPos.Equals(transform.position))
			{
				//GameLog.LogError("GameText_RemapRect update:");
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
					vh.PopulateUIVertex(ref vert, i);
					vert.position = RemapData.CalcPointPosition(vert.position, ltwMat, wtlMat);
					vh.SetUIVertex(vert, i);
					//GameLog.Info("OnPopulateMesh:" + i + ","  + vert.position.ToString());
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
	}
}

