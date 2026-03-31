using System;
using GameFramework.Logic;
using UnityEngine;

namespace HotFix_Project
{
    public class AnnouncementToggle_Logic : GameFramework.Logic.BaseUILogic
    {
        public GameToggle AnnouncementToggle_0_tgl;
        public GameText GameText_0_txt;
        public Action<int> onClickCall;
        public int index;
        
        protected sealed override void InitUIComBind()
        {
            AnnouncementToggle_0_tgl = uiBinder.GameToggleList[0].toggle;
            GameText_0_txt = uiBinder.GameTextList[0].text;
        }
        
        protected sealed override void ClearComBind()
        {
            AnnouncementToggle_0_tgl.onValueChangedDiff -= OnToggleClick;
            AnnouncementToggle_0_tgl = null;
            GameText_0_txt = null;
        }

        public AnnouncementToggle_Logic(BaseUICom uiCom)
        {
            base.InitUILogic(uiCom);
            uiCom.PlayUIInAnim();
        }

        public void SetData(int announceIndex, string name, Action<int> call)
        {
            index = announceIndex;
            GameText_0_txt.text = name;
            onClickCall = call;
            AnnouncementToggle_0_tgl.onValueChangedDiff += OnToggleClick;
        }
        
        public void OnToggleClick(bool isOn)
        {
            if (isOn)
            {
                if (onClickCall != null)
                {
                    GameText_0_txt.color = Color.white;
                    onClickCall?.Invoke(index);
                }
            }
            else
            {
                Color newColor;
                if (ColorUtility.TryParseHtmlString("#8896B9", out newColor))
                {
                    GameText_0_txt.color = newColor;
                }
            }
        }
    }
}