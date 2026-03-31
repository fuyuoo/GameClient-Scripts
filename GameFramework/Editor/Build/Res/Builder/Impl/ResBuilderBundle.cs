// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBuilderBundle.cs
// Time:        2023-04-24 16:32:33
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResBuilderBundle
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Kernel;
using LitJson;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	/// <summary>
	/// 构建Asset资源。
	/// </summary>
	public class ResBuilderBundle : ResBuilderGeneral
	{
		private static ResStructure m_ResStructure;
		private static ResManifest m_ResManifest;

		/// <summary>
		/// 默认的Manifest。
		/// </summary>
		private AssetBundleManifest DefaultManifest { get; set; }
		/// <summary>
		/// 自定义Manifest。
		/// </summary>
		private AssetBundleManifest CustomManifest { get; set; }

		/// <summary>
		/// 资源构建结构。
		/// </summary>
		public ResStructure Structure
		{
			get
			{
				if (m_ResStructure == null)
				{
					m_ResStructure = ResStructure.Instance;
				}

				return m_ResStructure;
			}
		}

		/// <summary>
		/// 新版的Manifest。
		/// </summary>
		private ResManifest Manifest
		{
			get
			{
				if (m_ResManifest == null)
				{
					m_ResManifest = GetManifest();
				}

				return m_ResManifest;
			}
		}

		public ResBuilderBundle(ResBuilder builder) : base(builder)
		{
		}

		/// <summary>
		/// 构建前事件，先解析结构，再清理空间，提交打包速度。
		/// </summary>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		protected override bool OnPreAssetBuild()
		{
			try
			{
				Structure.Parse();
			}
			catch (Exception e)
			{
				throw new FrameworkException(e.Message);
			}

			ClearWork();

			return true;
		}

		protected override bool OnAssetBuild()
		{
			// 构建AssetBundle
			if (!BuildAssetBundle())
			{
				Debug.LogError("[Build] build asset bundle failure.");
				return false;
			}
			
			// 构建非AssetBundle
			if (!BuildAssetNormal())
			{
				Debug.LogError("[Build] build asset normal failure.");
				return false;
			}
			
			// 资源加密
			GameLog.Debug($"[Res] IsEncrypted: {Option.IsEncrypted}");
			if (Option.IsEncrypted)
			{
				if (!EncryptionAssetBundle())
				{
					Debug.LogError("[Build] encryption assetBundle failure.");
				}
			}
			
			// 构建资源依赖
			if (!BuildManifest())
			{
				Debug.LogError("[Build] build custom manifest failure.");
				return false;
			}
			
			// 资源加密
			if (Option.IsEncrypted)
			{
				if (!EncryptionManifest())
				{
					Debug.LogError("[Build] encryption manifest failure.");
				}
			}
			
			// 创建资源信息
			if (!CreateResInfoConfig())
			{ 
				Debug.LogError("[Build] create resInfo failure.");
				return false;
			}
			
			// 生成预加载列表
			if (Option.PlatformType == PlatformType.WebGL)
			{
				CreatePreloadAndCustomPreloadList();	
			}
			// 生成不卸载列表
			CreateDontUnloadList();
			
			return true;
		}

		/// <summary>
		/// 创建自定义索引文件。
		/// </summary>
		private ResManifest GetManifest()
		{
			return EditorUtility.GetScriptableObject<ResManifest>(BuildPath.GetManifestFilePath());
		}

		/// <summary>
		/// 清理工作空间。
		/// </summary>
		private void ClearWork()
		{
			if (!Option.IsIncrementalBuild)
			{
				if (Directory.Exists(Option.WorkingPath))
				{
					Directory.Delete(Option.WorkingPath, true);
				}
				return;
			}
			// 清理已删除文件
			AssetBundleBuild[] builds = Structure.GetBundleBuilds();
			Dictionary<string, AssetBundleBuild> buildMap = new Dictionary<string, AssetBundleBuild>();
			foreach (AssetBundleBuild build in builds)
			{
				string bundlePath = Utility.Path.GetCombinePath(Option.WorkingResBundlePath, build.assetBundleName);
				buildMap.Add(bundlePath, build);
			}

			string[] files = Directory.GetFiles(Option.WorkingResBundlePath, "*.*", SearchOption.AllDirectories);
			foreach (string file in files)
			{
				string filePath = Utility.Path.GetStandardPath(file);
				if (filePath.EndsWith(BuildConst.ManifestSuffix))
				{
					string bundlePath = filePath.Substring(0, filePath.LastIndexOf('.'));
					if (!File.Exists(bundlePath))
					{
						FileUtil.DeleteFileOrDirectory(filePath);
					}
				}
				else
				{
					if (!buildMap.ContainsKey(filePath))
					{
						string manifestPath = Utility.Text.Format("{0}{1}", filePath, BuildConst.ManifestSuffix);
						if (File.Exists(manifestPath))
						{
							FileUtil.DeleteFileOrDirectory(manifestPath);
						}

						FileUtil.DeleteFileOrDirectory(filePath);
					}
				}
			}

			// 删除Manifest文件
			string manifestBundlePath = Utility.Path.GetCombinePath(Option.WorkingResBundlePath, BuildPath.GetManifestBundleName(Option.PlatformType));
			if (File.Exists(manifestBundlePath))
			{
				string manifestPath = Utility.Text.Format("{0}{1}", manifestBundlePath, BuildConst.ManifestSuffix);
				if (File.Exists(manifestPath))
				{
					FileUtil.DeleteFileOrDirectory(manifestPath);
				}

				FileUtil.DeleteFileOrDirectory(manifestBundlePath);
			}

			// 移除空目录
			Utility.Path.RemoveEmptyDirectory(Option.WorkingResBundlePath);
			if (!Directory.Exists(Option.WorkingResBundlePath))
			{
				Directory.CreateDirectory(Option.WorkingResBundlePath);
			}

			// 删除根目录下面文件
			DirectoryInfo directoryInfo = new DirectoryInfo(Option.WorkingPath);
			FileInfo[] fileInfos = directoryInfo.GetFiles();
			foreach (var fileInfo in fileInfos)
			{
				fileInfo.Delete();
			}
		}

		/// <summary>
		/// 构建默认AssetBundle。
		/// </summary>
		/// <returns></returns>
		/// <exception cref="FrameworkException"></exception>
		private bool BuildAssetBundle()
		{
			AssetBundleBuild[] builds = Structure.GetBundleBuilds();
			if (builds.Length <= 0)
			{
				Debug.LogError("[Res] Build assetBundle build is empty.");
				return false;
			}
			if (!Directory.Exists(Option.WorkingResBundlePath))
			{
				Directory.CreateDirectory(Option.WorkingResBundlePath);
			}
			// 构建AssetBundle
			DefaultManifest = BuildPipeline.BuildAssetBundles(Option.WorkingResBundlePath, builds, Option.AssetBundleOption, Option.Target);
			if (DefaultManifest == null)
			{
				throw new FrameworkException("[Res] Build assetBundle failure.");
			}
			
			return true;
		}

		/// <summary>
		/// 构建普通资源，指直接拷贝资源。
		/// </summary>
		/// <returns></returns>
		private bool BuildAssetNormal()
		{
			string[] assets =  Structure.GetNormalAssets();
			foreach (var assetPath in assets)
			{
				string normalName = Structure.GetNormalName(assetPath);
				
				string srcFilePath = EditorUtility.Path.GetFullPath(assetPath);
				string dstFilePath = $"{Option.WorkingResPath}{normalName}";
				if (File.Exists(dstFilePath))
				{
					FileUtil.DeleteFileOrDirectory(dstFilePath);
				}
				EditorUtility.CopyFileOrDirectory(srcFilePath, dstFilePath);
			}
			return true;
		}

		/// <summary>
		/// 获取自定义索引文件构建列表。
		/// </summary>
		/// <returns></returns>
		private AssetBundleBuild[] GetManifestBuild()
		{
			if (DefaultManifest == null)
			{
				Debug.LogError("[Res] res bundle build failure, not found DefaultManifest.");
				return null;
			}

			List<string> dirRefs = new List<string>();
			List<ResAssetInfo> assetRefs = new List<ResAssetInfo>();
			List<ResBundleInfo> bundleRefs = new List<ResBundleInfo>();
			
			List<KeyValuePair<string, bool>> resNameList = new List<KeyValuePair<string, bool>>();
			string[] bundleNames = DefaultManifest.GetAllAssetBundles();
			foreach (var bundleName in bundleNames)
			{
				resNameList.Add(new KeyValuePair<string, bool>(bundleName, true));
			}
			string[] normalNames = Structure.GetAllNormals();
			foreach (var normalName in normalNames)
			{
				resNameList.Add(new KeyValuePair<string, bool>(normalName, false));
			}
			
			Dictionary<string, int> bundle2Ids = new Dictionary<string, int>();
			for (int i = 0; i < resNameList.Count; i++)
			{
				KeyValuePair<string, bool> pair = resNameList[i];
				string bundleName = pair.Key;
				bundle2Ids[bundleName] = i;
			}
			
			Dictionary<int, List<string>> containAssets = new Dictionary<int, List<string>>();
			ResStructureAsset[] assets = Structure.GetAssets();
			for (int i = 0; i < assets.Length; i++)
			{
				ResStructureAsset item = assets[i];
				string path = item.Path;
				string dir = Utility.Path.GetStandardPath(Path.GetDirectoryName(path));
				int index = dirRefs.FindIndex(o => o.Equals(dir));
				if (index == -1)
				{
					index = dirRefs.Count;
					dirRefs.Add(dir);
				}

				ResAssetInfo asset = new ResAssetInfo();
				asset.Name = Path.GetFileName(item.Path);
				string bundleName = item.Bundle;
				if (!bundle2Ids.ContainsKey(bundleName))
				{
					Debug.LogError($"[Build] asset={item.Path}, bundle={bundleName}");
					throw new FileNotFoundException($"Not found {bundleName} bundle file.");
				}
				asset.Bundle = bundle2Ids[bundleName];
				asset.Dir = index;
				assetRefs.Add(asset);

				if (containAssets.ContainsKey(asset.Bundle))
				{
					containAssets[asset.Bundle].Add(asset.Name);
				}
				else
				{
					List<string> listStr = new List<string>();
					listStr.Add(asset.Name);
					containAssets.Add(asset.Bundle, listStr);
				}
			}

			for (int i = 0; i < resNameList.Count; i++)
			{
				var pair = resNameList[i];
				string resName = pair.Key;
				string resPath = string.Format("{0}{1}", Option.WorkingResBundlePath, resName);
				if (!pair.Value)
				{
					resPath = string.Format("{0}{1}", Option.WorkingResPath, resName);
				}
				if (File.Exists(resPath))
				{
					using (FileStream fs = File.OpenRead(resPath))
					{
						ResBundleInfo bundleInfo = new ResBundleInfo();
						string realResName = pair.Value ? $"bundle/{resName}" : resName;
						
						bundleInfo.Name = Path.ChangeExtension(realResName, null);
						bundleInfo.Id = i;
						bundleInfo.Length = fs.Length;
						bundleInfo.Type = pair.Value ? (int)ResType.Bundle : (int)ResType.Normal;
						bundleInfo.Md5 = VerifierMd5Utility.GetFileMD5(fs).ToLower();
						bundleInfo.LoadType = Option.PlatformType == PlatformType.WebGL ? ResLoadType.LoadFromWeb : ResLoadType.LoadFromFile;

						if (containAssets.ContainsKey(i))
						{
							bundleInfo.ContainAssets = containAssets[i].ToArray();
						}
						string[] deps = DefaultManifest.GetAllDependencies(resName);
						int[] bundle2IdsArr = Array.ConvertAll(deps, input => bundle2Ids[input]);
						DepBundleInfo[] depInfos = new DepBundleInfo[bundle2IdsArr.Length];
						for (int j = 0; j < bundle2IdsArr.Length; j++)
						{
							depInfos[j].DepBundleId = bundle2IdsArr[j];
							if (containAssets.ContainsKey(bundle2IdsArr[j]))
							{
								depInfos[j].Assets = containAssets[bundle2IdsArr[j]].ToArray();
							}
						}

						bundleInfo.DepInfos = depInfos;
						bundleRefs.Add(bundleInfo);
					}
				}
				else
				{
					Debug.LogErrorFormat("[Res] Bundle file={0} not exist.", resPath);
				}
			}

			Manifest.Dirs = dirRefs.ToArray();
			Manifest.Assets = assetRefs.ToArray();
			Manifest.Bundles = bundleRefs.ToArray();

			UnityEditor.EditorUtility.SetDirty(Manifest);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();

			// 输出日志，方便查看
			string manifestJson = JsonMapper.ToJson(Manifest);
			string outputPath = GetOutputLogPath();
			if (File.Exists(outputPath))
			{
				File.Delete(outputPath);
			}
			File.WriteAllText(outputPath, manifestJson);

			AssetBundleBuild build = new AssetBundleBuild();
			build.assetNames = new string[]
			{
					AssetDatabase.GetAssetPath(Manifest)
			};

			build.assetBundleName = GetManifestAssetBundleName();

			return new AssetBundleBuild[]
			{
					build
			};
		}

		private bool BuildManifest()
		{
			AssetBundleBuild[] builds = GetManifestBuild();
			if (builds.Length <= 0)
			{
				Debug.LogError("Build manifest build is empty.");
				return false;
			}
			// 打包Manifest包
			CustomManifest = BuildPipeline.BuildAssetBundles(Option.WorkingResPath, builds, Option.AssetBundleOption, Option.Target);
			if (CustomManifest == null)
			{
				throw new FrameworkException("[Res] Build assetBundle manifest failure.");
			}
			
			return true;
		}

		private string GetOutputLogPath()
		{
			return $"Logs/assetBundleBuild_{DateTime.Now:yyyyMMddHHmmssfff}.json";
		}

		/// <summary>
		/// Manifest的AssetBundleName。
		/// </summary>
		/// <returns></returns>
		private string GetManifestAssetBundleName()
		{
			return Utility.Text.Format("{0}{1}", Option.PlatformTypeName, GDef.BundleSuffix);
		}
		
		/// <summary>
		/// 创建资源信息文件。
		/// </summary>
		/// <returns></returns>
		private bool CreateResInfoConfig()
        {
            Dictionary<string, BuilderBundleInfo> bundleInfos = new();
            BuildUtility.ParseResInfos(Option.WorkingPath, bundleInfos);
            
            ResInfoConfig resInfoConfig = new ResInfoConfig();
            resInfoConfig.AppVersion = Option.PubConfig.AppVersion;
            resInfoConfig.ResVersion = Option.VerConfig.PatchVersion;
            foreach (KeyValuePair<string, BuilderBundleInfo> pair in bundleInfos)
            {
                resInfoConfig.ResInfoList.Add(new ResFileInfo()
                {
                        Path = pair.Value.Path, 
                        Md5 = pair.Value.Md5,
                        Length = pair.Value.Length
                });
            }

            // 资源信息配置文件
            string resInfoConfigPath = Option.ResInfoFilePath;
            ResInfoConfigEditor.Save(resInfoConfigPath, resInfoConfig);
            
            return true;
        }

		/// <summary>
		/// 生成预加载列表文件。
		/// </summary>
		private void CreatePreloadAndCustomPreloadList()
		{
			AssetSettings assetSettings = FrameworkSettings.instance.GetConfig<AssetSettings>();
			if (assetSettings == null)
			{
				throw new Exception("FrameworkSetting AssetSettings is null, Please go to the framework settings to add the AssetSettings file ");
			}
			
			Manifest.Init();
			PreloadConfig preloadConfig = PreloadConfig.Load();
			preloadConfig.Clear();
			PreloadCustomConfig preloadCustomConfig = PreloadCustomConfig.Load();
			preloadCustomConfig.Clear();
				
			if (Option.RunType == BuildRunType.CLI && Option.PlatformType == PlatformType.WebGL)
			{
				// 处理预加载资源 本地打包暂时不开启, 且清理掉
				AddAssetsToConfig(assetSettings.PreloadAssets, preloadConfig.list, null, includeDependencies: true);
				Debug.LogFormat("[Build] res preloadConfig: {0}", preloadConfig);
				// 处理需要下载的预加载资源 本地打包暂时不开启，且清理掉
				AddAssetsToConfig(assetSettings.PreloadAssets, preloadCustomConfig.list, null, includeDependencies: true);
				AddAssetsToConfig(assetSettings.PreloadCustomAssets, preloadCustomConfig.list, null, includeDependencies: true);
				Debug.LogFormat("[Build] res customPreloadConfig: {0}", preloadCustomConfig);
			}
				
			preloadConfig.Save();
			preloadCustomConfig.Save();
		}

		/// <summary>
		/// 将资源路径添加到配置列表中。
		/// </summary>
		/// <param name="assets">资源路径集合</param>
		/// <param name="targetList">目标列表</param>
		/// <param name="firstPriorityList">目标列表</param>
		/// <param name="includeDependencies">是否包含依赖</param>
		private void AddAssetsToConfig(IEnumerable<string> assets, List<string> targetList, List<string> firstPriorityList, bool includeDependencies)
		{
			foreach (string assetPath in assets)
			{
				// 获取主资源的 AssetBundle 信息
				ResBundleInfo bundleInfo = Manifest.GetBundleInfo(assetPath);
				if (bundleInfo != null)
				{
					string assetBundlePath = GetPreloadWebGLFullPath(bundleInfo);
					AddToListIfNotExists(targetList, assetBundlePath, firstPriorityList);

					// 如果需要加载依赖资源
					if (includeDependencies)
					{
						ResBundleInfo[] dependencies = Manifest.GetAllDependencies(bundleInfo.Name);
						if (dependencies != null)
						{
							foreach (ResBundleInfo dependency in dependencies)
							{
								string dependencyPath = GetPreloadWebGLFullPath(dependency);
								AddToListIfNotExists(targetList, dependencyPath, firstPriorityList);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 如果列表中不存在，则添加元素。
		/// </summary>
		/// <param name="list">目标列表</param>
		/// <param name="firstTargetList">目标列表</param>
		/// <param name="item">待添加元素</param>
		private void AddToListIfNotExists(List<string> list, string item, List<string> firstTargetList = null)
		{
			if (firstTargetList == null)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			else
			{
				if (!firstTargetList.Contains(item) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}

		/// <summary>
		/// 获取预加载
		/// </summary>
		/// <param name="bundleInfo"></param>
		/// <returns></returns>
		private string GetPreloadWebGLFullPath(ResBundleInfo bundleInfo)
		{
			return string.Format("{0}StreamingAssets/res/bundle/{1}", Builder.GetWebCDNUrl(), bundleInfo.GetPath());
		}

		/// <summary>
		/// 生成不卸载资源列表。
		/// </summary>
		private void CreateDontUnloadList()
		{
			// todo 暂时没有时间，后续优化时候实现
		}

		protected override bool OnPostAssetBuild()
		{
			new ResAnalyzer().Parse(Builder.Option, m_ResManifest);
			return base.OnPostAssetBuild();
		}

		/// <summary>
		/// 获取AssetSettings。
		/// </summary>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		private AssetSettings GetAssetSettings()
		{
			AssetSettings assetSettings = FrameworkSettings.instance.GetConfig<AssetSettings>();
			if (assetSettings == null)
			{
				throw new Exception("FrameworkSetting AssetSettings is null, Please go to the framework settings to add the AssetSettings file ");
			}
			return assetSettings;
		}
		
		/// <summary>
		/// 加载AssetBundle。
		/// </summary>
		private bool EncryptionAssetBundle()
		{
			// 加密bundle
			byte[] encryptionKey = GetAssetSettings().EncryptionKey.GetBytesUTF8();
			string[] files = Directory.GetFiles(Option.WorkingResBundlePath, $"*{GDef.BundleSuffix}", SearchOption.AllDirectories);
			foreach (var file in files)
			{
				if (!SimpleOffsetEncryptionFile(file, encryptionKey))
				{
					Debug.LogError($"[Res] res encryption failure, file: {file}");
					return false;
				}
			}
			return true;
		}
		
		/// <summary>
		/// 资源配置文件加密
		/// </summary>
		/// <returns></returns>
		private bool EncryptionManifest()
		{ 
			// 加密bundle
			byte[] encryptionKey = GetAssetSettings().EncryptionKey.GetBytesUTF8();
			// 加密资源配置文件
			string resManifestPath = Option.ResManifestFilePath;
			if (!SimpleOffsetEncryptionFile(resManifestPath, encryptionKey))
			{
				Debug.LogError($"[Res] res resManifest encryption failure, file: {resManifestPath}");
				return false;
			}
			return true;
		}
		
		/// <summary>
		/// 读取文件并在前面添加固定流后写回
		/// </summary>
		/// <param name="filePath">文件完整路径</param>
		/// <param name="headerStream">要添加的固定流（字节数组）</param>
		/// <returns>处理是否成功</returns>
		public static bool SimpleOffsetEncryptionFile(string filePath, byte[] headerStream = null)
		{
			// 参数检查
			if (string.IsNullOrEmpty(filePath))
			{
				Debug.LogError("文件路径不能为空");
				return false;
			}
			if (!File.Exists(filePath))
			{
				Debug.LogError($"文件不存在: {filePath}");
				return false;
			}

			if (headerStream == null)
			{
				Debug.LogError("固定流不能为null");
				return false;
			}
			try
			{
				byte[] fileBytes = File.ReadAllBytes(filePath);
				byte[] newBytes = new byte[headerStream.Length + fileBytes.Length];
				System.Buffer.BlockCopy(headerStream, 0, newBytes, 0, headerStream.Length);
				System.Buffer.BlockCopy(fileBytes, 0, newBytes, headerStream.Length, fileBytes.Length);
				File.WriteAllBytes(filePath, newBytes);
				return true;
			}
			catch (System.Exception e)
			{
				Debug.LogError($"处理文件失败 {filePath}: {e.Message}");
				return false;
			}
		}
	}
}