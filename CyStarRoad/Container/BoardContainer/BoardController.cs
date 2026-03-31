// ========================================================================
// 描述：棋盘控制器，负责查询、生命周期、业务操作
// ========================================================================

using System.Collections.Generic;
using com.cyou.edog;
using Game.Core;
using GameFramework.Core;

namespace HotFix_Project
{
    /// <summary>
    /// 棋盘控制器
    /// </summary>
    public class BoardController : Singleton<BoardController>
    {
        #region Constants

        private const string SAVE_KEY = "board_save_data";

        #endregion

        #region Lifecycle

        /// <summary>
        /// 初始化棋盘：检查本地存档，决定从存档或配置表加载
        /// </summary>
        public void Init()
        {
            BoardSaveData saveData = GamePrefs.Global.GetObject<BoardSaveData>(SAVE_KEY, null);
            if (saveData != null)
            {
                GameLog.Info("[BoardController] 检测到本地存档，从存档恢复棋盘");
                LoadFromSave(saveData);
            }
            else
            {
                GameLog.Info("[BoardController] 无本地存档，从配置表初始化棋盘");
                InitFromTable(TableFirstBoard.GetAllData());
            }
        }

        /// <summary>
        /// 保存棋盘到本地存档
        /// </summary>
        public void Save()
        {
            BoardSaveData saveData = BuildSaveData();
            GamePrefs.Global.SetObject<BoardSaveData>(SAVE_KEY, saveData);
            GamePrefs.Global.Save();
            GameLog.Info("[BoardController] 棋盘存档已保存");
        }

        #endregion

        #region Query

