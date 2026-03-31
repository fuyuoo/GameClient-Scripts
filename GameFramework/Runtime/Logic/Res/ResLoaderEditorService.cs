using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace GameFramework.Logic
{
#if UNITY_EDITOR
	public class ResLoaderEditorService : Core.IResLoaderEditorService
	{
		public Object LoadAssetAtPath(string assetPath, Type type)
		{
			return UnityEditor.AssetDatabase.LoadAssetAtPath(assetPath, type);
		}

		public Object LoadMainAssetAtPath(string assetPath)
		{
			return UnityEditor.AssetDatabase.LoadMainAssetAtPath(assetPath);
		}

		public AsyncOperation LoadSceneAsyncInPlayMode(string path, LoadSceneParameters parameters)
		{
			return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path, parameters);
		}

		public string[] GetLabels(Object obj)
		{
			return UnityEditor.AssetDatabase.GetLabels(obj);
		}
	}
#endif
}