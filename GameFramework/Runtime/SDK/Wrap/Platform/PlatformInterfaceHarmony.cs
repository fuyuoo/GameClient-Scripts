// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlatformInterfaceHarmony.cs
// Tag:         平台鸿蒙接口实现
// Time:        2025-08-07 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlatformInterfaceHarmony 平台鸿蒙接口实现
// ========================================================================

#if !UNITY_EDITOR && UNITY_OPENHARMONY
using System;
using UnityEngine;

namespace GameFramework.SDK
{
	public class PlatformInterfaceHarmony : AbsPlatformInterface
	{
		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override void Init(GameObject go)
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
		}
		
		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override void CheckNotchInScreen(Action<bool, bool, float> callback)
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
		}

		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override void SetNotchInfo(System.Object data)
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
		}

		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override bool HasNotchInScreen()
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
			return false;
		}

		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override long GetSDCardFreeSize()
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
			return 0;
		}

		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override int CopyTextToClipboard(string text)
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
			return 0;
		}

		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override void SaveImageToAlbum(string path)
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
		}

		/// <summary>
		/// 方法暂未实现
		/// </summary>
		public override void GoToAppSetting()
		{
			// TODO: 待实现
			//throw new System.NotImplementedException();
		}

		public override void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}

		public override string GetVersionCode()
		{
			//throw new NotImplementedException();
			return "";
		}

		public override byte[] ReadFile(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				Debug.LogError("platform read fileName is empty.");
				return null;
			}
			byte[] bytes = null;

			{
				//WWW www = new WWW($"{GetStreamAssetsPath()}{fileName}");
				WWW www = new WWW($"{GetStreamAssetsPath()}{fileName}");
				while (!www.isDone)
				{
					/*wait*/
				}
				if (string.IsNullOrEmpty(www.error))
				{
					bytes = www.bytes;
				}
				www.Dispose();
			}
			return bytes;
		}
	}
}
#endif