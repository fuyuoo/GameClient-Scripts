using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Logic
{
    public class UIDelegateDefine
    {
        public static Action<string, Action> RemoveUIPlayOutAnimDelegate;
        public static Action<string> RemoveUIImmediateDelegate;

        public static void InitDelegateDefine(Action<string, Action> RemoveUIPlayOutAnimDelegate,
                Action<string> RemoveUIImmediateDelegate)
        {
            UIDelegateDefine.RemoveUIPlayOutAnimDelegate = RemoveUIPlayOutAnimDelegate;
            UIDelegateDefine.RemoveUIImmediateDelegate = RemoveUIImmediateDelegate;
        }
    }
}
