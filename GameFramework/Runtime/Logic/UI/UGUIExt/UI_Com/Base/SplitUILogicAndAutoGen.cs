#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;

namespace GameFramework.Logic
{
    public class SplitUILogicAndAutoGen
    {
        private const string AutoGenTemplatePath = "Assets/Editor/UIEditor/Templates/AutoGenTemplate.txt";

        [MenuItem("游戏工具箱/8：UI_Logic相关/5：拆分Logic代码和绑定代码", false, 8)]
        public static void ProcessAllLogicFile()
        {
            Debug.Log("Starting UI Logic and AutoGen split...");

            if (!Directory.Exists(UIEditorUtility.AllScriptsRootFolder))
            {
                Debug.LogError($"UI Logic root folder not found: {UIEditorUtility.AllScriptsRootFolder}");
                return;
            }

            if (!File.Exists(AutoGenTemplatePath))
            {
                Debug.LogError($"AutoGen template file not found: {AutoGenTemplatePath}");
                return;
            }

            string templateContent = File.ReadAllText(AutoGenTemplatePath);
            string[] allScriptFiles =
                Directory.GetFiles(UIEditorUtility.AllScriptsRootFolder, "*.cs", SearchOption.AllDirectories);
            string[] logicFiles = allScriptFiles
                .Where(file => !Path.GetFileName(file).EndsWith(UIEditorUtility.AutoGenFileEx)).ToArray();

            foreach (string logicFilePath in logicFiles)
            {
                ProcessLogicFile(logicFilePath, templateContent);
            }

            Debug.Log("UI Logic and AutoGen split finished.");
            AssetDatabase.Refresh();
        }

        public static void ProcessSingleLogicFile(string logicFilePath)
        {
            string templateContent = File.ReadAllText(AutoGenTemplatePath);
            ProcessLogicFile(logicFilePath, templateContent);
        }

        private static void ProcessLogicFile(string logicFilePath, string templateContent)
        {
            string logicFileName = Path.GetFileNameWithoutExtension(logicFilePath);
            string autoGenFilePath;
            if (logicFilePath.EndsWith(UIEditorUtility.LogicFileEx))
            {
                autoGenFilePath = logicFilePath.Replace(UIEditorUtility.LogicFileEx, UIEditorUtility.AutoGenFileEx);
            }
            else
            {
                autoGenFilePath = logicFilePath.Replace(".cs", UIEditorUtility.AutoGenFileEx);
            }

            var autoGenFileName = Path.GetFileNameWithoutExtension(autoGenFilePath);
            Debug.Log($"Processing {logicFileName}...");

            string logicContent = File.ReadAllText(logicFilePath);

            string autoGenContentToMove = ExtractAutoGenRegion(logicContent);
            if (string.IsNullOrEmpty(autoGenContentToMove))
            {
                Debug.LogWarning($"AutoGen region not found in {logicFileName}. Skipping.");
                return;
            }

            string modifiedLogicContent = RemoveAutoGenRegion(logicContent);
            modifiedLogicContent =
                Regex.Replace(modifiedLogicContent, @"public\s+(sealed\s+)?class", "public partial class");

            if (!File.Exists(autoGenFilePath))
            {
                Debug.Log($"Creating AutoGen file: {autoGenFileName}");
                string namespaceName = GetNamespace(logicContent);
                string className = GetClassName(logicContent);

                string newAutoGenContent = templateContent
                    .Replace("#{NAMESPACE}", namespaceName)
                    .Replace("#{CLASS_NAME}", className);

                newAutoGenContent = InsertAutoGenContentIntoTemplate(newAutoGenContent, autoGenContentToMove);

                File.WriteAllText(autoGenFilePath, newAutoGenContent);
            }
            else
            {
                Debug.Log($"Updating existing AutoGen file: {autoGenFileName}");
                string autoGenContent = File.ReadAllText(autoGenFilePath);

                string modifiedAutoGenContent = InsertAutoGenContentIntoTemplate(autoGenContent, autoGenContentToMove);

                File.WriteAllText(autoGenFilePath, modifiedAutoGenContent);
            }

            File.WriteAllText(logicFilePath, modifiedLogicContent);

            Debug.Log($"Finished processing {logicFileName}.");
        }

        private static string ExtractAutoGenRegion(string content)
        {
            string pattern =
                $@"{Regex.Escape(UIEditorUtility.AutoGenRegionStart)}(.*?){Regex.Escape(UIEditorUtility.AutoGenRegionEnd)}";
            Match match = Regex.Match(content, pattern, RegexOptions.Singleline);

            if (match.Success)
            {
                return match.Value;
            }

            return null;
        }

        private static string RemoveAutoGenRegion(string content)
        {
            string pattern =
                $@"\s*{Regex.Escape(UIEditorUtility.AutoGenRegionStart)}.*?{Regex.Escape(UIEditorUtility.AutoGenRegionEnd)}\s*";
            return Regex.Replace(content, pattern, "\n\t\t", RegexOptions.Singleline);
        }

        private static string InsertAutoGenContentIntoTemplate(string autoGenTemplateContent, string contentToInsert)
        {
            string pattern =
                $@"{Regex.Escape(UIEditorUtility.AutoGenRegionStart)}(.*?){Regex.Escape(UIEditorUtility.AutoGenRegionEnd)}";
            string replacement = contentToInsert;
            return Regex.Replace(autoGenTemplateContent, pattern, replacement, RegexOptions.Singleline);
        }


        private static string GetNamespace(string content)
        {
            Match match = Regex.Match(content, @"namespace\s+([a-zA-Z0-9_.]+)", RegexOptions.Singleline);
            if (match.Success && match.Groups.Count > 1)
            {
                return match.Groups[1].Value;
            }

            return "GameFramework.Logic";
        }

        private static string GetClassName(string content)
        {
            Match match = Regex.Match(content, @"public\s+sealed\s+partial\s+class\s+([a-zA-Z0-9_]+)\s*:",
                RegexOptions.Singleline);
            if (match.Success && match.Groups.Count > 1)
            {
                return match.Groups[1].Value;
            }

            match = Regex.Match(content, @"class\s+([a-zA-Z0-9_]+)", RegexOptions.Singleline);
            if (match.Success && match.Groups.Count > 1)
            {
                return match.Groups[1].Value;
            }

            return "UnknownClass";
        }
    }
}
#endif