// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResStructureRule.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResStructureRule
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源结构打包规则对象。
    /// </summary>
    [Serializable]
    public class ResStructureRule
    {
        /// <summary>
        /// 匹配路径。
        /// </summary>
        public string Path;

        /// <summary>
        /// 匹配模式。
        /// </summary>
        public string Pattern = "*.*";

        /// <summary>
        /// 包模式。
        /// </summary>
        public ResBundleMode Mode = ResBundleMode.Single;

        /// <summary>
        /// 获取所有导出Asset。
        /// </summary>
        /// <returns></returns>
        public string[] GetAssets()
        {
            string[] patterns = Pattern.Split(new[]
            {
                ','
            }, StringSplitOptions.RemoveEmptyEntries);

            if (!Directory.Exists(Path))
            {
                Debug.LogWarning("Rule searchPath not exist:" + Path);
                return Array.Empty<string>();
            }
            List<string> assets = new List<string>();
            foreach (string item in patterns)
            {
                string[] files = Directory.GetFiles(Path, item, SearchOption.AllDirectories);
                foreach (string file in files)
                {
                    if (Directory.Exists(file))
                    {
                        continue;
                    }
                    if (!BuildUtility.AssetIsValid(file))
                    {
                        continue;
                    }
                    string standardAssetPath = Utility.Path.GetStandardPath(file);
                    assets.Add(standardAssetPath);
                }
            }
            return assets.ToArray();
        }
    }
}
