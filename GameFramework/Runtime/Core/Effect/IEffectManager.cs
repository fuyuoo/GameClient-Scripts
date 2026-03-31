using System;
using UnityEngine;

namespace GameFramework.Core
{
	public interface IEffectManager
	{
		/// <summary>
		/// 创建UI特效。
		/// </summary>
		/// <param name="assetId"></param>
		/// <param name="parent"></param>
		/// <param name="callback"></param>
		void CreateUIEffectAsync(int assetId, Transform parent, Action<UnityEngine.Object> callback);
		
		/// <summary>
		/// 创建UI特效。
		/// </summary>
		/// <param name="assetPath"></param>
		/// <param name="parent"></param>
		/// <param name="callback"></param>
		void CreateUIEffectAsync(string assetPath, Transform parent, Action<UnityEngine.Object> callback);
	}
}