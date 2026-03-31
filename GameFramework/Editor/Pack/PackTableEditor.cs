// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PackTableEditor.cs
// Time:        2024-06-28 15:32:03
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PackTableEditor 配置表导出工具
// ========================================================================

using System.Collections;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	public class PackTableEditor: UnityEditor.Editor
	{
		private static readonly string s_ClientBatPath = $"{Application.dataPath}/../../../Public/Tables/1_客户端导表.bat";
		private static readonly string s_ServerBatPath = $"{Application.dataPath}/../../../Public/Tables/2_服务器导表.bat";
		private static readonly string s_AllBatPath = $"{Application.dataPath}/../../../Public/Tables/3_客户端+服务器导表.bat";
		
		/// <summary>
		/// 一键导出表格前端。
		/// </summary>
		[MenuItem("Tools/导表和协议/导出客户端表", false, 100)]
		private static void ExportTableClient()
		{
			EditorCoroutine.StartCoroutine(ExportProtoWithProgress(s_ClientBatPath));
		}
		
		/// <summary>
		/// 一键导出表格前端。
		/// </summary>
		[MenuItem("Tools/导表和协议/导出服务器表", false, 200)]
		private static void ExportTableServer()
		{
			EditorCoroutine.StartCoroutine(ExportProtoWithProgress(s_ServerBatPath));
		}
		
		/// <summary>
		/// 一键导出表格前端。
		/// </summary>
		[MenuItem("Tools/导表和协议/导出客户端+服务器表", false, 300)]
		private static void ExportTableAll()
		{
			EditorCoroutine.StartCoroutine(ExportProtoWithProgress(s_AllBatPath));
		}

		/// <summary>
		/// 执行Shell脚本。
		/// </summary>
		/// <param name="shellPath"></param>
		/// <returns></returns>
		private static IEnumerator ExportProtoWithProgress(string shellPath)
		{
			UnityEditor.EditorUtility.DisplayProgressBar("Exporting Table Files", "Running Script...", 0.5f);
			bool success = EditorUtility.Shell.RunCmdScript(shellPath);
			UnityEditor.EditorUtility.DisplayProgressBar("Exporting Table Files", "Finalizing...", 0.9f);
			yield return 1;
			UnityEditor.EditorUtility.ClearProgressBar();

			if (success)
			{
				UnityEditor.EditorUtility.DisplayDialog("Tips", "Export Table Success!", "Ok");
			}
			else
			{
				UnityEditor.EditorUtility.DisplayDialog("Tips", "Export Table Failure!", "Ok");
			}
		}
	}
}