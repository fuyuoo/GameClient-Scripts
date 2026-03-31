// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    EditorUtilityX.Shell.cs
// Time:        2024-1-4 15:43:21
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2024.3.30
// Description: 编辑器辅助类，脚本实行相关辅助类。
// ========================================================================

using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace GameFrameworkEditor
{
	public static partial class EditorUtility
	{
        public static class Shell
        {
            /// <summary>
            /// 运行指定路径的 .bat or shell 脚本并传递参数。
            /// </summary>
            /// <param name="scriptPath">文件的完整路径。</param>
            /// <param name="arguments">传递给文件的参数。</param>
            /// <returns>如果执行成功返回 true，否则返回 false。</returns>
            public static bool RunCmdScript(string scriptPath, string[] arguments = null)
            {
                if (!System.IO.File.Exists(scriptPath))
                {
                    UnityEngine.Debug.LogError("Script not found: " + scriptPath);
                    return false;
                }

                ProcessStartInfo processInfo = new ProcessStartInfo();
                processInfo.FileName = scriptPath;
                if (arguments != null)
                {
                    foreach (string argument in arguments)
                    {
                        processInfo.ArgumentList.Add(argument);
                    }
                }

                processInfo.RedirectStandardOutput = true;
                processInfo.RedirectStandardError = true;
                processInfo.CreateNoWindow = true;
                processInfo.UseShellExecute = false;
                processInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(scriptPath) ?? string.Empty;

                try
                {
                    using (Process process = Process.Start(processInfo))
                    {
                        if (Application.platform == RuntimePlatform.WindowsEditor ||
                            Application.platform == RuntimePlatform.WindowsPlayer)
                        {
                            process.StartInfo.FileName = "cmd.exe";
                        }
                        else if (Application.platform == RuntimePlatform.OSXEditor ||
                                 Application.platform == RuntimePlatform.OSXPlayer)
                        {
                            process.StartInfo.FileName = "/bin/bash";
                        }
                        process.OutputDataReceived += ((_, args) =>
                        {
                            if (!string.IsNullOrEmpty(args.Data))
                            {
                                UnityEngine.Debug.Log(args.Data);
                            }
                        });
                        process.ErrorDataReceived += (_, args) =>
                        {
                            if (!string.IsNullOrEmpty(args.Data))
                            {
                                UnityEngine.Debug.LogError(args.Data);
                            }
                        };
                        
                        // 获取标准输出和错误输出
                        string output = process.StandardOutput.ReadToEnd();
                        string error = process.StandardError.ReadToEnd();

                        process.WaitForExit();

                        // 检查退出代码
                        if (process.ExitCode == 0)
                        {
                            UnityEngine.Debug.Log("Script file executed successfully.");
                            if (!string.IsNullOrEmpty(output))
                            {
                                UnityEngine.Debug.Log("Output: " + output);
                            }
                            return true;
                        }
                        else
                        {
                            UnityEngine.Debug.LogError("Script file execution failed with exit code: " + process.ExitCode);
                            if (!string.IsNullOrEmpty(error))
                            {
                                UnityEngine.Debug.LogError("Error: " + error);
                            }
                            return false;
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    UnityEngine.Debug.LogError("Error executing Script file: " + ex.Message);
                    return false;
                }
            }
        }
    }
}