// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ProtoEditor.cs
// Time:        2024-06-28 15:32:03
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PackProtoEditor 消息协议导出快捷方式
// ========================================================================

using System.Collections;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	public class PackProtoEditor : UnityEditor.Editor
	{
		/// <summary>
		/// 导出协议文件。
		/// </summary>
		[MenuItem("Tools/导表和协议/导出协议Proto", false, 500)]
		private static void ExportProtoAll()
		{
			EditorCoroutine.StartCoroutine(ExportProtoWithProgress());
		}

		private static IEnumerator ExportProtoWithProgress()
		{
			string shellPath = $"{Application.dataPath}/../../../Public/ProtoBufer/Run.bat";

			UnityEditor.EditorUtility.DisplayProgressBar("Exporting Proto Files", "Running Script...", 0.5f);
			bool success = EditorUtility.Shell.RunCmdScript(shellPath);
			UnityEditor.EditorUtility.DisplayProgressBar("Exporting Proto Files", "Finalizing...", 0.9f);
			yield return 1;
			UnityEditor.EditorUtility.ClearProgressBar();

			if (success)
			{
				UnityEditor.EditorUtility.DisplayDialog("Tips", "Export Proto Success!", "Ok");
			}
			else
			{
				UnityEditor.EditorUtility.DisplayDialog("Tips", "Export Proto Failure!", "Ok");
			}
		}
	}
}