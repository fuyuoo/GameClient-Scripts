using System;
using GameFramework.Core;
using Game.Core;
using UnityEngine;
using System.Collections.Generic;
using GameFramework.Logic;

namespace HotFix_Project
{
    public class LoginSceneLogic
    {

        #region ============ 属性定义 ================
        public List<string> ignorUIIDList = new List<string>() { UIID.UI_Test, UIID.UI_NoticeTipsUP, UIID.UI_LoginGame, UIID.UI_Disconnect, UIID.UI_Loading };
        #endregion

        public void OnEnterLogic(LoginScene scene, Action onFinished)
        {
            //不在检测弱网
            ClientNetworkManager.Inst.EndNetworkSmoothCheck();

            //背景音乐
            int audioId = 10001;
            //如果是重载场景 不再播放动画
            if (GlobalDataMgr.Inst.isReloadLoginScene)
            {   // 分帧加载
                GameTimer.AddFrameUpdateListenerGlobal(1, -1, (Action<FrameCallbackEvent>)((e) =>
                {
                    if (e.PassedTimeOrFrame == 1)
                    {
                        GameAudio.InitSettingData(true);
                        
						//GameAudio.playAudio(audioId);
                    }
                    else if (e.PassedTimeOrFrame == 2)
                    {
                        GameLog.LogError("OnEnterLogicOnEnterLogicOnEnterLogic");
                        GameUISystem.Inst.CreateUIAsync(UIID.UI_LoginGame);
                    }
                    else if (e.PassedTimeOrFrame == 3)
                    {
                        e.StopAndRemove();
                        // 注意：这个回调很重要，一定要最后调用，不要注释掉。
                        onFinished.Invoke();// 注意：这个回调很重要，一定要最后调用，不要注释掉。

                    }
                }));
            }
            else
            {
                EnterMainGame(audioId, onFinished);
            }
            
#if CY_HW_SDK
		//Init场景加载结束
		// SDKPlatformHelper.PostStepEvent("Login", (int)SDKPlatformHelper.APM_LOGIN_STEP.EnterLoginComplete, 0, 0, "EnterLoginStart Success", SDKPlatformHelper.APM_LOGIN_STEP.EnterLoginComplete.ToString(), false, true);
		//SDKPlatformHelper.LoadlevelCompleted();
#endif
        }

        void EnterMainGame(int audioId, Action onFinished)
        {
            // 分帧加载
            GameTimer.AddFrameUpdateListenerGlobal(1, -1, (Action<FrameCallbackEvent>)((e) =>
            {
                if (e.PassedTimeOrFrame == 1)
                {
                    GameAudio.InitSettingData(true);
					//播放背景音乐
					//GameAudio.playAudio(audioId);
                }
                else if (e.PassedTimeOrFrame == 2)
                {
                    GameLog.LogWarning("EnterMainGameEnterMainGameEnterMainGameEnterMainGame");
                    //加载登录界面
                    GameUISystem.Inst.CreateUIAsync(UIID.UI_LoginGame, (Action<BaseUILogic>)((ui) =>
                    {
                        UnityEngine.Object.Destroy(ResUpdateController.Inst.gameObject);
                    }));
                }
                else if (e.PassedTimeOrFrame == 3)
                {
                    //加载结束
                    e.StopAndRemove();
                    // 注意：这个回调很重要，一定要最后调用，不要注释掉。
                    onFinished.Invoke();// 注意：这个回调很重要，一定要最后调用，不要注释掉。

                }
            }));
        }

        public void OnExitLogic(LoginScene scene, Action onFinished)
        {
            GlobalDataMgr.Inst.ShowLoading(UI_LoadingType.ToMainScene);
            GameUISystem.Inst.RemoveUIImmediate(UIID.UI_LoginGame);
            // 注意：这个回调很重要，一定要最后调用，不要注释掉。
            onFinished.Invoke();// 注意：这个回调很重要，一定要最后调用，不要注释掉。
        }

    }
}
