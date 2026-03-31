#if UNITY_EDITOR
using System.IO;
using UnityEditor;
namespace GameFramework.Logic
{
    public static class UIEditorUtility
    {
        public const string AllUIRootFolder = "Assets/GameResource/UIResource/UIPrefab";
        public const string AllScriptsRootFolder = "Assets/Scripts/CyStarRoad/UILogic/";
        public const string UILogicSpace = "HotFix_Project";
        public const string AutoGenFileEx = "_AutoGen.cs";
        public const string LogicFileEx = "_Logic.cs";
        
        public const string AutoGenRegionStart = "#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======";
        public const string AutoGenRegionEnd = "#endregion";
        
        public static void GenerateUILogicScripts(string className, bool isUICom = false)
        {
            var folderPath = isUICom ? Path.Combine(AllScriptsRootFolder, "UICom") : Path.Combine(AllScriptsRootFolder, className);
            
            // 1: 创建目录结构
            AssetDatabase.CreateFolder(Path.GetDirectoryName(folderPath), Path.GetFileName(folderPath));

            string LogicScriptPath = folderPath + "/" + className + LogicFileEx;
            string AutoGenScriptPath = folderPath + "/" + className + AutoGenFileEx;

            // 读取模板文件
            string templateFolderPath = "Assets/Editor/UIEditor/Templates/";
            string autoGenTemplateContent = File.ReadAllText(templateFolderPath + "AutoGenTemplate.txt");
            var logicFileName = isUICom ? "LogicComTemplate.txt" : "LogicTemplate.txt";
            string logicTemplateContent = File.ReadAllText(templateFolderPath + logicFileName);

            // 替换模板变量
            var logicClassName = className + LogicFileEx.Replace(".cs", string.Empty);
            autoGenTemplateContent = autoGenTemplateContent.Replace("#{NAMESPACE}", UILogicSpace);
            autoGenTemplateContent = autoGenTemplateContent.Replace("#{CLASS_NAME}", logicClassName);

            logicTemplateContent = logicTemplateContent.Replace("#{NAMESPACE}", UILogicSpace);
            logicTemplateContent = logicTemplateContent.Replace("#{CLASS_NAME}", logicClassName);

            // 写入 AutoGen.cs 文件
            using (StreamWriter sw = File.CreateText(AutoGenScriptPath))
            {
                sw.Write(autoGenTemplateContent);
            }

            // 写入 Logic.cs 文件
            using (StreamWriter sw = File.CreateText(LogicScriptPath))
            {
                sw.Write(logicTemplateContent);
            }
        }
    }
}
#endif