// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    TaskBase.cs
// Time:        2021-07-04 03:57:52
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 任务对象基类。
// ========================================================================

namespace GameFramework.Base
{
    public abstract class TaskBase : IReference
    {
        /// <summary>
        /// 任务优先级。
        /// </summary>
        private const int DEFAULT_PRIORITY = 0;

        /// <summary>
        /// 任务Id。
        /// </summary>
        public int SerialId
        {
            get;
            set;
        }

        /// <summary>
        /// 任务优先级。
        /// </summary>
        public int Priority
        {
            get;
            set;
        }

        /// <summary>
        /// 任务是否完成。
        /// </summary>
        public bool IsDone
        {
            get;
            set;
        }

        /// <summary>
        /// 构造函数。
        /// </summary>
        public TaskBase()
        {
            SerialId = 0;
            Priority = DEFAULT_PRIORITY;
            IsDone = false;
        }

        /// <summary>
        /// 初始化任务。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="priority"></param>
        public void Init(int id, int priority)
        {
            SerialId = id;
            Priority = priority;
            IsDone = false;
        }

        /// <summary>
        /// 清理任务对象。
        /// </summary>
        public virtual void Clear()
        {
            SerialId = 0;
            Priority = DEFAULT_PRIORITY;
            IsDone = false;
        }
    }
}