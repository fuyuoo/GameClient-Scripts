// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ResWindow.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: ResWindow
// ========================================================================

using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 资源导出图形界面窗口。
    /// </summary>
    public partial class ResWindow : EditorWindow
    {
        /// <summary>
        /// 资源构建者。
        /// </summary>
        private ResBuilder m_Builder;

        /// <summary>
        /// 是否在构建。
        /// </summary>
        private bool m_IsBuild = false;

        /// <summary>
        /// 资源构建参数选项。
        /// </summary>
        public BuildOption Option
        {
            get;
            private set;
        }

        /// <summary>
        /// 资源构建窗口。
        /// </summary>
        public static void ShowWindow()
        {
            ResWindow window = GetWindow<ResWindow>("Res Window", true);
            window.minSize = new Vector2(1200f, 750f);
        }

        private void OnEnable()
        {
            if (m_Builder == null)
            {
                Option = new BuildOption();
                Option.PlatformType = PlatformType.Window;
                Option.ChannelType = ChannelType.WindowCustom;
                Option.BuildType = BuildType.App;
                Option.ConfigureType = ConfigureType.Development;
                Option.ModeType = BuildModeType.Original;
                
                Option.InitPlatformOption();
                
                m_Builder = new ResBuilder(Option);
            }
        }

        private void Update()
        {
            if (m_IsBuild)
            {
                m_IsBuild = false;
                m_Builder.Build();
            }
        }

        /// <summary>
        /// 界面内容。
        /// </summary>
        private void OnGUI()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(position.width), GUILayout.Height(position.height));
            {
                GUILayout.Space(5f);
                EditorGUILayout.LabelField("General Information", EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical("box");
                {
                    OnGUIGeneral();
                }

                EditorGUILayout.EndVertical();
                GUILayout.Space(5f);
                EditorGUILayout.LabelField("Param Information", EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical("box");
                {
                    OnGUIParam();
                }

                EditorGUILayout.EndVertical();

                GUILayout.Space(5f);
                EditorGUILayout.LabelField("Working Output Information", EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical("box");
                {
                    OnGUIWorkingOutput();
                }

                EditorGUILayout.EndVertical();

                GUILayout.Space(5f);
                EditorGUILayout.LabelField("Version Output Information", EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical("box");
                {
                    OnGUIVersionOutput();
                }

                EditorGUILayout.EndVertical();
                GUILayout.Space(5f);
                EditorGUILayout.LabelField("Build Information", EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical();
                {
                    OnGUIBuild();
                }
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 通用设置。
        /// </summary>
        private void OnGUIGeneral()
        {
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Company Name", GUILayout.Width(160f));
                EditorGUILayout.LabelField(Option.CompanyName);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Product Code Name", GUILayout.Width(160f));
                EditorGUILayout.LabelField(Option.PubConfig.ProductCodeName);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Product Name", GUILayout.Width(160f));
                EditorGUILayout.LabelField(Option.PubConfig.ProductName);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Package Name", GUILayout.Width(160f));
                EditorGUILayout.LabelField(Option.PackageName);
            }

            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Major Version", GUILayout.Width(160f));
                Option.PubConfig.AppVersion = EditorGUILayout.IntField(Option.PubConfig.MajorVersion);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("App Version", GUILayout.Width(160f));
                Option.PubConfig.AppVersion = EditorGUILayout.IntField(Option.PubConfig.AppVersion);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Minor Version", GUILayout.Width(160f));
                Option.PubConfig.MinorVersion = EditorGUILayout.IntField(Option.PubConfig.MinorVersion);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Patch Version", GUILayout.Width(160f));
                Option.PubConfig.PatchVersion = EditorGUILayout.IntField(Option.PubConfig.PatchVersion);
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Game Version", GUILayout.Width(160f));
                EditorGUILayout.LabelField(Option.PubConfig.GameVersion);
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Build Type", GUILayout.Width(160f));
                Option.ConfigureType = (ConfigureType) EditorGUILayout.EnumPopup(Option.ConfigureType);
            }
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// 构建资源参数。
        /// </summary>
        private void OnGUIParam()
        {
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Build Platform Type", GUILayout.Width(160f));
                Option.PlatformType = (PlatformType) EditorGUILayout.EnumPopup(Option.PlatformType);
                Option.InitPlatformOption();
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Build Bundle Options", GUILayout.Width(160f));
                Option.AssetBundleOption = (BuildAssetBundleOptions) EditorGUILayout.EnumFlagsField(Option.AssetBundleOption);
            }

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// 输出工作路径，无法指定。
        /// </summary>
        private void OnGUIWorkingOutput()
        {
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Root Directory", GUILayout.Width(160f));
                GUILayout.Label(m_Builder.Option.TempRootPath);
            }

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// 输出版本路径，可以自行指定.
        /// </summary>
        private void OnGUIVersionOutput()
        {
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Root Directory", GUILayout.Width(160f));
                m_Builder.Option.RootPath = EditorGUILayout.TextField(m_Builder.Option.RootPath);
                if (GUILayout.Button("Browse...", GUILayout.Width(80f)))
                {
                    BrowseOutputDirectory();
                }
            }

            EditorGUILayout.EndHorizontal();

            // EditorGUILayout.BeginHorizontal();
            // {
            //     EditorGUILayout.LabelField("Package Path", GUILayout.Width(160f));
            //     GUILayout.Label(m_Builder.Option.PackagePath);
            // }
            //
            // EditorGUILayout.EndHorizontal();
            // EditorGUILayout.BeginHorizontal();
            // {
            //     EditorGUILayout.LabelField("Version Path", GUILayout.Width(160f));
            //     GUILayout.Label(m_Builder.Option.VersionPath);
            // }
            //
            // EditorGUILayout.EndHorizontal();
            // EditorGUILayout.BeginHorizontal();
            // {
            //     EditorGUILayout.LabelField("Logs Path", GUILayout.Width(160f));
            //     GUILayout.Label(m_Builder.Option.LogsPath);
            // }
            //
            // EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// 开始构建。
        /// </summary>
        private void OnGUIBuild()
        {
            if (GUILayout.Button("Save", GUILayout.Height(60)))
            {
                m_Builder.Option.PubConfig.Save();
                AssetDatabase.Refresh();
            }

            EditorGUI.BeginDisabledGroup(!m_Builder.CheckedValid());
            {
                if (GUILayout.Button("Start Build Res", GUILayout.Height(60)))
                {
                    m_IsBuild = true;
                }
            }

            EditorGUI.EndDisabledGroup();
        }

        /// <summary>
        /// 选择目录。
        /// </summary>
        private void BrowseOutputDirectory()
        {
            string outPath = UnityEditor.EditorUtility.OpenFolderPanel("Select Output Directory", "", string.Empty);

            if (!string.IsNullOrEmpty(outPath))
            {
                m_Builder.Option.RootPath = Path.GetFullPath(outPath);
            }
        }
    }
}
