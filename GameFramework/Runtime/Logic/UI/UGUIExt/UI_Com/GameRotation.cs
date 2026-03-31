using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
using GameFramework.Core;

namespace GameFramework.Logic
{
	// 添加到AddCompentMenu中
	[AddComponentMenu("游戏UI/GameRotation")]
	public class GameRotation : GameImage
	{
		public Vector2 LineSecondPoint;
		public Vector2 ParentPoint;
		public override void GraphicUpdateComplete()
		{
			var rectT = transform as RectTransform;
			if (LineSecondPoint != rectT.pivot)
			{
				var parentT = transform.parent as RectTransform;
				if(parentT != null)
				{
					var offset = ParentPoint - parentT.pivot;
					var delta = offset * parentT.rect.size;
					Vector2 pos = rectT.localPosition;
					if (delta != pos)
					{
						var parentDir = parentT.TransformPoint(delta) - rectT.position;
						var localOffset = LineSecondPoint - rectT.pivot;
						var localDelta = localOffset * rectT.rect.size;
						var selfDir = rectT.TransformPoint(localDelta) - rectT.position;
						var quat = Quaternion.FromToRotation(selfDir, parentDir);
						var euler = quat.eulerAngles;
						if (euler.x != 0 || euler.y != 0)
						{
							GameLog.LogError($"quat:{quat.eulerAngles}, self:<color=#FFFF00>{selfDir.ToString("F6")}</color>, parent:<color=#FFFF00>{parentDir.ToString("F6")}</color>");
						}
						else if(euler.z > 2f)
						{
							//GameLog.LogError($"rotate:{quat.eulerAngles}, self:<color=#FFFF00>{selfDir.ToString("F6")}</color>, parent:<color=#FFFF00>{parentDir.ToString("F6")}</color>");
							rectT.rotation = rectT.rotation * quat;
						}
					}
				}
			}
			base.GraphicUpdateComplete();
		}
// 		private void OnDrawGizmos()
// 		{
// 			var rectT = transform as RectTransform;
// 			if (LineSecondPoint != rectT.pivot)
// 			{
// 				var parentT = transform.parent as RectTransform;
// 				if (parentT != null)
// 				{
// 					var offset = ParentPoint - parentT.pivot;
// 					var delta = offset * parentT.rect.size;
// 					Vector2 pos = rectT.localPosition;
// 					if (delta != pos)
// 					{
// 						var parentDir = parentT.TransformPoint(delta) - rectT.position;
// 						var localOffset = LineSecondPoint - rectT.pivot;
// 						var localDelta = localOffset * rectT.rect.size;
// 						var selfDir = rectT.TransformPoint(localDelta) - rectT.position;
// 						var quat = Quaternion.FromToRotation(selfDir, parentDir);
// 						Gizmos.color = Color.blue;
// 						Gizmos.DrawLine(rectT.position, rectT.position + selfDir.normalized * 5);
// 						Gizmos.DrawLine(rectT.position, rectT.position + parentDir.normalized * 5);
// 					}
// 				}
// 			}
// 		}
	}
}
