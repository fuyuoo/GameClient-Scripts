// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    TimerManager.cs
// Tag:		时间管理器实现
// Time:        2025-07-05 20:36:32
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: TimerManager
// ========================================================================

using System;
using GameFramework.Base;
using UnityEngine;

namespace GameFramework.Core
{
	public sealed class FrameCallbackEvent : BaseCallbackEvent
	{
		private Action<FrameCallbackEvent> m_Callback;
		private string m_CallbackTargetStr;

		/// <summary>
		/// 构造函数 .
		/// </summary>
		public FrameCallbackEvent()
		{
			Reset(0, 0, true, null, null, null);
		}

		/// <summary>
		/// 重置操作
		/// </summary>
		/// <param name="updateRate"></param>
		/// <param name="updateCount"></param>
		/// <param name="isGlobal"></param>
		/// <param name="lifeDepend"></param>
		/// <param name="framecallback"></param>
		/// <param name="userData"></param>
		/// <returns></returns>
		public FrameCallbackEvent Reset(int updateRate, int updateCount, bool isGlobal, GameObject lifeDepend,
				Action<FrameCallbackEvent> framecallback, object userData = null)
		{
			if (framecallback != null)
				m_GUID = GameTimer.GetGUID(); // 重置GUID
			else
				m_GUID = 0;
			m_UserData = userData;
			m_UpdateRate = updateRate;
			m_UpdateCount = (updateCount > -1) ? (updateCount * (int)m_UpdateRate) : -1; // frame计时器 需要转成int, Time计时器需要使用float
			m_Callback = framecallback;
			m_PassedTimeOrFrame = 0;
			m_IsGlobal = isGlobal;
			m_LifeDepend = lifeDepend;
			m_State = GameTimeEventState.empty;
			TimerType = GameTimerType.Frame;
			m_PassedUpdateCount = 0;
			if (framecallback != null)
			{
				m_CallbackTargetStr = framecallback.Target != null ? framecallback.Target.GetType().FullName : string.Empty;
				//callbackMethodStr = framecallback.Method != null ? framecallback.Method.ToString() : string.Empty;
			}
			else
			{
				m_CallbackTargetStr = "null";
				//callbackMethodStr = "null";
			}

			return this;
		}
		
		/// <summary>
		/// 更新操作实现。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		/// <returns></returns>
		public override GameTimeEventState OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			// lambda表达式的target的是null。只能使用具名函数，不能使用匿名函数
			bool isLoseDepend = false;
			if (!m_IsGlobal)
			{
				if (m_LifeDepend == null)
				{
					isLoseDepend = true;
				}
			}
			if (isLoseDepend || m_Callback.Equals(null) || (m_UpdateCount != -1 && m_PassedTimeOrFrame >= m_UpdateCount))
			{
				m_State = GameTimeEventState.stoped;
			}
			if (m_State == GameTimeEventState.stoped)
			{
				return m_State;
			}
			if (m_Callback != null)
			{
				m_PassedTimeOrFrame++;
				if (m_PassedTimeOrFrame % m_UpdateRate == 0 || (m_UpdateCount != -1 && m_PassedTimeOrFrame <= m_UpdateCount))
				{
					m_PassedUpdateCount++;
					m_Callback.Invoke(this);
				}
			}

			return m_State;
		}

