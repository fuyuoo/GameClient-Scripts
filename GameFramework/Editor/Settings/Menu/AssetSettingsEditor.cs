using System.Collections.Generic;
using System.IO;
using GameFramework.Core;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	public class AssetSettingsEditor : Editor
	{
		private static AssetSettings m_AssetSettings;
		private static AssetSettings AssetSettings => m_AssetSettings ?? FrameworkSettings.instance.GetConfig<AssetSettings>();

		[MenuItem("Assets/Tools/Asset/AddAssetToPreLoadList")]
		private static void AddAssetToPreloadList()
		{
            AddAssetsToTargetList(GetSelectExportAssetPaths(), AssetSettings.PreloadAssets);
		}
		
		[MenuItem("Assets/Tools/Asset/AddAssetToPreloadCustomList")]
		private static void AddAssetToPreloadDownloadList()
		{
			AddAssetsToTargetList(GetSelectExportAssetPaths(), AssetSettings.PreloadCustomAssets);
		}

		[MenuItem("Assets/Tools/Asset/AddAssetToDontUnloadList")]
		private static void AddAssetToDontUnloadList()
		{
			AddAssetsToTargetList(GetSelectExportAssetPaths(), AssetSettings.DontUnloadAssets);
		}
		
		[MenuItem("Assets/Tools/Asset/AddAssetToDontBuildList")]
		private static void AddAssetToDontBuildList()
		{
			AddAssetsToTargetList(EditorUtility.Path.GetSelectionAssetPaths(), AssetSettings.DontBuildAssets);
		}
		
		[MenuItem("Tools/Res/Track Asset Download")]
		private static void ToggleFeature()
		{
			AssetSettings.IsTrack = !AssetSettings.IsTrack;
			UnityEditor.EditorUtility.SetDirty(AssetSettings);
			AssetDatabase.SaveAssetIfDirty(AssetSettings);
			AssetDatabase.SaveAssets();
		}

		[MenuItem("Tools/Res/Track Asset Download", true)]
		private static bool ToggleFeatureValidate()
		{
			Menu.SetChecked("Tools/Res/Track Asset Download", AssetSettings.IsTrack);
			return true;
		}

		/// <summary>
		/// 选择导出路径列表。
		/// </summary>
		/// <returns></returns>
		private static string[] GetSelectExportAssetPaths()
		{
			List<string> selectionList = new List<string>();
			Object[] selectedObjects = Selection.objects;

			foreach (Object obj in selectedObjects)
			{
				string path = AssetDatabase.GetAssetPath(obj);
				if (Directory.Exists(path))
				{
					string[] allFiles = AssetDatabase.FindAssets("*", new []{ path });
					foreach (string file in allFiles)
					{
						string assetPath = AssetDatabase.GUIDToAssetPath(file);
						if (!selectionList.Contains(assetPath) && assetPath.StartsWith(ResConst.RootDir))
						{
							selectionList.Add(assetPath);
						}
					}
				}
				else if (File.Exists(path))
				{
					if (!selectionList.Contains(path) && path.StartsWith(ResConst.RootDir))
					{
						selectionList.Add(path);
					}
				}
			}
			return selectionList.ToArray();
		}

		/// <summary>
		/// 添加资源到目标列表。
		/// </summary>
		/// <param name="assetPaths"></param>
		/// <param name="targetList"></param>
		private static void AddAssetsToTargetList(string[] assetPaths, List<string> targetList)
		{
			if (assetPaths == null)
			{
				Debug.LogError("Select asset object is invalid.");
				return;
			}
			if (targetList == null)
			{
				Debug.LogError("Target list is invalid.");
				return;
			}

			foreach (string assetPath in assetPaths)
			{
				if (!targetList.Contains(assetPath))
				{
					targetList.Add(assetPath);
				}
				else
				{
					Debug.LogErrorFormat("[Res] asset : {0} already add targetList.", assetPath);	
				}
			}
			
			UnityEditor.EditorUtility.SetDirty(AssetSettings);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			Selection.activeObject = AssetSettings;
		}
	}
}