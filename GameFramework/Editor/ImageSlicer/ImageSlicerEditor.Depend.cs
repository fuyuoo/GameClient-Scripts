using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;

namespace GameFrameworkEditor
{
    public partial class ImageSlicerEditor : EditorWindow
    {
        private bool isUpdateDependPrefab = false;

        private static void InitPart()
        {
            allAssetPaths = AssetDatabase.GetAllAssetPaths();
            allAssetPaths = allAssetPaths.Where(path => path.EndsWith(".prefab")).ToArray();
        }

        private void OnGUIPart()
        {
            isUpdateDependPrefab = EditorGUILayout.Toggle("自动更新所有引用Prefab", isUpdateDependPrefab);
        }

        private void ProcessDependencies(string assetPath, bool isSlice)
        {
            if (isUpdateDependPrefab)
            {
                FindDependencies(assetPath, isSlice);
            }
        }

        private void FindDependencies(string assetPath, bool isSlice)
        {
            List<string> dependentPrefabPaths = new List<string>();
            foreach (string path in allAssetPaths)
            {
                string[] dependencies = AssetDatabase.GetDependencies(path, true);
                foreach (string dependency in dependencies)
                {
                    if (dependency == assetPath)
                    {
                        dependentPrefabPaths.Add(path);
                        break;
                    }
                }
            }

            if (dependentPrefabPaths.Count > 0)
            {
                foreach (string prefabPath in dependentPrefabPaths)
                {
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                    if (prefab == null)
                    {
                        Debug.LogError($"读取失败，Prefab: {prefabPath}");
                        continue;
                    }

                    Debug.Log($"修改 Prefab:<color=yellow>{prefabPath}</color>");
                    bool isModified = false;
                    Image[] images = prefab.GetComponentsInChildren<Image>(true);
                    //RawImage[] rawImages = prefab.GetComponentsInChildren<RawImage>(true);

                    Image.Type targetImageType = Image.Type.Simple;
                    if (isSlice)
                    {
                        targetImageType = Image.Type.Sliced;
                    }

                    foreach (Image image in images)
                    {
                        if (image.sprite != null && AssetDatabase.GetAssetPath(image.sprite) == assetPath)
                        {
                            if (image.type == Image.Type.Simple)
                            {
                                image.type = targetImageType;
                            }

                            isModified = true;
                        }
                    }

                    //foreach (RawImage rawImage in rawImages)
                    //{
                    //    if (rawImage.texture != null && AssetDatabase.GetAssetPath(rawImage.texture) == assetPath)
                    //    {
                    //        isModified = true;
                    //    }
                    //}

                    if (isModified)
                    {
                        PrefabUtility.SavePrefabAsset(prefab);
                    }
                }
            }
            else
            {
                Debug.Log($"assetPath {assetPath} 没有找到任何依赖Prefab");
            }
        }
    }
}