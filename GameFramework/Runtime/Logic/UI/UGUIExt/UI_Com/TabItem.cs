using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameFramework.Core;
using System;
using GameFramework.Logic;

namespace GameFramework.Logic
{

    [Obsolete("Usage GameFramework.Core.GameTabItem")]
    public class TabItem : MonoBehaviour
    {
        public GameButton btn;
        public GameObject normal;

        public GameObject select;
        //public int index;
    }
}
