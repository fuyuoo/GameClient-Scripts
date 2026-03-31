using System;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameFramework.Logic
{
    public interface ITabGroup
    {
        public event Action<TabEventData> OnValueChanged;
        public event Action<TabEventData> OnTabSelected;

        public int SelectedIndex { get; }

        public void ChangeSelectIndex(int index);
    }

    public struct TabEventData
    {
        public int SelectedIndex;
        public ITabItem SelectedItem;

        public int LastIndex;

        public readonly bool IsChanged => LastIndex != SelectedIndex;
    }

    /// <summary>
    /// 用于做分组Tab
    /// 目前只支持多选1
    /// </summary>
    public class GameTabGroup : UIBehaviour, ITabGroup
    {
        /// <summary>
        /// 接口不能是Object对象，未来希望只引用接口类型
        /// 内部不要使用此字段，只作为序列化使用
        /// </summary>
        [SerializeField]
        public List<BaseGameTabItem> GameTabItems = new();

        private List<ITabItem> m_TabItemList;
        protected List<ITabItem> TabItemList
        {
            get
            {
                if (m_TabItemList == null)
                {
                    m_TabItemList = new List<ITabItem>(GameTabItems);
                }
                return m_TabItemList;
            }
        }

        private TabEventData m_SelectedData = new()
        {
            SelectedIndex = -1, 
            LastIndex = -1,
            SelectedItem = null,
        };
        public int SelectedIndex => m_SelectedData.SelectedIndex;

        public event Action<TabEventData> OnValueChanged;
        public event Action<TabEventData> OnTabSelected;

        protected override void Start()
        {
            base.Start();
            foreach (var item in TabItemList)
            {
                item.ItemInit(OnClickedItem);
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            foreach (var item in TabItemList)
            {
                item.ItemDestroy();
            }
            OnValueChanged = null;
            OnTabSelected = null;
        }

        private void OnClickedItem(ITabItem selectedTabItem)
        {
            m_SelectedData = new TabEventData()
            {
                SelectedIndex = TabItemList.IndexOf(selectedTabItem),
                LastIndex = m_SelectedData.SelectedIndex,
                SelectedItem = selectedTabItem
            };
            OnTabSelected?.Invoke(m_SelectedData);

            if (!m_SelectedData.IsChanged)
            {
                //同一个被点击
                return;
            }
            for (int i = 0; i < TabItemList.Count; i++)
            {
                var item = TabItemList[i];
                item.SelectedChange(item == selectedTabItem);
            }

            OnValueChanged?.Invoke(m_SelectedData);
        }

        public void ChangeSelectIndex(int index)
        {
            if (TabItemList.Count > index)
            {
                OnClickedItem(TabItemList[index]);
            }
            else
            {
                GameLog.LogError("Param error, index is large: {0}", index);
            }
        }
        
        public void SetSelectIndexView(int index)
        {
            for (int i = 0; i < TabItemList.Count; i++)
            {
                var item = TabItemList[i];
                item.SelectedChange(i == index);
            }
        }
    }
}