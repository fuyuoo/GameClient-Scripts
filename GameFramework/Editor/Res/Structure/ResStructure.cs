// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResStructure.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResStructure
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using GameFramework.Base;
using GameFramework.Core;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源结构，主要设计打包规则。
    /// </summary>
    public class ResStructure : ScriptableObject
    {
        private static readonly string s_AssetPath = "Assets/Scripts/GameFramework/Editor/Res/Structure/ResStructure.asset";
        private static readonly int s_MaxTextureBundleSize = 1024 * 3;
        
        private static readonly bool s_IsOptimizeDepsCategorized = true;
        
        /// <summary>
        /// 资源打包规则表。
        /// </summary>
        [SerializeField]
        public ResStructureRule[] StructureRules = Array.Empty<ResStructureRule>();
        
        /// <summary>
        /// Asset对象列表。
        /// </summary>
        [NonSerialized]
        private ResStructureAsset[] m_Assets = Array.Empty<ResStructureAsset>();
        /// <summary>
        /// Bundle对象列表。
        /// </summary>
        [NonSerialized]
        private ResStructureBundle[] m_Bundles = Array.Empty<ResStructureBundle>();

        /// <summary>
        /// Asset资源到Bundle资源的映射关系。打包资源
        /// </summary>
        private readonly Dictionary<string, string> m_Asset2Bundles = new Dictionary<string, string>();
        /// <summary>
        /// Asset资源到Normal资源的映射关系。非打包资源
        /// </summary>
        private readonly Dictionary<string, string> m_Asset2Normals = new Dictionary<string, string>();

        private readonly Dictionary<string, string[]> m_ConflictedAssets = new Dictionary<string, string[]>();
        private readonly List<string> m_DuplicatedAssets = new List<string>();
        private readonly Dictionary<string, HashSet<string>> m_TrackerAssets = new Dictionary<string, HashSet<string>>();
        
        /// <summary>
        /// 资源到Atlas的映射。
        /// </summary>
        private readonly Dictionary<string, string> m_AssetsDepsAtlas = new Dictionary<string, string>();

        /// <summary>
        /// 获取所有打包Assets。
        /// </summary>
        /// <returns></returns>
        public ResStructureAsset[] GetAssets()
        {
            return m_Assets;
        }
        
        /// <summary>
        /// 获取所有打包Bundle。
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, List<string>> GetBundles()
        {
            Dictionary<string, List<string>> bundles = new Dictionary<string, List<string>>();
            foreach (KeyValuePair<string, string> pair in m_Asset2Bundles)
            {
                string bundleName = pair.Value;
                List<string> assets;
                if (!bundles.TryGetValue(bundleName, out assets))
                {
                    assets = new List<string>();
                    bundles[bundleName] = assets;
                }
                if (!assets.Contains(pair.Key))
                {
                    assets.Add(pair.Key);
                }
            }
            return bundles;
        }

        /// <summary>
        /// 获取Bundle构建列表。
        /// </summary>
        /// <returns></returns>
        public AssetBundleBuild[] GetBundleBuilds()
        {
            List<AssetBundleBuild> builds = new List<AssetBundleBuild>();

            foreach (ResStructureBundle bundle in m_Bundles)
            {
                AssetBundleBuild build = new AssetBundleBuild();
                build.assetNames = bundle.Assets;
                build.assetBundleName = bundle.Name;
                builds.Add(build);
            }

            return builds.ToArray();
        }
        
        /// <summary>
        /// 获取普通资源Assets。
        /// </summary>
        /// <returns></returns>
        public string[] GetNormalAssets()
        {
            List<string> assets = new List<string>();
            if (m_Asset2Normals != null)
            {
                foreach (var pair in m_Asset2Normals)
                {
                    assets.Add(pair.Key);
                }
            }
            return assets.ToArray();
        }
        
        /// <summary>
        /// 获取所有非打包资源，当前非打包资源只支持1对1关系。
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetNormals()
        {
            Dictionary<string, string> normals = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> pair in m_Asset2Normals)
            {
                string normalName = pair.Value;
                if (!normals.ContainsKey(normalName))
                {
                    normals[normalName] = pair.Key;
                }
                else
                {
                    throw new FormatException($"[Res] normals asset already exit, assetPath: {pair.Key}");
                }
            }
            return normals;
        }

        /// <summary>
        /// 获取所有普通资源列表。
        /// </summary>
        /// <returns></returns>
        public string[] GetAllNormals()
        {
            return m_Asset2Normals.Values.ToArray();
        }

        /// <summary>
        /// 获取普通资源名称。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        public string GetNormalName(string assetPath)
        {
            string value;
            if (m_Asset2Normals.TryGetValue(assetPath, out value))
            {
                return value;
            }
            return null;
        }

        /// <summary>
        /// 解析入口。
        /// </summary>
        /// <returns></returns>
        public void Parse()
        {
            try
            {
                Clear();

                PackAllAtlas();
                
                CollectAsset();
                
                CollectAtlasAsset();
                OptimizeAtlasAsset();
                
                AnalysisAsset();
                OptimizeAsset();

                ApplyAllAsset();
                
                Save();
            }
            catch (Exception e)
            {
                throw new FrameworkException(e.StackTrace);
            }
            finally
            {
                UnityEditor.EditorUtility.ClearProgressBar();
            }
        }

        /// <summary>
        /// 清理。
        /// </summary>
        private void Clear()
        {
            m_Asset2Bundles.Clear();
            m_ConflictedAssets.Clear();
            m_DuplicatedAssets.Clear();
            m_TrackerAssets.Clear();
            m_AssetsDepsAtlas.Clear();
        }
        
        private void PackAllAtlas()
        {
            SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);
        }

        /// <summary>
        /// 保存。
        /// </summary>
        private void Save()
        {
            Dictionary<string, List<string>> bundles = GetBundles();
            m_Bundles = new ResStructureBundle[bundles.Count];
            int i = 0;

            foreach (KeyValuePair<string, List<string>> item in bundles)
            {
                m_Bundles[i] = new ResStructureBundle(item.Key, item.Value.ToArray());
                i++;
            }

            UnityEditor.EditorUtility.ClearProgressBar();
            UnityEditor.EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// 收集图集依赖。
        /// </summary>
        private void CollectAtlasAsset()
        {
            string atlasFullPath = BuildConst.ExportRootFullPath;
            string[] atlasFiles = Directory.GetFiles(atlasFullPath, "*.spriteatlasv2", SearchOption.AllDirectories);
            foreach (string atlasFile in atlasFiles)
            {
                string atlasAssetPath = EditorUtility.Path.GetAssetPath(atlasFile);
                string[] atlasDepsAssets = AssetDatabase.GetDependencies(atlasAssetPath);
                foreach (string atlasDepsAsset in atlasDepsAssets)
                {
                    m_AssetsDepsAtlas[atlasDepsAsset] = atlasAssetPath;
                }
            }
        }

        /// <summary>
        /// 收集所有资源。
        /// </summary>
        private void CollectAsset()
        {
            int length = StructureRules.Length;

            for (int i = 0; i < length; i++)
            {
                ResStructureRule rule = StructureRules[i];
                if (UnityEditor.EditorUtility.DisplayCancelableProgressBar($"Collect Asset {i}/{length}", rule.Path, i / (float) length))
                {
                    break;
                }
                ParseSingleRule(rule);
            }
        }

        /// <summary>
        /// 应用Assets信息。
        /// </summary>
        private void ApplyAllAsset()
        {
            List<ResStructureAsset> assets = new List<ResStructureAsset>();
            foreach (KeyValuePair<string, string> item in m_Asset2Bundles)
            {
                assets.Add(new ResStructureAsset(item.Value, item.Key, (int)ResType.Bundle));
            }
            foreach (KeyValuePair<string, string> item in m_Asset2Normals)
            {
                assets.Add(new ResStructureAsset(item.Value, item.Key, (int)ResType.Normal));
            }
            m_Assets = assets.ToArray();
        }

        /// <summary>
        /// 分析所有资源。
        /// </summary>
        private void AnalysisAsset()
        {
            Dictionary<string, List<string>> bundles = GetBundles();
            int i = 0, max = bundles.Count;

            foreach (KeyValuePair<string, List<string>> item in bundles)
            {
                string bundle = item.Key;

                if (UnityEditor.EditorUtility.DisplayCancelableProgressBar(string.Format("Analysis Asset {0}/{1}", i, max), bundle, i / (float) max))
                {
                    break;
                }
                List<string> assetPaths = bundles[bundle];
                if (assetPaths.Exists(BuildUtility.AssetIsScene) && !assetPaths.TrueForAll(BuildUtility.AssetIsScene))
                {
                    m_ConflictedAssets.Add(bundle, assetPaths.ToArray());
                }
                string[] dependencies = AssetDatabase.GetDependencies(assetPaths.ToArray(), true);
                if (dependencies.Length > 0)
                {
                    foreach (string asset in dependencies)
                    {
                        if (BuildUtility.AssetIsValid(asset) && !BuildUtility.IsAssetStrip(asset))
                        {
                            HashSet<string> assets;
                            if (!m_TrackerAssets.TryGetValue(asset, out assets))
                            {
                                assets = new HashSet<string>();
                                m_TrackerAssets.Add(asset, assets);
                            }
                            assets.Add(bundle);
                        }
                    }
                }
                i++;
            }

            foreach(var asset in m_TrackerAssets)
            {
                if(asset.Value.Count > 1)
                {
                    string bundleName;
                    m_Asset2Bundles.TryGetValue(asset.Key, out bundleName);

                    if (string.IsNullOrEmpty(bundleName))
                    {
                        m_DuplicatedAssets.Add(asset.Key);
                    }
                }                   
            }
        }

        /// <summary>
        /// 优化图集资源，将图集所有资源都放在一个bundle中。如何父节点是一个包，则忽略图集规则。
        /// </summary>
        private void OptimizeAtlasAsset()
        {
            if (m_AssetsDepsAtlas == null)
            {
                return;
            }
            foreach (KeyValuePair<string, string> pair in m_AssetsDepsAtlas)
            {
                string assetPath = pair.Key;
                string atlasAssetPath = pair.Value;
                string atlasBundleName = BuildUtility.GetResName(atlasAssetPath.Substring(0, atlasAssetPath.LastIndexOf('.')));
                if (m_Asset2Bundles.TryGetValue(assetPath, out string bundleName))
                {
                    string preBundleName = bundleName.Substring(0, bundleName.LastIndexOf(".", StringComparison.Ordinal));
                    if (!atlasBundleName.Contains(preBundleName))
                    {
                        m_Asset2Bundles[assetPath] = atlasBundleName;
                    }
                }
            }
        }

        /// <summary>
        /// 优化所有资源。
        /// </summary>
        /// <exception cref="FrameworkException"></exception>
        private void OptimizeAsset()
        {
            int conflictedCount = m_ConflictedAssets.Count;
            int i = 0;
            foreach (KeyValuePair<string, string[]> item in m_ConflictedAssets)
            {
                if (UnityEditor.EditorUtility.DisplayCancelableProgressBar(string.Format("Optimize Conflicted {0}/{1}", i, conflictedCount), item.Key, i / (float) conflictedCount))
                {
                    break;
                }

                string[] assets = item.Value;
                foreach (string asset in assets)
                {
                    if (!BuildUtility.AssetIsScene(asset))
                    {
                        m_DuplicatedAssets.Add(asset);
                    }
                }
                i++;
            }
            
            // 分组字典，按照类型存储冲突的资源
            Dictionary<string, List<string>> categorizedAssets = new Dictionary<string, List<string>>();
            int duplicatedCount = m_DuplicatedAssets.Count;
                       
            for (i = 0; i < duplicatedCount; i++)
            {
                string asset = m_DuplicatedAssets[i];
                if (UnityEditor.EditorUtility.DisplayCancelableProgressBar(string.Format("Optimize Conflicted {0}/{1}", i, duplicatedCount), asset, i / (float)conflictedCount))
                {
                    break;
                }
                if (!BuildUtility.AssetIsScene(asset))
                {
                    m_DuplicatedAssets.Add(asset);
                    // 获取资源类型
                    if (s_IsOptimizeDepsCategorized)
                    {
                        string assetType = AssetDatabase.GetMainAssetTypeAtPath(asset).Name;
                        if (!categorizedAssets.TryGetValue(assetType, out var assetList))
                        {
                            assetList = new List<string>();
                            categorizedAssets[assetType] = assetList;
                        }
                        assetList.Add(asset);
                    }
                }
            }

            Dictionary<string, List<string>> tex2Mats = new Dictionary<string, List<string>>();

            List<string> texAssetList = new List<string>();
            if(categorizedAssets.TryGetValue("Texture2D", out var texs))
            {
                texAssetList = texs;
            }
            foreach(var category in categorizedAssets)
            {
                List<string> removeMats = new();
                if(category.Key.ToLower() == "material")
                {
                    foreach (var matPath in category.Value)
                    {
                        Material material = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                        //获取材质依赖的所有texture
                        var texProperties = material.GetTexturePropertyNames();
                        foreach (var texProperty in texProperties)
                        {
                            var tex = material.GetTexture(texProperty);
                            if (tex != null)
                            {
                                string texPath = AssetDatabase.GetAssetPath(tex);  
                                if(texAssetList.Contains(texPath))      
                                {
                                    if (tex2Mats.ContainsKey(texPath))
                                    {
                                        tex2Mats[texPath].Add(matPath);
                                    }
                                    else
                                    {
                                        tex2Mats.Add(texPath, new List<string>(){matPath});
                                    }
                                    removeMats.Add(matPath);
                                }                                      
                            }
                        }
                    }
                    foreach (string mat in removeMats)
                    {
                        category.Value.Remove(mat);
                    }                  
                }
            }

            // 简单优化分组策略
            Dictionary<string, List<string>> simpleOptimizeCategorizedAssets = new Dictionary<string, List<string>>();
            // 按类型分组打包           
            foreach (var category in categorizedAssets)
            {
                // 目前仅仅处理贴图，后续有时间再优化
                if (category.Key.ToLower() == "texture2d")
                {
                    Dictionary<string, int> textureSortAssets = new Dictionary<string, int>();
                    foreach (var texture in category.Value)
                    {
                        float fileSize = CalculateTextureSizeBytes(AssetDatabase.LoadAssetAtPath<Texture2D>(texture));
                        if (!textureSortAssets.ContainsKey(texture))
                        {
                            textureSortAssets.Add(texture, (int)fileSize);
                        }
                    }
                    
                    // 按照 value 值降序排序
                    Dictionary<string, int> sortedDictionary = textureSortAssets.OrderBy(pair => pair.Value)
                            .ToDictionary(pair => pair.Key, pair => pair.Value);

                    Dictionary<int, List<string>> splitTextures = SplitGroupByType(sortedDictionary , tex2Mats, s_MaxTextureBundleSize);
                    foreach (var splitTexture in splitTextures)
                    {
                        string typeKey = string.Format("{0}_{1}", category.Key, splitTexture.Key);
                        simpleOptimizeCategorizedAssets.Add(typeKey, splitTexture.Value);
                    }
                }
                else
                {
                    simpleOptimizeCategorizedAssets.Add(category.Key, category.Value);
                }
            }

            // 按类型分组打包
            foreach (var category in simpleOptimizeCategorizedAssets)
            {
                string assetType = category.Key;
                List<string> assets = category.Value;

                Debug.Log($"Optimizing Category: {assetType}, Count: {assets.Count}");

                foreach (string assetPath in assets)
                {
                    if (m_AssetsDepsAtlas.ContainsKey(assetPath))
                    {
                        continue;
                    }
                    string bundleName;
                    if (assetType == "Shader")
                    {
                        bundleName = BuildUtility.GetDepShaderBundleName();
                    }
                    else
                    {
                        if (assetType.ToLower() == "animationclip" || assetType.ToLower() == "animatorcontroller")
                        {
                            bundleName = BuildUtility.GetDepBundleName("animatorcontroller"); 
                        }
                        else
                        {
                            bundleName = BuildUtility.GetDepBundleName(assetType);
                        }
                    }
                    m_Asset2Bundles[assetPath] = bundleName;
                }
            }
            
        }
        
        /// <summary>
        /// 按照图片类型分组。
        /// </summary>
        /// <param name="sortedDictionary"></param>
        /// <param name="tex2Mats"></param>
        /// <param name="maxSize"></param>
        /// <returns></returns>
        public static Dictionary<int, List<string>> SplitGroupByType(Dictionary<string, int> sortedDictionary, Dictionary<string, List<string>> tex2Mats, int maxSize)
        {
            Dictionary<int, List<string>> result = new Dictionary<int, List<string>>();

            // 分别用于存放 common 类型和其他类型的文件
            List<string> commonGroup = new List<string>();
            List<string> otherGroup = new List<string>();

            // 遍历所有文件
            foreach (var item in sortedDictionary)
            {
                string filePath = item.Key;

                // 判断文件类型，是否属于 Assets/Art/effect/common 类型
                bool isCommonType = filePath.StartsWith("Assets/Art/effect/common");

                if (isCommonType)
                {
                    // 如果是 common 类型的文件，添加到 commonGroup
                    commonGroup.Add(filePath);
                    if (tex2Mats.ContainsKey(filePath))
                    {
                        // 将与贴图相关的材质一起放入
                        commonGroup.AddRange(tex2Mats[filePath]);
                    }
                }
                else
                {
                    // 如果是其他类型的文件，直接添加到 otherGroup
                    otherGroup.Add(filePath);
                    if (tex2Mats.ContainsKey(filePath))
                    {
                        // 将与贴图相关的材质一起放入
                        otherGroup.AddRange(tex2Mats[filePath]);
                    }
                }
            }

            // 将 commonGroup 和 otherGroup 分别添加到结果中
            int groupIndex = 1;
            if (commonGroup.Count > 0)
            {
                result[groupIndex] = commonGroup;
                groupIndex++;
            }
            if (otherGroup.Count > 0)
            {
                result[groupIndex] = otherGroup;
            }

            return result;
        }

        private List<string> SortByDepsSimilarity(List<string> textures)
        {
            List<string> res = new();
            List<string> temp = new();

            textures.Sort((a, b) =>
            {
                var aSet = m_TrackerAssets[a];
                var bSet = m_TrackerAssets[b];
                return aSet.Count.CompareTo(bSet.Count);
            });
            while(textures.Count > 0)
            {
                var texture = textures[0];
                res.Add(texture);
                temp.Add("##"  + texture + " is First");
                textures.Remove(texture);
                if(m_TrackerAssets.TryGetValue(texture, out var deps))
                {
                    float simTotal = 0;
                    List<int> contains = new List<int>();
                    List<float> sims = new();
                    for(int i = 0; i < textures.Count; i++)
                    {
                        var texture2 = textures[i];
                        if(m_TrackerAssets.TryGetValue(texture2, out var deps2))
                        {
                            var sim = JaccardSimilarity(deps, deps2);
                            if(sim > 0.1f)
                            {
                                simTotal += sim;
                                contains.Add(i);
                                sims.Add(sim);
                            }
                        }
                        else
                        {
                            Debug.LogError("Can't find texture: " + texture);
                        }
                    }
                    for(int j = 0; j < contains.Count; j++)
                    {
                        res.Add(textures[contains[j]]);
                        temp.Add("    >>>" + "similar to : " + texture + " ->" + sims[j]);
                    }
                    foreach(var i in contains)
                    {
                        textures.RemoveAt(i);
                    }
                }
                else
                {
                    Debug.LogError("Can't find texture: " + texture);
                }
            }
            var m_Sb = new StringBuilder();

            int k = 0;
            foreach (var texture in res)
            {
                m_Sb.AppendLine(texture + "deps : ");
                m_Sb.AppendLine(temp[k++]);
                foreach (var dep in m_TrackerAssets[texture])
                {
                    m_Sb.AppendLine("  ---" + dep);
                }
            }
            string outputPath = "Logs/TextureSim.txt";;
			if (File.Exists(outputPath))
			{
				File.Delete(outputPath);
			}
			File.WriteAllText(outputPath, m_Sb.ToString());
            return res;
        }
        
        public float JaccardSimilarity(HashSet<string> a, HashSet<string> b)
        {
            HashSet<string> union = new HashSet<string>(a);
            union.UnionWith(b);

            HashSet<string> intersection = new HashSet<string>(a);
            intersection.IntersectWith(b);

            return (float)intersection.Count / union.Count;
        }

        /// <summary>
        /// 解析单个资源规则。
        /// </summary>
        /// <param name="rule"></param>
        private void ParseSingleRule(ResStructureRule rule)
        {
            string[] assets = rule.GetAssets();
            foreach (string asset in assets)
            {
                ResType resType = GetResType(asset);
                if (resType == ResType.Bundle)
                {
                    switch (rule.Mode)
                    {
                        case ResBundleMode.Single:
                            m_Asset2Bundles[asset] = BuildUtility.GetResName(asset.Substring(0, asset.LastIndexOf('.')));
                            break;
                        case ResBundleMode.Directory:
                            m_Asset2Bundles[asset] = BuildUtility.GetResName(Path.GetDirectoryName(asset));
                            break;
                        case ResBundleMode.TopDirectory:
                            string dirPath = Utility.Path.GetStandardPath(Path.GetDirectoryName(asset));
                            if (!string.IsNullOrEmpty(dirPath) && !dirPath.Equals(rule.Path))
                            {
                                int pos = dirPath.IndexOf("/", rule.Path.Length + 1, StringComparison.Ordinal);
                                if (pos != -1)
                                {
                                    dirPath = dirPath.Substring(0, pos);
                                }
                                m_Asset2Bundles[asset] = BuildUtility.GetResName(dirPath);
                            }
                            else
                            {
                                m_Asset2Bundles[asset] = BuildUtility.GetResName(asset.Substring(0, asset.LastIndexOf('.')));
                            }
                            break;
                        case ResBundleMode.RootDirectory:
                            m_Asset2Bundles[asset] = BuildUtility.GetResName(Path.GetFileName(rule.Path));
                            break;
                        default:
                            throw new FrameworkException("[Build]ResBundleMode is invalid.");
                    }
                }
                else if (resType == ResType.Normal)
                {
                    string fileName = asset.Substring(0, asset.LastIndexOf('.'));
                    m_Asset2Normals[asset] = BuildUtility.GetResName(fileName);
                }
            }
        }
        
        /// <summary>
        /// 是否为忽略打包资源。
        /// </summary>
        /// <param name="assetPath"></param>
        /// <returns></returns>
        public ResType GetResType(string assetPath)
        {
            if (assetPath == null)
            {
                return ResType.Invalid;
            }
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
            if (asset == null)
            {
                return ResType.Invalid;
            }
            string[] labels = AssetDatabase.GetLabels(asset);
            if (Array.Exists(labels, label => label == ResConst.IgnoreBuildLabel))
            {
                return ResType.Invalid;
            }
            if (Array.Exists(labels, label => label == ResConst.NormalBuildLabel))
            {
                return ResType.Normal;
            }
            return ResType.Bundle;
        }
        
        private static MethodInfo getStorageMemorySizeLongMethod;
        /// <summary>
        /// 计算贴图大小
        /// </summary>
        /// <param name="tTexture"></param>
        /// <returns></returns>
        public static float CalculateTextureSizeBytes(Texture tTexture)
        {
            if(tTexture == null)
                return 0;
            if(getStorageMemorySizeLongMethod == null)
            {
                System.Type textureUtilType = typeof(TextureImporter).Assembly.GetType("UnityEditor.TextureUtil");
                getStorageMemorySizeLongMethod = textureUtilType.GetMethod("GetStorageMemorySizeLong", BindingFlags.Static | BindingFlags.Public);
            }
            long fileSize = (long)getStorageMemorySizeLongMethod.Invoke(null, new object[] { tTexture });
            return fileSize / 1024.0f;
        }
        
        /// <summary>
        /// 获取资源结构对象。
        /// </summary>
        public static ResStructure Instance => EditorUtility.GetScriptableObject<ResStructure>(s_AssetPath);
    }
}
