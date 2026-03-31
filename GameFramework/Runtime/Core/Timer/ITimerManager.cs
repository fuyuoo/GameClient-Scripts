// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ITimerManager.cs
// Tag:		时间管理器接口
// Time:        2025-07-05 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ITimerManager
// ========================================================================

using System;
using UnityEngine;

namespace GameFramework.Core
{
	public interface ITimerManager
	{
		/// <summary>
		/// 注册一个全局帧更新监听器，用来在游戏帧更新时执行回调函数！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如 ：AddFrameUpdateListenerGlobal(6, 100, OnFrameUpdate); 表示：6帧执行一次回调, 执行100次, 共600帧 </para>
		/// 再或者AddFrameUpdateListener(1, -1, OnGameUpdate); 表示:1帧执行一次, -1表示无限循环
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少帧触发一次回调，1则每帧都执行一次，10表示10帧触发一次</param>
		/// <param name="updateCount">触发回掉的次数 -1表示无限循环，100表示触发100次</param>
		/// <param name="callback">回调函数，参数为FrameCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		/// <param name="isCheck">是否检查</param>
		long AddFrameUpdateListenerGlobal(int updateRate, int updateCount, Action<FrameCallbackEvent> callback,
				object userData = null, bool fireImmediately = false, bool isCheck = true);

		/// <summary>
		/// 注册一个帧更新监听器，用来在游戏帧更新时执行回调函数！生命周期依赖于GameObject，当GameObject不可用时自动停止计时器。
		/// <para>例如 ：AddFrameUpdateListenerDepend(6, 100, gameObj, OnFrameUpdate); 表示：6帧执行一次回调, 执行100次, 共600帧 </para>
		/// 再或者AddFrameUpdateListener(1, -1, gameObj，OnGameUpdate); 表示:1帧执行一次, -1表示无限循环
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少帧触发一次回调，1则每帧都执行一次，10表示10帧触发一次</param>
		/// <param name="updateCount">触发回掉的次数 -1表示无限循环，100表示触发100次</param>
		/// <param name="lifeDepend">事件生命周期依赖对象</param>
		/// <param name="callback">回调函数，参数为FrameCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		long AddFrameUpdateListenerDepend(int updateRate, int updateCount, GameObject lifeDepend,
				Action<FrameCallbackEvent> callback, object userData = null, bool fireImmediately = false);

		/// <summary>
		/// 注册一个全局时间监听器，用于需要计时操作的地方！需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如：AddTimeUpdateListenerGlobal(0.1f, 3, TimeType.scaledTime, OntimeUpdate,"用户自定义数据"); 表示：0.1秒执行一次，执行3次，一共是0.3秒 第一个参数gameobject可以为null</para>
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少秒执行一次回调，如果设置成1则每秒执行一次</param>
		/// <param name="loopCount">执行次数 ，这个值在这里表示执行多少次回调，如果设置成100则表示执行100次</param>
		/// <param name="type">时间类型：使用缩放时间还是真实时间，Unity会有时间缩放的操作，服务器可以忽略这个参数</param>
		/// <param name="callback">回调函数，参数为TimeCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">是否立即出发计时器，否则从0开始计时等待第一次触发间隔到了才去触发</param>
		long AddTimeUpdateListenerGlobal(float updateRate, int loopCount, TimeType type,
				Action<TimeCallbackEvent> callback, object userData = null, bool fireImmediately = false);

		/// <summary>
		/// 注册一个时间监听器，用于需要计时操作的地方！生命周期依赖于GameObject，当GameObject不可用时自动停止计时器。需要手动调用RemoveUpdateListener操作删除监听器。
		/// <para>例如：AddTimeUpdateListenerDepend(0.1f, 3, TimeType.scaledTime, gameObj，OntimeUpdate,"用户自定义数据"); 表示：0.1秒执行一次，执行3次，一共是0.3秒 </para>
		/// </summary>
		/// <param name="updateRate">回调函数触发频率，代表多少秒执行一次回调，如果设置成1则每秒执行一次</param>
		/// <param name="loopCount">执行次数 ，这个值在这里表示执行多少次回调，如果设置成100则表示执行100次</param>
		/// <param name="lifeDepend">生命周期所依赖的显示对象，当显示对象不可用时，自动停止并清除此计时器</param>
		/// <param name="type">时间类型：使用缩放时间还是真实时间，Unity会有时间缩放的操作，服务器可以忽略这个参数</param>
		/// <param name="callback">回调函数，参数为TimeCallbackEvent</param>
		/// <param name="userData">通过回调函数的参数可以使用用户自定义数据！</param>
		/// <param name="fireImmediately">通过回调函数的参数可以使用用户自定义数据！</param>
		long AddTimeUpdateListenerDepend(float updateRate, int loopCount, TimeType type, GameObject lifeDepend,
				Action<TimeCallbackEvent> callback, object userData = null, bool fireImmediately = false);

		/// <summary>
		/// 根据GUID获取回调事件
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="guid">注册时返回的时间管理器GUID</param>
		/// <returns></returns>
		T FindFrameCallbackEventWithGUID<T>(long guid) where T : BaseCallbackEvent, new();

		/// <summary>
		/// 根据GUID移除时间管理器监听对象
		/// </summary>
		/// <param name="guid">注册时返回的时间管理器GUID</param>
		void RemoveUpdateListener(long guid);

		/// <summary>
		/// 获取 GUID唯一自增标识 ，暂时只在Time系统中使用
		/// </summary>
		/// <returns></returns>
		long GetGUID();
	}
}