// ========================================================================
// 描述：棋盘模型类，持有 ISlot 二维数组，封装格子访问与初始化路径
// ========================================================================

using System.Collections.Generic;
using Game.Core;
using GameFramework.Core;

namespace HotFix_Project
{
    /// <summary>
    /// 棋盘模型类
    /// </summary>
    public class Board
    {
        #region Constants

        public const int ROWS = 7;
        public const int COLS = 9;

        #endregion

        #region Private Fields

        private ISlot[,] _slots;

        #endregion

        #region Public Methods

        /// <summary>
        /// 安全读取格子，越界返回 null
        /// </summary>
        public ISlot GetSlot(int x, int y)
        {
            if (!IsValidPos(x, y))
            {
                return null;
            }
            return _slots[x, y];
        }

        /// <summary>
        /// 安全写入格子，越界忽略
        /// </summary>
        public void SetSlot(int x, int y, ISlot slot)
        {
            if (!IsValidPos(x, y))
            {
                return;
            }
            _slots[x, y] = slot;
        }

        /// <summary>
        /// 坐标合法性检查
        /// </summary>
        public bool IsValidPos(int x, int y)
        {
            return x >= 0 && x < ROWS && y >= 0 && y < COLS;
        }

        /// <summary>
        /// 从 TableFirstBoard 配置表初始化（首次无存档时调用）
        /// </summary>
        public void InitFromTable(List<TableFirstBoard> tableData)
        {
            _slots = new ISlot[ROWS, COLS];

            foreach (TableFirstBoard record in tableData)
            {
                if (record.PositionXY == null || record.PositionXY.Length < 2)
                {
                    GameLog.LogWarning($"[Board] TableFirstBoard ID={record.ID} PositionXY 数据不足，跳过");
                    continue;
                }

                int x = record.PositionXY[0];
                int y = record.PositionXY[1];

                if (!IsValidPos(x, y))
                {
                    GameLog.LogWarning($"[Board] TableFirstBoard ID={record.ID} 坐标越界 ({x},{y})，跳过");
                    continue;
                }

                // 当前 Slot 未实现，留 null 占位；待 Slot 开发后在此创建实例
                _slots[x, y] = null;
            }
        }

        /// <summary>
        /// 从本地存档恢复（有存档时调用）
        /// </summary>
        public void LoadFromSave(BoardSaveData saveData)
        {
            _slots = new ISlot[ROWS, COLS];

            foreach (SlotSaveEntry entry in saveData.Slots)
            {
                if (!IsValidPos(entry.X, entry.Y))
                {
                    GameLog.LogWarning($"[Board] 存档坐标越界 ({entry.X},{entry.Y})，跳过");
                    continue;
                }

                // 当前 Slot 未实现，留 null 占位；待 Slot 开发后在此恢复实例
                _slots[entry.X, entry.Y] = null;
            }
        }

        /// <summary>
        /// 生成当前棋盘的存档数据
        /// </summary>
        public BoardSaveData BuildSaveData()
        {
            BoardSaveData saveData = new BoardSaveData();

            if (_slots == null)
            {
                return saveData;
            }

            for (int x = 0; x < ROWS; x++)
            {
                for (int y = 0; y < COLS; y++)
                {
                    if (_slots[x, y] != null)
                    {
                        saveData.Slots.Add(new SlotSaveEntry { X = x, Y = y });
                    }
                }
            }

            return saveData;
        }

        #endregion
    }
}
