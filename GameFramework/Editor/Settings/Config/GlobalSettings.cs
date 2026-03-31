// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GlobalSettings.cs
// Time:        2022-08-09 16:52:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: GlobalSettings
// ========================================================================

using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameFrameworkEditor
{
	[Serializable]
	public class FTPSettings
	{
		public string FTPServer;
		public string FTPServerUsername;
		public string FTPServerPassword;
	}
	
	[CreateAssetMenu(fileName = "GlobalSettings", menuName = "Config/Global Settings")]
	public class GlobalSettings : ScriptableObject
	{
		public string FrameworkVersion = "2.0.0";
		[ReadOnly]
		public string FrameworkDoc = "http://10.12.25.80:3000/";

		[Button("Open")]
		private void OpenDoc()
		{
			Application.OpenURL(FrameworkDoc);
		}
		
		[SerializeField]
		public FTPSettings DevFileFTP;
		[SerializeField]
		public FTPSettings DevCDNFTP;
		[SerializeField]
		public FTPSettings DisCDNFTP;
	}
}