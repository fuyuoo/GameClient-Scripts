using System;
using System.Text;
using GameFramework.Base;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
	public interface UI_RemapRect
	{
		void SetRemap(Vector3[] cmCorners, Vector3[] sfrCorners, Boolean isCull);
		Boolean IsRemap();
		void ResetRemap();
		void SetAllDirty();
	}
	public class UI_RemapData
	{
		//A-------------------------D
		//|                         |
		//|                         |
		//|                         |
		//|                         |
		//|                         |
		//B-------------------------C

		//SrcFullRectCorners_World()
		//1(a) 2(d)
		//0(b) 3(c)

		//RemappedCorners_World()
		//2(a) 0(d)
		//3(b) 1(c)
		//小写字母的一般代表线段，大写字母的代表点
		[NonSerialized]
		private Vector3 Vec_bd_Src_World;
		[NonSerialized]
		private Vector3 Point_B_Src_World;
		[NonSerialized]
		private Vector3 Vec_ba_Mapped_World;
		[NonSerialized]
		private Vector3 Vec_cd_Mapped_World;
		[NonSerialized]
		private Vector3 Point_C_Mapped_World;
		[NonSerialized]
		private Vector3 Point_B_Mapped_World;
		[NonSerialized]
		private Vector3[] RemappedCorners_World = new Vector3[4];
		[NonSerialized]
		private Vector3[] SrcFullRectCorners_World = new Vector3[4];
		public void SetRemap(Vector3[] cmCorners, Vector3[] sfrCorners)
		{
			RemappedCorners_World[0] = cmCorners[0];
			RemappedCorners_World[1] = cmCorners[1];
			RemappedCorners_World[2] = cmCorners[2];
			RemappedCorners_World[3] = cmCorners[3];

			SrcFullRectCorners_World[0] = sfrCorners[0];
			SrcFullRectCorners_World[1] = sfrCorners[1];
			SrcFullRectCorners_World[2] = sfrCorners[2];
			SrcFullRectCorners_World[3] = sfrCorners[3];

			Vec_bd_Src_World = SrcFullRectCorners_World[2] - SrcFullRectCorners_World[0];
			Point_B_Src_World = SrcFullRectCorners_World[0];

			Vec_ba_Mapped_World = RemappedCorners_World[2] - RemappedCorners_World[3];
			Vec_cd_Mapped_World = RemappedCorners_World[0] - RemappedCorners_World[1];

			Point_C_Mapped_World = RemappedCorners_World[1];

			Point_B_Mapped_World = RemappedCorners_World[3];

			//GameLog.Info("SetCircleMap");
		}
		public Vector3 CalcPointPosition(Vector3 srcPos, Matrix4x4 localToWorldMatrix, Matrix4x4 worldToLocalMatrix)
		{
			var ltwMat = localToWorldMatrix;
			var wtlMat = worldToLocalMatrix;

			Vector4 tmpPointSelf_Local;
			Vector3 vec_b_self_Src_World;
			Vector3 point_ba_SelfShadow_Mapped_World;
			Vector3 point_cd_SelfShadow_Mapped_World;
			Single xs, ys;
			{
				tmpPointSelf_Local = srcPos;
				tmpPointSelf_Local.w = 1;
				//得到B到self的在原形状上的向量(world space )
				vec_b_self_Src_World = (Vector3)(ltwMat * tmpPointSelf_Local) - Point_B_Src_World;
				//calc Self Point's scale in B->Self Vector
				//计算self在BD上的XY轴位置的比例
				xs = vec_b_self_Src_World.x / Vec_bd_Src_World.x;
				ys = vec_b_self_Src_World.y / Vec_bd_Src_World.y;
				//用Y轴上的比例求出self在BA(Mapped)和CD(Mapped)上的两个投影点
				point_ba_SelfShadow_Mapped_World = ys * Vec_ba_Mapped_World + Point_B_Mapped_World;
				point_cd_SelfShadow_Mapped_World = ys * Vec_cd_Mapped_World + Point_C_Mapped_World;
				//两个投影点连线，根据X轴的比例得出self在mapped上的位置
				Vector4 realWorldPoint = (point_ba_SelfShadow_Mapped_World + xs * (point_cd_SelfShadow_Mapped_World - point_ba_SelfShadow_Mapped_World));
				realWorldPoint.w = 1;
				//转换到local space
				return wtlMat * realWorldPoint;
			}
		}
		public override String ToString()
		{
			var sb = new StringBuilder();
			sb.Clear();
			sb.Append("Remap:");
			sb.Append(RemappedCorners_World[0]);
			sb.Append(',');
			sb.Append(RemappedCorners_World[1]);
			sb.Append(',');
			sb.Append(RemappedCorners_World[2]);
			sb.Append(',');
			sb.Append(RemappedCorners_World[3]);
			sb.Append("\nSrc:");
			sb.Append(SrcFullRectCorners_World[0]);
			sb.Append(',');
			sb.Append(SrcFullRectCorners_World[1]);
			sb.Append(',');
			sb.Append(SrcFullRectCorners_World[2]);
			sb.Append(',');
			sb.Append(SrcFullRectCorners_World[3]);
			return sb.ToString();
		}
	}
	public class UI_CircleSimulateData
	{
		#region 模拟N面环形筒状物相关参数
		[NonSerialized]
		private Int32 CircleRemapIndex = 1;//Index一般情况没什么用
		[NonSerialized]
		private Int32 CircleRemapN = 1;//代表圆外接正CircleRemapN边型一般情况没什么用
		[NonSerialized]
		private Single VisualRadius = 1f;//半径，一般都是localspace下的
		[NonSerialized]
		private Single VisualAngle = 0f;//模拟的角度，这个角度不会改变；弧度
		[NonSerialized]
		private Single CurFrontAngle = 0f;//现在正面的角度（与自己的角度相减可以得到自己当前的角度）
		[NonSerialized]
		private Quaternion CurRotation = new Quaternion();
		[NonSerialized]
		private Vector3 CurRotationEuler = new Vector3();
		[NonSerialized]
		public Vector3[] SrcfourCornersArray = new Vector3[4];//本item原始尺寸下Rect四个角的世界坐标
		[NonSerialized]
		public Vector3[] TarfourCornersArray = new Vector3[4];//本item投影到圆筒上的Rect四个角的世界坐标
		private static Vector3[] TmpfourCornersArray = new Vector3[4];
		#endregion
		public void InitCircleRemapData(Int32 index, Int32 n, Single radius, Single angle, Single pitchAngle)
		{
			VisualRadius = radius;
			CircleRemapN = n;
			VisualAngle = angle;
			CircleRemapIndex = index;
			CurRotationEuler = new Vector3(pitchAngle, 0, 0);
			CurRotation = Quaternion.Euler(CurRotationEuler);
		}
		public void UpdateFrontAngle(Single frontAngle, Single tan05, 
										RectTransform selfTransform, //自身的transform
										Camera camera,//用哪个摄像机来计算结果(这个可以优化掉)
										RectTransform cameraCenterTransform,//(这需要是一个中心对准camera的transform)
										RectTransform finalShadowTransform//这是最终投影到哪个transform的local坐标系下
									)
		{
			CurFrontAngle = frontAngle;

			var rectT = selfTransform;
			var selfAngle = VisualAngle - CurFrontAngle;
			var hh = rectT.rect.height / 2;
			var ww = rectT.rect.width / 2;
			var canvasTransform = cameraCenterTransform;
			var tmpLocalPos = new Vector3(VisualRadius * Mathf.Sin(selfAngle), 0, -VisualRadius * Mathf.Cos(selfAngle));
			Vector2 nor = new Vector2(-tmpLocalPos.z, tmpLocalPos.x).normalized * (tan05 * VisualRadius);
			//GameLog.LogWarning("nor:" + nor + ",tmpLocalPos:" + tmpLocalPos);
			//为了保证正面显示的时候尺寸不变，把计算的圆心向摄像机方向移动半径长
			var deltaY = -Mathf.Sin(CurRotationEuler.x * Mathf.PI / 180) * VisualRadius;
			TmpfourCornersArray[0] = (Vector4)(CurRotation * (tmpLocalPos + new Vector3(nor.x, hh, nor.y))) + new Vector4(0, 0, VisualRadius, 1) + new Vector4(0, deltaY, 0, 0);
			TmpfourCornersArray[1] = (Vector4)(CurRotation * (tmpLocalPos + new Vector3(nor.x, -hh, nor.y))) + new Vector4(0, 0, VisualRadius, 1) + new Vector4(0, deltaY, 0, 0);
			TmpfourCornersArray[2] = (Vector4)(CurRotation * (tmpLocalPos + new Vector3(-nor.x, hh, -nor.y))) + new Vector4(0, 0, VisualRadius, 1) + new Vector4(0, deltaY, 0, 0);
			TmpfourCornersArray[3] = (Vector4)(CurRotation * (tmpLocalPos + new Vector3(-nor.x, -hh, -nor.y))) + new Vector4(0, 0, VisualRadius, 1) + new Vector4(0, deltaY, 0, 0);

			for (var j = 0; j < 4; j++)
			{
				//透视的摄像机，摄像机的方向与自己身平面不垂直，会导致计算出的结果自带角度，修正一下
				var tmp = camera.WorldToScreenPoint(canvasTransform.TransformPoint(TmpfourCornersArray[j])/*rectT.localToWorldMatrix * TmpfourCornersArray[j]*/);
				tmp.z = canvasTransform.position.z - camera.transform.position.z;
				TarfourCornersArray[j] = camera.ScreenToWorldPoint(tmp);
				TarfourCornersArray[j] = canvasTransform.InverseTransformPoint(TarfourCornersArray[j]);
				TarfourCornersArray[j] = finalShadowTransform.TransformPoint(TarfourCornersArray[j]);
			}

			rectT.GetWorldCorners(SrcfourCornersArray);
		
		}
		public Boolean IsInRect(Vector2 worldPos)
		{
			//A-------------------------D
			//|                         |
			//|                         |
			//|                         |
			//|                         |
			//|                         |
			//B-------------------------C
			//TarfourCornersArray()
			//2(a) 0(d)
			//3(b) 1(c)
			var d = TarfourCornersArray[0];
			var c = TarfourCornersArray[1];
			var a = TarfourCornersArray[2];
			var b = TarfourCornersArray[3];

			var r1 = (b.x - a.x) * (worldPos.y - a.y) - (b.y - a.y) * (worldPos.x - a.x);
			var r2 = (c.x - b.x) * (worldPos.y - b.y) - (c.y - b.y) * (worldPos.x - b.x);
			var r3 = (d.x - c.x) * (worldPos.y - c.y) - (d.y - c.y) * (worldPos.x - c.x);
			var r4 = (a.x - d.x) * (worldPos.y - d.y) - (a.y - d.y) * (worldPos.x - d.x);

			return (r1 >= 0 && r2 >= 0 && r3 >= 0 && r4 >= 0) || (r1 <= 0 && r2 <= 0 && r3 <= 0 && r4 <= 0);
		}
		public override String ToString()
		{
			var sb = StringBuilderEx.Inst;
			sb.Clear();
			sb.Append("Tar:");
			sb.Append(TarfourCornersArray[0]);
			sb.Append(',');
			sb.Append(TarfourCornersArray[1]);
			sb.Append(',');
			sb.Append(TarfourCornersArray[2]);
			sb.Append(',');
			sb.Append(TarfourCornersArray[3]);
			sb.Append("\nSrc:");
			sb.Append(SrcfourCornersArray[0]);
			sb.Append(',');
			sb.Append(SrcfourCornersArray[1]);
			sb.Append(',');
			sb.Append(SrcfourCornersArray[2]);
			sb.Append(',');
			sb.Append(SrcfourCornersArray[3]);
			return sb.ToString();
		}
	}
}