// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BaseScene.cs
// Time:        2025-05-19 17:01:04
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     V1.0.0
// Description: BaseScene 场景状态基类。
// ========================================================================

using System;
using GameFramework.Core;

namespace GameFramework.Logic
{
    /// <summary>
    /// 场景逻辑状态
    /// </summary>
    public enum SceneLogicState
    {
        Empty,
        BeforeEnterStart,
        BeforeEnterOver,
        OnEnterStart,
        OnEnterOver,
        AfterEnterStart,
        AfterEnterOver,
        BeforeExitStart,
        BeforeExitOver,
        OnExitStart,
        OnExitOver,
        AfterExitStart,
        AfterExitOver,
    }

    /// <summary>
    /// SceneLogic的基类，按照场景会扩展出 LoginSceneLogic , MainSceneLogic,等等。
    /// </summary>
    public abstract class BaseScene
    {
        public SceneLogicState SceneLogicState => m_SceneLogicState;

        private SceneLogicState m_SceneLogicState = SceneLogicState.Empty;
        private long enterFrameListenerGUID = 0;
        private long exitFrameListenerGUID = 0;

        public virtual void EnterSceneLogic()
        {
            GameTimer.RemoveUpdateListener(enterFrameListenerGUID);
            enterFrameListenerGUID = GameTimer.AddFrameUpdateListenerGlobal(1, -1, (e) =>
            {
                // 下面的这些对于sceneLogicState的if判断如果使用elseif则执行时间至少需要3帧，而直接使用if能够保证在1帧之内全部完成。
                // 如果后期发现单帧中Befor，on，After一起处理导致性能消耗过高或者出现性能峰值，则可以通过else if 把Befor，on，after的处理分摊到三帧中去处理
                if (m_SceneLogicState == SceneLogicState.Empty)
                {
                    if (m_SceneLogicState == SceneLogicState.BeforeEnterStart) return;
                    m_SceneLogicState = SceneLogicState.BeforeEnterStart;
                    BeforEnterSceneLogic(() => { m_SceneLogicState = SceneLogicState.BeforeEnterOver; });
                }

                if (m_SceneLogicState == SceneLogicState.BeforeEnterOver)
                {
                    if (m_SceneLogicState == SceneLogicState.OnEnterStart) return;
                    m_SceneLogicState = SceneLogicState.OnEnterStart;
                    OnEnterSceneLogic(() =>
                    {
                        m_SceneLogicState = SceneLogicState.OnEnterOver;
                        GameAudio.stopAllAudios(false);
                    });
                }

                if (m_SceneLogicState == SceneLogicState.OnEnterOver)
                {
                    if (m_SceneLogicState == SceneLogicState.AfterEnterStart) return;
                    m_SceneLogicState = SceneLogicState.AfterEnterStart;
                    AfterEnterSceneLogic(() =>
                    {
                        m_SceneLogicState = SceneLogicState.AfterEnterOver;
                        GameAudio.PlayBgmAudio(true);
                    });
                }

                if (m_SceneLogicState == SceneLogicState.AfterEnterOver)
                {
                    e.StopAndRemove();
                }
            });
        }

        public virtual void ExitSceneLogic()
        {
            GameTimer.RemoveUpdateListener(exitFrameListenerGUID);
            exitFrameListenerGUID = GameTimer.AddFrameUpdateListenerGlobal(1, -1, (e) =>
            {
                // 下面的这些对于sceneLogicState的if判断如果使用elseif则执行时间至少需要3帧，而直接使用if能够保证在1帧之内全部完成。
                // 如果后期发现单帧中Before，on，After一起处理导致性能消耗过高或者出现性能峰值，则可以通过else if 把Befor，on，after的处理分摊到三帧中去处理
                if (m_SceneLogicState == SceneLogicState.AfterEnterOver)
                {
                    if (m_SceneLogicState == SceneLogicState.BeforeExitStart) return;
                    m_SceneLogicState = SceneLogicState.BeforeExitStart;
                    BeforExitSceneLogic(() => { m_SceneLogicState = SceneLogicState.BeforeExitOver; });
                }

                if (m_SceneLogicState == SceneLogicState.BeforeExitOver)
                {
                    if (m_SceneLogicState == SceneLogicState.OnExitStart) return;
                    m_SceneLogicState = SceneLogicState.OnExitStart;
                    OnExitSceneLogic(() => { m_SceneLogicState = SceneLogicState.OnExitOver; });
                }

                if (m_SceneLogicState == SceneLogicState.OnExitOver)
                {
                    if (m_SceneLogicState == SceneLogicState.AfterExitStart) return;
                    m_SceneLogicState = SceneLogicState.AfterExitStart;
                    AfterExitSceneLogic(() => { m_SceneLogicState = SceneLogicState.AfterExitOver; });
                }

                if (m_SceneLogicState == SceneLogicState.AfterExitOver)
                {
                    e.StopAndRemove();
                }
            });
        }

        protected virtual void BeforExitSceneLogic(Action onFinished)
        {
            onFinished?.Invoke();
        }

        protected virtual void OnExitSceneLogic(Action onFinished)
        {
            onFinished?.Invoke();
        }

        protected virtual void AfterExitSceneLogic(Action onFinished)
        {
            onFinished?.Invoke();
        }

        protected virtual void BeforEnterSceneLogic(Action onFinished)
        {
            onFinished?.Invoke();
        }

        protected virtual void OnEnterSceneLogic(Action onFinished)
        {
            onFinished?.Invoke();
        }

        protected virtual void AfterEnterSceneLogic(Action onFinished)
        {
            onFinished?.Invoke();
        }
    }
}