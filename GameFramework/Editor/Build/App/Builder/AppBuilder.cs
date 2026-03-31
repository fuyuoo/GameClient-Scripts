// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilder.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilder
// ========================================================================

using System;
using System.Collections.Generic;
using System.IO;
using GameFrameworkEditor;
using GameFrameworkEditor;
using GameEditor;
using GameFramework.Base;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppBuilder : BuilderBase
    {
        private ChannelVO m_CurChannelVo;

        private AppBuilderResult m_Result;
        private readonly IAppBuilderPlatform m_Builder;

        public ChannelVO CurChannelVO
        {
            get => m_CurChannelVo;
            private set => m_CurChannelVo = value ?? throw new FrameworkException("Channel Info is Invalid.");
        }

        public IAppBuilderPlatform Builder => m_Builder;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="option"></param>
        /// <param name="builder"></param>
        internal AppBuilder(BuildOption option, IAppBuilderPlatform builder)
        {
            // 版本参数
            m_Option = option;
            Debug.Log($"[Build] build option param: {m_Option}");
            
            // 应用构建器
            m_Builder = builder;
        }

        /// <summary>
        /// 构建版本入口。
        /// </summary>
        /// <param name="option"></param>
        public static void Build(BuildOption option)
        {
            if (option.ChannelType == ChannelType.Invalid)
            {
                return;
            }
            IAppBuilderPlatform builder = AppBuilderFactory.GetBuilder(option);
            new AppBuilder(option, builder).Build();
        }

        /// <summary>
        /// 构建前事件。
        /// </summary>
        protected override bool OnPreBuild()
        {
            if (!CheckedValid())
            {
                throw new FrameworkException("[App] BuildApp param is invalid.");
            }

            SetAppSymbol();
            
            // 初始化渠道
            CurChannelVO = Option.PubConfig.GetChannelByType(Option.PlatformType, Option.ChannelType);

            // 清空临时目录
            if (Directory.Exists(Option.VersionInstallTempPath))
            {
                FileUtil.DeleteFileOrDirectory(Option.VersionInstallTempPath);
            }
            Directory.CreateDirectory(Option.VersionInstallTempPath);

            // 设置构建信息
            PlayerSettings.bundleVersion = Option.PubConfig.GameVersion;
            PlayerSettings.productName = Option.PubConfig.ProductName;
            PlayerSettings.applicationIdentifier = CurChannelVO.BundleId;
            
            BuildUtility.UpdateAppConfig(Option);
            
            Builder.OnPreBuild();
            BuildAppRes();

            return true;
        }

        /// <summary>
        /// 构建事件。
        /// </summary>
        protected override bool OnBuild()
        {
            try
            {
                m_Result = Builder.OnBuild();
                if (m_Result.IsSuccess)
                {
                    Debug.Log("[Build] build success.");                    
                }
                else
                {
                    throw new FrameworkException("[Build] build app failure.");
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e.StackTrace);
                UnityEditor.EditorUtility.ClearProgressBar();
                throw new FrameworkException(e.Message);
            }
            return true;
        }
        
        /// <summary>
        /// 构建后处理事件。
        /// </summary>
        protected override bool OnPostBuild()
        {
            if (!CheckedValid())
            {
                throw new FrameworkException("[App] BuildApp param is invalid.");
            }
            m_Builder.OnPostBuild();  
            
            Debug.Log($"Build app success, appConfig: {Option.AppConfig}");
            Debug.Log($"Build app success, verConfig: {Option.VerConfig}");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return true;
        }

        /// <summary>
        /// 构建应用资源。
        /// </summary>
        private void BuildAppRes()
        {
            BuildResPipeline.Build(Option);
        }

        /// <summary>
        /// 设置应用宏定义。
        /// </summary>
        private void SetAppSymbol()
        {
            // 设置渠道标记
            EditorUtility.Symbols.AddDefineSymbol(string.Format("unity_channel_{0}", Option.ChannelType).ToUpper());
            if (Option.ConfigureType != ConfigureType.Distribution)
            {
                EditorUtility.Symbols.AddDefineSymbol("ENABLE_WX_PERF_FEATURE");
            }
            // 其他全局宏定义
        }

        /// <summary>
        /// 检查是否有效。
        /// </summary>
        /// <returns></returns>
        public bool CheckedValid()
        {
            string error = BuildUtility.CheckedValid(Option, Option.VerConfig);
            if (string.IsNullOrEmpty(error))
            {
                return true;
            }

            throw new FrameworkException(error);
        }
    }
}
