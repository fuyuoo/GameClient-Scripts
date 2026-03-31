// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EditorCoroutine.cs
// Time:        2022-05-07 15:36:51
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 编辑器下携程
// ========================================================================

using UnityEditor;
using System.Collections;
using System.Collections.Generic;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 编辑器下携程
    /// </summary>
    public static class EditorCoroutine
    {
        private static List<EditorCoroutineTask> s_EditorCoroutineList;
        private static List<IEnumerator> s_EnumeratorList;
        
        /// <summary>
        /// 编辑器携程任务对象。
        /// </summary>
        private class EditorCoroutineTask : IEnumerator
        {
            private Stack<IEnumerator> m_ExecutionStack;

            public EditorCoroutineTask(IEnumerator iterator)
            {
                this.m_ExecutionStack = new Stack<IEnumerator>();
                this.m_ExecutionStack.Push(iterator);
            }

            public bool MoveNext()
            {
                IEnumerator i = this.m_ExecutionStack.Peek();

                if (i.MoveNext())
                {
                    object result = i.Current;
                    if (result != null && result is IEnumerator)
                    {
                        this.m_ExecutionStack.Push((IEnumerator) result);
                    }

                    return true;
                }
                else
                {
                    if (this.m_ExecutionStack.Count > 1)
                    {
                        this.m_ExecutionStack.Pop();

                        return true;
                    }
                }

                return false;
            }

            public void Reset()
            {
                throw new System.NotSupportedException("This Operation Is Not Supported.");
            }

            public object Current
            {
                get
                {
                    return this.m_ExecutionStack.Peek().Current;
                }
            }

            public bool Find(IEnumerator iterator)
            {
                return this.m_ExecutionStack.Contains(iterator);
            }
        }

        /// <summary>
        /// 启动携程
        /// </summary>
        /// <param name="iterator"></param>
        /// <returns></returns>
        public static IEnumerator StartCoroutine(IEnumerator iterator)
        {
            if (s_EditorCoroutineList == null)
            {
                s_EditorCoroutineList = new List<EditorCoroutineTask>();
            }

            if (s_EnumeratorList == null)
            {
                s_EnumeratorList = new List<IEnumerator>();
            }

            if (s_EditorCoroutineList.Count == 0)
            {
                EditorApplication.update += Update;
            }

            s_EnumeratorList.Add(iterator);

            return iterator;
        }

        /// <summary>
        /// 查找协程。
        /// </summary>
        /// <param name="iterator"></param>
        /// <returns></returns>
        private static bool Find(IEnumerator iterator)
        {
            foreach (EditorCoroutineTask editorCoroutine in s_EditorCoroutineList)
            {
                if (editorCoroutine.Find(iterator))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 协程更新事件。
        /// </summary>
        private static void Update()
        {
            s_EditorCoroutineList.RemoveAll(coroutine =>
            {
                return coroutine.MoveNext() == false;
            });

            if (s_EnumeratorList.Count > 0)
            {
                foreach (IEnumerator iterator in s_EnumeratorList)
                {
                    if (!Find(iterator))
                    {
                        s_EditorCoroutineList.Add(new EditorCoroutineTask(iterator));
                    }
                }

                s_EnumeratorList.Clear();
            }

            if (s_EditorCoroutineList.Count == 0)
            {
                EditorApplication.update -= Update;
            }
        }
    }
}
