
using System;

using UnityEngine;

namespace GameFramework.Logic
{
    public interface ITabItem
    {
        public void SelectedChange(bool isSelected);
        public void ItemInit(Action<ITabItem> onClickCall);
        public void ItemDestroy();
    }

    public class GameTabItem : BaseGameTabItem {}

    public abstract class BaseGameTabItem : MonoBehaviour, ITabItem
    {
        [SerializeField]
        protected GameButton Button;

        [SerializeField]
        protected GameObject NormalView;

        [SerializeField]
        protected GameObject SelectedView;

        protected Action<ITabItem> m_OnClickCall;
        public GameText NormalViewText;
        public GameText SelectedViewText;

        public void ItemInit(Action<ITabItem> onClickCall)
        {
            if (Button != null)
            {
                Button.onClick2 += OnClicked;
            }
            m_OnClickCall = onClickCall;
        }

        public void ItemDestroy()
        {
            if (Button != null)
            {
                Button.onClick2 -= OnClicked;
            }
            m_OnClickCall = null;
        }

        public void SelectedChange(bool isSelected)
        {
            SelectedView?.SetActive(isSelected);
            NormalView?.SetActive(!isSelected);
        }

        private void OnClicked(GameButton button)
        {
            m_OnClickCall?.Invoke(this);
        }
        public void SetText(int text)
        {
            NormalViewText = NormalView.GetComponentInChildren<GameText>();
            SelectedViewText = SelectedView.GetComponentInChildren<GameText>();
            NormalViewText.SetLanguageStr(text);
            SelectedViewText.SetLanguageStr(text);

        }
    }
}