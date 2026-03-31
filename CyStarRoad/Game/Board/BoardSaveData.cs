// ========================================================================
// 描述：棋盘本地存档 DTO，由 PrefsManager 序列化持久化
// ========================================================================

using System;
using System.Collections.Generic;

namespace HotFix_Project
{
    [Serializable]
    public class SlotSaveEntry
    {
        public int X;
        public int Y;
        public int ItemId;
        public int Type;
        public int CurrentStack;
    }

    [Serializable]
    public class BoardSaveData
    {
        public List<SlotSaveEntry> Slots = new List<SlotSaveEntry>();
    }
}
