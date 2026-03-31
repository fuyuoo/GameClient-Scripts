// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SettingWindow.cs
// Time:        2022-03-01 13:09:38
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: SettingWindow
// ========================================================================

using System;
using System.Collections.Generic;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    public class SettingWindow : EditorWindow
    {
        private PublishConfig m_Config;

        private ConfigureType m_ConfigureType;

        private readonly List<string> m_PlatformTypes = new List<string>();
        private int m_PlatformTypeSelectedIndex = -1;
        private Vector2 m_PlatformTypeScrollPos = Vector2.zero;
        private PlatformType m_PlatformType = PlatformType.Invalid;

        private readonly List<string> m_ChannelTypes = new List<string>();
        private int m_ChannelTypeSelectedIndex = -1;
        private Vector2 m_ChannelTypeScrollPos = Vector2.zero;
        private ChannelType m_ChannelType = ChannelType.Invalid;

        private static ConfigureType s_ConfigureType = ConfigureType.Invalid;

        public PublishConfig Config
        {
            get
            {
                return m_Config;
            }
        }

        public ConfigureType ConfigureType
        {
            get
            {
                return m_ConfigureType;
            }
            set
            {
                m_ConfigureType = value;
            }
        }

        public int PlatformTypeSelectedIndex
        {
            get
            {
                return m_PlatformTypeSelectedIndex;
            }
            set
            {
                if (m_PlatformTypeSelectedIndex != value)
                {
                    m_PlatformTypeSelectedIndex = value;
                    OnPlatformSelectedChanged();
                }
            }
        }

        public int ChannelTypeSelectedIndex
        {
            get
            {
                return m_ChannelTypeSelectedIndex;
            }
            set
            {
                if (m_ChannelTypeSelectedIndex != value)
                {
                    m_ChannelTypeSelectedIndex = value;
                    OnChannelSelectedChanged();
                }
            }
        }

        [MenuItem("Tools/Config/Build Config", false, 52)]
        public static void ShowWindow()
        {
            SettingWindow window = GetWindow<SettingWindow>();
            window.titleContent = new GUIContent("Project Setting");
            window.minSize = new Vector2(1136, 780);
        }

        private void OnEnable()
        {
            InitConfig(ConfigureType.Invalid);
        }

        /// <summary>
        /// 初始化构建版本类型
        /// </summary>
        /// <param name="configureType"></param>
        private void InitConfig(ConfigureType configureType)
        {
            if (configureType == ConfigureType.Invalid)
            {
                m_Config = PublishConfig.Load();
            }
            else
            {
                m_Config = PublishConfig.LoadByConfigureType(configureType);
            }

            if (m_Config == null)
            {
                return;
            }

            m_PlatformTypes.Clear();

            foreach (PlatformVO platformInfo in m_Config.Platforms)
            {
                m_PlatformTypes.Add(platformInfo.Name);
            }
        }

        private void OnDisable()
        {
            if (m_Config != null)
            {
                m_Config.SaveByConfigureType(ConfigureType);
            }
        }
        
        /// <summary>
        /// 编辑器工具初始化
        /// </summary>
        public void OnGUI()
        {
            GUILayout.BeginVertical();

            GUILayout.BeginVertical("Box");
            DrawGlobalParam();
            GUILayout.EndVertical();

            GUILayout.BeginHorizontal("Box");

            GUILayout.BeginVertical(GUILayout.Width(180));
            DrawAllPlatformType();
            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUILayout.Width(180));
            DrawAllChannelType();
            GUILayout.EndVertical();

            GUILayout.BeginVertical();
            DrawChannelParam();
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();

            GUILayout.BeginVertical("Box");
            DrawFinal();
            GUILayout.EndVertical();

            GUILayout.EndVertical();
        }

        /// <summary>
        /// 配置全局配置
        /// </summary>
        private void DrawGlobalParam()
        {
            // 版本信息
            GUILayout.Label("Version Info");
            GUILayout.BeginVertical("Box");

            if (Config != null)
            {
                Config.ProductCodeName = EditorGUILayout.TextField("ProjectCodeName", Config.ProductCodeName);
                Config.ProductName = EditorGUILayout.TextField("ProjectName", Config.ProductName);

                Config.MajorVersion = EditorGUILayout.IntField("Major Version", Config.MajorVersion);
                Config.AppVersion = EditorGUILayout.IntField("App Version", Config.AppVersion);
                Config.MinorVersion = EditorGUILayout.IntField("Minor Version", Config.MinorVersion);
                Config.PatchVersion = EditorGUILayout.IntField("Patch Version", Config.PatchVersion);
                
                Config.ResURL = EditorGUILayout.TextField("Res URL", Config.ResURL);
                Config.DefaultServer = EditorGUILayout.TextField("Default Server", Config.DefaultServer);

                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField("Build Version", Config.BuildVersion);
                EditorGUILayout.LabelField("Game Version", Config.GameVersion);

                EditorGUILayout.Space(6);

                ConfigureType = (ConfigureType) EditorGUILayout.EnumPopup("Configure Type", ConfigureType);

                if (s_ConfigureType != ConfigureType)
                {
                    s_ConfigureType = ConfigureType;
                    InitConfig(ConfigureType);
                }
            }

            GUILayout.EndVertical();

            // 平台信息
            GUILayout.Label("Platform Info");
            GUILayout.BeginVertical("Box");

            GUILayout.EndVertical();
        }

        /// <summary>
        /// 配置平台类型
        /// </summary>
        private void DrawAllPlatformType()
        {
            GUILayout.Label($"Total {Config.Platforms.Count} Platform");
            GUILayout.BeginVertical("Box");
            m_PlatformTypeScrollPos = GUILayout.BeginScrollView(m_PlatformTypeScrollPos);
            PlatformTypeSelectedIndex = GUILayout.SelectionGrid(PlatformTypeSelectedIndex, m_PlatformTypes.ToArray(), 1, GUILayout.Height(50 * m_PlatformTypes.Count),
                    GUILayout.Width(160));

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        /// <summary>
        /// 配置渠道类型
        /// </summary>
        private void DrawAllChannelType()
        {
            if (PlatformTypeSelectedIndex < 0)
            {
                return;
            }

            GUILayout.Label($"{m_PlatformType.ToString()} {m_ChannelTypes.Count} Channel");
            GUILayout.BeginVertical("Box");
            m_ChannelTypeScrollPos = GUILayout.BeginScrollView(m_ChannelTypeScrollPos);
            ChannelTypeSelectedIndex =
                    GUILayout.SelectionGrid(ChannelTypeSelectedIndex, m_ChannelTypes.ToArray(), 1, GUILayout.Height(45 * m_ChannelTypes.Count), GUILayout.Width(160));

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        /// <summary>
        /// 配置渠道类型参数
        /// </summary>
        private void DrawChannelParam()
        {
            if (m_PlatformTypeSelectedIndex < 0 || m_ChannelTypeSelectedIndex < 0)
            {
                GUILayout.Label("Please select platform or channel.");

                return;
            }

            if (m_PlatformType == PlatformType.Invalid || m_ChannelType == ChannelType.Invalid)
            {
                GUILayout.Label("Please select platform or channel.");

                return;
            }

            GUILayout.Label(string.Format("Channel {0} Param", m_ChannelTypes[m_ChannelTypeSelectedIndex]));
            GUILayout.BeginVertical("Box");

            ChannelVO channelInfo = Config.GetChannelByType(m_PlatformType, m_ChannelType);
            if (channelInfo != null)
            {
                channelInfo.Desc = EditorGUILayout.TextField("Desc", channelInfo.Desc);
                channelInfo.Name = EditorGUILayout.TextField("Name", channelInfo.Name);
                // channelInfo.Code = EditorGUILayout.TextField("Code", channelInfo.Code);
                channelInfo.BundleId = EditorGUILayout.TextField("BundleId", channelInfo.BundleId);
            }

            GUILayout.EndVertical();
        }

        /// <summary>
        /// 配置结束
        /// </summary>
        private void DrawFinal()
        {
            if (GUILayout.Button("Save", GUILayout.Height(60)))
            {
                if (Config != null)
                {
                    Config.SaveByConfigureType(ConfigureType);
                }
            }
        }

        /// <summary>
        /// 设备平台类型变更
        /// </summary>
        private void OnPlatformSelectedChanged()
        {
            m_PlatformType = m_PlatformTypes[PlatformTypeSelectedIndex].ToEnum<PlatformType>();
            if (m_PlatformType == PlatformType.Invalid)
            {
                return;
            }

            m_ChannelTypes.Clear();
            m_ChannelTypeSelectedIndex = -1;

            PlatformVO platformInfo = Config.GetPlatformByType(m_PlatformType);
            if (platformInfo != null)
            {
                foreach (ChannelVO channelInfo in platformInfo.Channels)
                {
                    m_ChannelTypes.Add(channelInfo.Name);
                }
            }
        }

        /// <summary>
        /// 渠道类型变更
        /// </summary>
        private void OnChannelSelectedChanged()
        {
            m_ChannelType = m_ChannelTypes[ChannelTypeSelectedIndex].ToEnum<ChannelType>();
            if (m_ChannelType == ChannelType.Invalid)
            {
                return;
            }
        }
    }
}
