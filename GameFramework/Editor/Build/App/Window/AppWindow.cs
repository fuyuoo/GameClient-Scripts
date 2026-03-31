// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppWindow.cs
// Time:        2021-12-29 14:33:20
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppWindow
// ========================================================================

using System;
using System.IO;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    public partial class AppWindow : EditorWindow
    {
        private AppBuilder m_Builder;
        private bool m_IsBuilding;

        private string[] m_TabArray =
        {
            "iOS", "Android", "MacOS", "Window", "HarmonyOS", "Linux"
        };
        private int m_CurTabIndex = 0;

        private Android m_Android;
        private iOS m_iOS;
        private MacOS m_MacOS;
        private Window m_Window;

        public BuildOption Option
        {
            get;
            private set;
        }

        public static void ShowWindow()
        {
            AppWindow window = GetWindow<AppWindow>("App Window", true);
            window.minSize = new Vector2(1200f, 750f);
        }

        private void OnEnable()
        {
            if (m_Builder == null)
            {
                Option = new BuildOption();
                Option.BuildType = BuildType.App;
                Option.PlatformType = PlatformType.Window;
                Option.ConfigureType = ConfigureType.Development;
                Option.ModeType = BuildModeType.Original;
                Option.ChannelType = ChannelType.UnityEditor;
                
                Option.InitPlatformOption();
                
                m_Builder = new AppBuilder(Option, null);
            }

            m_Android = new Android(m_Builder.Option);
            m_iOS = new iOS(m_Builder.Option);
            m_MacOS = new MacOS(m_Builder.Option);
            m_Window = new Window(m_Builder.Option);
        }

        private void Update()
        {
            if (m_IsBuilding)
            {
                m_IsBuilding = false;
                m_Builder.Build();
            }
        }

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
                EditorGUILayout.LabelField("Special Information", EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical("box");
                {
                    OnGUIPlatform();
                }

                EditorGUILayout.EndVertical();

                GUILayout.Space(5f);
                EditorGUILayout.LabelField("Woriking Output Information", EditorStyles.boldLabel);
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
        /// 通用设置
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
                EditorGUILayout.LabelField("Update Root Uri", GUILayout.Width(160f));
                Option.PubConfig.ResURL = EditorGUILayout.TextField(Option.PubConfig.ResURL);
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

            EditorGUILayout.BeginVertical();
            foreach (ChannelType channelType in Enum.GetValues(typeof(ChannelType)))
            {
                if (channelType == ChannelType.Invalid)
                {
                    continue;
                }

                if (channelType == Option.ChannelType)
                {
                    EditorGUILayout.BeginHorizontal();
                    {
                        EditorGUILayout.LabelField("Application Name", GUILayout.Width(160f));
                        EditorGUILayout.LabelField(EditorUtility.GetApplicationName(Option.ConfigureType, Option.PubConfig.ProductCodeName, channelType, Option.PubConfig.BuildVersion, Option.SVNVersion, Option.Time));
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Scripting Backend", GUILayout.Width(160f));
                Option.ScriptingBackend = (ScriptingImplementation) EditorGUILayout.EnumPopup(Option.ScriptingBackend);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Build Type", GUILayout.Width(160f));
                Option.ConfigureType = (ConfigureType) EditorGUILayout.EnumPopup(Option.ConfigureType);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Channel Type", GUILayout.Width(160f));
                Option.ChannelType = (ChannelType) EditorGUILayout.EnumPopup(Option.ChannelType);
            }

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// 特殊设置
        /// </summary>
        private void OnGUIPlatform()
        {
            m_CurTabIndex = GUILayout.Toolbar(m_CurTabIndex, m_TabArray, GUILayout.Height(25));
            
            Option.PlatformType = (PlatformType)(m_CurTabIndex + 1);
            Option.InitPlatformOption();
            
            switch (Option.PlatformType)
            {
                case PlatformType.iOS:
                    m_iOS.OnGUI();
                    break;
                case PlatformType.Android:
                    m_Android.OnGUI();
                    break;
                case PlatformType.MacOS:
                    m_MacOS.OnGUI();
                    break;
                case PlatformType.Window:
                    m_Window.OnGUI();
                    break;
                default:
                    break;
            }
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
        /// 构建
        /// </summary>
        private void OnGUIBuild()
        {
            if (GUILayout.Button("Save", GUILayout.Height(60)))
            {
                m_Builder.Option.PubConfig.Save();
            }

            EditorGUI.BeginDisabledGroup(!m_Builder.CheckedValid());
            {
                if (GUILayout.Button("Start Build App", GUILayout.Height(60)))
                {
                    m_IsBuilding = true;
                }
            }
            EditorGUI.EndDisabledGroup();
        }
        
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
