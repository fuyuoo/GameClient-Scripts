using System.Collections.Generic;
using Game.Core;
using GameFramework.Core;

namespace HotFix_Project
{
	/// <summary>
	/// 游戏数据容器。暂时这么写吧。
	/// </summary>
    public static class GameContainerManager
    {
		private static readonly List<IBaseContainer> s_ContainerList = new List<IBaseContainer>(16);
		
		public static void Init()
		{
			// 全局数据消息
			GlobalDataMgr.Inst.Init();
			GlobalMsgMgr.Inst.Init();
			
			// 玩家数据消息
			PlayerDataMgr.Inst.Init();
			PlayerMsgMgr.Inst.Init();



			// 棋盘数据
			BoardDataMgr.Inst.Init();

			// 其他数据对象初始化
		}
		
		public static void Push(IBaseContainer container)
		{
			if (s_ContainerList.Contains(container))
			{
				GameLog.LogError(container.GetType() +" 类型为何会重复？");
				return;
			}
			s_ContainerList.Add(container);
		}
		
		public static void Clear()
        {
            foreach(var container in s_ContainerList)
			{
                container.Clear();
                GameLog.Info("当前玩家数据 " + container.GetType() + " 数据已清除");
            }
        }
	}
}
