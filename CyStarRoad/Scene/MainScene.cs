using System;
using GameFramework.Logic;

namespace HotFix_Project
{
    /// <summary>
    /// 主场景逻辑类，用来控制主场景的所有逻辑
    /// </summary>
    public class MainScene : BaseScene
    {
        private readonly MainSceneLogic m_LogicInst;
        
        public MainScene()
        {
            m_LogicInst = new MainSceneLogic();
        }

        protected sealed override void OnEnterSceneLogic(Action onFinished)
        {
            m_LogicInst.OnEnterLogic(this, onFinished);
        }

        protected sealed override void OnExitSceneLogic(Action onFinished)
        {
            m_LogicInst.OnExitLogic(this, onFinished);
        }

    }
}
