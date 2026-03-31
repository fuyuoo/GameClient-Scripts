using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameFramework.Logic
{

    [RequireComponent(typeof(SpriteMask))]
    public class SpriteMaskOrderAdaptiveCanvas : MonoBehaviour
    {
        [SerializeField] private SpriteMask spriteMask;

        [Sirenix.OdinInspector.LabelText("SpriteMask相对于基础层的偏移量")][SerializeField]
        private int offsetOrder = 0;

        [FormerlySerializedAs("offsetAddOrder")]
        [Sirenix.OdinInspector.InfoBox("SpriteMask的backOrder和frontOrder之间的间隔,这个值必须要大于等于2,然后特效的层级得位于它们之间")]
        [SerializeField]
        [Sirenix.OdinInspector.MinValue(2)]
        [Sirenix.OdinInspector.MaxValue(20)]
        private int m_OffsetAddOrder = 2;

        private Canvas m_Canvas = null;

        void Start()
        {
            this.Init();
            GameEvent.AddEventListenerDepend(CE_UI_DEPTHCHANGED.ID, gameObject, SetSpriteMaskSortingOrder);
        }

        void Init()
        {
            if (null == m_Canvas)
            {
                var trans = transform;
                m_Canvas = trans.GetComponent<Canvas>();
                while (trans != null && m_Canvas == null)
                {
                    trans = trans.parent;
                    if (trans != null)
                    {
                        m_Canvas = trans.GetComponent<Canvas>();
                    }
                }
            }

            if (null == spriteMask)
            {
                spriteMask = GetComponent<SpriteMask>();
            }

            SetSpriteMaskSortingOrder();
        }

        private void SetSpriteMaskSortingOrder(BaseGameEvent gameEvent = null)
        {
            if (null != spriteMask && null != m_Canvas)
            {
                spriteMask.isCustomRangeActive = true;
                var safeOffsetAddOrder = Mathf.Max(m_OffsetAddOrder, 2);
                spriteMask.frontSortingOrder = m_Canvas.sortingOrder + offsetOrder + safeOffsetAddOrder;
                spriteMask.backSortingOrder = m_Canvas.sortingOrder + offsetOrder;
            }
        }
#if UNITY_EDITOR
        void Reset()
        {
            Init();
        }
#endif
    }
}