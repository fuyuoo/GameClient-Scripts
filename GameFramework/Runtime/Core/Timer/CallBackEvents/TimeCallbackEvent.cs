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
	/// <summary>
	/// 使用的时间，是scaled还是真实时间
	/// </summary>
	public enum TimeType
	{
		scaledTime,
		unScaledTime,
	}

	/// <summary>
	/// 计时监听器回调Event，包含了当前计时相关的所有参数，以及用户自定义数据Userdata，以及一些常用操作，例如 StartTimer(), ReStartTimer(), StopTimer()
	/// </summary>
	public sealed class TimeCallbackEvent : BaseCallbackEvent
	{
		/// <summary>
		/// 发生时间丢失操作后（暂停Unity，断点调试代码）对于丢失时间内时间回调的处理
		/// </summary>
		public enum LostTimeToDo
		{
			/// <summary>
			/// 忽略掉所有丢失时间内的回调事件, 接着当前时间继续计时
			/// </summary>
			DropAll,

			/// <summary>
			/// 每帧补偿一次丢失的时间回调，直到补偿完毕为止.
			/// </summary>
			CallBackEachFrame,
		}

		private TimeType m_TimeType = TimeType.scaledTime;
		private Action<TimeCallbackEvent> m_Callback;
		private string m_CallbackTargetStr;
		private int m_LeftCount;
		private LostTimeToDo m_LostTodo = LostTimeToDo.DropAll; // 时间丢失后 处理方式
		
		/// <summary>
		/// 剩余次数。
		/// </summary>
		private int m_RemainingUpdateCount;

		/// <summary>
		/// 构造函数.
		/// </summary>
		public TimeCallbackEvent()
		{
			Reset(0, 0, TimeType.unScaledTime, true, null, null, null);
		}

		// 重置
		public TimeCallbackEvent Reset(float updateRate, int loopCount, TimeType type, bool isGlobal,
				GameObject lifeDepend, Action<TimeCallbackEvent> finishCallback, object UserData = null)
		{
			if (finishCallback != null)
				m_GUID = GameTimer.GetGUID(); // 重置GUID
			else
				m_GUID = 0;
			m_UserData = UserData;
			m_UpdateRate = updateRate;
			m_Callback = finishCallback;
			if (finishCallback != null)
				m_CallbackTargetStr = finishCallback.Target != null ? finishCallback.Target.GetType().FullName : string.Empty;
			else
				m_CallbackTargetStr = "null";
			//if (m_OnFinishcallback == null)
			//    m_targetIsNull = true;
			//else
			//    m_targetIsNull = (m_OnFinishcallback.Target == null);
			m_IsGlobal = isGlobal;
			m_LifeDepend = lifeDepend;
			m_TimeType = type;
			m_State = GameTimeEventState.empty;
			m_PassedTimeOrFrame = 0;
			m_UpdateCount = loopCount;
			m_RemainingUpdateCount = m_UpdateCount;
			m_LeftCount = loopCount;
			TimerType = GameTimerType.Time;
			m_LostTodo = LostTimeToDo.DropAll;
			m_PassedUpdateCount = 0;
			
			return this;
		}

		// 更新操作
		public override GameTimeEventState OnUpdate(float deltaTime, float unscaledDeltaTime)
		{
			bool isCanfire = IsCanCallBack();
			if (!isCanfire)
			{
				m_State = GameTimeEventState.stoped;
			}
			if (m_State != GameTimeEventState.runing)
			{
				return m_State;
			}
			if (m_TimeType == TimeType.scaledTime)
			{
				m_PassedTimeOrFrame += deltaTime;
			}
			else if (m_TimeType == TimeType.unScaledTime)
			{
				m_PassedTimeOrFrame += unscaledDeltaTime;
			}
			if (m_PassedTimeOrFrame >= m_UpdateRate)
			{
				// 这里需要保证高延迟下计时器能够被触发正确的次数 , 这种情况只会发生在unScaledTime情况下，scaledTime和Frame帧更新不会有这个问题
				int count = (int)(m_PassedTimeOrFrame / m_UpdateRate);
				int passedCount = count;
				float passedTimeOrFrame = passedCount * m_UpdateRate; // 这里需要计算出pass掉的时间或者帧率
				bool hasLostTime = false;
				// 可以触发2次含两次以上才算作时间丢失操作！否则默认都按照正常1次触发的处理流程走
				if (count >= 2)
				{
					hasLostTime = true;
					count = 1; // 这里强制回1，跳过的更新都不处理了，心跳处理那里会有问题，如果以后有其他需求在单独处理吧！现在这里只要卡了超过1个更新周期都强制到1个更新周期
					//GameLog.Info("发现了长时间延迟，导致触发 "+count+" 次TimeCallbackEvent，请检查是否触发正确！");
				}
				if (!m_Callback.Equals(null))
				{
					for (int i = 0; i < count; i++)
					{
						m_PassedUpdateCount++;
						m_Callback.Invoke(this);
						if (CanGoNext())
						{
							// 发生时间丢失，确认如何处理丢失的时间回调, 只可以在unsacledTime情况下需要处理，scaledTime不需要处理时间丢失问题.
							if (hasLostTime && m_TimeType == TimeType.unScaledTime)
							{
								if (m_LostTodo == LostTimeToDo.DropAll)
								{
									// 这样会直接忽略掉丢失的时间内应该触发的时间回调，不会触发这些丢失的时间内应该触发的事件回调。
									m_PassedTimeOrFrame -= passedTimeOrFrame;
									//GameLog.Info("unScaledTime 抛弃丢失的时间回调正常触发一次");
								}
								else if (m_LostTodo == LostTimeToDo.CallBackEachFrame)
								{
									// 这样会把Unity因为暂停 而丢失掉的时间触发 给补上（将系统窗口焦点从unity转到vs后unity会暂停，或者断点调试）
									// 注意这里是每一帧检查并补发一次时间回调，而不是在1帧内把丢失的时间回调全部补齐
									m_PassedTimeOrFrame -= m_UpdateRate;
									//GameLog.Info("unScaledTime 每帧补偿一次丢失的时间回调,剩余次数：" + passedCount);
								}
							}
							else
							{
								// 正常触发流程 1次
								m_PassedTimeOrFrame -= m_UpdateRate;
								//GameLog.Info("正常触发一次");
							}
						}
						else
						{
							m_State = GameTimeEventState.stoped;
							break;
						}
					}
				}
			}

			return m_State;
		}

		/// <summary>
		/// 重新开始计时
		/// </summary>
		public override void ReStartTimer()
		{
			base.ReStartTimer();
			m_LeftCount = m_RemainingUpdateCount;
		}

		// 设置时间丢失后的处理方式
		public void SetLostTimeToDo(LostTimeToDo todo)
		{
			m_LostTodo = todo;
		}

		// 是否可以添加
		public bool IsCanAddTimeListener(TimeCallbackEvent timeCallbackEvent)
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
			    && timeCallbackEvent.m_TimeType == m_TimeType
			    && timeCallbackEvent.m_UserData == m_UserData)
			{
				if (isNestedType)
				{
					GameLog.LogError("重复添加Timer计时器1：信息如下 This : \n" + this + "\n========== Newer : \n" + timeCallbackEvent);
					return false;
				}
				if (timeCallbackEvent.m_Callback.Target == m_Callback.Target)
				{
					GameLog.LogError("重复添加Timer计时器2：信息如下 This : \n" + this + "\n========== Newer : \n" + timeCallbackEvent);
					return false;
				}
				return true;
			}

			return true;
		}

		public override string ToString()
		{
			StringBuilderEx strbuilder = StringBuilderEx.Inst;
			strbuilder.Append(" --- m_lifeDepend：").Append(m_LifeDepend == null ? "null" : m_LifeDepend.name)
					.Append(m_LifeDepend == null ? -1 : m_LifeDepend.GetHashCode()).Append("\n");
			strbuilder.Append(" --- m_OnFinishcallback：").Append(m_Callback)
					.Append(m_Callback.GetHashCode()).Append("\n");
			strbuilder.Append(" --- m_OnFinishcallback.Method：").Append(m_Callback.Method)
					.Append(m_Callback.Method.GetHashCode()).Append("\n");
			strbuilder.Append(" --- m_OnFinishcallback.Target：")
					.Append(m_Callback.Target == null ? "null" : m_Callback.Target)
					.Append(m_Callback.Target == null ? -1 : m_Callback.Target.GetHashCode())
					.Append("\n");
			strbuilder.Append(" --- callbackTargetStr：").Append(m_CallbackTargetStr).Append("\n");
			strbuilder.Append(" --- m_leftCount：").Append(m_LeftCount).Append("\n");
			strbuilder.Append(" --- m_state：").Append(m_State).Append("\n");
			strbuilder.Append(" --- m_updateCount：").Append(m_UpdateCount).Append("\n");
			strbuilder.Append(" --- m_timeType：").Append(m_UpdateRate).Append("\n");
			strbuilder.Append(" --- m_timeType：").Append(m_TimeType).Append("\n");
			strbuilder.Append(" --- TimerType：").Append(TimerType);
			strbuilder.Append(" --- userdata: ").Append(m_UserData == null ? "null" : m_UserData).Append(" hashCode = ")
					.Append(m_UserData == null ? "null" : m_UserData.GetHashCode().ToString());
			return strbuilder.ToString();
		}

		// 判断要添加的这个callbackEvent是否是lambda匿名函数。
		private bool IsNestedType(TimeCallbackEvent timeCallbackEvent)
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
				GameLog.LogError("发现无效的Timer监听器回调方法：Target == null，信息如下：\n" + timeCallbackEvent);
				return true;
			}

			return false;
		}


		private bool CanGoNext()
		{
			if (m_UpdateCount < 0)
			{
				return true;
			}
			if (--m_RemainingUpdateCount == 0)
			{
				return false;
			}
			return true;
		}

		private bool IsCanCallBack()
		{
			if (m_Callback == null)
			{
				return false;
			}
			if (State == GameTimeEventState.stoped)
			{
				return false;
			}
			if (!m_IsGlobal && m_LifeDepend == null)
			{
				return false;
			}
			return true;
		}
	}
}