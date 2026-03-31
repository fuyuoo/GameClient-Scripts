using System;
using Game.Core;
using GameFramework.Base;
using ProtoBuf;
using UnityEngine;

namespace Game.Core
{
    class Listener
    {
        public GameObject lifeDependTarget;
        //public string callbackTargetStr;
        public Action<IExtensible> callback;
        public long guid;
        public string ErrorLog;

		public void Init(GameObject lifeDependTarget, Action<IExtensible> callback, long guid)
		{
			this.lifeDependTarget = lifeDependTarget;
			this.callback = callback;
			//listener.callbackTargetStr = callback.Target != null ? callback.Target.ToString() : string.Empty;
			this.guid = guid;
			this.ErrorLog = string.Empty;
		}

        public override string ToString()
        {
            StringBuilderEx strbuilder = StringBuilderEx.Inst;
            strbuilder.Clear();
            strbuilder.Append(" --- lifeDependTarget = ").Append(lifeDependTarget?.name ?? "无效");
            strbuilder.Append(" --- callback = ").Append(callback);
            strbuilder.Append(" --- callBack.Target = ").Append(callback?.Target);
            strbuilder.Append(" --- guid = ").Append(guid);
            return strbuilder.ToString();
        }
    }
}