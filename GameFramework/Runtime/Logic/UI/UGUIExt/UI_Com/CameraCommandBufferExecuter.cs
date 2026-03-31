using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Sirenix.OdinInspector;

namespace GameFramework.Logic
{
    /// <summary>
    /// 这个文件是整体控制和执行CommandBuffer的地方
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public partial class CameraCommandBufferExecuter : MonoBehaviour
    {
        public enum CBType
        {
            Error,
            Once,
        }

        public class CommandBufferData
        {
            public Int32 CBId;
            public CameraEvent Event;
            public GameObject DependedGO;
            public CommandBuffer CB;
            public Func<CommandBuffer, CameraEvent> CBPopulateFunc;

            public void Clear()
            {
                CBId = 0;
                DependedGO = null;
                CB = null;
                CBPopulateFunc = null;
                Event = CameraEvent.AfterEverything;
            }
        }

        private CommandBuffer m_OnceCB;
        private List<Func<CommandBuffer, CameraEvent>> AllOnceFuncs = new List<Func<CommandBuffer, CameraEvent>>();

        private Camera SelfCamera;
        private List<CommandBuffer> EmptyCommandBuffers = new List<CommandBuffer>();

        #region MonoBehaviour Methods

        private void Awake()
        {
            m_OnceCB = new CommandBuffer();
            m_OnceCB.Clear();
        }

        private void Start()
        {
            SelfCamera = GetComponent<Camera>();
        }

        private void OnEnable()
        {
            if (SelfCamera == null)
            {
                SelfCamera = GetComponent<Camera>();
            }

            OnEnable_Bloom();
        }

        private void OnDisable()
        {
            OnDisable_Bloom();
        }

        private void OnDestroy()
        {
            m_OnceCB.Release();
            m_OnceCB = null;
            foreach (var cb in EmptyCommandBuffers)
            {
                cb.Release();
            }

            EmptyCommandBuffers.Clear();
        }

        private void OnPostRender()
        {
            foreach (var act in AllOnceFuncs)
            {
                if (act != null)
                {
                    m_OnceCB.Clear();
                    act.Invoke(m_OnceCB);
                    Graphics.ExecuteCommandBuffer(m_OnceCB);
                }
            }

            AllOnceFuncs.Clear();
        }

        #endregion

        private CommandBuffer GetEmptyCommandBuffer()
        {
            if (EmptyCommandBuffers.Count > 0)
            {
                var ret = EmptyCommandBuffers[0];
                EmptyCommandBuffers.RemoveAt(0);
                ret.Clear();
                return ret;
            }

            return new CommandBuffer();
        }

        private void RecycleCommandBuffer(CommandBuffer cb)
        {
            EmptyCommandBuffers.Add(cb);
            cb.Clear();
        }

        /// <summary>
        /// push一个commandbuffer进来
        /// </summary>
        /// <param name="t"></param>
        /// <param name="cbFunc"></param>
        /// <param name="dependedGO">依赖的GO，如果GO被删除，下次操作时会被删除</param>
        /// <returns>这个返回值在remove的时候使用</returns>
        public void PushCBFunc(CBType t, Func<CommandBuffer, CameraEvent> cbFunc)
        {
            switch (t)
            {
                case CBType.Once:
                {
                    AllOnceFuncs.Add(cbFunc);
                }
                    break;
            }
        }

        public void PushPostRenderAction(Action action)
        {
            this.StartCoroutine(WaitFrameEndCallback(action));
        }

        private System.Collections.IEnumerator WaitFrameEndCallback(Action action)
        {
            yield return GlobalFieldDefine.GlobalWaitForEndOfFrame;
            if (action != null)
            {
                action.Invoke();
            }
        }
    }
}