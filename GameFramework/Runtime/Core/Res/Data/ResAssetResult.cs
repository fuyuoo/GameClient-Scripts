// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResAssetResult.cs
// Time:        2022-04-22 11:22:08
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ResAssetResult 支持引用池对象需继承接口IReference 需实现Clear接口
// ========================================================================

using GameFramework.Base;
using UnityEngine;
using UnityEngine.Video;

namespace GameFramework.Core
{
	public class ResAssetResult : IReference
	{
		private static readonly IResManager s_ResManager;
		static ResAssetResult()
		{
			s_ResManager = GameRes.Manager;
		}
		
		private Object m_Asset;

		private bool m_CanClear;
		private bool m_IsDone;
		private string m_AssetPath;
		private string m_Error;

		private object m_UserData;

		public Object asset => m_Asset;
		
		public Sprite sprite => m_Asset as Sprite;
		public Texture texture => m_Asset as Texture;
		public Texture2D texture2D => m_Asset as Texture2D;
		public TextAsset textAsset => m_Asset as TextAsset;
		public GameObject gameObject => m_Asset as GameObject;
		public AudioClip audioClip => m_Asset as AudioClip;
		public VideoClip videoClip => m_Asset as VideoClip; 
		public AnimationClip animationClip => m_Asset as AnimationClip;

		public bool isDone => m_IsDone;
		public string assetPath => m_AssetPath;
		public string error => m_Error;
		public object userData => m_UserData;

		public bool isValid => m_Asset != null;

		/// <summary>
		/// 获取指定类型资源。
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public T GetAsset<T>() where T : Object
		{
			if (isValid)
			{
				return m_Asset as T;
			}
			return null;
		}

		/// <summary>
		/// 释放资源。
		/// </summary>
		public void Release()
		{
			if (isValid)
			{
				s_ResManager.UnloadAsset(assetPath);
			}
			if (m_CanClear)
			{
				ReferencePool.Release(this);	
			}
		}
		
		public static ResAssetResult Create(string assetPath, Object asset, bool isDone, string error, object userData = null)
		{
			ResAssetResult assetResult = ReferencePool.Acquire<ResAssetResult>();
			assetResult.m_IsDone = isDone;
			assetResult.m_AssetPath = assetPath;
			assetResult.m_Asset = asset;
			assetResult.m_Error = error;
			assetResult.m_UserData = userData;
			assetResult.m_CanClear = true;
			
			return assetResult;
		}
		
		public void Clear()
		{
			m_CanClear = false;
			m_Asset = null;
			m_AssetPath = null;
			m_Error = null;
			m_IsDone = false;
		}
	}
}