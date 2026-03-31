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

using GameFramework.Base;
using Object = System.Object;

namespace GameFramework.Core
{
	/// <summary>
	/// 计时回调事件的状态，空状态，开始计时，结束计时
	/// </summary>
	public enum GameTimeEventState
	{
		empty,
		runing,
		stoped,
	}

	/// <summary>
	/// 时间回调事件类型
	/// </summary>
	public enum GameTimerType
	{
		Null,
		Frame,
		Time,
	}

	public abstract class BaseCallbackEvent
	{
		/// <summary>
		/// 自增的，不可以手动设置 ，必须通过子类接口设置
		/// </summary>
		protected long m_GUID = 0;

		protected object m_UserData;
		protected float m_PassedTimeOrFrame = 0; // 已经消耗的时间或者帧率
		protected float m_UpdateRate = 0; // 更新频率 两次callback之间的间隔时间
		protected int m_UpdateCount = 1; // 循环次数

		/// <summary>
		/// 已更新次数。
		/// </summary>
		protected int m_PassedUpdateCount;

		protected GameTimeEventState m_State = GameTimeEventState.empty; // 当前事件所处的状态
		public GameTimerType TimerType = GameTimerType.Null; // 计时器类型
		
		/// <summary>
		/// 获取CallBackEvent唯一ID
		/// </summary>
		public long GUID
		{
			get { return m_GUID; }
		}
		
		/// <summary>
		/// 获取已经消耗掉的时间或者帧数
		/// </summary>
		public float PassedTimeOrFrame
		{
			get { return m_PassedTimeOrFrame; }
		}

		/// <summary>
		/// 获取当前事件的状态。
		/// </summary>
		public GameTimeEventState State
		{
			get { return m_State; }
		}

		/// <summary>
		/// 获取循环次数。-1表示无限循环。
		/// </summary>
		public int UpdateCount
		{
			get { return m_UpdateCount; }
		}

		/// <summary>
		/// 用户透传参数。
		/// </summary>
		public object UserData
		{
			get { return m_UserData; }
		}

		/// <summary>
		/// 获取已经更新次数。
		/// </summary>
		public int PassedUpdateCount
		{
			get { return m_PassedUpdateCount; }
		}

		/// <summary>
		/// 是否最后一次更新。
		/// </summary>
		public bool IsLastUpdate
		{
			get
			{
				if (m_UpdateCount < 0)
				{
					return false;
				}
				if (m_PassedUpdateCount >= m_UpdateCount)
				{
					return true;
				}
				return false;
			}
		}

		/// <summary>
		/// 统一更新接口，由子类实现。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		/// <returns></returns>
		public abstract GameTimeEventState OnUpdate(float deltaTime, float unscaledDeltaTime);

		/// <summary>
		/// 是否是全局事件。
		/// </summary>
		protected bool m_IsGlobal = true;

		/// <summary>
		/// 生命周期依赖对象。
		/// </summary>
		protected UnityEngine.GameObject m_LifeDepend = null;

		/// <summary>
		/// 开始计时操作
		/// </summary>
		public T StartTimer<T>(bool fireImmediately) where T : BaseCallbackEvent
		{
			m_State = GameTimeEventState.runing;
			if (fireImmediately)
			{
				OnUpdate(m_UpdateRate, m_UpdateRate);
			}

			return (T)this;
		}

		/// <summary>
		/// 重新开始计时
		/// </summary>
		public virtual void ReStartTimer()
		{
			m_PassedTimeOrFrame = 0;
		}

		/// <summary>
		///  结束计时操作
		/// </summary>
		public void StopAndRemove()
		{
			m_State = GameTimeEventState.stoped;
		}

		/// <summary>
		/// 重载 ==
		/// </summary>
		/// <param name="rec1"></param>
		/// <param name="rec2"></param>
		/// <returns></returns>
		public static bool operator ==(BaseCallbackEvent rec1, BaseCallbackEvent rec2)
		{
			//注意我们调用Equals来判断是否相等。而不是使用==判断，如果用==就死循环了！
			return Object.Equals(rec1, rec2);
		}

		/// <summary>
		/// 重载 ！=
		/// </summary>
		/// <param name="rec1"></param>
		/// <param name="rec2"></param>
		/// <returns></returns>
		public static bool operator !=(BaseCallbackEvent rec1, BaseCallbackEvent rec2)
		{
			return !Object.Equals(rec1, rec2);
		}

		/// <summary>
		///  warning CS0661: `GameFramework.Core.BaseCallbackEvent' defines operator == or operator != but does not override Object.GetHashCode()
		/// </summary>
		/// <returns></returns>
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// 重载比较方法
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		public override bool Equals(object obj)
		{
			//判断与之比较的类型是否为null。这样不会造成递归的情况
			if (obj == null)
				return false;

			if (GetType() != obj.GetType())
				return false;

			BaseCallbackEvent rec = (BaseCallbackEvent)obj;
			return (rec.GetHashCode() == this.GetHashCode() &&
			        rec.m_State == this.m_State &&
			        rec.m_UpdateCount == this.m_UpdateCount &&
			        rec.m_PassedTimeOrFrame == this.m_PassedTimeOrFrame &&
			        rec.m_UpdateRate == this.m_UpdateRate &&
			        rec.m_UserData == this.m_UserData && rec.m_GUID == this.m_GUID);
		}

		public override string ToString()
		{
			StringBuilderEx strBuilder = StringBuilderEx.Inst;
			strBuilder.Append("===== CallbackEvent  详细信息如下 =====\n");
			strBuilder.Append("m_GUID = ").Append(m_GUID).Append("\n");
			strBuilder.Append("m_isGlobal = ").Append(m_IsGlobal).Append("\n");
			if (m_LifeDepend != null)
				strBuilder.Append("m_lifeDepend = ").Append(m_LifeDepend).Append("\n");
			else
				strBuilder.Append("m_lifeDepend = null").Append("\n");
			strBuilder.Append("m_updateRate = ").Append(m_UpdateRate).Append("\n");
			strBuilder.Append("m_updateCount = ").Append(m_UpdateCount).Append("\n");
			strBuilder.Append("m_state = ").Append(m_State).Append("\n");
			return strBuilder.ToString();
		}

		// 这里需要注意测试，hashcode的值，如果a.equals(b)那么要确保a.GetHashCode()==b.GetHashCode() 
		// 这里不必重写 GetHashCode  参见：http://blog.csdn.net/chenyuxu0/article/details/5886771 评论2
		//public override int GetHashCode()
		//{
		//    return this.m_GUID.GetHashCode();
		//}
	}
}