        /// <summary>
        /// 查询所有空闲格子（slot 为 null 的位置）
        /// </summary>
        public List<(int x, int y)> GetEmptySlots()
        {
            List<(int x, int y)> result = new List<(int x, int y)>();

            for (int x = 0; x < BoardDataMgr.ROWS; x++)
            {
                for (int y = 0; y < BoardDataMgr.COLS; y++)
                {
                    if (BoardDataMgr.Inst.GetSlot(x, y) == null)
                    {
                        result.Add((x, y));
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 查询指定位置附近空闲格子（曼哈顿距离范围内）
        /// </summary>
        /// <param name="centerX">中心X坐标</param>
        /// <param name="centerY">中心Y坐标</param>
        /// <param name="range">曼哈顿距离范围（默认1表示相邻）</param>
        public List<(int x, int y)> GetNearbyEmptySlots(int centerX, int centerY, int range = 1)
        {
            List<(int x, int y)> result = new List<(int x, int y)>();

            for (int x = centerX - range; x <= centerX + range; x++)
            {
                for (int y = centerY - range; y <= centerY + range; y++)
                {
                    // 跳过中心点
                    if (x == centerX && y == centerY)
                    {
                        continue;
                    }

                    // 曼哈顿距离判断
                    int distance = System.Math.Abs(x - centerX) + System.Math.Abs(y - centerY);
                    if (distance > range)
                    {
                        continue;
                    }

                    if (BoardDataMgr.Inst.IsValidPos(x, y) && BoardDataMgr.Inst.GetSlot(x, y) == null)
                    {
                        result.Add((x, y));
                    }
                }
            }

            return result;
        }

        #endregion

        #region Operations



        /// <summary>
        /// 尝试移除指定位置的道具
        /// </summary>
        /// <param name="x">目标X坐标</param>
        /// <param name="y">目标Y坐标</param>
        /// <returns>是否成功移除</returns>
        public bool TryRemoveItem(int x, int y)
        {
            if (!BoardDataMgr.Inst.IsValidPos(x, y))
            {
                GameLog.LogWarning($"[BoardController] 移除失败，坐标越界 ({x},{y})");
                return false;
            }

            if (BoardDataMgr.Inst.GetSlot(x, y) == null)
            {
                GameLog.LogWarning($"[BoardController] 移除失败，格子为空 ({x},{y})");
                return false;
            }

            BoardDataMgr.Inst.SetSlot(x, y, null);

            GameLog.Info($"[BoardController] 移除成功 ({x},{y})");
            // TODO: 派发事件通知 UI 刷新
            return true;
        }

        /// <summary>
        /// 尝试移动道具到目标位置
        /// </summary>
        /// <param name="fromX">源X坐标</param>
        /// <param name="fromY">源Y坐标</param>
        /// <param name="toX">目标X坐标</param>
        /// <param name="toY">目标Y坐标</param>
        /// <returns>是否成功移动</returns>
        public bool TryMoveItem(int fromX, int fromY, int toX, int toY)
        {
            if (!BoardDataMgr.Inst.IsValidPos(fromX, fromY) || !BoardDataMgr.Inst.IsValidPos(toX, toY))
            {
                GameLog.LogWarning($"[BoardController] 移动失败，坐标越界");
                return false;
            }

            ISlot sourceSlot = BoardDataMgr.Inst.GetSlot(fromX, fromY);
            if (sourceSlot == null)
            {
                GameLog.LogWarning($"[BoardController] 移动失败，源格子为空 ({fromX},{fromY})");
                return false;
            }

            if (BoardDataMgr.Inst.GetSlot(toX, toY) != null)
            {
                GameLog.LogWarning($"[BoardController] 移动失败，目标格子非空 ({toX},{toY})");
                return false;
            }

            BoardDataMgr.Inst.SetSlot(toX, toY, sourceSlot);
            BoardDataMgr.Inst.SetSlot(fromX, fromY, null);

            GameLog.Info($"[BoardController] 移动成功 ({fromX},{fromY}) -> ({toX},{toY})");
            // TODO: 派发事件通知 UI 刷新
            return true;
        }
        
        
        

        #endregion

        #region Private Methods

        /// <summary>
        /// 从 TableFirstBoard 配置表初始化（首次无存档时调用）
        /// </summary>
        private void InitFromTable(List<TableFirstBoard> tableData)
        {
            foreach (TableFirstBoard record in tableData)
            {
                if (record.Item_Id < 0 || record.PositionXY == null || record.PositionXY.Length < 2)
                {
                    GameLog.LogWarning($"[BoardController] TableFirstBoard ID={record.ID} PositionXY 数据不足，跳过");
                    continue;
                }

                int x = record.PositionXY[0];
                int y = record.PositionXY[1];

                if (!BoardDataMgr.Inst.IsValidPos(x, y))
                {
                    GameLog.LogWarning($"[BoardController] TableFirstBoard ID={record.ID} 坐标越界 ({x},{y})，跳过");
                    continue;
                }

                SlotInitData initData = new SlotInitData
                {
                    ItemId = record.Item_Id,
                    Type = record.Type,
                    CurrentStack = 0
                };
                // TODO: 待 Slot 具体类实现后替换 new Slot()
                ISlot slot = null;
                slot.Init(initData);
                BoardDataMgr.Inst.SetSlot(x, y, slot);
            }
        }

        /// <summary>
        /// 从本地存档恢复
        /// </summary>
        private void LoadFromSave(BoardSaveData saveData)
        {
            foreach (SlotSaveEntry entry in saveData.Slots)
            {
                if (!BoardDataMgr.Inst.IsValidPos(entry.X, entry.Y))
                {
                    GameLog.LogWarning($"[BoardController] 存档坐标越界 ({entry.X},{entry.Y})，跳过");
                    continue;
                }

                SlotInitData initData = new SlotInitData
                {
                    ItemId = entry.ItemId,
                    Type = entry.Type,
                    CurrentStack = entry.CurrentStack
                };
                // TODO: 待 Slot 具体类实现后替换 new Slot()
                ISlot slot = null;
                // slot.Init(initData);
                BoardDataMgr.Inst.SetSlot(entry.X, entry.Y, slot);
            }
        }

        /// <summary>
        /// 生成当前棋盘的存档数据
        /// </summary>
        private BoardSaveData BuildSaveData()
        {
            BoardSaveData saveData = new BoardSaveData();

            for (int x = 0; x < BoardDataMgr.ROWS; x++)
            {
                for (int y = 0; y < BoardDataMgr.COLS; y++)
                {
                    ISlot slot = BoardDataMgr.Inst.GetSlot(x, y);
                    if (slot != null)
                    {
                        saveData.Slots.Add(new SlotSaveEntry
                        {
                            X = x,
                            Y = y,
                            ItemId = slot.ItemId,
                            Type = slot.Type,
                            CurrentStack = slot.CurrentStack
                        });
                    }
                }
            }

            return saveData;
        }

        #endregion
    }
}
