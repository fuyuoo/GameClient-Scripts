using GameFramework.Core;

namespace HotFix_Project
{
	public class GuideManager : GameManagerBase<GuideManager>, IGuideManager
	{
		protected override void OnInit()
		{
			GameLog.Info("引导管理器 管理器初始化");
		}

		protected override void OnClear()
		{
			GameLog.Info("引导管理器 管理器清理");
		}
	}
}