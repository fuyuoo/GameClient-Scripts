// ========================================================================
// 描述：棋盘数据管理器，纯本地存档，无服务端交互
// ========================================================================

using Game.Core;
using GameFramework.Core;

namespace HotFix_Project
{
    /// <summary>
    /// 棋盘数据管理器
    /// </summary>
    public class BoardDataMgr : BaseContainer<BoardDataMgr>
    {
        #region Constants

        private const string SAVE_KEY = "board_save_data";

        #endregion

        #region Private Fields

        private Board _board;

        #endregion

        #region Public Methods

        /// <summary>
        /// 获取当前棋盘实例
        /// </summary>
        public Board GetBoard()
        {
            return _board;
        }

        /// <summary>
        /// 初始化：检查本地存档，决定从存档或配置表加载棋盘
        /// </summary>
        public override void Init()
        {
            _board = new Board();

            BoardSaveData saveData = GamePrefs.Global.GetObject<BoardSaveData>(SAVE_KEY, null);
            if (saveData != null)
            {
                GameLog.Info("[BoardDataMgr] 检测到本地存档，从存档恢复棋盘");
                _board.LoadFromSave(saveData);
            }
            else
            {
                GameLog.Info("[BoardDataMgr] 无本地存档，从配置表初始化棋盘");
                _board.InitFromTable(TableFirstBoard.GetAllData());
            }
        }

        /// <summary>
        /// 将当前棋盘状态序列化写入本地存档
        /// </summary>
        public void Save()
        {
            if (_board == null)
            {
                GameLog.LogWarning("[BoardDataMgr] Save 调用时 _board 为 null，跳过");
                return;
            }

            BoardSaveData saveData = _board.BuildSaveData();
            GamePrefs.Global.SetObject<BoardSaveData>(SAVE_KEY, saveData);
            GamePrefs.Global.Save();
            GameLog.Info("[BoardDataMgr] 棋盘存档已保存");
        }

        /// <summary>
        /// 清空业务数据（不影响监听注册）
        /// </summary>
        public override void Clear()
        {
            _board = null;
        }

        #endregion
    }
}