		// 是否可以添加
		public bool IsCanAddFrameListener(FrameCallbackEvent timeCallbackEvent)
		{
			if (State == GameTimeEventState.stoped)
			{
				return true; // stoped 直接添加新的监听器。
			}
			if (!m_IsGlobal && m_LifeDepend == null) 
			{
				return true; // 生命依赖对象已经无效，重新添加监听器
			}
			if (m_IsGlobal != timeCallbackEvent.m_IsGlobal) 
			{
				return true; // 全局监听器和局部监听器区分开来
			}
			bool isNestedType = IsNestedType(timeCallbackEvent);
			// 不能直接使用callback进行==判断，因为每次都是new出来的对象，method和target也一样地址每次都不一样（只能判断字符串值是否相同）
			if (timeCallbackEvent.m_LifeDepend == m_LifeDepend
			    && timeCallbackEvent.m_CallbackTargetStr == m_CallbackTargetStr
			    && timeCallbackEvent.m_Callback.Method == m_Callback.Method //回调函数相同
			    && timeCallbackEvent.m_UpdateRate == m_UpdateRate
			    && timeCallbackEvent.m_UpdateCount == m_UpdateCount
			    && timeCallbackEvent.m_UserData == m_UserData)
			{
				if (isNestedType)
				{
					GameLog.LogError("重复添加Frame计时器：信息如下: this \n" + this + "\n========== Newer\n" + timeCallbackEvent);
					return false;
				}
				else
				{
					if (timeCallbackEvent.m_Callback.Target == m_Callback.Target)
					{
						GameLog.LogError("重复添加Frame计时器：信息如下: this \n" + this + "\n========== Newer\n" +
						                 timeCallbackEvent);
						return false;
					}
					else
						return true;
				}
			}

			return true;
		}


		public override string ToString()
		{
			StringBuilderEx strbuilder = StringBuilderEx.Inst;
			strbuilder.Append(" --- m_lifeDepend：").Append(m_LifeDepend == null ? "null" : m_LifeDepend.name)
					.Append(m_LifeDepend == null ? -1 : m_LifeDepend.GetHashCode()).Append("\n");
			strbuilder.Append(" --- m_callback：").Append(m_Callback).Append(m_Callback.GetHashCode()).Append("\n");
			strbuilder.Append(" --- m_OnFinishcallback.Method：").Append(m_Callback.Method)
					.Append(m_Callback.Method.GetHashCode()).Append("\n");
			strbuilder.Append(" --- m_OnFinishcallback.Target：")
					.Append(m_Callback.Target == null ? "null" : m_Callback.Target)
					.Append(m_Callback.Target == null ? -1 : m_Callback.Target.GetHashCode()).Append("\n");
			strbuilder.Append(" --- callbackTargetStr：").Append(m_CallbackTargetStr).Append("\n");
			strbuilder.Append(" --- m_timeType：").Append(m_UpdateRate).Append("\n");
			strbuilder.Append(" --- m_passedTimeOrFrame：").Append(m_PassedTimeOrFrame).Append("\n");
			strbuilder.Append(" --- m_updateCount：").Append(m_UpdateCount).Append("\n");
			strbuilder.Append(" --- m_state：").Append(m_State).Append("\n");
			strbuilder.Append(" --- TimerType：").Append(TimerType);
			strbuilder.Append(" --- userdata: ").Append(m_UserData == null ? "null" : m_UserData).Append(" hashCode = ")
					.Append(m_UserData == null ? "null" : m_UserData.GetHashCode().ToString());
			return strbuilder.ToString();
		}

		// 判断要添加的这个callbackEvent是否是lambda匿名函数。
		private bool IsNestedType(FrameCallbackEvent timeCallbackEvent)
		{
			var callback = timeCallbackEvent.m_Callback;
			var Target = callback.Target;
			if (Target != null)
			{
				var memberType = Target.GetType().MemberType;
				if (memberType == System.Reflection.MemberTypes.NestedType)
				{
					//GameLog.Info("::lambda匿名函数：" + callback.Method + "\n" + timeCallbackEvent);
					return true;
				}
				else if (memberType == System.Reflection.MemberTypes.TypeInfo)
				{
					//GameLog.LogWarning("::实名函数：" + callback.Method + "\n" + timeCallbackEvent);
				}
				else
				{
					GameLog.LogError("::发现其他类型：" + callback.Method + "\n" + timeCallbackEvent);
				}
			}
			else
			{
				GameLog.LogError(timeCallbackEvent + " 的 Target == null");
			}

			return false;
		}
	}
}