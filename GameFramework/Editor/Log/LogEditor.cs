using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Callbacks;

namespace GameFrameworkEditor
{
    /// <summary>
    /// Unity Console Log双击跳转功能
    /// 实现双击日志时直接定位到实际调用日志的函数，而不是跳转到日志封装类内部
    /// </summary>
    public static class LogEditor
    {
        private static bool IS_PROCESSING;

        private static string SCRIPT_ROOT = "Assets/Scripts/GameFramework/Runtime/Core/Log";

        [OnOpenAsset(0)]
        public static bool OnOpenAsset(int instanceID, int line)
        {
            if (IS_PROCESSING)
            {
                return false;
            }

            var assetPath = AssetDatabase.GetAssetPath(instanceID);

            // 只有直接双击日志，即OnOpenAsset打开GameDebugSystem才会搜索调用堆栈
            // 否则返回false，不做任何操作
            if (!assetPath.Contains(SCRIPT_ROOT))
                return false;

            IS_PROCESSING = true;
            try
            {
                // 获取当前选中的日志的堆栈跟踪信息
                string stackTrace = GetStackTrace();
                if (string.IsNullOrEmpty(stackTrace))
                {
                    return false;
                }

                // 解析堆栈跟踪，找到实际调用日志的代码位置
                string[] lines = stackTrace.Split('\n');
                foreach (string logLine in lines)
                {
                    // 跳过Log相关脚本
                    if (logLine.Contains(" (at ") && !logLine.Contains(SCRIPT_ROOT))
                    {
                        int startIndex = logLine.LastIndexOf("(at ", StringComparison.Ordinal) + 4;
                        int endIndex = logLine.LastIndexOf(")", StringComparison.Ordinal);

                        if (startIndex > 0 && endIndex > startIndex)
                        {
                            string pathLine = logLine.Substring(startIndex, endIndex - startIndex);

                            // 兼容Windows路径中的盘符冒号，使用最后一个冒号区分行号
                            int lastColonIndex = pathLine.LastIndexOf(':');
                            if (lastColonIndex > 0 && lastColonIndex < pathLine.Length - 1)
                            {
                                string filePath = pathLine.Substring(0, lastColonIndex);
                                string linePart = pathLine.Substring(lastColonIndex + 1);
                                if (int.TryParse(linePart, out int fileLine))
                                {
                                    // 打开对应的代码文件并跳转到指定行
                                    UnityEngine.Object obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(filePath);
                                    if (obj != null)
                                    {
                                        AssetDatabase.OpenAsset(obj, fileLine);
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }

                return false;
            }
            finally
            {
                IS_PROCESSING = false;
            }
        }

        /// <summary>
        /// 获取当前选中日志的堆栈跟踪信息
        /// </summary>
        private static string GetStackTrace()
        {
            try
            {
                Assembly editorWindowAssembly = typeof(EditorWindow).Assembly;
                Type consoleWindowType = editorWindowAssembly.GetType("UnityEditor.ConsoleWindow");

                if (consoleWindowType == null)
                {
                    return null;
                }

                FieldInfo consoleWindowFieldInfo =
                    consoleWindowType.GetField("ms_ConsoleWindow", BindingFlags.Static | BindingFlags.NonPublic);
                if (consoleWindowFieldInfo == null)
                {
                    return null;
                }

                EditorWindow consoleWindow = consoleWindowFieldInfo.GetValue(null) as EditorWindow;

                if (consoleWindow == null || consoleWindow != EditorWindow.focusedWindow)
                {
                    return null;
                }

                FieldInfo activeTextFieldInfo =
                    consoleWindowType.GetField("m_ActiveText", BindingFlags.Instance | BindingFlags.NonPublic);
                if (activeTextFieldInfo == null)
                {
                    return null;
                }

                return (string)activeTextFieldInfo.GetValue(consoleWindow);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}