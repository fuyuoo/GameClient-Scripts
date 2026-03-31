
using GameFramework.Base;

namespace Game.Core
{
    /// <summary>
    /// 游戏内各个系统模块执行流程的通用接口 
    /// </summary>
    public class BaseSystem
    {
        public SystemState systemState { get; protected set; }
        public virtual void InitSystem(object data = null)
        {
            if (systemState != SystemState.Null)
                return;
            systemState = SystemState.InitOver;
        }

        public virtual void InitSystem()
        {
            if (systemState != SystemState.Null)
                return;
            systemState = SystemState.InitOver;
        }

        public virtual void RestSystem() { }

        public virtual void ClearSystem()
        {
            if (systemState == SystemState.Null)
                return;
            systemState = SystemState.Null;
        }

        public bool isInitOver { get { return systemState == SystemState.InitOver; } }
    }
    
}
