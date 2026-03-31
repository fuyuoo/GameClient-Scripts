// ========================================================================
// File: GMEDriver.cs
// 说明：在场景里创建一个隐藏物体，自动在 Update() 调用 Poll()。
// 生效条件：CY_VOICE_GME && !UNITY_WEBGL
// 建议目录：Assets/Scripts/VoiceChat/GME/
// 命名空间：VoiceChat
// ========================================================================
#if CY_VOICE_GME && !UNITY_WEBGL
using UnityEngine;

namespace VoiceChat
{
    internal sealed class GMEDriver : MonoBehaviour
    {
        private static GMEDriver _inst;
        public static GMEDriver GetOrCreate()
        {
            if (_inst != null) return _inst;
            var go = new GameObject("__GME_VoiceDriver__");
            go.hideFlags = HideFlags.HideAndDontSave;
            Object.DontDestroyOnLoad(go);
            _inst = go.AddComponent<GMEDriver>();
            return _inst;
        }

        private void Update()
        {
            // 每帧驱动一次
            VoiceSDK.Voice().Poll();
        }
    }
}
#endif