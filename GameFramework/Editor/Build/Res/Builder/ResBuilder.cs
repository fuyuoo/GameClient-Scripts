// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResBuilder.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResBuilder
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源构建器。
    /// </summary>
    public sealed class ResBuilder : BuilderBase
    {
        /// <summary>
        /// 资源构建器列表。
        /// </summary>
        private List<ResBuilderGeneral> m_Builders;
        /// <summary>
        /// 构造俩表。
        /// </summary>
        public List<ResBuilderGeneral> Builders => m_Builders;

        internal ResBuilder(BuildOption option)
        {
            m_Option = option;
            Debug.Log($"[Build] build option param: {m_Option}");
        }

        /// <summary>
        /// 构建。
        /// </summary>
        /// <param name="option"></param>
        public static void Build(BuildOption option)
        {
            new ResBuilder(option).Build();
        }

        /// <summary>
        /// 构建预处理函数。
        /// </summary>
        protected override bool OnPreBuild()
        {
            if (!CheckedValid())
            {
                throw new FrameworkException("[Res] Option param is invalid.");
            }
            
            CheckWorking();
            ClearDepAsset();
            
            BuildUtility.UpdateAppConfig(Option);
            BuildUtility.UpdateVerConfig(Option);

            foreach (ResBuilderGeneral builder in GetRealBuilderArray())
            {
                builder?.OnPreBuild();
            }
            
            return true;
        }

        /// <summary>
        /// 构建函数。
        /// </summary>
        protected override bool OnBuild()
        {
            if (!CheckedValid())
            {
                throw new FrameworkException("[Res] Option param is invalid.");
            }

            foreach (ResBuilderGeneral builder in GetRealBuilderArray())
            {
                builder?.Build();
            }

            return true;
        }

        /// <summary>
        /// 构建后处理事件函数
        /// </summary>
        protected override bool OnPostBuild()
        {
            if (!CheckedValid())
            {
                throw new FrameworkException("[Res] Option param is invalid.");
            }
            
            foreach (ResBuilderGeneral builder in GetRealBuilderArray())
            {
                builder?.OnPostBuild();
            }
            
            BuildUtility.UpdateVerConfig(Option, false);

            // 构建完成
            Debug.Log($"[Res] build success, verConfig： {Option.VerConfig}");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return true;
        }
        
        /// <summary>
        /// 获取构建目标对象。
        /// </summary>
        /// <returns></returns>
        public ResBuilderGeneral[] GetRealBuilderArray()
        {
            if (!CheckedValid())
            {
                throw new FrameworkException("[Res] Option param is invalid.");
            }

            if (m_Builders == null)
            {
                m_Builders = new List<ResBuilderGeneral>();
            }

            if (m_Builders.Count <= 0)
            {
                m_Builders.Add(new ResBuilderScript(this));
                m_Builders.Add(new ResBuilderBundle(this));
                m_Builders.Add(new ResBuilderConfig(this));

                if (Option.BuildType == BuildType.Res && Option.ModeType == BuildModeType.Patch)
                { 
                    m_Builders.Add(new ResBuilderPatch(this));
                }
            }

            return m_Builders.ToArray();
        }

        /// <summary>
        /// 构建路径是否有效。
        /// </summary>
        /// <returns></returns>
        public bool CheckedValid()
        {
            string error = BuildUtility.CheckedValid(Option, Option.VerConfig);
            if (string.IsNullOrEmpty(error))
            {
                return true;
            }
            throw new FrameworkException($"[Res] build exception, message: {error}");
        }

        /// <summary>
        /// 检查工作空间。
        /// </summary>
        private void CheckWorking()
        {
            if (!Directory.Exists(Option.RootPath))
            {
                Directory.CreateDirectory(Option.RootPath);
            }

            if (!Directory.Exists(Option.WorkingPath))
            {
                Directory.CreateDirectory(Option.WorkingPath);
            }

            if (!Directory.Exists(Option.WorkingResBundlePath))
            {
                Directory.CreateDirectory(Option.WorkingResBundlePath);
            }
        }

        /// <summary>
        /// 清除资源引用。
        /// </summary>
        private void ClearDepAsset()
        {
            // TMP_Settings.defaultFontAsset = null;
            // TMP_Settings.defaultSpriteAsset = null;
            
            // EditorUtility.SetDirty(TMP_Settings.instance);
            // AssetDatabase.SaveAssetIfDirty(TMP_Settings.instance);
        }
    }
}
