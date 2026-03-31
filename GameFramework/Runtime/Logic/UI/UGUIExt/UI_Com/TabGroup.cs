using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GameFramework.Core;
using System;
using GameFramework.Logic;

namespace GameFramework.Logic
{

    [Obsolete("Usage GameFramework.Core.GameTabGroup")]
    public class TabGroup : MonoBehaviour
    {
        public List<TabItem> btns = new List<TabItem>();

        //private Dictionary<GameButton,TabItem> dic=new Dictionary<GameButton, TabItem> ();
        private TabItem selectItem = null;
        public Action<int> onValueChange;
        public int selectIndex = -1;

        // todo: 其实内部也不应该缓存，应该修改onValueChang接口
        /// <summary>
        /// 记录上一次点击的index，方便外层使用，不要总缓存点击
        /// </summary>
        public int lastSelectedIndex { get; private set; }

        private void Start()
        {
            for (int i = 0; i < btns.Count; i++)
            {
                btns[i].btn.onClick2 = Click;
                //btns[i].index = i;
                //dic.Add(btns[i].btn, btns[i]);
            }
        }

        private void Click(GameButton btn)
        {
            //GameLog.LogError("btn:" + btn.name);

            //TabItem item = dic[btn];
            if (selectItem != null && selectItem.btn == btn)
            {
                return;
            }


            for (var i = 0; i < btns.Count; i++)
            {
                if (null == btns[i])
                {
                    continue;
                }

                if (btns[i].btn == btn)
                {
                    btns[i].normal?.SetActive(false);
                    btns[i].select?.SetActive(true);

                    selectItem = btns[i];
                    lastSelectedIndex = selectIndex;
                    selectIndex = i;

                    onValueChange?.Invoke(selectIndex);
                }
                else
                {
                    btns[i].normal?.SetActive(true);
                    btns[i].select?.SetActive(false);
                }
            }
        }

        public void SelectByIndex(int index)
        {
            if (index >= 0 && index < btns.Count)
            {
                selectItem = btns[index];
                selectIndex = index;

                for (int i = 0; i < btns.Count; i++)
                {
                    if (btns[i] == selectItem)
                    {
                        btns[i].normal.SetActive(false);
                        btns[i].select.SetActive(true);
                    }
                    else
                    {
                        btns[i].normal.SetActive(true);
                        btns[i].select.SetActive(false);
                    }
                }
            }
        }

        // BOSS副本
        public void CloseNormalByIndex(int index)
        {
            if (index >= 0 && index < btns.Count)
            {
                btns[index].normal.SetActive(false);
                btns[index].select.SetActive(false);
            }
        }
    }
}