using System.Collections.Generic;
using System.Text.RegularExpressions;
using GameFramework.Core;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	[CreateAssetMenu(fileName = "AssetSettings", menuName = "Config/Asset Settings")]
	public class AssetSettings : ScriptableObject
	{
		/// <summary>
		/// 加密Key。
		/// </summary>
		[SerializeField]
		[ShowInInspector]
		[PropertyOrder(0)]
		[LabelText("8位数字秘钥")]
		[ValidateInput("ValidateEightDigits", "必须输入8位数字", InfoMessageType.Error)]
		public string EncryptionKey = "73821768";

		private bool ValidateEightDigits(string value)
		{
			if (string.IsNullOrEmpty(value)) 
			{
				return false;
			}
			// 检查是否只包含数字且长度为8
			return Regex.IsMatch(value, @"^\d{8}$");
		}

		/// <summary>
		/// 是否追踪资源，收集到预下载列表，避免手动添加。
		/// </summary>
		public bool IsTrack = false;

		/// <summary>
		/// 预加载资源列表。
		/// </summary>
		[SerializeField] 
		public List<string> PreloadAssets = new List<string>();

		/// <summary>
		/// 游戏内预下载列表。
		/// </summary>
		public List<string> PreloadCustomAssets = new List<string>();

		/// <summary>
		/// 不卸载资源列表。
		/// </summary>
		[SerializeField] public List<string> DontUnloadAssets = new List<string>();

		/// <summary>
		/// 构建时需要剔除的资源列表。
		/// </summary>
		[SerializeField] public List<string> DontBuildAssets = new List<string>();

		private void OnEnable()
		{
			if (IsTrack)
			{
				ResManagerEditor.OnLoadAssetCallback += AddAssetToDownload;
			}
		}

		private void OnDisable()
		{
			if (IsTrack)
			{
				ResManagerEditor.OnLoadAssetCallback -= AddAssetToDownload;
				AssetDatabase.SaveAssetIfDirty(this);
				AssetDatabase.Refresh();
			}
		}

		/// <summary>
		/// 添加资源到预下载列表。
		/// </summary>
		/// <param name="assetPath"></param>
		private void AddAssetToDownload(string assetPath)
		{
			if (assetPath == null)
			{
				Debug.LogError("Select asset object is invalid.");
				return;
			}

			if (!PreloadCustomAssets.Contains(assetPath))
			{
				PreloadCustomAssets.Add(assetPath);
			}

			UnityEditor.EditorUtility.SetDirty(this);
		}
	}
}