// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ICoroutineManager.cs
// Tag:		携程的管理器接口
// Time:        2025-07-05 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ICoroutineManager
// ========================================================================

using System.Collections;
using UnityEngine;

namespace GameFramework.Core
{
	public interface ICoroutineManager
	{
        /// <summary>
        /// 1: 执行一个协程 依赖于传入gameobject的声明周期
        /// </summary>
        /// <param name="enumerator">协程</param>
        /// <param name="lifeDepend">依赖的gameobject，当gameobject销毁协同停止</param>
        /// <param name="repeat">是否允许同一个logic的同一个协同执行多次</param>
        /// <returns></returns>
        Coroutine StartCoroutine(IEnumerator enumerator, GameObject lifeDepend, bool repeat = false);

        /// <summary>
		/// 1: 单纯的使用MainGameControler的gameobject执行一个协程
		/// </summary>
		/// <param name="enumerator">协程</param>
		/// <returns></returns>
		Coroutine StartCoroutineOnly(IEnumerator enumerator);

        /// <summary>
        /// 2: 停止一个协程 参数协程实例
        /// </summary>
        /// <param name="coroutine"></param>
		void StopCoroutine(Coroutine coroutine);

        /// <summary>
        /// 2: 停止一个协程 参数依赖的GameObject
        /// </summary>
        /// <param name="gameObjTmp"></param>
		void StopCoroutine(GameObject gameObjTmp);

        /// <summary>
        /// 清空所有协程
        /// </summary>
		void ClearCoroutine();
	}
}