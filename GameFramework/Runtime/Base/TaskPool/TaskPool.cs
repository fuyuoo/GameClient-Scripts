// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    TaskPool.cs
// Time:        2021-07-04 03:56:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 通用的任务池对象。
// ========================================================================

using System.Collections.Generic;

namespace GameFramework.Base
{
    public class TaskPool<T> where T : TaskBase
    {
        private readonly Stack<ITaskAgent<T>> m_FreeAgents;
        private readonly LinkedList<ITaskAgent<T>> m_WorkingAgents;

        private readonly LinkedList<T> m_WaitingTasks;

        /// <summary>
        /// 是否暂停。
        /// </summary>
        public bool IsPaused
        {
            get;
            set;
        }

        public TaskPool()
        {
            m_FreeAgents = new Stack<ITaskAgent<T>>();
            m_WorkingAgents = new LinkedList<ITaskAgent<T>>();
            m_WaitingTasks = new LinkedList<T>();
            IsPaused = false;
        }

        /// <summary>
        /// 空闲任务代理数量。
        /// </summary>
        public int FreeAgentCount
        {
            get
            {
                return m_FreeAgents.Count;
            }
        }

        /// <summary>
        /// 工作的任务代理数量。
        /// </summary>
        public int WorkingAgentCount
        {
            get
            {
                return m_WorkingAgents.Count;
            }
        }

        /// <summary>
        /// 总任务代理数量。
        /// </summary>
        public int TotalAgentCount
        {
            get
            {
                return FreeAgentCount + WorkingAgentCount;
            }
        }

        /// <summary>
        /// 等待任务数量。
        /// </summary>
        public int WaitingTaskCount
        {
            get
            {
                return m_WaitingTasks.Count;
            }
        }

        /// <summary>
        /// 任务轮询。
        /// </summary>
        /// <param name="elapseSeconds"></param>
        /// <param name="realElapseSeconds"></param>
        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (IsPaused)
            {
                return;
            }

            ProcessWorkingTask(elapseSeconds, realElapseSeconds);
            ProcessWaitingTask(elapseSeconds, realElapseSeconds);
        }

        /// <summary>
        /// 处理工作中任务。
        /// </summary>
        /// <param name="elapseSeconds"></param>
        /// <param name="realElapseSeconds"></param>
        private void ProcessWorkingTask(float elapseSeconds, float realElapseSeconds)
        {
            LinkedListNode<ITaskAgent<T>> current = m_WorkingAgents.First;
            while (current != null)
            {
                TaskBase task = current.Value.Task;
                if (!task.IsDone)
                {
                    current.Value.Update(elapseSeconds, realElapseSeconds);
                    current = current.Next;

                    continue;
                }

                LinkedListNode<ITaskAgent<T>> next = current.Next;
                current.Value.Reset();
                m_FreeAgents.Push(current.Value);
                m_WorkingAgents.Remove(current);
                ReferencePool.Release(task);
                current = next;
            }
        }

        /// <summary>
        /// 处理等待任务。
        /// </summary>
        /// <param name="elapseSeconds"></param>
        /// <param name="realElapseSeconds"></param>
        private void ProcessWaitingTask(float elapseSeconds, float realElapseSeconds)
        {
            LinkedListNode<T> current = m_WaitingTasks.First;
            while (current != null && m_FreeAgents.Count > 0)
            {
                ITaskAgent<T> agent = m_FreeAgents.Pop();
                LinkedListNode<ITaskAgent<T>> agentNode = m_WorkingAgents.AddLast(agent);
                T task = current.Value;
                LinkedListNode<T> next = current.Next;
                TaskStatus status = agent.Start(task);
                if (status == TaskStatus.Done || status == TaskStatus.HasToWait || status == TaskStatus.UnknownError)
                {
                    agent.Reset();
                    m_FreeAgents.Push(agent);
                    m_WorkingAgents.Remove(agentNode);
                }

                if (status == TaskStatus.Done || status == TaskStatus.CanResume || status == TaskStatus.UnknownError)
                {
                    m_WaitingTasks.Remove(current);
                }

                if (status == TaskStatus.Done || status == TaskStatus.UnknownError)
                {
                    ReferencePool.Release(task);
                }

                current = next;
            }
        }

        /// <summary>
        /// 添加任务代理。
        /// </summary>
        /// <param name="agent"></param>
        public void AddAgent(ITaskAgent<T> agent)
        {
            if (agent == null)
            {
                return;
            }

            agent.Init();
            m_FreeAgents.Push(agent);
        }

        /// <summary>
        /// 添加任务。
        /// </summary>
        /// <param name="task">任务对象。</param>
        public void AddTask(T task)
        {
            LinkedListNode<T> current = m_WaitingTasks.First;
            while (current != null)
            {
                if (task.Priority <= current.Value.Priority)
                {
                    break;
                }

                current = current.Previous;
            }

            if (current != null)
            {
                m_WaitingTasks.AddAfter(current, task);
            }
            else
            {
                m_WaitingTasks.AddFirst(task);
            }
        }

        /// <summary>
        /// 移除任务。
        /// </summary>
        /// <param name="taskId">任务Id</param>
        /// <returns></returns>
        public bool RemoveTask(int taskId)
        {
            LinkedListNode<T> curWaitingTask = m_WaitingTasks.First;
            while (curWaitingTask != null)
            {
                LinkedListNode<T> next = curWaitingTask.Next;
                if (curWaitingTask.Value.SerialId == taskId)
                {
                    T task = curWaitingTask.Value;
                    m_WaitingTasks.Remove(curWaitingTask);
                    ReferencePool.Release(task);
                    return true;
                }
                curWaitingTask = next;
            }
            
            LinkedListNode<ITaskAgent<T>> curWorkingAgent = m_WorkingAgents.First;
            while (curWorkingAgent != null)
            {
                LinkedListNode<ITaskAgent<T>> next = curWorkingAgent.Next;
                ITaskAgent<T> workingAgent = curWorkingAgent.Value;
                T task = workingAgent.Task;
                if (task.SerialId == taskId)
                {
                    workingAgent.Reset();
                    m_FreeAgents.Push(workingAgent);
                    m_WorkingAgents.Remove(curWorkingAgent);
                    ReferencePool.Release(task);
                    return true;
                }

                curWorkingAgent = next;
            }

            return false;
        }

        /// <summary>
        /// 移除所有任务。
        /// </summary>
        public void RemoveAllTask()
        {
            foreach (T task in m_WaitingTasks)
            {
                ReferencePool.Release(task);
            }
            m_WaitingTasks.Clear();
            
            foreach (ITaskAgent<T> workingAgent in m_WorkingAgents)
            {
                T task = workingAgent.Task;
                workingAgent.Reset();
                m_FreeAgents.Push(workingAgent);
                ReferencePool.Release(task);
            }
            m_WorkingAgents.Clear();
        }

        /// <summary>
        /// 关闭任务池。
        /// </summary>
        public void Shutdown()
        {
            RemoveAllTask();
            while (FreeAgentCount > 0)
            {
                m_FreeAgents.Pop().Shutdown();
            }
        }
    }
}