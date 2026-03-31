// ========================================================================
// File: VoiceSDK.cs
// 说明：统一入口，基于编译宏选择第三方实现；默认使用空实现。
// 建议目录：Assets/Scripts/VoiceChat/
// 命名空间：VoiceChat
// ========================================================================
namespace VoiceChat
{
    /// <summary>
    /// VoiceSDK：统一入口，决定使用哪个实现。
    /// - 在 PlayerSettings 的 Scripting Define Symbols 中添加 CY_VOICE_GME 来启用 GME 实现。
    /// - 没有宏时将回退到默认空实现（不报错、仅打印日志）。
    /// </summary>
    public static class VoiceSDK
    {
        private static IVoiceService s_Voice;
        public static IVoiceService Voice()
        {
            if (s_Voice == null)
            {
#if CY_VOICE_GME && !UNITY_WEBGL // WebGL 不支持 GME 原生库
                s_Voice = new GMEVoiceService();
#else
                s_Voice = new DefaultVoiceService();
#endif
            }
            return s_Voice;
        }
    }
}