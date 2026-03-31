using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameFramework.Core
{
	public interface IResLoaderEditorService
	{
		UnityEngine.Object LoadAssetAtPath(string assetPath, System.Type type);
		
		UnityEngine.Object LoadMainAssetAtPath(string assetPath);

		AsyncOperation LoadSceneAsyncInPlayMode(string path, LoadSceneParameters parameters);

		string[] GetLabels(UnityEngine.Object obj);
	}
}