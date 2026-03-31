// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ITaskAgent.cs
// Time:        2021-07-04 03:58:18
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 任务代理接口，主要负责执行和更新任务。
// ========================================================================

namespace GameFramework.Base
{
    public interface ITaskAgent<T> where T : TaskBase
    {
        /// <summary>
        /// 任务对象。
        /// </summary>
        T Task
        {
            get;
        }

        /// <summary>
        /// 初始化任务。
        /// </summary>
        void Init();

        /// <summary>
        /// 任务代理循环。
        /// </summary>
        /// <param name="elapseSeconds"></param>
        /// <param name="realElapseSeconds"></param>
        void Update(float elapseSeconds, float realElapseSeconds);

        /// <summary>
        /// 开始处理任务。
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        TaskStatus Start(T task);

        /// <summary>
        /// 停止正在处理任务并重置代理。
        /// </summary>
        void Reset();

        /// <summary>
        /// 关闭代理。
        /// </summary>
        void Shutdown();
    }
}