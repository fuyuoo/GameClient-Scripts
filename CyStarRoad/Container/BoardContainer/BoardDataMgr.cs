// ========================================================================
// 描述：棋盘数据管理器，仅提供基础 CRUD 操作
// ========================================================================

using GameFramework.Core;

namespace HotFix_Project
{
    /// <summary>
    /// 棋盘数据管理器（纯数据层）
    /// </summary>
    public class BoardDataMgr : BaseContainer<BoardDataMgr>
    {
        #region Constants

        public const int ROWS = 7;
        public const int COLS = 9;

        #endregion

        #region Private Fields

        private ISlot[,] _slots;

        #endregion

        #region Public Properties

        /// <summary>
        /// 获取格子总数
        /// </summary>
        public int SlotCount => ROWS * COLS;

        #endregion

        #region Public Methods

        /// <summary>
        /// 初始化数据存储（仅分配内存，不加载数据）
        /// </summary>
        public override void Init()
        {
            _slots = new ISlot[ROWS, COLS];
        }

        /// <summary>
        /// 坐标合法性检查
        /// </summary>
        public bool IsValidPos(int x, int y)
        {
            return x >= 0 && x < ROWS && y >= 0 && y < COLS;
        }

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
        /// 清空数据存储
        /// </summary>
        public override void Clear()
        {
            _slots = null;
        }

        #endregion
    }
}
