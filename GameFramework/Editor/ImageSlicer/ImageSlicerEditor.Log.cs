using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System;

namespace GameFrameworkEditor
{
    public partial class ImageSlicerEditor : EditorWindow
    {
        private string logFolderPath;
        private string logFilePath;

        void CreateLog()
        {
            logFolderPath = Path.Combine(Application.dataPath, "../Logs");
            Directory.CreateDirectory(logFolderPath);

            string fileName = DateTime.Now.ToString("yyyyMMdd-HH") + ".txt";
            fileName = "ImageSlicer_" + fileName;
            logFilePath = Path.Combine(logFolderPath, fileName);

            using (File.Create(logFilePath))
            {
            }
        }

        void HandleLog(string logString)
        {
            StringBuilder logEntry = new StringBuilder();
            logEntry.AppendLine($"[{DateTime.Now:HH:mm:ss.fff}] {logString}");

            File.AppendAllText(logFilePath, logEntry.ToString());
        }
    }
}