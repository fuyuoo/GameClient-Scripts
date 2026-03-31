using System;
using System.Collections;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace GameFramework.Logic
{
	/// <summary>
	/// 这是一个新的复用滚动列表
	/// 这个文件的功能主要是计算各种位置与大小，和判断相交之类的
	/// </summary>
	public sealed partial class GameScrollRect_V2 : ScrollRect
	{
		/// <summary>
		/// 数据与位置类
		/// 保存了对应位置的数据与坐标位置
		/// 用来判断是否需要显示item
		/// </summary>
		public class DataPos
		{
			//本数据在列表中的位置
			public Int32 Index;
			//真正的数据
			public System.Object Data;
			//如果在视野范围内就指向对应的GO
			public GameObject VisableGO;
			public RectTransform.Edge FirstEdge = RectTransform.Edge.Left;
			public RectTransform.Edge SecondEdge = RectTransform.Edge.Top;
			//位置与大小
			public Rect Rect { get; private set; }
			public Rect RectReal { get; private set; }
			/// <summary>
			/// 设置进入视野的GO的Transform信息
			/// </summary>
			/// <param name="vGO"></param>
			public void SetGO(GameObject vGO, RectTransform.Edge hEdge, RectTransform.Edge vEdge)
			{
				if (vGO == null) return;
				VisableGO = vGO;
				var rectT = VisableGO.transform as RectTransform;
				//rectT.pivot = rectT.anchorMin = rectT.anchorMax = new Vector2(0, 1);
				rectT.localScale = Vector3.one;
				rectT.localEulerAngles = Vector3.zero;
				//VisableGO.name = Index.ToString();
				rectT.anchoredPosition3D = Vector3.zero;
				//rectT.anchoredPosition = RectPos.position;
				rectT.pivot = new Vector2(hEdge == RectTransform.Edge.Left ? 0 : 1,
												vEdge == RectTransform.Edge.Bottom ? 0 : 1);
				rectT.SetInsetAndSizeFromParentEdge(hEdge, RectReal.position.x, RectReal.width);
				rectT.SetInsetAndSizeFromParentEdge(vEdge, RectReal.position.y, RectReal.height);
			}
			/// <summary>
			/// 设置自己的Rect
			/// </summary>
			/// <param name="rect"></param>
			/// <param name="lt"></param>
			public void SetRect(Rect rect)
			{
				Rect = rect;
				//GameLog.LogWarning("index:" + Index + ",rect:" + rect);
			}
			public void RefreshRealRect(Vector2 contentSize, RectTransform.Edge standardHEdge, RectTransform.Edge standardVEdge)
			{
				var posX = Rect.x;
				var posY = Rect.y;
				if (standardHEdge == RectTransform.Edge.Right)
				{
					posX = contentSize.x - Rect.x - Rect.width;
				}
				if(standardVEdge == RectTransform.Edge.Top)
				{
					posY = contentSize.y - Rect.y  - Rect.height;
				}
				RectReal = new Rect(posX, posY, Rect.width, Rect.height);
			}
			/// <summary>
			/// 判断是否相交
			/// </summary>
			/// <param name="otherData"></param>
			/// <returns></returns>
			public Boolean Overlaps(DataPos otherData)
			{
				return Rect.Overlaps(otherData.Rect);
			}
			/// <summary>
			/// 判断是否相交
			/// </summary>
			/// <param name="otherRect"></param>
			/// <returns></returns>
			public Boolean Overlaps(Rect otherRect)
			{
				return Rect.Overlaps(otherRect);
			}
			public override String ToString()
			{
				return String.Format("index:{0},x:{1},y:{2},w:{3},h:{4}\n real:{5}", Index, Rect.x, Rect.y, Rect.width, Rect.height, RectReal);
			}
		}

		private float GetGridBlockSizeY(Boolean isMarginal) { return CellSize.y + (isMarginal ? 0: SpacingSize.y); }
		private float GetGridBlockSizeX(Boolean isMarginal) { return CellSize.x + (isMarginal ? 0 : SpacingSize.x); }
		private Vector2 GetGridBlockSize() { return CellSize + SpacingSize; }

		/// <summary>
		/// 计算某一位置的item应该占多大
		/// </summary>
		/// <param name="dp"></param>
		/// <param name="column"></param>
		/// <param name="row"></param>
		/// <param name="lastItemRect"></param>
		/// <param name="isFirst"></param>
		/// <returns></returns>
		private Rect GetBlockRect(DataPos dp, Int32 column, Int32 row, Rect lastItemRect, Boolean isFirst, RectTransform.Edge dir)
		{
			switch (LayoutMode)
			{
				case LayoutType.Grid:
					return new Rect(GetGridBlockSizeX(false) * column, GetGridBlockSizeY(false) * row, CellSize.x, CellSize.y);
				case LayoutType.Horizontal:
				case LayoutType.Vertical:
					var size = Vector2.zero;
					if (CalcSizeAction != null)
					{
						size = CalcSizeAction.Invoke(dp.Data);
					}
					else if (ChildItem != null)
					{
						size = (ChildItem.transform as RectTransform).sizeDelta;
					}
					else
					{
						size = new Vector2(1,1);
						GameLog.LogError("<color=#FF0000>Error Error Error!</color> <color=#FFFF00>NO CalcSizeAction ! NO ChildItem</color>---><color=#FF0000>" + gameObject.name + "</color>");
					}
					return new Rect(LayoutMode == LayoutType.Horizontal ?
									(lastItemRect.position + new Vector2(lastItemRect.width + (isFirst ? 0: SpacingSize.x), 0))
									:
									(lastItemRect.position + new Vector2(0, lastItemRect.height + (isFirst ? 0 : SpacingSize.y)))
									, size);
			}
			return Rect.zero;
		}
		/// <summary>
		/// 根据当前的数据，重新计算一下Content的大小
		/// </summary>
		private void RefreshContentSize()
		{
			if (!IsDPsChanged)
			{
				return;
			}
			var vp = viewport;
			IsDPsChanged = false;
			IsMoveDirty = true;
			if (DataAndPosProviders == null)
			{
				return;
			}
			switch(LayoutMode)
			{
				case LayoutType.Grid:
					if (FirstEdge == RectTransform.Edge.Bottom || FirstEdge == RectTransform.Edge.Top)
					{
						if (SecondEdge == RectTransform.Edge.Bottom || SecondEdge == RectTransform.Edge.Top)
						{
							GameLog.LogError(String.Format("Order Dir ({0})--->({1}) Error", FirstEdge, SecondEdge));
							return;
						}
					}
					else
					{
						if (SecondEdge == RectTransform.Edge.Left || SecondEdge == RectTransform.Edge.Right)
						{
							GameLog.LogError(String.Format("Order Dir ({0})--->({1}) Error", FirstEdge, SecondEdge));
							return;
						}
					}
					break;
				case LayoutType.Vertical:
					if (FirstEdge == RectTransform.Edge.Left || FirstEdge == RectTransform.Edge.Right)
					{
						GameLog.LogError(String.Format("Order Dir {0} Error", FirstEdge));
						return;
					}
					if (SecondEdge == RectTransform.Edge.Bottom || SecondEdge == RectTransform.Edge.Top)
					{
#if UNITY_EDITOR
						GameLog.LogError(String.Format("Order Dir ({0})--->({1}) Error", FirstEdge, SecondEdge));
						//return;
#endif
						SecondEdge = RectTransform.Edge.Left;
					}
					break;
				case LayoutType.Horizontal:
					if (FirstEdge == RectTransform.Edge.Top || FirstEdge == RectTransform.Edge.Bottom)
					{
						GameLog.LogError(String.Format("Order Dir {0} Error", FirstEdge));
						return;
					}
					if (SecondEdge == RectTransform.Edge.Left || SecondEdge == RectTransform.Edge.Right)
					{
#if UNITY_EDITOR
						GameLog.LogError(String.Format("Order Dir ({0})--->({1}) Error", FirstEdge, SecondEdge));
#endif
						SecondEdge = RectTransform.Edge.Bottom;
						//return;
					}
					break;
			}
			
			var dataCount = DataAndPosProviders.Count;
			RowCount = 1;
			ColumnCount = 1;
			//求行数与列数
			if (dataCount > 0)
			{
				switch (LayoutMode)
				{
					case LayoutType.Grid:
						switch (GridConstraint)
						{
							case GridLayoutGroup.Constraint.Flexible:
								//优先排满一行
								ColumnCount = Mathf.Max(Mathf.FloorToInt(vp.rect.width / GetGridBlockSizeX(false)), 1);
								RowCount = Mathf.Max(Mathf.CeilToInt((Single)dataCount / ColumnCount), 1);
								break;
							case GridLayoutGroup.Constraint.FixedColumnCount:
								ColumnCount = Mathf.Max(ConstraintCount, 1);
								RowCount = Mathf.Max(Mathf.CeilToInt((Single)dataCount / ColumnCount), 1);
								break;
							case GridLayoutGroup.Constraint.FixedRowCount:
								RowCount = Mathf.Max(ConstraintCount, 1);
								ColumnCount = Mathf.Max(Mathf.CeilToInt((Single)dataCount / RowCount), 1);
								break;
							default:
								GameLog.LogError("InitScrollRect Error GridConstraint:" + GridConstraint);
								break;
						}
						break;
					case LayoutType.Horizontal:
						ColumnCount = dataCount;
						RowCount = 1;
						break;
					case LayoutType.Vertical:
						ColumnCount = 1;
						RowCount = dataCount;
						break;
					default:
						GameLog.LogError("InitScrollRect LayoutMode:" + LayoutMode);
						break;
				}
			}

			//GameLog.LogError("Content size:" + size);
			//行数列数已经确定，下面该设置每个item的位置和大小了
			var row = 0;
			var column = 0;
			DataPos tmpDP = null;
			var lastRect = Rect.zero;
			var isFirst = true;
			if((LayoutMode == LayoutType.Horizontal && FirstEdge == RectTransform.Edge.Left) ||
				(LayoutMode == LayoutType.Vertical && FirstEdge == RectTransform.Edge.Bottom))
			{
				for (var i = dataCount - 1; i >= 0; --i)
				{
					tmpDP = DataAndPosProviders[i];
					GetRowAndCol(i, RowCount, ColumnCount, LayoutMode, FirstEdge, SecondEdge, out row, out column);
					tmpDP.Index = i;
					var tmpRect = GetBlockRect(tmpDP, column, row, lastRect, isFirst, FirstEdge);
					isFirst = false;
					tmpDP.SetRect(tmpRect);
					lastRect = tmpRect;
					//GameLog.LogError("data :" + i + " , " + tmpDP.ToString() + "," +tmpDP.Data.ToString());
				}
			}
			else
			{
				for (var i = 0; i < dataCount; ++i)
				{
					tmpDP = DataAndPosProviders[i];
					GetRowAndCol(i, RowCount, ColumnCount, LayoutMode, FirstEdge, SecondEdge, out row, out column);
					tmpDP.Index = i;
					var tmpRect = GetBlockRect(tmpDP, column, row, lastRect, isFirst, FirstEdge);
					isFirst = false;
					tmpDP.SetRect(tmpRect);
					lastRect = tmpRect;
					//GameLog.LogError("data :" + i + " , " + tmpDP.ToString() + "," +tmpDP.Data.ToString());
				}
			}

			var size = Vector2.zero;
			var tmpVec2 = Vector2.zero;
			//这里需要上边遍历后的结果，所以拆成两部分了
			if (dataCount > 0)
			{
				switch (LayoutMode)
				{
					case LayoutType.Grid:
						// 如果要使用grid模式，理论上不允许size小于等于0，所以会自动设置到0.01f上
						CellSize = new Vector2(Mathf.Max(CellSize.x, 0.01f), Mathf.Max(CellSize.y, 0.01f));
						size.x = GetGridBlockSizeX(true) + GetGridBlockSizeX(false) * Mathf.Max(0, (ColumnCount - 1));
						size.y = GetGridBlockSizeY(true) + GetGridBlockSizeY(false) * Mathf.Max(0, (RowCount - 1));
						break;
					case LayoutType.Horizontal:
					case LayoutType.Vertical:
						//水平和竖直布局就很随意了，按照item自己的size进行计算
						//如果有通过data计算CalcSizeAction方法就使用它进行计算
						var tmpMax = Vector2.zero;
						var tmpAll = Vector2.zero;
						if (CalcSizeAction != null)
						{
							tmpVec2 = Vector2.zero;
							for (int i = 0; i < dataCount; ++i)
							{
								tmpDP = DataAndPosProviders[i];
								//GetRowAndCol(i, RowCount, ColumnCount, LayoutMode, FirstEdge, SecondEdge, out row, out column);
// 								row = i / ColumnCount;
// 								column = i % ColumnCount;
								tmpVec2 = tmpDP.Rect.size + new Vector2((i == 0)?0: SpacingSize.x, (i == 0) ? 0 : SpacingSize.y);
								tmpAll += tmpVec2;
								tmpMax = new Vector2(Mathf.Max(tmpMax.x, tmpVec2.x), Mathf.Max(tmpMax.y, tmpVec2.y));
							}
							size = LayoutMode == LayoutType.Vertical ? new Vector2(tmpMax.x, tmpAll.y) : new Vector2(tmpAll.x, tmpMax.y);
						}
						else if (ChildItem != null)
						{
							tmpVec2 = (ChildItem.transform as RectTransform).rect.size;
							size.x = tmpVec2.x + (tmpVec2.x + SpacingSize.x) * Mathf.Max(0, (ColumnCount - 1));
							size.y = tmpVec2.y + (tmpVec2.y + SpacingSize.y) * Mathf.Max(0, (RowCount - 1));
						}
						else
						{
							GameLog.LogError("Error CalcSizeAction is null, and  Childitem is null too");
						}
						break;
				}
			}
			var ct = this.content;
			ct.sizeDelta = size;
			//GameLog.LogWarning($"content size:({size.ToString("F6")},Time:{Time.time.ToString("F6")})");
			var pos = ct.anchoredPosition3D;
			SetPivot(content, LayoutMode, FirstEdge, SecondEdge);
			ct.anchoredPosition3D = pos;//临时写法，如果在设置锚点中心点之前是有位移的，那么尝试设置成相同唯位移，这个在改变锚点和中心点时是不正确的写法

			var itemHStandardEdge = RectTransform.Edge.Left;
			var itemVStandardEdge = RectTransform.Edge.Bottom;
			GetHVStandardEdge(out itemHStandardEdge, out itemVStandardEdge);
			//所有数据都设置好了，也得到了真正的size，下一步就是设置每个item真正的位置了
			for (var i = 0; i < dataCount; ++i)
			{
				DataAndPosProviders[i].RefreshRealRect(size, itemHStandardEdge, itemVStandardEdge);
			}
			
		}
		public static void SetPivot(RectTransform rectT, LayoutType layoutMode, RectTransform.Edge firstDir, RectTransform.Edge secondDir)
		{
			switch(layoutMode)
			{
				case LayoutType.Horizontal:
					rectT.pivot = new Vector2(firstDir == RectTransform.Edge.Right ? 0 : 1,
												secondDir == RectTransform.Edge.Bottom ? 0 : 1);
					rectT.anchorMin = rectT.anchorMax = rectT.pivot;
					rectT.SetInsetAndSizeFromParentEdge(firstDir == RectTransform.Edge.Right
															? 
															RectTransform.Edge.Left
															: 
															RectTransform.Edge.Right
														, 0, rectT.rect.width);
					rectT.SetInsetAndSizeFromParentEdge(secondDir == RectTransform.Edge.Bottom
															?
															RectTransform.Edge.Bottom
															:
															RectTransform.Edge.Top
														, 0, rectT.rect.height);
					break;
				case LayoutType.Vertical:
					rectT.pivot = new Vector2(secondDir == RectTransform.Edge.Right ? 1 : 0, 
												firstDir == RectTransform.Edge.Bottom ? 1 : 0);
					rectT.anchorMin = rectT.anchorMax = rectT.pivot;
					rectT.SetInsetAndSizeFromParentEdge(firstDir == RectTransform.Edge.Bottom
															?
															RectTransform.Edge.Top
															:
															RectTransform.Edge.Bottom
														, 0, rectT.rect.height);
					rectT.SetInsetAndSizeFromParentEdge(secondDir == RectTransform.Edge.Left
															?
															RectTransform.Edge.Left
															:
															RectTransform.Edge.Right
														, 0, rectT.rect.width);
					break;
				case LayoutType.Grid:
					var isLeft = firstDir == RectTransform.Edge.Right || secondDir == RectTransform.Edge.Right;
					var isTop = firstDir == RectTransform.Edge.Bottom || secondDir == RectTransform.Edge.Bottom;
					rectT.pivot = new Vector2(isLeft ? 0 : 1, isTop ? 1 : 0);
					rectT.anchorMin = rectT.anchorMax = rectT.pivot;
					rectT.SetInsetAndSizeFromParentEdge(isLeft ? RectTransform.Edge.Left: RectTransform.Edge.Right, 0, rectT.rect.width);
					rectT.SetInsetAndSizeFromParentEdge(isTop ? RectTransform.Edge.Top : RectTransform.Edge.Bottom, 0, rectT.rect.height);
					break;
			}
		}
		public static void GetRowAndCol(Int32 idx, Int32 rowCount, Int32 colCount, LayoutType layoutMode, RectTransform.Edge firstEdge, RectTransform.Edge secondEdge, out Int32 row, out Int32 col)
		{
			row = 0;
			col = 0;
			switch(layoutMode)
			{
				case LayoutType.Grid:
					{
						#region Gird下求行列
						switch (firstEdge)
						{
							case RectTransform.Edge.Left:
								if (secondEdge == RectTransform.Edge.Bottom)
								{
									row = rowCount - 1 - idx / colCount;
									col = colCount - 1 - idx % colCount;
								}
								else if (secondEdge == RectTransform.Edge.Top)
								{
									row = idx / colCount;
									col = colCount - 1 - idx % colCount;
								}
								break;
							case RectTransform.Edge.Right:
								if (secondEdge == RectTransform.Edge.Bottom)
								{
									row = rowCount - 1 - idx / colCount;
									col = idx % colCount;
								}
								else if (secondEdge == RectTransform.Edge.Top)
								{
									row = idx / colCount;
									col = idx % colCount;
								}
								break;
							case RectTransform.Edge.Top:
								if (secondEdge == RectTransform.Edge.Left)
								{
									col = colCount - 1 - idx / rowCount;
									row = idx % rowCount;
								}
								else if (secondEdge == RectTransform.Edge.Right)
								{
									col = idx / rowCount;
									row = idx % rowCount;
								}
								break;
							case RectTransform.Edge.Bottom:
								if (secondEdge == RectTransform.Edge.Left)
								{
									col = colCount - 1 - idx / rowCount;
									row = rowCount - 1 - idx % rowCount;
								}
								else if (secondEdge == RectTransform.Edge.Right)
								{
									col = idx / rowCount;
									row = rowCount - 1 - idx % rowCount;
								}
								break;
						}
						#endregion
					}
					break;
				case LayoutType.Horizontal:
					row = 0;
					if(firstEdge == RectTransform.Edge.Left)
					{
						col = colCount - 1 - idx;
					}
					else
					{
						col = idx;
					}
					break;
				case LayoutType.Vertical:
					col = 0;
					if (firstEdge == RectTransform.Edge.Top)
					{
						row = idx;
					}
					else
					{
						row = rowCount - 1 - idx;
					}
					break;
			}
		}
		private Rect GetViewportRect()
		{
			if (viewport == null)
			{
				GameLog.LogError("Error viewport is null,GameObject Name:" + gameObject.name);
				return Rect.zero;
			}
			var viewSize = viewport.rect.size;
			//这里我们要求content左下角相对view节点左上角的位移，现在默认view是content的父节点
			//1。anchoredPosition是pivot相对于&&&四个锚点的中心&&&的位移
			//我们要用三个向量加一起计算出偏移量
			var ctPivot2TopLeftOffset = new Vector2(-content.pivot.x, -content.pivot.y) * content.rect.size;
			//GameLog.LogError("ctPivot2TopLeftOffset:" + ctPivot2TopLeftOffset);
			var ctParentTopLeft2Anchored = new Vector2(content.anchorMin.x + content.anchorMax.x, content.anchorMin.y + content.anchorMax.y - 2) * viewSize * 0.5f;
			//GameLog.LogError("ctParentTopLeft2Anchored:" + ctParentTopLeft2Anchored);
			var ctAnchoredPos = ctParentTopLeft2Anchored + ctPivot2TopLeftOffset + content.anchoredPosition;
			//GameLog.LogError("ctAnchoredPos:" + ctAnchoredPos);

			//GameLog.LogError("PIVOT：" + (content.pivot * viewSize).ToString() + ",pos:" + content.anchoredPosition );
			Rect viewRect = new Rect(-ctAnchoredPos.x - ViewSizeMinExt.x,
										-viewSize.y - ctAnchoredPos.y - ViewSizeMinExt.y,
										viewSize.x + ViewSizeMinExt.x + ViewSizeMaxExt.x,
										viewSize.y + ViewSizeMinExt.y + ViewSizeMaxExt.y);
			return viewRect;
		}
		/// <summary>
		/// 判断所有数据，检查哪些item应该显示，哪些应该不显示
		/// </summary>
		private void CheckItemsPos()
		{
			//GameLog.Info("CheckItemsPos:");
			if (viewport == null)
			{
				GameLog.LogError("Error viewport is null,GameObject Name:" + gameObject.name);
				return;
			}
			GameObject tmp = null;
			Rect viewRect = GetViewportRect();

			//GameLog.LogError("viewRect:" + viewRect);
			//GameLog.LogError(viewport.rect);
			var newInviewDPs = ListPool<DataPos>.Get();
			var itemHStandardEdge = RectTransform.Edge.Left;
			var itemVStandardEdge = RectTransform.Edge.Bottom;
			GetHVStandardEdge(out itemHStandardEdge, out itemVStandardEdge);
			foreach (var dp in DataAndPosProviders)
			{
				if (dp.Overlaps(viewRect))
				{
					if (dp.VisableGO == null)
					{
						newInviewDPs.Add(dp);
					}
					else
					{
						//暂时这么写，目前有个insert功能，可能导致已显示的GO位置不太正确，靠这个无脑刷新一下
						dp.SetGO(dp.VisableGO, itemHStandardEdge, itemVStandardEdge);
					}
				}
				else
				{
					if (dp.VisableGO != null)
					{
						tmp = dp.VisableGO;
						dp.VisableGO = null;
						RecycleChildItem(tmp, dp.Data);
						//GameLog.LogError(dp.Index + " Out");
					}
				}
			}
			var count = newInviewDPs.Count;
			DataPos tmpDP = null;
			for (var i = 0; i < count; i++)
			{
				tmpDP = newInviewDPs[i];
				tmp = GetEmptyChildItem(tmpDP.Data);
				tmp.transform.SetParent(content);
				tmpDP.SetGO(tmp, itemHStandardEdge, itemVStandardEdge);
				//						if (SetDataAction != null)
				{
					SetDataAction.Invoke(tmp, tmpDP.Data);
					//#if UNITY_EDITOR
					tmp.name = "EditorRuntime_" + content.name + "_" + tmpDP.Index.ToString();
					//#endif
				}
				// 						else
				// 						{
				// #if UNITY_EDITOR
				// 							tmp.name = "NoSetDataAction_" + dp.Index.ToString();
				// #endif
				// 						}
				//GameLog.LogError(dp.Index+" In");

			}
			ListPool<DataPos>.Release(newInviewDPs);
		}
		private void GetHVStandardEdge(out RectTransform.Edge h, out RectTransform.Edge v)
		{
			h = RectTransform.Edge.Left;
			v = RectTransform.Edge.Bottom;
			switch (LayoutMode)
			{
				case LayoutType.Grid:
					if (FirstEdge == RectTransform.Edge.Right || SecondEdge == RectTransform.Edge.Right)
					{
						h = RectTransform.Edge.Left;
					}
					if (FirstEdge == RectTransform.Edge.Bottom || SecondEdge == RectTransform.Edge.Bottom)
					{
						v = RectTransform.Edge.Top;
					}
					break;
				case LayoutType.Horizontal:
					if (FirstEdge == RectTransform.Edge.Right)
					{
						h = RectTransform.Edge.Left;
					}
					v = SecondEdge;
					break;
				case LayoutType.Vertical:
					if (FirstEdge == RectTransform.Edge.Top)
					{
						v = RectTransform.Edge.Bottom;
					}
					h = SecondEdge;
					break;
			}
		}
		public OverlapType GetOverlapStatus(GameObject obj)
		{
			foreach (var dp in DataAndPosProviders)
			{
				if (dp.VisableGO == obj)
				{
					RefreshContentSize();
					return GetOverlapStatus(dp.Index);
				}
			}
			return OverlapType.None;
		}
		public OverlapType GetOverlapStatus(Int32 idx)
		{
			RefreshContentSize();
			if (idx < 0 || idx >= DataAndPosProviders.Count)
			{
				return OverlapType.None;
			}
			var tarDP = DataAndPosProviders[idx];
			Rect viewRect = GetViewportRect();
			if (!tarDP.Overlaps(viewRect))
			{
				return OverlapType.Outside;
			}
			var dpRect = tarDP.Rect;
			var dpLB = dpRect.min;
			var dpRT = dpRect.max;
			var viLB = viewRect.min;
			var viRT = viewRect.max;
			if (dpLB.x >= viLB.x && dpLB.y >= viLB.y &&
				dpRT.x <= viRT.x && dpRT.y <= viRT.y)
			{
				return OverlapType.Inside;
			}
			return OverlapType.Overlap;
		}

		private Vector2 CalcDPPos(DataPos tarDP, HorizontalAlignType hAlignment = HorizontalAlignType.Left, VerticalAlignType vAlignment = VerticalAlignType.Upper, Vector2 offset = default(Vector2))
		{
			var ct = content;
			var vt = viewport;
			//有负号
			Vector2 tarPos = ct.anchoredPosition;
			Vector2 alignOffset = Vector2.zero;
			Vector2 pivot = ct.pivot;
			if (vertical)
			{
				tarPos.y = (pivot.y) * ct.rect.size.y - tarDP.Rect.position.y - (pivot.y) * tarDP.Rect.height;
				switch (vAlignment)
				{
					case VerticalAlignType.None:
					case VerticalAlignType.Upper:
                        break;
					case VerticalAlignType.Lower:
						alignOffset.y = (pivot.y) * (tarDP.Rect.size.y - vt.rect.size.y);
						break;
					case VerticalAlignType.Middle:
						alignOffset.y = (tarDP.Rect.size.y - vt.rect.size.y) * 0.5f;
						break;
					default:
						throw new NotImplementedException("VerticalAlignType:" + vAlignment + " not Implemented");
				}
			}
			if (horizontal)
			{
				tarPos.x = -tarDP.Rect.position.x;
				switch (hAlignment)
				{
					case HorizontalAlignType.None:
					case HorizontalAlignType.Left:
						break;
					case HorizontalAlignType.Right:
						alignOffset.x = (vt.rect.size.x - tarDP.Rect.size.x);
						break;
					case HorizontalAlignType.Center:
						alignOffset.x = (vt.rect.size.x - tarDP.Rect.size.x) * 0.5f;
						break;
					default:
						throw new NotImplementedException("HorizontalAlignType:" + hAlignment + " not Implemented");
				}
			}
			tarPos += alignOffset + offset;
			//三种模式下设置的目标掉不太一样
			switch (movementType)
			{
				case MovementType.Unrestricted://无限制模式目标点不做修改
					break;
				case MovementType.Clamped://这个需要把目标点限制在范围内
				case MovementType.Elastic://惯性模式虽然可以先弹出viewport范围，但是没什么用，修改成与Clamped模式相同
					if (vertical)
					{
						if(FirstEdge == RectTransform.Edge.Bottom || SecondEdge == RectTransform.Edge.Bottom)
						{
							tarPos.y = Mathf.Min(Mathf.Max(0, tarPos.y), Mathf.Max(ct.rect.height - vt.rect.height, 0));
						}
						else
						{
							tarPos.y = Mathf.Max(Mathf.Min(0, tarPos.y), Mathf.Min(vt.rect.height - ct.rect.height, 0));
						}
					}
					if (horizontal)
					{
						tarPos.x = Mathf.Max(Mathf.Min(0, tarPos.x), Mathf.Min(vt.rect.width - ct.rect.width, 0));//TODO现在都是左上开始排列的玩法，才能用这个0做处理
					}
					break;
				default:
					GameLog.LogError("new movementType found:" + movementType);
					break;
			}
			return tarPos;
		}
		/// <summary>
		/// 移动列表使之能定位到给定数据的位置上
		/// 线性插值的移动，带结束回调
		/// </summary>
		/// <param name="obj">目标的GO</param>
		/// <param name="flyTime">飞行时间，负数就是直接设置过去</param>
		/// <param name="endCallback">结束时的回调</param>
		public void LocateAtTarget(GameObject obj, Single flyTime, HorizontalAlignType hAlignment = HorizontalAlignType.Left, VerticalAlignType vAlignment = VerticalAlignType.Upper, Action endCallback = null)
		{
			RefreshContentSize();
			foreach (var dp in DataAndPosProviders)
			{
				if (dp.VisableGO == obj)
				{
					LocateAtTarget(dp.Index, flyTime, hAlignment, vAlignment, Vector2.zero, endCallback);
					break;
				}
			}
		}

		/// <summary>
		/// 移动列表使之能定位到给定数据的位置上
		/// 线性插值的移动，带结束回调
		/// </summary>
		/// <param name="idx">目标index</param>
		/// <param name="flyTime">飞行时间，负数就是直接设置过去</param>
		/// <param name="endCallback">结束时的回调</param>
		public void LocateAtTarget(Int32 idx, Single flyTime, HorizontalAlignType hAlignment = HorizontalAlignType.Left, VerticalAlignType vAlignment = VerticalAlignType.Upper, Vector2 offset = default(Vector2),Action endCallback = null)
		{
			if (idx < 0 || idx >= DataAndPosProviders.Count)
			{
				return;
			}
			StopMovement();
			RefreshContentSize();
			var ct = content;
			var tarDP = DataAndPosProviders[idx];
			//有负号
			Vector2 tarPos = CalcDPPos(tarDP, hAlignment, vAlignment, offset);

			if (flyTime > 0)
			{
				SelfTweenMove = true;
				SelfTweenSrcPos = ct.anchoredPosition;
				SelfTweenTarPos = tarPos;
				SelfTweenEndCallback = endCallback;
				SelfTweenDefaultFlyTime = flyTime;
			}
			else
			{
				ct.anchoredPosition = tarPos;
				if (endCallback != null)
				{
					endCallback.Invoke();
				}
			}
		}

		[NonSerialized]
		private Boolean SelfTweenMove = false;
		[NonSerialized]
		private Vector2 SelfTweenSrcPos = Vector2.zero;
		[NonSerialized]
		private Vector2 SelfTweenTarPos = Vector2.zero;
		[NonSerialized]
		private Action SelfTweenEndCallback = null;
		[NonSerialized]
		private Single SelfTweenDefaultFlyTime = 0.2f;
		[NonSerialized]
		private Single SelfTweenPassTime = 0f;

		private void TweenMoveToPos()
		{
			if (SelfTweenDefaultFlyTime == 0)
			{
				SelfTweenDefaultFlyTime = 1;
			}
			//SelfTweenMoveTime = Time.time + flyTime;
			{
				SelfTweenPassTime += Time.deltaTime;
				Vector2 vCur;
				//if ((SelfTweenTarPos - content.anchoredPosition).sqrMagnitude <= 0.001f)
				if ((SelfTweenTarPos - content.anchoredPosition).sqrMagnitude <= 1f)
				{
					vCur = SelfTweenTarPos;
					//SelfTweenMoveTime = 0;
					velocity = Vector2.zero;
					if (SelfTweenEndCallback != null)
					{
						SelfTweenEndCallback.Invoke();
						SelfTweenEndCallback = null;
					}
					StopMovement();
				}
				else
				{
					vCur = SimulateScrollRectLateUpdate(Time.deltaTime, SelfTweenPassTime, SelfTweenDefaultFlyTime, SelfTweenSrcPos, SelfTweenTarPos, content.anchoredPosition);
				}
				SetContentAnchoredPosition(vCur);
			}
		}
		/// <summary>
		/// UGUI.ScrollRect.LateUpdate中的一部分代码演变而来
		/// </summary>
		private Vector2 SimulateScrollRectLateUpdate(Single deltaTime, Single passedTime, Single flyTime, Vector2 src, Vector2 tar, Vector2 position)
		{
			Vector2 offset = tar - position;
			if ((offset != Vector2.zero || velocity != Vector2.zero))
			{
				var velocity = this.velocity;
				var IsPosChanged = false;
				for (int axis = 0; axis < 2; axis++)
				{
					if (movementType == MovementType.Elastic && offset[axis] != 0)
					{
						float speed = velocity[axis];
						position[axis] = Mathf.SmoothDamp(position[axis], position[axis] + offset[axis], ref speed, elasticity, Mathf.Infinity, deltaTime);
						if (Mathf.Abs(speed) < 1)
							speed = 0;
						velocity[axis] = speed;
						IsPosChanged = true;
					}
					else if (inertia)
					{
						velocity[axis] *= Mathf.Pow(decelerationRate, deltaTime);
						if (Mathf.Abs(velocity[axis]) < 1)
							velocity[axis] = 0;
						position[axis] += velocity[axis] * deltaTime;
						IsPosChanged = true;
					}
					else
					{
						velocity[axis] = 0;
					}
				}
				this.velocity = velocity;
				if(IsPosChanged)
				{
					position = Vector2.Lerp(src, tar, passedTime / flyTime);
				}
			}
			return position;
		}
		public override void StopMovement()
		{
			base.StopMovement();
			SelfTweenMove = false;
			SelfTweenEndCallback = null;
			SelfTweenPassTime = 0f;
		}
	}
}
