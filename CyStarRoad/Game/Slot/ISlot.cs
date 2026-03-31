// ========================================================================
// 描述：棋盘格子接口，Slot 开发阶段补充具体成员
// ========================================================================

namespace HotFix_Project
{
    /// <summary>
    /// 棋盘格子接口，Slot 开发阶段补充具体成员
    /// </summary>
    public interface ISlot
    {
        // 只读属性（供 BuildSaveData 序列化）
        int ItemId { get; }
        int Type { get; }
        int CurrentStack { get; }

        // 统一初始化入口
        void Init(SlotInitData data);
    }
}
