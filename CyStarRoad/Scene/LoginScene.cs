using Game.Core;
using System;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

namespace HotFix_Project
{
	/// <summary>
	/// 登录场景逻辑类，用来控制登录场景的所有逻辑
	/// </summary>
	public class LoginScene : BaseScene
	{
		private readonly LoginSceneLogic m_LogicSceneInst;

		private long m_ListenerLoginRet = 0;
		private long m_ListenerPlayerDataComplete = 0;

		public LoginScene()
		{
			m_LogicSceneInst = new LoginSceneLogic();
		}

		protected sealed override void BeforEnterSceneLogic(Action onFinished)
		{
			m_ListenerLoginRet = GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_LOGIN_RET, On_LC_LOGIN_RET);
			m_ListenerPlayerDataComplete = GameNetWorkSystem.Inst.AddMessageListenerGlobal(MessageID.LC_PlayerData_Complate, On_LC_PlayerData_Complate);

			if (GlobalDataMgr.Inst.isReloadLoginScene)
			{
				//MSDKExtraJsonData.extraJsonData = null;// 切场景到登录界面时要清理掉,这里暂时不能清除掉，游戏内触发异账号序号返回登录界面重新登录，如果这里清除了则无法使用异账号的信息进行登录操作了。
				GameContainerManager.Clear();
				GameNetWorkSystem.Inst.DeConnectToGameServer();
				GameAudio.PauseGroup(SoundDefine.GROUP_MASTER);
				GameAudio.ClearSaveAudio();
				GameUISystem.Inst.ClearPushPopUI();
				//拍摄过程中掉线踢回到登录界面恢复加速
				Time.timeScale = 1.0f;

				System.GC.Collect();
			}

			onFinished.Invoke();
		}

		protected sealed override void OnEnterSceneLogic(Action onFinished)
		{
			m_LogicSceneInst.OnEnterLogic(this, onFinished);
		}

		void On_LC_LOGIN_RET(ProtoBuf.IExtensible message)
		{
			if (message == null)
			{
				GameLog.LogError("On_LC_LOGIN_RET message == null");
				return;
			}

			GlobalDataMgr.Inst.ShowLoading(UI_LoadingType.ToMainScene);
		}

		void On_LC_PlayerData_Complate(ProtoBuf.IExtensible message)
		{
			try
			{
				if (SceneController.Inst != null)
				{
					SceneController.Inst.ChangeSceneLogic<MainScene>();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to change scene: " + ex.Message);
			}
		}

		protected sealed override void BeforExitSceneLogic(Action onFinished)
		{
			GameUISystem.Inst.RemoveUIImmediate(UIID.UI_WaitNetWork);
			onFinished.Invoke();
		}

		protected sealed override void OnExitSceneLogic(Action onFinished)
		{
			GameNetWorkSystem.Inst.RemoveMessageListener(m_ListenerLoginRet);
			GameNetWorkSystem.Inst.RemoveMessageListener(m_ListenerPlayerDataComplete);

			m_LogicSceneInst.OnExitLogic(this, onFinished);
		}
	}
}