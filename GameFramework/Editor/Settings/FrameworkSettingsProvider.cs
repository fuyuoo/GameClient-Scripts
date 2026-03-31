// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    FrameworkSettingsProvider.cs
// Time:        2022-08-09 16:52:34
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2022.0.1
// Description: FrameworkSettingsProvider
// ========================================================================

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	public class FrameworkSettingsProvider : SettingsProvider
	{
		private SerializedObject m_SerializedObject;
		private FrameworkSettings m_SettingManager;
		private Vector2 m_ScrollPosition;
		private readonly Dictionary<ScriptableObject, UnityEditor.Editor> m_ConfigEditors = new();

		public FrameworkSettingsProvider(string path, SettingsScope scope = SettingsScope.Project) : base(path, scope)
		{
		}

		public override void OnActivate(string searchContext, UnityEngine.UIElements.VisualElement rootElement)
		{
			m_SettingManager = FrameworkSettings.instance;
			m_SerializedObject = new SerializedObject(m_SettingManager);
			RefreshEditors();
		}

		public override void OnGUI(string searchContext)
		{
			m_SerializedObject.Update();

			EditorGUILayout.BeginVertical(GUILayout.ExpandWidth(true));

			// 标题
			DrawHeader();

			// 配置管理按钮
			DrawManagementButtons();

			// 配置列表
			DrawConfigList();

			EditorGUILayout.EndVertical();

			if (m_SerializedObject.hasModifiedProperties)
			{
				m_SerializedObject.ApplyModifiedProperties();
				m_SettingManager.Save();
			}
		}

		/// <summary>
		/// 绘制标题。
		/// </summary>
		private void DrawHeader()
		{
			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("Framework Settings", EditorStyles.boldLabel);
			EditorGUILayout.Space(10);
		}

		/// <summary>
		/// 绘制配置管理按钮。
		/// </summary>
		private void DrawManagementButtons()
		{
			EditorGUILayout.BeginHorizontal();

			if (GUILayout.Button("Add Config", GUILayout.Width(100)))
			{
				ShowAddConfigMenu();
			}

			if (GUILayout.Button("Refresh", GUILayout.Width(100)))
			{
				RefreshEditors();
			}

			if (GUILayout.Button("Save All", GUILayout.Width(100)))
			{
				SaveAllConfigs();
			}

			EditorGUILayout.EndHorizontal();
			EditorGUILayout.Space(10);
		}

		/// <summary>
		/// 绘制配置列表。
		/// </summary>
		private void DrawConfigList()
		{
			if (m_SettingManager.Configs.Count == 0)
			{
				EditorGUILayout.HelpBox("没有添加任何配置文件。点击「添加配置」按钮来添加配置文件。", MessageType.Info);
				return;
			}

			m_ScrollPosition = EditorGUILayout.BeginScrollView(m_ScrollPosition);

			for (int i = 0; i < m_SettingManager.Configs.Count; i++)
			{
				var config = m_SettingManager.Configs[i];
				if (config == null)
				{
					m_SettingManager.RemoveConfig(config);
					continue;
				}

				DrawConfigSection(config, i);
			}

			EditorGUILayout.EndScrollView();
		}

		private void DrawConfigSection(ScriptableObject config, int index)
		{
			EditorGUILayout.BeginVertical(GUI.skin.box);

			// 配置头部
			EditorGUILayout.BeginHorizontal();

			// 配置名称和类型
			EditorGUILayout.LabelField($"{config.name} ({config.GetType().Name})", EditorStyles.boldLabel);

			GUILayout.FlexibleSpace();

			// 选择按钮
			if (GUILayout.Button("Select", GUILayout.Width(60)))
			{
				Selection.activeObject = config;
				EditorGUIUtility.PingObject(config);
			}

			// 移除按钮
			if (GUILayout.Button("Remove", GUILayout.Width(60)))
			{
				if (UnityEditor.EditorUtility.DisplayDialog("移除配置", $"确定要移除 {config.name} 吗？", "移除", "取消"))
				{
					m_SettingManager.RemoveConfig(config);
					m_ConfigEditors.Remove(config);
					return;
				}
			}

			EditorGUILayout.EndHorizontal();

			// 配置内容
			EditorGUILayout.Space(5);

			if (!m_ConfigEditors.ContainsKey(config) || m_ConfigEditors[config] == null)
			{
				m_ConfigEditors[config] = UnityEditor.Editor.CreateEditor(config);
			}

			if (m_ConfigEditors.ContainsKey(config) && m_ConfigEditors[config] != null)
			{
				EditorGUI.indentLevel++;
				m_ConfigEditors[config].OnInspectorGUI();
				EditorGUI.indentLevel--;
			}

			EditorGUILayout.EndVertical();
			EditorGUILayout.Space(5);
		}

		private void ShowAddConfigMenu()
		{
			GenericMenu menu = new GenericMenu();

			// 添加预定义的配置类型
			menu.AddItem(new GUIContent("Global Settings"), false, () => CreateAndAddConfig<GlobalSettings>());
			menu.AddItem(new GUIContent("Asset Settings"), false, () => CreateAndAddConfig<AssetSettings>());
			menu.AddSeparator("");
			menu.AddItem(new GUIContent("Select already asset..."), false, SelectExistingConfig);

			menu.ShowAsContext();
		}

		private void CreateAndAddConfig<T>() where T : ScriptableObject
		{
			string defaultName = typeof(T).Name;
			string path = UnityEditor.EditorUtility.SaveFilePanelInProject(
					"create config",
					defaultName,
					"asset",
					"select save config folder");

			if (!string.IsNullOrEmpty(path))
			{
				T config = ScriptableObject.CreateInstance<T>();
				AssetDatabase.CreateAsset(config, path);
				m_SettingManager.AddConfig(config);
				AssetDatabase.SaveAssets();
				AssetDatabase.Refresh();
				RefreshEditors();

				// 选中新创建的配置
				Selection.activeObject = config;
				EditorGUIUtility.PingObject(config);
			}
		}

		private void SelectExistingConfig()
		{
			string path = UnityEditor.EditorUtility.OpenFilePanel("select config", "Assets", "asset");
			if (!string.IsNullOrEmpty(path))
			{
				// 转换为相对路径
				if (path.StartsWith(Application.dataPath))
				{
					path = "Assets" + path.Substring(Application.dataPath.Length);
				}

				ScriptableObject config = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
				if (config != null)
				{
					m_SettingManager.AddConfig(config);
					RefreshEditors();
				}
				else
				{
					UnityEditor.EditorUtility.DisplayDialog("错误", "选择的文件不是有效的 ScriptableObject 配置文件", "确定");
				}
			}
		}

		private void RefreshEditors()
		{
			m_ConfigEditors.Clear();
			foreach (var config in m_SettingManager.Configs)
			{
				if (config != null)
				{
					m_ConfigEditors[config] = UnityEditor.Editor.CreateEditor(config);
				}
			}
		}

		private void SaveAllConfigs()
		{
			foreach (var config in m_SettingManager.Configs)
			{
				if (config != null)
				{
					UnityEditor.EditorUtility.SetDirty(config);
				}
			}

			m_SettingManager.Save();
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();

			Debug.Log("所有配置文件已保存");
		}

		[SettingsProvider]
		public static SettingsProvider CreateCustomConfigSettingsProvider()
		{
			return new FrameworkSettingsProvider("Project/Framework Settings");
		}
	}
}