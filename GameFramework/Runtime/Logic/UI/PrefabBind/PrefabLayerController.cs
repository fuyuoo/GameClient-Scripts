using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameFramework.Logic
{

	public class PrefabLayerController : MonoBehaviour
	{
		[FormerlySerializedAs("canvasList")][SerializeField]
		private Canvas[] m_canvasList = new Canvas[0];

		public void SetLayer(int orderSorting)
		{
			for (int i = 0; i < m_canvasList.Length; i++)
			{
				if (null == m_canvasList[i])
				{
					GameLog.LogError(gameObject.name + " is null");
					continue;
				}

				m_canvasList[i].sortingOrder = orderSorting + 2 * i + 1;
				m_canvasList[i].overrideSorting = true;
			}
		}

		public void AddClipMask2D(Vector2 sizeDelta)
		{
			for (int i = 0; i < m_canvasList.Length; i++)
			{
				if (null == m_canvasList[i])
				{
					GameLog.LogError(gameObject.name + " is null");
					continue;
				}

				RectTransform rectTransform = m_canvasList[i].GetComponent<RectTransform>();
				rectTransform.sizeDelta = sizeDelta;
				rectTransform.localPosition -= Vector3.up * ScreenFitUtil.Inst.OffsetBgHeight;
				UnityEngine.UI.RectMask2D rectMask2D =
						m_canvasList[i].gameObject.GetComponent<UnityEngine.UI.RectMask2D>();
				if (null == rectMask2D)
				{
					m_canvasList[i].gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
				}
			}
		}
	}
}