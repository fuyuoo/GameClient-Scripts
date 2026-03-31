// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameTimer.cs
// Time:        2025-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: GameTimer 时间更新对外包装
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
	public static class GameTimer
	{
		/// <summary>
		/// 管理器。
		/// </summary>
		private static ITimerManager s_Manager;
		
		/// <summary>
		/// 获取管理器。
		/// </summary>
		internal static ITimerManager Manager
		{
			get { return s_Manager ?? (s_Manager = TimerManager.Inst); }
		}
		
		/// <summary>
		/// 设置管理器。
		/// </summary>
		/// <param name="manager"></param>
		/// <exception cref="Exception"></exception>
		public static void SetManager(ITimerManager manager)
		{
			if (s_Manager != null && s_Manager != manager)
				throw new System.Exception("[GameTimer] Don't set timer manager many times");
			s_Manager = manager;
		}

		/// <summary>
		/// 注册一个全局帧更新监听器，用来在游戏帧更新时执行回调函数！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如 ：AddFrameUpdateListenerGlobal(6, 100, OnFrameUpdate); 表示：6帧执行一次回调, 执行100次, 共600帧 </para>
		/// 再或者AddFrameUpdateListener(1, -1, OnGameUpdate); 表示:1帧执行一次, -1表示无限循环
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少帧触发一次回调，1则每帧都执行一次，10表示10帧触发一次</param>
		/// <param name="updateCount">触发回掉的次数 -1表示无限循环，100表示触发100次</param>
		/// <param name="callback">回调函数，参数为FrameCallbackEvent</param>
		/// <param name="UserData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		/// <param name="isCheck"></param>
		public static long AddFrameUpdateListenerGlobal(int updateRate, int updateCount, Action<FrameCallbackEvent> callback,
				object UserData = null, bool fireImmediately = false, bool isCheck = true)
		{
			return Manager.AddFrameUpdateListenerGlobal(updateRate, updateCount, callback, UserData, fireImmediately, isCheck);
		}

		/// <summary>
		/// 注册一个帧更新监听器，用来在游戏帧更新时执行回调函数！生命周期依赖于gameObj，当gameObj不可用时自动停止计时器。
		/// <para>例如 ：AddFrameUpdateListenerDepend(6, 100, gameObj, OnFrameUpdate); 表示：6帧执行一次回调, 执行100次, 共600帧 </para>
		/// 再或者AddFrameUpdateListener(1, -1, gameObj，OnGameUpdate); 表示:1帧执行一次, -1表示无限循环
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少帧触发一次回调，1则每帧都执行一次，10表示10帧触发一次</param>
		/// <param name="updateCount">触发回掉的次数 -1表示无限循环，100表示触发100次</param>
		/// <param name="lifeDepend"></param>
		/// <param name="callback">回调函数，参数为FrameCallbackEvent</param>
		/// <param name="UserData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		public static long AddFrameUpdateListenerDepend(int updateRate, int updateCount, GameObject lifeDepend,
				Action<FrameCallbackEvent> callback, object UserData = null, bool fireImmediately = false)
		{
			return Manager.AddFrameUpdateListenerDepend(updateRate, updateCount, lifeDepend, callback, UserData, fireImmediately);
		}

		/// <summary>
		/// 注册一个时间监听器，用于需要计时操作的地方！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如：AddTimeUpdateListenerGlobal(0.1f, 3, TimeType.scaledTime, OntimeUpdate,"用户自定义数据"); 表示：0.1秒执行一次，执行3次，一共是0.3秒 第一个参数gameobject可以为null</para>
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少秒执行一次回调，如果设置成1则每秒执行一次</param>
		/// <param name="loopCount">执行次数 ，这个值在这里表示执行多少次回调，如果设置成100则表示执行100次</param>
		/// <param name="type">时间类型：使用缩放时间还是真实时间，Unity会有时间缩放的操作，服务器可以忽略这个参数</param>
		/// <param name="callback">回调函数，参数为TimeCallbackEvent</param>
		/// <param name="UserData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		public static long AddTimeUpdateListenerGlobal(float updateRate, int loopCount, TimeType type,
				Action<TimeCallbackEvent> callback, object UserData = null, bool fireImmediately = false)
		{
			return Manager.AddTimeUpdateListenerGlobal(updateRate, loopCount, type, callback, UserData, fireImmediately);
		}

		/// <summary>
		/// 注册一个时间监听器，用于需要计时操作的地方！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如：AddTimeUpdateListenerDepend(0.1f, 3, TimeType.scaledTime, gameObj，OntimeUpdate,"用户自定义数据"); 表示：0.1秒执行一次，执行3次，一共是0.3秒 </para>
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少秒执行一次回调，如果设置成1则每秒执行一次</param>
		/// <param name="loopCount">执行次数 ，这个值在这里表示执行多少次回调，如果设置成100则表示执行100次</param>
		/// <param name="lifeDepend">生命周期所依赖的显示对象，当显示对象不可用时，自动停止并清除此计时器</param>
		/// <param name="type">时间类型：使用缩放时间还是真实时间，Unity会有时间缩放的操作，服务器可以忽略这个参数</param>
		/// <param name="callback">回调函数，参数为TimeCallbackEvent</param>
		/// <param name="UserData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately"></param>
		public static long AddTimeUpdateListenerDepend(float updateRate, int loopCount, TimeType type, GameObject lifeDepend,
				Action<TimeCallbackEvent> callback, object UserData = null, bool fireImmediately = false)
		{
			return Manager.AddTimeUpdateListenerDepend(updateRate, loopCount, type, lifeDepend, callback, UserData, fireImmediately);
		}

		/// <summary>
		/// 通过注册时返回的long值，查找到对应类型的xxxxCallbackEvent
		/// </summary>
		/// <param name="guid">guid</param>
		/// <returns></returns>
		public static T FindFrameCallbackEventWithGUID<T>(long guid) where T : BaseCallbackEvent, new()
		{
			return Manager.FindFrameCallbackEventWithGUID<T>(guid);
		}

		/// <summary>
		/// 停止计时器
		/// </summary>
		/// <param name="guid">注册时返回的long值</param>
		public static void RemoveUpdateListener(long guid)
		{
			Manager.RemoveUpdateListener(guid);
		}

		/// <summary>
		/// 获取 GUID唯一自增标识 ，暂时只在Time系统中使用
		/// </summary>
		/// <returns></returns>
		public static long GetGUID()
		{
			return Manager.GetGUID();
		}
	}
}