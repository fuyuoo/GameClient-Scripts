using System;
using GameFramework.Core;
using Game.Core;
using System.Collections.Generic;
using GameFramework.SDK;

namespace HotFix_Project
{
	public class MainSceneLogic
	{
		public readonly List<string> IgnorUIIDList = new List<string>(2)
		{
				UIID.UI_Test,
				UIID.UI_NoticeTipsUP,
				UIID.UI_Loading
		};

		//进入当前场景
		public void OnEnterLogic(MainScene scene, Action onFinished)
		{
			GameUISystem.Inst.CreateUIAsync(UIID.UI_Main);

			//背景音乐
			int audioId = 10001;
			// 分帧加载
			GameTimer.AddFrameUpdateListenerGlobal(1, -1, (e) =>
			{
				if (e.PassedTimeOrFrame == 1)
				{
					GameAudio.InitSettingData(true);
					//播放背景音乐
					//GameAudio.playAudio(audioId);
					//加载场景界面
					//GameUISystem.Inst.CreateUIAsycn(UIID.UI_MainBG, UICanvasFlag.Canvas0);
				}
				else if (e.PassedTimeOrFrame == 2)
				{
					SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.EnterGameOK);
					if (GlobalDataMgr.Inst.playerBaseInfo != null)
					{
						string nickName = GlobalDataMgr.Inst.playerBaseInfo.NickName;
						if (string.IsNullOrEmpty(nickName))
						{
							nickName = "Dragon";
						}
					}
					else
					{
						GameLog.LogError("GlobalDataSystem.Inst.playerBaseInfo is null!!!!!!!!!!!!!!!!");
					}
				}
				else if (e.PassedTimeOrFrame == 3)
				{
					// 当前场景事件监听
					Event_Register();
				}
				else if (e.PassedTimeOrFrame == 4)
				{
					GlobalDataMgr.Inst.RemoveLoading();
					SDKManager.Inst.printGameEvent(SDKPlatformHelper.EEventID.EnterGameOK);

					//加载完成
					//GlobalDataSystem.Inst.isReloadLoginScene = false;
					e.StopAndRemove();

					// 注意：这个回调很重要，一定要最后调用，不要注释掉。
					onFinished.Invoke(); // 注意：这个回调很重要，一定要最后调用，不要注释掉。
				}
			});
		}

		//注册场景监听事件
		public void Event_Register()
		{
			//进去主场景后请求数据
		}

		//移除监听事件
		public void Event_UnRegister()
		{
		}

		//退出当前场景              
		public void OnExitLogic(MainScene scene, Action onFinished)
		{
			Event_UnRegister();
			// GameUISystem.Inst.UIScreenShot(false);
			GameUISystem.Inst.RemoveAllUIWithIgnoreList(IgnorUIIDList);
			GameUISystem.Inst.ClearRecycleUIAll();
			// 注意：这个回调很重要，一定要最后调用，不要注释掉。
			onFinished.Invoke(); // 注意：这个回调很重要，一定要最后调用，不要注释掉。
		}
	}
}