
namespace GameFramework.Base
{
    /// <summary>
    /// 应用后台唤醒
    /// </summary>
    public class CE_OnPause : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();

        public bool isPause = true;
    }

    /// <summary>
    /// 当UI的Depth发生变化的事件
    /// </summary>
    public class CE_UI_DEPTHCHANGED : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 通用提示事件
    /// </summary>
    public class CE_PUSH_NOTICE_EVENT : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();

        //提示信息字典号
        public int contentID;
    }


    /// <summary>
    /// 游戏关闭事件
    /// </summary>
    public class CE_GameClientQuit : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 切换语言环境
    /// </summary>
    public class CE_LanguageChange : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 切换语言环境
    /// </summary>

    public class CE_ChangeScreen : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }
}


