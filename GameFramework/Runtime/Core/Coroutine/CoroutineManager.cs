// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    CoroutineManager.cs
// Tag:		携程的管理器接口
// Time:        2025-07-05 20:36:32
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: CoroutineManager
// ========================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
	public class CoroutineManager : FrameworkManagerBase<CoroutineManager>, ICoroutineManager
	{
		private readonly List<GameCoroutineData> m_CoroutineList = new List<GameCoroutineData>(8);
		public long m_TickTime;

		/// <summary>
		/// 1: 执行一个协程 依赖于传入gameObject的声明周期
		/// </summary>
		/// <param name="_enumerator">协程</param>
		/// <param name="lifeDepend">依赖的gameObject，当gameObject销毁协同停止</param>
		/// <param name="repeat">是否允许同一个logic的同一个协同执行多次</param>
		/// <returns></returns>
		public Coroutine StartCoroutine(IEnumerator _enumerator, GameObject lifeDepend, bool repeat = false)
		{
			if (lifeDepend == null)
			{
				throw new NullReferenceException("依赖的GameObject不能为空。");
			}
			string tempEnumeratorStr = _enumerator.ToString();
			Coroutine coroutine = null;
			GameCoroutineData gameCoroutineData = m_CoroutineList.Find(a => a.go == lifeDepend && a.enumeratorStr.Equals(tempEnumeratorStr));
			if (null != gameCoroutineData && !repeat)
			{
				StopCoroutine(gameCoroutineData.coroutine);
				coroutine = CoroutineComponent.Inst.StartCoroutine(_enumerator);
				gameCoroutineData.enumeratorStr = tempEnumeratorStr;
				gameCoroutineData.coroutine = coroutine;
				gameCoroutineData.go = lifeDepend;
			}
			else
			{
				coroutine = CoroutineComponent.Inst.StartCoroutine(_enumerator);
				m_CoroutineList.Add(new GameCoroutineData() { go = lifeDepend, coroutine = coroutine, enumeratorStr = tempEnumeratorStr });
			}
			return coroutine;
		}

		/// <summary>
		/// 1: 单纯的使用MainGameController的gameObject执行一个协程
		/// </summary>
		/// <param name="enumerator">协程</param>
		/// <returns></returns>
		public Coroutine StartCoroutineOnly(IEnumerator enumerator)
		{
			return CoroutineComponent.Inst.StartCoroutine(enumerator);
		}
		
		/// <summary>
		/// 停止一个协程。
		/// </summary>
		/// <param name="coroutine"></param>
		public void StopCoroutine(Coroutine coroutine)
		{
			if (coroutine == null) return;
			int len = m_CoroutineList.Count - 1;
			for (int i = len; i >= 0; --i)
			{
				var item = m_CoroutineList[i];
				if (item.coroutine == coroutine)
				{
					m_CoroutineList.RemoveAt(i);
					break;
				}
			}
			RealStopCoroutine(coroutine);
		}

		/// <summary>
		/// 停止一个协程。
		/// </summary>
		/// <param name="gameObjTmp"></param>
		public void StopCoroutine(GameObject gameObjTmp)
		{
			if (gameObjTmp == null) 
				return;
			int len = m_CoroutineList.Count - 1;
			for (int i = len; i >= 0; --i)
			{
				var item = m_CoroutineList[i];
				if (item.go == gameObjTmp)
				{
					RealStopCoroutine(item.coroutine);
					m_CoroutineList.RemoveAt(i);
				}
			}
		}

		private void RealStopCoroutine(Coroutine coroutine)
		{
			if (coroutine == null)
				return;
			CoroutineComponent.Inst.StopCoroutine(coroutine);
		}

		public void ClearCoroutine()
		{
			if (m_CoroutineList.Count <= 0) 
				return;
			// 1: 判断lifeDependObj是否已经失效,如果失效停止协程，并删除。
			int len = m_CoroutineList.Count - 1;
			for (int i = len; i >= 0; --i)
			{
				var item = m_CoroutineList[i];
				if (item.go == null)
				{
					RealStopCoroutine(item.coroutine);
					m_CoroutineList.RemoveAt(i);
				}
				else if (item.coroutine == null)
				{
					m_CoroutineList.RemoveAt(i);
				}
			}
		}

		/// <summary>
		/// 模块心跳。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			ClearCoroutine();
		}

		protected override void OnInit()
		{
		}

		protected override void OnClear()
		{
		}
	}

	class GameCoroutineData
	{
		public GameObject go;
		public Coroutine coroutine;
		public string enumeratorStr;
	}
}
