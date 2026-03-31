using GameFramework.Logic;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameFramework.Logic
{

    [RequireComponent(typeof(SpriteMask))]
    public class SpriteMaskOrderAdaptive : MonoBehaviour
    {
        [SerializeField] private SpriteMask spriteMask;

        [FormerlySerializedAs("offsetOrder")][Sirenix.OdinInspector.LabelText("SpriteMask相对于基础层的偏移量")][SerializeField]
        private int m_OffsetOrder = 0;

        [FormerlySerializedAs("offsetAddOrder")]
        [Sirenix.OdinInspector.InfoBox("SpriteMask的backOrder和frontOrder之间的间隔,这个值必须要大于等于2,然后特效的层级得位于它们之间")]
        [SerializeField]
        [Sirenix.OdinInspector.MinValue(2)]
        [Sirenix.OdinInspector.MaxValue(20)]
        private int m_OffsetAddOrder = 2;

        private BaseUI baseUI;

        void Start()
        {
            this.Init();
            GameEvent.AddEventListenerDepend(CE_UI_DEPTHCHANGED.ID, gameObject, SetSpriteMaskSortingOrde);
        }

        void Init()
        {
            if (null == baseUI)
            {
                var trans = transform;
                baseUI = trans.GetComponent<BaseUI>();
                while (trans != null && baseUI == null)
                {
                    trans = trans.parent;
                    if (trans != null)
                    {
                        baseUI = trans.GetComponent<BaseUI>();
                    }
                }
            }

            if (null == spriteMask)
                spriteMask = GetComponent<SpriteMask>();

            SetSpriteMaskSortingOrde();
        }

        void SetSpriteMaskSortingOrde(BaseGameEvent gameEvent = null)
        {
            if (null != spriteMask && null != baseUI)
            {
                spriteMask.isCustomRangeActive = true;
                var safeOffsetAddOrder = Mathf.Max(m_OffsetAddOrder, 2);
                spriteMask.frontSortingOrder = baseUI.UICanvas.sortingOrder + m_OffsetOrder + safeOffsetAddOrder;
                spriteMask.backSortingOrder = baseUI.UICanvas.sortingOrder + m_OffsetOrder;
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