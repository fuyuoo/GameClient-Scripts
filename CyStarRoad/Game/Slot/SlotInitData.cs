// ========================================================================
// 描述：Slot 初始化数据 DTO，Table 和存档两条路径共用
// ========================================================================

namespace HotFix_Project
{
    /// <summary>
    /// Slot 初始化数据，Table 和存档两条路径共用
    /// </summary>
    public class SlotInitData
    {
        /// <summary>道具ID</summary>
        public int ItemId;
        /// <summary>格子状态</summary>
        public int Type;
        /// <summary>当前叠加数量，Table 初始化时为 0</summary>
        public int CurrentStack;
    }
}
