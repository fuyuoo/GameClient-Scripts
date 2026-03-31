using System.Collections.Generic;
using GameFramework.Base;

namespace Game.Core
{
    /// <summary>
    /// SOCKET 连接成功事件
    /// </summary>
    public class CE_SOCKETCONNECTED : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 客户端断线消息
    /// </summary>
    public class CE_CLIENT_DISCONNECTED : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();

        public int args = 0;
    }

    /// <summary>
    /// 客户端重连成功，各个界面可以监听并刷新数据
    /// </summary>
    public class CE_CLIENT_RECONNECTED : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();

        public int args = 0;
    }

    /// <summary>
    /// 主界面的动画播放事件
    /// </summary>
    public class CE_UIMAINANIMAION_EVENT : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    ///<summary>
    ///loading界面移除
    /// </summary>
    public class CE_RemoveLoadingEvent : BaseGameEvent
    {
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 金币刷新
    /// </summary>
    public class CE_RESOURCE_COIN_FRESH : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 钻石刷新
    /// </summary>
    public class CE_RESOURCE_DIAMON_FRESH : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 体力刷新
    /// </summary>
    public class CE_RESOURCE_POWER_FRESH : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 洗练石刷新
    /// </summary>
    public class CE_RESOURCE_REFINED_FRESH : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 圣物币刷新
    /// </summary>
    public class CE_RESOURCE_HALLOWS_FRESH : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 公会币刷新
    /// </summary>
    public class CE_RESOURCE_GUILD_FRESH : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 断开连接时关闭省电模式界面
    /// </summary>
    public class CE_StandbyModePanelClose : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    public class CE_ChangeHalfScreen : BaseGameEvent
    {
        /// <summary>
        /// 事件ID,具体数值由GetEventID函数自动生成，如果需要手动指定某个ID请获取BaseGameEvent.MaxEventID，并在此基础上进行向后的计数操作;
        /// <para>例如：public static readonly int ID = BaseGameEvent.MaxEventID + 1;</para>
        /// </summary>
        public static readonly int ID = GetEventID();
    }

    #region 棋盘

    /// <summary>
    /// 棋盘数据更新事件
    /// </summary>
    public class CE_Board_DataUpdate : BaseGameEvent
    {
        public static readonly int ID = GetEventID();
    }

    /// <summary>
    /// 单个格子变化事件
    /// </summary>
    public class CE_Board_CellChange : BaseGameEvent
    {
        public static readonly int ID = GetEventID();
        public UnityEngine.Vector2Int Position;
    }

    #endregion
}
