using GameFramework.Base;
using GameFramework.Core;

namespace GameFramework.Logic
{
	/// <summary>
	/// 游戏逻辑控制模块，用来负责游戏的逻辑状态切换，开始，暂停，结束，跳转，等等！
	/// </summary>
	public sealed class SceneController : TSingleton<SceneController>
	{
		// 当前的Scene逻辑对象
		public BaseScene SceneLogic
		{
			get; private set;
		}
		private long eventListenerGUID = 0;

		/// <summary>
		/// 立即切换游戏状态，不用去等待当前状态的完毕操作（进入操作/退出操作）。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		public void ChangeSceneLogic<T>() where T : BaseScene, new()
		{
			if (SceneLogic != null && SceneLogic.GetType() == typeof(T))
			{
				return;
			}
			GameLog.Info("ChangeSceneLogic -->> " + typeof(T).ToString());

			// 清理上一个状态
			if (SceneLogic != null)
			{
				SceneLogic.ExitSceneLogic();
			}
			GameTimer.RemoveUpdateListener(eventListenerGUID);
			eventListenerGUID = GameTimer.AddFrameUpdateListenerGlobal(1, -1, (e) =>
			{
				if (SceneLogic == null || SceneLogic.SceneLogicState == SceneLogicState.AfterExitOver)
				{
					// 创建新状态
					SceneLogic = null;
					SceneLogic = new T();
					// 进入新状态
					SceneLogic.EnterSceneLogic();
					// 停掉计时器
					e.StopAndRemove();
				}
			});
		}
	}
}